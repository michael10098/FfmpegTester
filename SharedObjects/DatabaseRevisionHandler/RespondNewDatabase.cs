using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SharedObjects.DatabaseRevisionHandler
{
    /// <summary>
    /// This message indicate the results of a ProcessNewDatabase message.
    /// </summary>
    [Serializable]
    public class RespondNewDatabase
    {
        public RespondNewDatabase(
            bool processOk,
            string exceptionErrorMessage)
        {
            ProcessedOk = processOk;
            ExceptionErrorMessage = exceptionErrorMessage;
        }

        public bool ProcessedOk { get; set; }
        public string ExceptionErrorMessage { get; set; }
    }
}
