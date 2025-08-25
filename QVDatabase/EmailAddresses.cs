using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class EmailAddresses
    {
        public EmailAddresses() { }

        public EmailAddresses(
            string generalLogEmail,
            string cameraRecordingTrackerEmail)
        {
            _generalLogEmail = generalLogEmail;
            _cameraRecordingTrackerEmail = cameraRecordingTrackerEmail;
        }

        /// <summary>
        /// Make a copy of this data
        /// </summary>
        /// <param name="OdbcLocations"></param>
        public EmailAddresses(EmailAddresses emailAddresses)
        {
            _generalLogEmail = emailAddresses._generalLogEmail;
            _cameraRecordingTrackerEmail = emailAddresses._cameraRecordingTrackerEmail;
        }

        #region Properties

        /// <summary>
        /// The email address that indicates where emails should be sent for all 
        /// general log entries that require an email to be sent.
        /// </summary>
        public string GeneralLogEmail
        {
            get { return _generalLogEmail; }
            set { _generalLogEmail = value; }
        }

        /// <summary>
        /// The email address that indicates where emails should be sent for the
        /// camera record tracker.
        /// </summary>
        public string CameraRecordingTrackerEmail
        {
            get { return _cameraRecordingTrackerEmail; }
            set { _cameraRecordingTrackerEmail = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// The email address that indicates where emails should be sent for all 
        /// general log entries that require an email to be sent.
        /// </summary>
        private string _generalLogEmail = "";

        /// <summary>
        /// The email address that indicates where emails should be sent for the
        /// camera record tracker.
        /// </summary>
        private string _cameraRecordingTrackerEmail = "";

        #endregion
    }
}
