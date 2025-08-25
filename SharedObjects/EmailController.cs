using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Mail;
using System.Net.Mime;
using System.Net;
using System.IO;
using System.Threading;

using System.Threading.Tasks;
using System.Configuration;

namespace SharedObjects
{
    public class EmailController
    {
        /// <summary>
        /// Gets all of the current SMTP settings.
        /// </summary>
        /// <param name="emailFrom"></param>
        /// <param name="smtpHost"></param>
        /// <param name="port"></param>
        /// <param name="enableSSL"></param>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <param name="domain"></param>
        static public void GetSMTPSettings(
            out string emailFrom,
            out string smtpHost,
            out uint port,
            out bool enableSSL,
            out string userName,
            out string password,
            out string domain)
        {
            emailFrom = _emailFrom;
            smtpHost = _smtpHost;
            port = _port;
            enableSSL = _enableSSL;
            userName = _userName;
            password = _password;
            domain = _domain;
        }

        /// <summary>
        /// This function should be called anytime the SMTP values change.
        /// These values are stored in the QuickView metadata.  When a database changed
        /// event occurrs, this function should be called.
        /// </summary>
        /// <param name="emailFrom"></param>
        /// <param name="smtpHost"></param>
        /// <param name="port"></param>
        /// <param name="enableSSL"></param>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <param name="domain"></param>
        static public void SetSMTPSettings(
            string emailFrom,
            string smtpHost,
            uint port,
            bool enableSSL,
            string userName,
            string password,
            string domain)
        {
            bool dataChanged = false;
            lock (_emailJobLock)
            {
                // see if we have not yet retrieved the SMTP settings
                if (_settingsRetrieved == false)
                {
                    GetSMTPSettings();
                    _settingsRetrieved = true;
                }

                // see if any of the settings have changed
                if (_emailFrom != emailFrom ||
                    _smtpHost != smtpHost ||
                    _port != port ||
                    _enableSSL != enableSSL ||
                    _userName != userName ||
                    _password != password ||
                    _domain != domain)
                {
                    _emailFrom = emailFrom;
                    _smtpHost = smtpHost;
                    _port = port;
                    _enableSSL = enableSSL;
                    _userName = userName;
                    _password = password;
                    _domain = domain;
                    // indicate that the data has changed
                    dataChanged = true;
                }
            }

            // has the data changed
            if (dataChanged == true)
            {
                // set all of the values in the system settings
                string[] valueArray = new string[7];
                valueArray[0] = emailFrom;
                valueArray[1] = smtpHost;
                valueArray[2] = port.ToString();
                valueArray[3] = enableSSL.ToString();
                valueArray[4] = userName;
                valueArray[5] = QVDatabase.Cryptography.HashEncrypt(password, p, s);
                valueArray[6] = domain;

                // set the new values in the app data
                SharedFunctions.SetAppDataValues(
                    "SMTPSettings",
                    new string[] {
                    "From",
                    "SMTPHost",
                    "Port",
                    "EnableSSL",
                    "UserName",
                    "Password",
                    "Domain" },
                    valueArray);
            }
        }

        /// <summary>
        /// This function is called only from ProcessSendEmail.  The _emailJobLock should 
        /// be locked before this function is called.  This function gets the SMTP settings
        /// from the App data.
        /// </summary>
        static private void GetSMTPSettings()
        {
            string[] valueArray = SharedFunctions.GetAppDataValues(
                "SMTPSettings",
                new string[] {
                    "From",
                    "SMTPHost",
                    "Port",
                    "EnableSSL",
                    "UserName",
                    "Password",
                    "Domain" });
            _emailFrom = valueArray[0];
            _smtpHost = valueArray[1];
            uint portValue;
            if (uint.TryParse(valueArray[2], out portValue))
                _port = portValue;
            bool enableSSLValue;
            if (bool.TryParse(valueArray[3], out enableSSLValue))
                _enableSSL = enableSSLValue;
            _userName = valueArray[4];
            _password = QVDatabase.Cryptography.HashDecrypt(valueArray[5], p, s);
            _domain = valueArray[6];
        }

        /// <summary>
        /// Sends an email out asyncronously.
        /// </summary>
        /// <param name="to">The email addres of where to send this email to.</param>
        /// <param name="subject">The subject of the email.</param>
        /// <param name="isBodyHTML">True if the body of this email is HTML.</param>
        /// <param name="body">The body of the email.</param>
        /// <param name="attachmentName">The name of the attachment to the email.</param>
        /// <param name="attachmentStream">The a stream that will be used to add the attachment.</param>
        public static Task<EmailResult> SendEmailAsync(
            string to,
            string subject,
            bool isBodyHTML,
            string body,
            string attachmentName,
            Stream attachmentStream)
        {
            return Task<EmailResult>.Run(() => SendEmail(
                to,
                subject,
                isBodyHTML,
                body,
                attachmentName,
                attachmentStream));
        }

        /// <summary>
        /// Sends an email out syncronously.
        /// </summary>
        /// <param name="to">The email addres of where to send this email to.</param>
        /// <param name="subject">The subject of the email.</param>
        /// <param name="isBodyHTML">True if the body of this email is HTML.</param>
        /// <param name="body">The body of the email.</param>
        /// <param name="attachmentName">The name of the attachment to the email.</param>
        /// <param name="attachmentStream">The a stream that will be used to add the attachment.</param>
        public static EmailResult SendEmail(
            string to,
            string subject,
            bool isBodyHTML,
            string body,
            string attachmentName,
            Stream attachmentStream)
        {
            // This lock is used to keep the email code so that is only emails one email at a time.
            // I am not sure it is needed.  However, there were some problems with the SMTP mail client
            // when it tried to send multiple emails.  This may correct the problem.
            lock (_emailJobLock)
            {
                // see if we have not yet retrieved the SMTP settings
                if (_settingsRetrieved == false)
                {
                    GetSMTPSettings();
                    _settingsRetrieved = true;
                }

                bool sentOk = false;
                string errorMessage = "";

                try
                {
                    using (SmtpClient smtpClient = new SmtpClient())
                    using (MailMessage message = new MailMessage(
                        _emailFrom,
                        to,
                        subject,
                        body))
                    {
                        // set if the body is HTML
                        message.IsBodyHtml = isBodyHTML;
                        // if we have something to attach to this email then attach it
                        if (attachmentName != null && attachmentStream != null)
                        {
                            ContentType ct = new ContentType();
                            ct.MediaType = MediaTypeNames.Text.Plain;
                            ct.Name = attachmentName;
                            Attachment a = new Attachment(attachmentStream, ct);
                            message.Attachments.Add(a);
                        }
                        smtpClient.Host = _smtpHost;
                        if (_port != 0)
                            smtpClient.Port = (int)_port;
                        smtpClient.EnableSsl = _enableSSL;
                        if (_userName != "" || _password != "" || _domain != "")
                        {
                            smtpClient.UseDefaultCredentials = false;
                            smtpClient.Credentials = new NetworkCredential(
                                _userName,
                                _password,
                                _domain);
                        }

                        smtpClient.Send(message);
                        sentOk = true;
                    }
                }
                catch (Exception ex)
                {
                    sentOk = false;
                    errorMessage = ex.Message;
                }

                string sentOkString;
                EmailResult emailResult;
                if (sentOk == false)
                {
                    emailResult = new EmailResult(
                        false,
                        errorMessage,
                        to);
                    sentOkString = "Message Send Error: " + errorMessage;
                }
                else
                {
                    emailResult = new EmailResult(
                        true,
                        errorMessage,
                        to);
                    sentOkString = "Message Sent Ok";
                }

                // create a path to the Email Controller event files
                string generalLoggerPath = Path.Combine(SharedFunctions.GetProgramDataPath(), "GeneralLogger");
                string pathToEmailControllerPath =
                    Path.Combine(SharedFunctions.GetProgramDataPath() +
                    "EmailControllerFiles");
                if (Directory.Exists(pathToEmailControllerPath) == false)
                    Directory.CreateDirectory(pathToEmailControllerPath);
                string pathToEmailControllerFilename = Path.Combine(pathToEmailControllerPath, "EmailController.txt");

                // record the event in a file so that it can be logged.
                SharedFunctions.RecordEvent(
                    pathToEmailControllerFilename,
                    sentOkString + "\n" +
                    "From: " + _emailFrom + "\n" +
                    "To: " + to + "\n" +
                    "Subject: " + subject + "\n" +
                    "Body: " + body + "\n");
                return emailResult;
            }
        }

        public class EmailResult
        {
            public EmailResult(
                bool sentOk,
                string errorMessage,
                string emailTo)
            {
                SentOk = sentOk;
                ErrorMessage = errorMessage;
                EmailTo = emailTo;
            }

            public bool SentOk;
            public string ErrorMessage;
            public string EmailTo;
        }

        /// <summary>
        /// This lock is used to keep the email code so that is only emails one email at a time.
        /// I am not sure it is needed.  However, there were some problems with the SMTP mail client
        /// when it tried to send multiple emails.  This may correct the problem.
        /// </summary>
        static private object _emailJobLock = new object();

        /// <summary>
        /// When this value is false, it means that we have not retrieved the SMTP settings from the xml data.
        /// When the ProcessSendEmail is called and it finds that this value is false, it should retrieve the xml data
        /// and set this value to true so that it does not do this again.
        /// </summary>
        static private bool _settingsRetrieved = false;

        // all of the values below specify the SMTP settings.
        static private string _emailFrom = "QVApplianceService@leverageis.com";
        static private string _smtpHost = "smtp.gmail.com";
        static private uint _port = 587;
        static private bool _enableSSL = true;
        static private string _userName = "mikesoftware.exception@gmail.com";
        static private string _password = "exception@1";
        static private string _domain = "";

        // hash encryption values
        static private byte[] p = { 59, 62, 84, 86, 158, 40, 147, 252, 246, 239, 245, 164, 9, 99, 28, 37, 21, 53, 123 };
        static private byte[] s = { 53, 188, 154, 212, 168, 114, 135, 104, 139, 181, 107, 149, 97 };
    }
}
