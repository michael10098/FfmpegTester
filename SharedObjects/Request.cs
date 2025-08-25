using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SharedObjects
{
    /// <summary>
    /// This class is an enumeration of requests that can be sent from the QuickView client to the DetectAppliance.
    /// </summary>
    [Serializable]
    public class Request
    {
        public Request(RequestTypeEnum requestType)
        {
            _requestType = requestType;
        }

        /// <summary>
        /// This is the enumeration for the different types of requests
        /// </summary>
        public enum RequestTypeEnum
        {
            /// <summary>
            /// Request for the detect events.
            /// </summary>
            REQUEST_DETECT_EVENTS,
            REQUEST_CLIENT_CONNECTED
        }

        /// <summary>
        /// The request type.
        /// </summary>
        public RequestTypeEnum RequestType
        {
            get { return _requestType; }
            set { _requestType = value; }
        }

        private RequestTypeEnum _requestType;
    }
}
