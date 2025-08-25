using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace QVDatabase
{
    [Serializable]
    public class Camera : LatLng
    {
        public Camera() { }

        public Camera(
            Guid gUID,
            String name,
            int threeDigitID,
            String iPAddress,
            int videoChannel,
            CameraTypeEnum cameraType,
            string username,
            string password,
            string streamURL,
            bool indoor,
            bool realTime,
            int range,
            bool hasMicrophone,
            bool hasSpeaker,
            bool hasPTZ,
            bool hasALPR,
            bool hasFusion,
            string PTZType,
            List<PrivacyMask> privacyMaskList,
            LatLng latLng)
        {
            _gUID = gUID;
            _name = name;
            _threeDigitID = threeDigitID;
            _iPAddress = iPAddress;
            _videoChannel = videoChannel;
            _cameraType = cameraType;
            _username = username;
            _password = password;
            _streamURL = streamURL;
            _indoor = indoor;
            _realTime = realTime;
            _range = range;
            _hasMicrophone = hasMicrophone;
            _hasSpeaker = hasSpeaker;
            _hasPTZ = hasPTZ;
            _hasALPR = hasALPR;
            _hasFusion = hasFusion;
            _pTZType = PTZType;
            _privacyMaskList = privacyMaskList;
            _latitude = latLng.Latitude;
            _longitude = latLng.Longitude;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="camera"></param>
        public Camera(Camera camera)
        {
            _gUID = camera._gUID;
            _name = camera._name;
            _threeDigitID = camera._threeDigitID;
            _iPAddress = camera._iPAddress;
            _videoChannel = camera._videoChannel;
            _cameraType = camera._cameraType;
            _username = camera._username;
            _password = camera._password;
            _streamURL = camera._streamURL;
            _indoor = camera._indoor;
            _realTime = camera._realTime;
            _range = camera._range;
            _hasMicrophone = camera._hasMicrophone;
            _hasSpeaker = camera._hasSpeaker;
            _hasPTZ = camera._hasPTZ;
            _hasALPR = camera._hasALPR;
            _hasFusion = camera._hasFusion;
            _pTZType = camera._pTZType;
            _privacyMaskList = camera._privacyMaskList;
            _latitude = camera._latitude;
            _longitude = camera._longitude;
        }

        public string GetPassword()
        {
            return _password;
        }

        public void SetPassword(string password)
        {
            _password = password;
        }

        public override string ToString()
        {
            return _name + " - " + _iPAddress;
        }

        #region Properties

        /// <summary>
        /// The QUID of the camera.
        /// </summary>
        public Guid GUID
        {
            get { return _gUID; }
            set { _gUID = value; }
        }

        /// <summary>
        /// The name of the camera.
        /// </summary>
        public String Name
        {
            get { return _name; }
            set { _name = value; }
        }

        /// <summary>
        /// A unique three digit camera ID.
        /// </summary>
        public int ThreeDigitID
        {
            get { return _threeDigitID; }
            set { _threeDigitID = value; }
        }

        /// <summary>
        /// The address of the camera.
        /// </summary>
        public String IPAddress
        {
            get { return _iPAddress; }
            set { _iPAddress = value; }
        }

        /// <summary>
        /// The Video Channel the camera is connected to.  Only if this is
        /// an encoder with multiple channels on the same IPAddress.
        /// </summary>
        public int VideoChannel
        {
            get { return _videoChannel; }
            set { _videoChannel = value; }
        }

        /// <summary>
        /// The type of camera.
        /// </summary>
        public CameraTypeEnum CameraType
        {
            get { return _cameraType; }
            set { _cameraType = value; }
        }

        /// <summary>
        /// Deprecated:  This was used to store a link to IP Addresses of the NVR link.
        /// NVRGUID should be used to store the link to the NVR.
        /// </summary>
        [Obsolete("This NVR information will be placed as a reference to this camera in the NVRs section of the database")]
        public string NVRIPAddress
        {
            get { return ""; }
        }

        /// <summary>
        /// The GUID of the NVR.
        /// </summary>
        [Obsolete("This NVR information will be placed as a reference to this camera in the NVRs section of the database")]
        public Guid NVRGUID
        {
            get { return Guid.Empty; }
        }

        /// <summary>
        /// The GUID of the secondary NVR.
        /// </summary>
        [Obsolete("This NVR information will be placed as a reference to this camera in the NVRs section of the database")]
        public Guid NVRGUIDSec
        {
            get { return Guid.Empty; }
        }

        /// <summary>
        /// If the camera is has a restreamer attached to it, then this is the URL of the restreamer.
        /// </summary>
        [Obsolete ("This NVR information will be placed as a reference to this camera in the NVRs section of the database")]
        public string NVRStreamURL
        {
            get { return ""; }
        }

        /// <summary>
        /// The Stream Profile that the NVR will use to record the camera.
        /// </summary>
        [Obsolete("This NVR information will be placed as a reference to this camera in the NVRs section of the database")]
        public string NVRStreamProfile
        {
            get { return ""; }
        }

        /// <summary>
        /// The Stream Type that the NVR will use to record the camera.
        /// </summary>
        [Obsolete("This NVR information will be placed as a reference to this camera in the NVRs section of the database")]
        public QVDatabase.Camera.NVRStreamTypeEnum NVRStreamType
        {
            get { return QVDatabase.Camera.NVRStreamTypeEnum.STREAM_TYPE_UDP; }
        }

        /// <summary>
        /// The Width the the NVR should record at.  Should be copied from the Stream Profile parameters.
        /// </summary>
        [Obsolete("This NVR information will be placed as a reference to this camera in the NVRs section of the database")]
        public int NVRWidth
        {
            get { return 0; }
        }

        /// <summary>
        /// The Height the the NVR should record at.  Should be copied from the Stream Profile parameters.
        /// </summary>
        [Obsolete("This NVR information will be placed as a reference to this camera in the NVRs section of the database")]
        public int NVRHeight
        {
            get { return 0; }
        }

        /// <summary>
        /// The number of days of video that the NVR should record.
        /// </summary>
        [Obsolete("This NVR information will be placed as a reference to this camera in the NVRs section of the database")]
        public double NVRDaysRecordingConfigured
        {
            get { return 0; }
        }

        /// <summary>
        /// The cameras username
        /// </summary>
        public string Username
        {
            get { return _username; }
            set { _username = value; }
        }

        public string PasswordHash
        {
            get { return Cryptography.HashEncrypt(_password, Database.p, Database.s); }
            set { _password = Cryptography.HashDecrypt(value, Database.p, Database.s); }
        }

        /// <summary>
        /// If the camera type is a CAMERA_TYPE_STREAMER then StreamURL contains
        /// the URL to access this camera.
        /// </summary>
        public String StreamURL
        {
            get { return _streamURL; }
            set { _streamURL = value; }
        }

        public bool Indoor
        {
            get { return _indoor; }
            set { _indoor = value; }
        }

        public bool RealTime
        {
            get { return _realTime; }
            set { _realTime = value; }
        }

        /// <summary>
        /// The range of the camera.
        /// </summary>
        public int Range
        {
            get { return _range; }
            set { _range = value; }
        }

        /// <summary>
        /// True if this camera has a microphone
        /// </summary>
        public bool HasMicrophone
        {
            get { return _hasMicrophone; }
            set { _hasMicrophone = value; }
        }

        /// <summary>
        /// True if this camera has a speaker
        /// </summary>
        public bool HasSpeaker
        {
            get { return _hasSpeaker; }
            set { _hasSpeaker = value; }
        }

        /// <summary>
        /// Is true if this camera has a PTZ
        /// </summary>
        public bool HasPTZ
        {
            get { return _hasPTZ; }
            set { _hasPTZ = value; }
        }

        /// <summary>
        /// Is true if this camera has an ALPR
        /// </summary>
        public bool HasALPR
        {
            get { return _hasALPR; }
            set { _hasALPR = value; }
        }

        /// <summary>
        /// Is true if this camera is capable of restreaming through a Fusion gateway.
        /// </summary>
        public bool HasFusion
        {
            get { return _hasFusion; }
            set { _hasFusion = value; }
        }

        /// <summary>
        /// This is the type of PTZ that is connected to the camera.
        /// </summary>
        public string PTZType
        {
            get { return _pTZType; }
            set { _pTZType = value; }
        }

        /// <summary>
        /// This is a list of privacy masks for this camera.
        /// </summary>
        public List<PrivacyMask> PrivacyMaskList
        {
            get { return _privacyMaskList; }
            set { _privacyMaskList = value; }
        }

        public enum CameraTypeEnum
        {
            [Description("Indigo Vision")]
            CAMERA_TYPE_INDIGO,
            [Description("Axis")]
            CAMERA_TYPE_AXIS,
            [Description("Bosch")]
            CAMERA_TYPE_BOSCH,
            [Description("IqInvision")]
            CAMERA_TYPE_IQINVISION,
            [Description("Sony")]
            CAMERA_TYPE_SONY,
            [Description("Panasonic")]
            CAMERA_TYPE_PANASONIC,
            [Description("Cisco")]
            CAMERA_TYPE_CISCO,
            [Description("Streamer")]
            CAMERA_TYPE_STREAMER,
            [Description("Pelco")]
            CAMERA_TYPE_PELCO,
            [Description("Axis - MPEG4")]
            CAMERA_TYPE_AXIS_MPEG4,
            [Description("Samsung")]
            CAMERA_TYPE_SAMSUNG,
            [Description("SightLogix")]
            CAMERA_TYPE_SIGHTLOGIX,
            [Description("Samsung Encoder")]
            CAMERA_TYPE_SAMSUNG_ENCODER,
            [Description("Samsung SUNAPI")]
            CAMERA_TYPE_SAMSUNG_SUNAPI,
            [Description("Vivotek")]
            CAMERA_TYPE_VIVOTEK,
            [Description("Arecont")]
            CAMERA_TYPE_ARECONT,
            [Description("Arecont MJPEG")]
            CAMERA_TYPE_ARECONT_MJPEG,
            [Description("Arecont Use Images")]
            CAMERA_TYPE_ARECONT_MJPEG2,
            [Description("Indigo Vision BX100")]
            CAMERA_TYPE_INDIGO_BX100,
            [Description("Indigo Vision BX400")]
            CAMERA_TYPE_INDIGO_BX400,
            [Description("Indigo Vision BX420")]
            CAMERA_TYPE_INDIGO_BX420,
            [Description("Speco")]
            CAMERA_TYPE_SPECO,
            [Description("Cohu")]
            CAMERA_TYPE_COHU,
            [Description("Iteris")]
            CAMERA_TYPE_ITERIS,
            [Description("Econolite")]
            CAMERA_TYPE_ECONOLITE,
            [Description("Unknown")]
            CAMERA_TYPE_UNKNOWN
        };

        public enum NVRStreamTypeEnum
        {
            [Description("UDP")]
            STREAM_TYPE_UDP,
            [Description("TCP")]
            STREAM_TYPE_TCP,
            [Description("Multicast")]
            STREAM_TYPE_MULTICAST,
            [Description("Unknown")]
            STREAM_TYPE_UNKNOWN
        };

        public enum FusionStreamTypeEnum
        {
            [Description("UDP")]
            STREAM_TYPE_UDP,
            [Description("TCP")]
            STREAM_TYPE_TCP,
            [Description("Multicast")]
            STREAM_TYPE_MULTICAST,
            [Description("Unknown")]
            STREAM_TYPE_UNKNOWN
        };

        #endregion

        #region Private

        /// <summary>
        /// The GUID of the camera.
        /// </summary>
        private Guid _gUID = Guid.NewGuid();

        /// <summary>
        /// The name of the camera.
        /// </summary>
        private String _name;

        /// <summary>
        /// A unique three digit camera ID.
        /// </summary>
        private int _threeDigitID;

        /// <summary>
        /// The address of the camera.
        /// </summary>
        private String _iPAddress;

        /// <summary>
        /// The Video Channel the camera is connected to.  Only if this is
        /// an encoder with multiple channels on the same IPAddress.
        /// </summary>
        private int _videoChannel = 1;

        /// <summary>
        /// The type of camera.
        /// </summary>
        private CameraTypeEnum _cameraType = CameraTypeEnum.CAMERA_TYPE_INDIGO;

        /// <summary>
        /// The cameras username
        /// </summary>
        private string _username = "";

        /// <summary>
        /// The cameras password
        /// </summary>
        private string _password = "";

        /// <summary>
        /// If the camera type is a CAMERA_TYPE_STREAMER then StreamURL contains
        /// the URL to access this camera.
        /// </summary>
        private String _streamURL = "";

        /// <summary>
        /// Is true if this camera is an indoor camera.
        /// </summary>
        private bool _indoor = false;

        /// <summary>
        /// Is true if this camera displays its video in realtime.  If the video from this
        /// camera has latency, this value is false.
        /// </summary>
        private bool _realTime = true;

        /// <summary>
        /// Deprecated: The range of the camera.
        /// </summary>
        private int _range = 0;

        /// <summary>
        /// If true then this camera has a microphone
        /// </summary>
        private bool _hasMicrophone = false;

        /// <summary>
        /// If true than this camera has a speaker
        /// </summary>
        private bool _hasSpeaker = false;

        /// <summary>
        /// Is true if this camera can PTZ
        /// </summary>
        private bool _hasPTZ = false;

        /// <summary>
        /// Is true if this camera has an ALPR
        /// </summary>
        private bool _hasALPR = false;

        /// <summary>
        /// Is true if this camera is capable of restreaming through a Fusion gateway.
        /// </summary>
        private bool _hasFusion = false;

        /// <summary>
        /// This is the type of PTZ that is connected to the camera.
        /// </summary>
        private string _pTZType = "";

        /// <summary>
        /// This is a list of privacy masks for this camera.
        /// </summary>
        private List<PrivacyMask> _privacyMaskList = new List<PrivacyMask>();

        #endregion
    }
}
