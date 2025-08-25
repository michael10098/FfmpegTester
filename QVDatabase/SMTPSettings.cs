using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    /// <summary>
    /// This contains all of the settings to communicate with the SMTP server.
    /// </summary>
    [Serializable]
    public class SMTPSettings
    {
        public SMTPSettings() { }

        public SMTPSettings(
            string emailFrom,
            string smtpHost,
            uint port,
            bool enableSSL,
            string userName,
            string password,
            string domain)
        {
            _emailFrom = emailFrom;
            _smtpHost = smtpHost;
            _port = port;
            _enableSSL = enableSSL;
            _userName = userName;
            _password = password;
            _domain = domain;
        }

        /// <summary>
        /// Make a copy of this data
        /// </summary>
        /// <param name="OdbcLocations"></param>
        public SMTPSettings(SMTPSettings sMTPSettings)
        {
            _emailFrom = sMTPSettings._emailFrom;
            _smtpHost = sMTPSettings._smtpHost;
            _port = sMTPSettings._port;
            _enableSSL = sMTPSettings._enableSSL;
            _userName = sMTPSettings._userName;
            _password = sMTPSettings._password;
            _domain = sMTPSettings._domain;
        }

        /// <summary>
        /// Get the password
        /// </summary>
        /// <returns></returns>
        public string GetPassword()
        {
            return _password;
        }

        /// <summary>
        /// Set the password
        /// </summary>
        /// <param name="password"></param>
        public void SetPassword(string password)
        {
            _password = password;
        }

        #region Properties

        /// <summary>
        /// The email address of where this email should come from.
        /// </summary>
        public string EmailFrom
        {
            get { return _emailFrom; }
            set { _emailFrom = value; }
        }

        /// <summary>
        /// The name or IP address that will be used for the SMTP transactions.
        /// </summary>
        public string SmtpHost
        {
            get { return _smtpHost; }
            set { _smtpHost = value; }
        }

        /// <summary>
        /// If this is a non zero, then this specifies the port to use when sending.
        /// </summary>
        public uint Port
        {
            get { return _port; }
            set { _port = value; }
        }

        /// <summary>
        /// If true, then SSL is enabled.
        /// </summary>
        public bool EnableSSL
        {
            get { return _enableSSL; }
            set { _enableSSL = value; }
        }

        /// <summary>
        /// If this is not "", then a userName is used to connect to the server.
        /// </summary>
        public string UserName
        {
            get { return _userName; }
            set { _userName = value; }
        }

        /// <summary>
        /// The hashed password that is used to connect to the server.
        /// </summary>
        public string PasswordHash
        {
            get { return Cryptography.HashEncrypt(_password, Database.p, Database.s); }
            set { _password = Cryptography.HashDecrypt(value, Database.p, Database.s); }
        }

        /// <summary>
        /// If this is not "", then a domain is used to connect to the server.
        /// </summary>
        public string Domain
        {
            get { return _domain; }
            set { _domain = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// The email address of where this email should come from.
        /// </summary>
        string _emailFrom = "QVApplianceService@leverageis.com";

        /// <summary>
        /// The name or IP address that will be used for the SMTP transactions.
        /// </summary>
        string _smtpHost = "smtp.gmail.com";

        /// <summary>
        /// If this is a non zero, then this specifies the port to use when sending.
        /// </summary>
        uint _port = 587;

        /// <summary>
        /// If true, then SSL is enabled.
        /// </summary>
        bool _enableSSL = true;

        /// <summary>
        /// If this is not "", then a userName is used to connect to the server.
        /// </summary>
        string _userName = "mikesoftware.exception@gmail.com";

        /// <summary>
        /// If this is not "", then a password is used to connect to the server.
        /// </summary>
        string _password = "exception@1";

        /// <summary>
        /// If this is not "", then a domain is used to connect to the server.
        /// </summary>
        string _domain = "";

        #endregion
    }
}
