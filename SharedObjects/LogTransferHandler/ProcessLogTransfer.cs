using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedObjects.LogTransferHandler
{
    [Serializable]
    public class ProcessLogTransfer
    {
        /// <summary>
        /// Requests that the detect appliance starts the file transfer.
        /// </summary>
        /// <param name="logFilesToTransfer">This is a list of files to transfer.</param>
        public ProcessLogTransfer(
            string[] logFilesToTransfer)
        {
            LogFilesToTransfer = logFilesToTransfer;
        }

        public string[] LogFilesToTransfer { get; set; }
    }
}
