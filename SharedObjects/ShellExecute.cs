using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Diagnostics;
using System.Threading;
using log4net;

namespace SharedObjects
{
    /// <summary>
    /// This class is used to control the executing of a command shell.  Everything is static so only one command 
    /// can be called at a time.
    /// </summary>
    public class ShellExecute
    {
        static ILog _log = LogManager.GetLogger("AllEvent");

        /// <summary>
        /// Calls an external program.  Just like calling a program in the command prompt.
        /// </summary>
        /// <param name="workingDirectory">This is the directory where all of the files are accessed from.</param>
        /// <param name="fileName">The filename of the program to call.</param>
        /// <param name="arguments">These are arguments that will be passed to the program.</param>
        /// <param name="aOutputWriter">A TextWriter that will be used to write all of the output of the program.</param>
        /// <param name="aErrorWriter">A TextWriter that will be used to write all of the errors of the program.</param>
        /// <param name="waitForever">If true, this call will wait forever.</param>
        /// <returns>Returns the exit code of the program.</returns>
        static public async Task<int> ShellExecAsync(
            string workingDirectory,
            string fileName,
            string arguments,
            Action<string> output,
            Action<string> error,
            bool waitForever,
            CancellationToken cancellationToken)
        {
            // set the result to -1 so that if this is never changed, it will indicate a problem
            int vResult = -1;
            // This is the process that is used for the shell.
            Process vProcess = null;
            // this eventHandled is used to signal that the process has exited
            TaskCompletionSource<bool> eventHandled = new TaskCompletionSource<bool>();
            EventHandler exitedEventHandler = new EventHandler((sender, e) => { eventHandled.TrySetResult(true); });

            _log.Debug(
                "Starting ShellStart workingDirectory: " + workingDirectory +
                ", fileName: " + fileName +
                ", arguments: " + arguments);
            // start the shell.  This will start the shell in a seperate process.
            vProcess = ShellStart(
                workingDirectory,
                fileName,
                arguments,
                output,
                error,
                exitedEventHandler);

            // see if the process started ok
            if (vProcess != null)
            {
                _log.Debug("Process Started ok");
                // get the start time
                DateTime timeStart = DateTime.UtcNow;
                // Wait of the program to exit.
                bool processHasExited = false;

                try
                {
                    // Wait for any task that signaled
                    // eventHandled - is set when the process exits or
                    // Task.Delay wait forever or wait 20 minutes
                    await Task.WhenAny(eventHandled.Task, Task.Delay(waitForever ? -1 : 60000 * 20, cancellationToken));
                }
                catch (OperationCanceledException)
                {
                    // do nothing
                }

                processHasExited = vProcess.HasExited;

                TimeSpan executeTime = DateTime.UtcNow - timeStart;

                if (processHasExited == true)
                {
                    // get the exit code
                    vResult = vProcess.ExitCode;
                }
                else
                {
                    // Do a try catch here in case the process exited between the time the WaitForExit was exited because of
                    // a timeout and the time it takes to get to the kill process statement.
                    try
                    {
                        // kill the process since it took too long
                        vProcess.Kill();
                    }
                    catch (Exception ex)
                    {
                        _log.Error("Could not kill the process.  Error: " + ex.Message);
                    }
                    // indicate an errer
                    vResult = -1000;
                }

                _log.Debug("Process exited ok, processHasExited: " + processHasExited +
                    ", IsCancellationRequested: " + cancellationToken.IsCancellationRequested + 
                    ", ExitCode: " + vResult +
                    ", executeTime: " + executeTime.ToString());

                // disconnect the exitedEventHandler
                vProcess.Exited -= exitedEventHandler;
                // close the process
                vProcess.Close();
                // dispose of the process and set it to null
                vProcess.Dispose();
            }

            // return the result
            return vResult;
        }

        /// <summary>
        /// This starts the shell and handles the gathering of output and error streams from the external program.
        /// </summary>
        /// <param name="workingDirectory">This is the directory where all of the files are accessed from.</param>
        /// <param name="fileName">The filename of the program to call.</param>
        /// <param name="arguments">These are arguments that will be passed to the program.</param>
        /// <param name="aOutputWriter">A TextWriter that will be used to write all of the output of the program.</param>
        /// <param name="aErrorWriter">A TextWriter that will be used to write all of the errors of the program.</param>
        /// <param name="exitedEventHandler">
        /// This is an event handler that is passed into this function so it can be connected 
        /// to the process before it is started.  If this event handler is not null, then outside of this function 
        /// the returned Process must be disconnected from the Exited event before it is disposed.  Otherwise there
        /// will be a memory leak.
        /// </param>
        /// <returns>Returns a pointer to the process.</returns>
        static private Process ShellStart(
            string workingDirectory,
            string fileName,
            string arguments,
            Action<string> output,
            Action<string> error,
            EventHandler exitedEventHandler = null)
        {
            // create a new process
            Process vProcess = new Process();
            if (exitedEventHandler != null)
            {
                vProcess.EnableRaisingEvents = true;
                vProcess.Exited += exitedEventHandler;
            }
            // set up the start info
            ProcessStartInfo vStartInfo = vProcess.StartInfo;
            // set the filename of the program to execute
            vStartInfo.FileName = fileName;
            // set all the arguments to be passed to the program
            vStartInfo.Arguments = arguments;
            // do not execute this in a shell
            vStartInfo.UseShellExecute = false;
            // do not create a window for this process
            vStartInfo.CreateNoWindow = true;
            // set the working directory of where this program will execute
            vStartInfo.WorkingDirectory = workingDirectory;

            // set up a thread to wait for all output data that is received
            vProcess.OutputDataReceived += (p, a) =>
            {
                if (a.Data != null)
                {
                    if (output != null)
                        output(a.Data);
                }
            };

            // redirect the Output and Input data
            vStartInfo.RedirectStandardOutput = true;
            vStartInfo.RedirectStandardInput = true;

            // set up a thread to wait for all error data that is received
            vProcess.ErrorDataReceived += (p, a) =>
            {
                if (a.Data != null)
                {
                    if (error != null)
                        error(a.Data);
                }
            };

            // redirect the Output and Input data
            vStartInfo.RedirectStandardError = true;
            vStartInfo.RedirectStandardInput = true;

            // start the process
            if (!vProcess.Start())
                return null;

            // start reading from the output and error streams
            vProcess.BeginOutputReadLine();
            vProcess.BeginErrorReadLine();
            // close the standard input
            vProcess.StandardInput.Close();

            // return the status
            return vProcess;
        }
    }
}
