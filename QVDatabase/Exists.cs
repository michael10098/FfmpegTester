using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;

namespace QVDatabase
{
    /// <summary>
    /// This class contains functions that process the file and directory exists asyncronously.
    /// </summary>
    public class Exists
    {
        /// <summary>
        /// See if the file exists.
        /// </summary>
        /// <param name="path">The path to the file.</param>
        /// <param name="timeout">The timeout in milliseconds.</param>
        /// <returns>Returns a ExistsResult that contains the Exists and the Timeout.</returns>
        static async public Task<ExistsResult> FileExistsAsync(string path, int timeout)
        {
            Task<bool> existsTask = Task<bool>.Run(() => { return File.Exists(path); });
            Task delayTask = Task.Delay(timeout);
            if (await Task.WhenAny(existsTask, delayTask) == existsTask)
                return new ExistsResult(existsTask.Result, false);
            else
                return new ExistsResult(false, true);
        }

        /// <summary>
        /// See if the directory exists.
        /// </summary>
        /// <param name="path">The path to the directory.</param>
        /// <param name="timeout">The timeout in milliseconds.</param>
        /// <returns>Returns a ExistsResult that contains the Exists and the Timeout.</returns>
        static async public Task<ExistsResult> DirectoryExistsAsync(string path, int timeout)
        {
            Task<bool> existsTask = Task<bool>.Run(() => { return Directory.Exists(path); });
            Task delayTask = Task.Delay(timeout);
            if (await Task.WhenAny(existsTask, delayTask) == existsTask)
                return new ExistsResult(existsTask.Result, false);
            else
                return new ExistsResult(false, true);
        }

        public class ExistsResult
        {
            public ExistsResult(
                bool exists,
                bool timeout)
            {
                Exists = exists;
                Timeout = timeout;
            }

            public bool Exists;
            public bool Timeout;
        }
    }
}
