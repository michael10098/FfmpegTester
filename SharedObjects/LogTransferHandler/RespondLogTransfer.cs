using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedObjects.LogTransferHandler
{
    [Serializable]
    public class RespondLogTransfer
    {
        /// <summary>
        /// This is used as a response to the ProcessingLogTransfer message.
        /// </summary>
        /// <param name="processing">True if we are currently processing this request.  Once finished, this is false</param>
        /// <param name="finished">True if we are finished processing.</param>
        /// <param name="successfulLogFiles">The files that were transferred successfully.</param>
        /// <param name="unsuccessfulLogFiles">The files that were not tranferred successfully.</param>
        public RespondLogTransfer(
            bool processing,
            bool finished,
            bool sentOk,
            string statusMessage,
            string emailTo,
            string exceptionMessage,
            string[] successfulLogFiles,
            string[] unsuccessfulLogFiles)
        {
            Processing = processing;
            Finished = finished;
            SentOk = sentOk;
            StatusMessage = statusMessage;
            EmailTo = emailTo;
            ExceptionMessage = exceptionMessage;
            SuccessfulLogFiles = successfulLogFiles;
            UnsuccessfulLogFiles = unsuccessfulLogFiles;
        }

        public bool Processing { get; set; }
        public bool Finished { get; set; }
        public bool SentOk { get; set; }
        public string StatusMessage { get; set; }
        public string EmailTo { get; set; }
        public string ExceptionMessage { get; set; }
        public string[] SuccessfulLogFiles { get; set; }
        public string[] UnsuccessfulLogFiles { get; set; }
    }
}
