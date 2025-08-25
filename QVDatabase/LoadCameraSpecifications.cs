using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Xml.Serialization;

namespace QVDatabase
{
    public class LoadCameraSpecifications
    {
        /// <summary>
        /// Get the CameraSpecifications.  Must lock CameraSpecifications every time this variable is accessed.
        /// </summary>
        public CameraSpecifications CameraSpecificationsAccess
        {
            get { return _cameraSpecifications; }
        }

        /// <summary>
        /// This object must be locked whenver CameraSpecifications is accessed.
        /// </summary>
        public object CameraSpecificationsLock
        {
            get { return _cameraSpecificationsLock; }
        }

        /// <summary>
        /// This event indicates that the CameraSpecifications was just loaded from the file.
        /// </summary>
        public event EventHandler<LoadedCameraSpecificationsFromFileEventArgs> LoadedCameraSpecificationsFromFileEvent;

        /// <summary>
        /// This event indicates that the file has changed.  It is triggered from the file watcher.
        /// </summary>
        public event EventHandler<CameraSpecificationsFileChangedArgs> CameraSpecificationsFileChangedEvent;

        void _fileSystemWatcher_Changed(object sender, FileSystemEventArgs e)
        {
            if (e.FullPath == _currentFileName)
            {
                // turn off the rising of events while we wait
                _fileSystemWatcher.EnableRaisingEvents = false;
                // Sleep for a few seconds to allow the file to be written.
                // If this sleep value is too short, it may cause a double "changed"
                // notification.  This would not be a big deal, except for extra processing
                // time to load the camera specifications twice.  This should not take time from other tasks
                // since the file watcher calls are on a seperate worker thread.
                System.Threading.Thread.Sleep(5000);
                DateTime lastWriteTime = File.GetLastWriteTime(_currentFileName);
                // check to last time the file was written.
                // this avoids multiple events from the file watcher.
                if (lastWriteTime != _lastRead)
                {
                    // the camera specifications file has changed
                    bool cameraSpecificationsLoadedOk;
                    string exceptionErrorMessage;
                    LoadCameraSpecificationsFromFile(
                        _currentFileName,
                        out cameraSpecificationsLoadedOk,
                        out exceptionErrorMessage);

                    // only do this if the camera specifications was loaded ok
                    if (cameraSpecificationsLoadedOk == true)
                    {
                        // send an event to indicate that the camera specifications file has changed
                        CameraSpecificationsFileChangedEvent?.Invoke(this, new CameraSpecificationsFileChangedArgs(_currentFileName, _previouslySaved));
                        _previouslySaved = false;

                        _lastRead = lastWriteTime;
                    }
                }
                // turn back on the rising of events while we wait
                _fileSystemWatcher.EnableRaisingEvents = true;
            }
        }

        /// <summary>
        /// This loads a camera specifications.
        /// </summary>
        /// <param name="filename">The filename of the camera specifications.</param>
        /// <param name="cameraSpecificationsLoadedOk">
        /// This is true if the camera specifications was loaded ok.</param>
        /// <param name="exceptionErrorMessage">This is the exception message if there was a problem loading the camera specifications.</param>
        /// <returns>True if successful in loading the filename.  False if the filename is not loaded correctly.</returns>
        public void LoadCameraSpecificationsFromFile(
            string filename,
            out bool cameraSpecificationsLoadedOk,
            out string exceptionErrorMessage)
        {
            _currentFileName = filename;

            if (_fileSystemWatcher != null)
            {
                _fileSystemWatcher.Dispose();
                _fileSystemWatcher = null;
            }
            // open the camera specifications
            _cameraSpecificationsLoadedOk = LoadCameraSpecificationsFile(
                filename,
                out exceptionErrorMessage);

            // announce that the camera specifications has changed
            LoadedCameraSpecificationsFromFileEvent?.Invoke(this, new LoadedCameraSpecificationsFromFileEventArgs(filename, _cameraSpecificationsLoadedOk, exceptionErrorMessage));

            if (_cameraSpecificationsLoadedOk == true)
            {
                // monitor the camera specifications for changes
                string currentFilePath = Path.GetDirectoryName(_currentFileName);
                _fileSystemWatcher = new FileSystemWatcher();
                _fileSystemWatcher.Path = currentFilePath;
                _fileSystemWatcher.NotifyFilter = NotifyFilters.LastWrite;
                _fileSystemWatcher.Changed += new FileSystemEventHandler(_fileSystemWatcher_Changed);
                _fileSystemWatcher.EnableRaisingEvents = true;
            }

            // set the exception error message
            _exceptionErrorMessage = exceptionErrorMessage;

            // return the indicators to show if the camera specifications loaded ok.
            cameraSpecificationsLoadedOk = _cameraSpecificationsLoadedOk;
        }

        private bool LoadCameraSpecificationsFile(
            string filename,
            out string exceptionErrorMessage)
        {
            object test = null;
            exceptionErrorMessage = "";
            bool loadedOk = false;
            XmlSerializer serializer = new XmlSerializer(typeof(CameraSpecifications));

            // see if the data file does not exist
            if (Task.Run<Exists.ExistsResult>(async () => await Exists.FileExistsAsync(filename, 10000)).Result.Exists == false)
            {
                // the camera specifications does not exist
                exceptionErrorMessage = filename + " does not exist";
                loadedOk = false;
            }
            else
            {
                FileStream fileStream = null;
                // try to load the file
                try
                {
                    // wait for the file to load
                    // open this file for read only.
                    fileStream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    test = serializer.Deserialize(fileStream) as CameraSpecifications;
                    if (test != null)
                    {
                        lock (_cameraSpecificationsLock)
                        {
                            _cameraSpecifications = test as CameraSpecifications;
                        }
                    }

                    loadedOk = true;
                }
                catch (Exception ex)
                {
                    // if we wanted to lock the file, but an error occurred and the filestream is open, then close the filestream
                    if (fileStream != null)
                    {
                        fileStream.Close();
                        fileStream = null;
                    }
                    // a problem has occured with loading the file
                    exceptionErrorMessage = filename + " failed to open Exception Message: " + ex.Message;
                    if (ex.InnerException != null)
                        exceptionErrorMessage += " Inner Exception Message: " + ex.InnerException.Message;

                    // see if an IOException error occurred.  If so, we assume that someone else is editing the camera specifications.
                    if (ex is IOException)
                        exceptionErrorMessage += "\r\nCould not load the Camera Specifications.  Someone else is editing the Camera Specifications.";
                }
                finally
                {
                    // if we are not locking the file and the file stream was opened, then close the filestream.
                    if (fileStream != null)
                    {
                        fileStream.Close();
                        fileStream = null;
                    }
                }
            }

            return loadedOk;
        }

        public bool SaveCameraSpecificationsToFile(
            string filename,
            out string error)
        {
            bool savedOk = false;
            error = "";
            XmlSerializer serializer = new XmlSerializer(typeof(CameraSpecifications));

            // Mark the flag as true before we start saving the file.  This way, when the file watcher fires that
            // the file has changed, it can use this flag to determine if the file watcher fired because of a file save.
            _previouslySaved = true;

            FileStream fileStream = null;
            try
            {
                fileStream = new FileStream(filename, FileMode.OpenOrCreate, FileAccess.Write);
                fileStream.SetLength(0);
                lock (_cameraSpecificationsLock)
                {
                    serializer.Serialize(fileStream, _cameraSpecifications);
                }

                savedOk = true;
            }
            catch (Exception ex)
            {
                // a problem has occured with saving the file
                if (ex.GetType() == typeof(IOException))
                    error = String.Format("Error saving file. {0}", ex.Message);
                else if (ex.GetType() == typeof(UnauthorizedAccessException))
                    error = String.Format("Error Saving file.  This file is read only. {0}", ex.Message);
                else if (ex.GetType() == typeof(InvalidOperationException))
                    error = String.Format("Error serializing file. {0}", ex.Message);
            }
            finally
            {
                if (fileStream != null)
                {
                    fileStream.Close();
                    fileStream = null;
                }
            }

            return savedOk;
        }

        #region Properties

        /// <summary>
        /// This is true if the camera specifications was loaded ok.
        /// </summary>
        public bool CameraSpecificationsLoadedOk
        {
            get { return _cameraSpecificationsLoadedOk; }
        }

        #endregion

        public class LoadedCameraSpecificationsFromFileEventArgs : EventArgs
        {
            public LoadedCameraSpecificationsFromFileEventArgs(string filename, bool loadedOk, string exceptionErrorMessage)
            {
                _filename = filename;
                _loadedOk = loadedOk;
                _exceptionErrorMessage = exceptionErrorMessage;
            }

            public string Filename
            {
                get { return _filename; }
                set { _filename = value; }
            }

            public bool LoadedOk
            {
                get { return _loadedOk; }
                set { _loadedOk = value; }
            }

            public string ExceptionErrorMessage
            {
                get { return _exceptionErrorMessage; }
                set { _exceptionErrorMessage = value; }
            }

            private string _filename;
            private bool _loadedOk;
            private string _exceptionErrorMessage;
        }

        public class CameraSpecificationsFileChangedArgs : EventArgs
        {
            public CameraSpecificationsFileChangedArgs(string filename, bool previouslySaved)
            {
                _filename = filename;
                _previouslySaved = previouslySaved;
            }

            public string Filename
            {
                get { return _filename; }
                set { _filename = value; }
            }

            public bool PreviouslySaved
            {
                get { return _previouslySaved; }
                set { _previouslySaved = value; }
            }

            private string _filename;
            private bool _previouslySaved;
        }

        CameraSpecifications _cameraSpecifications = new CameraSpecifications();
        object _cameraSpecificationsLock = new object();
        string _currentFileName = "";
        FileSystemWatcher _fileSystemWatcher = null;
        /// <summary>
        /// This flag indicates that the camera specifications was previously saved by the save function.
        /// </summary>
        bool _previouslySaved = false;

        bool _cameraSpecificationsLoadedOk = false;
        string _exceptionErrorMessage = "";

        DateTime _lastRead = DateTime.MinValue;
    }
}
