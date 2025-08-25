using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SharedObjects.CameraRecordingTracker
{
    /// <summary>
    /// This is the response to the test email.
    /// </summary>
    [Serializable]
    public class TestEmailResponse
    {
        public TestEmailResponse(
            bool success,
            string errorMessage,
            string emailTo,
            string emailFrom,
            string smtpHost,
            uint port,
            bool enableSSL,
            string userName,
            string domain)
        {
            Success = success;
            ErrorMessage = errorMessage;
            EmailTo = emailTo;
            EmailFrom = emailFrom;
            SmtpHost = smtpHost;
            Port = port;
            EnableSSL = enableSSL;
            UserName = userName;
            Domain = domain;
        }

        public bool Success;
        public string ErrorMessage;
        public string EmailTo;
        public string EmailFrom;
        public string SmtpHost;
        public uint Port;
        public bool EnableSSL;
        public string UserName;
        public string Domain;
    }
}
