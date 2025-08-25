using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Threading;

namespace QVDatabase
{
    /// <summary>
    /// This class is used as an intermediary between the actual file watcher and the code that needs
    /// to get a FileChangedEvent.  Because the file watcher event can fire multiple times when the file is changed,
    /// this filters out the events.  The waitTimeForFileWatcher is a time that restarts every time a new 
    /// file watcher event happens for the same file.  Once that time elapses, it calls the FireChangedEvent.
    /// </summary>
    public class FileWatcherHandler : IDisposable
    {
        public event EventHandler<FileChangedArgs> FileChangedEvent;

        public FileWatcherHandler()
        {
            _watcher.Changed += _watcher_Changed;
        }

        public FileWatcherHandler(
            string path,
            string filter,
            NotifyFilters notifyFilters = NotifyFilters.LastWrite,
            bool includeSubdirectories = false,
            int waitTimeForFileWatcher = 30000)
        {
            _watcher.Changed += _watcher_Changed;
            Setup(
                path,
                filter,
                notifyFilters,
                includeSubdirectories,
                waitTimeForFileWatcher);
        }

        public void Dispose()
        {
            _watcher.Dispose();
            lock (_fileTimer)
            {
                // cancel all
                // Copy the _fileTime.Values to a new ctsList so that the cts can be 
                // cancelled and disposed.  By copying this, it fixes an exception that could occur.
                // When the CTS is cancelled, the same user interface thread bounces back to the code 
                // that was waiting in a delay function that was cancelled by this CTS.  When it bounced 
                // to that other code, it would get an exception error because that code removed an item
                // from the _fileTimer.Values list.  When the UI bounces back to this code, it was in a 
                // foreach loop that depeneded on no changes to the _fileTimer.Values.  The _fileTimer.Values
                // however, was changed.  This caused an exception.  I fixed this by copying the _fileTimer.Values
                // to a ctsList.  This fixed the exception from happening.
                List<CancellationTokenSource> ctsList = _fileTimer.Values.ToList();
                foreach (CancellationTokenSource cts in ctsList)
                {
                    cts.Cancel();
                    cts.Dispose();
                }
            }
        }

        /// <summary>
        /// Sets up the file watcher to start watching for events.
        /// </summary>
        /// <param name="path">The path to the folder to watch.</param>
        /// <param name="filter">This filters out the filename or filenames.</param>
        /// <param name="waitTimeForFileWatcher">The time to wait for the filewatcher to settle.</param>
        public void Setup(
            string path,
            string filter,
            NotifyFilters notifyFilters = NotifyFilters.LastWrite,
            bool includeSubdirectories = false,
            int waitTimeForFileWatcher = 30000)
        {
            _watcher.Path = path;
            _watcher.Filter = filter;
            _watcher.NotifyFilter = notifyFilters;
            _watcher.IncludeSubdirectories = includeSubdirectories;
            _waitTimeForFileWatcher = waitTimeForFileWatcher;
            _watcher.EnableRaisingEvents = true;
        }

        /// <summary>
        /// This function will add the Created event to the file watcher.
        /// However, the _watcher_Changed event will be connected.
        /// Once that event fires the FileChangedEvent, the event handler should 
        /// check to see if the file is changed or deleted.
        /// </summary>
        public void MonitorCreatedEvents()
        {
            _watcher.Created += _watcher_Changed;
        }

        /// <summary>
        /// This function will add the Deleted event to the file watcher.
        /// However, the _watcher_Changed event will be connected.
        /// Once that event fires the FileChangedEvent, the event handler should 
        /// check to see if the file is changed or deleted.
        public void MonitorDeletedEvents()
        {
            _watcher.Deleted += _watcher_Changed;
        }

        private void _watcher_Changed(object sender, FileSystemEventArgs e)
        {
            // Call the WatcherChangedAsync as a task.  This way we do not hold up the file watcher event.
            Task.Run(() => WatcherChangedAsync(e.FullPath));
        }

        async private void WatcherChangedAsync(string fullPath)
        {
            string fileName = Path.GetFileName(fullPath);
            string extension = Path.GetExtension(fileName);
            CancellationTokenSource cts = null;
            // lock the dictionary
            lock (_fileTimer)
            {
                // see if we have this entry in the dictionary
                if (_fileTimer.ContainsKey(fullPath))
                    // extend the timeout time
                    _fileTimer[fullPath].CancelAfter(_waitTimeForFileWatcher);
                else
                {
                    // create a new cts
                    cts = new CancellationTokenSource(_waitTimeForFileWatcher);
                    // add it to the dictionary
                    _fileTimer.Add(
                        fullPath,
                        cts);
                }
            }
            // see if a new cts was created
            if (cts != null)
            {
                try
                {
                    // Wait for double the time.  The cts should timeout first.
                    await Task.Delay(_waitTimeForFileWatcher * 2, cts.Token);
                }
                catch (Exception ex)
                {
                    // do nothing
                }
                
                // lock the dictionary
                lock (_fileTimer)
                {
                    if (_fileTimer.ContainsKey(fullPath))
                    {
                        // dispose of the cts
                        _fileTimer[fullPath].Dispose();
                        // remove this item
                        _fileTimer.Remove(fullPath);
                    }
                }
                
                // invoke a call to indicate the file has changed
                FileChangedEvent?.Invoke(this, new FileChangedArgs(fullPath));
            }
        }

        public class FileChangedArgs : EventArgs
        {
            public FileChangedArgs(string filename)
            {
                _filename = filename;
            }

            public string Filename
            {
                get { return _filename; }
                set { _filename = value; }
            }

            private string _filename;
        }

        /// <summary>
        /// This is the actual file watcher.
        /// </summary>
        private FileSystemWatcher _watcher = new FileSystemWatcher();
        /// <summary>
        /// This is the time that we will wait for the file watcher to settle down.
        /// </summary>
        private int _waitTimeForFileWatcher = 30000;
        /// <summary>
        /// This is used to time a file that the filewatcher records.
        /// It is in the format of string Filename and a CancellationTokenSource used as a timer.
        /// Because multiple threads can access this, it should be locked when it is used.
        /// </summary>
        private Dictionary<string, CancellationTokenSource> _fileTimer =
            new Dictionary<string, CancellationTokenSource>();
    }
}
