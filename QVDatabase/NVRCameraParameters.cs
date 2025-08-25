using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    /// <summary>
    /// This is stored under the NVR and is used to keep track of the parameters
    /// that are used to record a camera by an NVR.  The CameraGUID points to the camera
    /// that this applies to.
    /// </summary>
    [Serializable]
    public class NVRCameraParameters
    {
        public NVRCameraParameters() { }

        public NVRCameraParameters(
            Guid cameraGUID,
            bool primary,
            string streamURL,
            string streamProfile,
            Camera.NVRStreamTypeEnum streamType,
            int width,
            int height,
            double daysRecordingConfigured,
            double daysThumbnailRetention,
            int thumbnailWidth,
            int thumbnailHeight,
            double thumbnailSecondsPerFrame)
        {
            _cameraGUID = cameraGUID;
            _primary = primary;
            _streamURL = streamURL;
            _streamProfile = streamProfile;
            _streamType = streamType;
            _width = width;
            _height = height;
            _daysRecordingConfigured = daysRecordingConfigured;
            _daysThumbnailRetention = daysThumbnailRetention;
            _thumbnailWidth = thumbnailWidth;
            _thumbnailHeight = thumbnailHeight;
            _thumbnailSecondsPerFrame = thumbnailSecondsPerFrame;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="camera"></param>
        public NVRCameraParameters(NVRCameraParameters nVRCameraParameters)
        {
            _cameraGUID = nVRCameraParameters._cameraGUID;
            _primary = nVRCameraParameters._primary;
            _streamURL = nVRCameraParameters._streamURL;
            _streamProfile = nVRCameraParameters._streamProfile;
            _streamType = nVRCameraParameters._streamType;
            _width = nVRCameraParameters._width;
            _height = nVRCameraParameters._height;
            _daysRecordingConfigured = nVRCameraParameters._daysRecordingConfigured;
            _daysThumbnailRetention = nVRCameraParameters._daysThumbnailRetention;
            _thumbnailWidth = nVRCameraParameters._thumbnailWidth;
            _thumbnailHeight = nVRCameraParameters._thumbnailHeight;
            _thumbnailSecondsPerFrame = nVRCameraParameters._thumbnailSecondsPerFrame;
        }

        #region Parameters

        /// <summary>
        /// This is the GUID of the camera that this NVR is recording.  This camera cannot be removed 
        /// unless this entry is removed.
        /// </summary>
        public Guid CameraGUID
        {
            get { return _cameraGUID; }
            set { _cameraGUID = value; }
        }

        /// <summary>
        /// If this is true then this NVR is recording this camera as the primary NVR.
        /// </summary>
        public bool Primary
        {
            get { return _primary; }
            set { _primary = value; }
        }

        /// <summary>
        /// If the camera is has a restreamer attached to it, then this is the URL of the restreamer.
        /// </summary>
        public string StreamURL
        {
            get { return _streamURL; }
            set { _streamURL = value; }
        }

        /// <summary>
        /// The Stream Profile that the NVR will use to record the camera.
        /// </summary>
        public string StreamProfile
        {
            get { return _streamProfile; }
            set { _streamProfile = value; }
        }

        /// <summary>
        /// The Stream Type that the NVR will use to record the camera.
        /// </summary>
        public QVDatabase.Camera.NVRStreamTypeEnum StreamType
        {
            get { return _streamType; }
            set { _streamType = value; }
        }

        /// <summary>
        /// The Width the the NVR should record at.  Should be copied from the Stream Profile parameters.
        /// </summary>
        public int Width
        {
            get { return _width; }
            set { _width = value; }
        }

        /// <summary>
        /// The Height the the NVR should record at.  Should be copied from the Stream Profile parameters.
        /// </summary>
        public int Height
        {
            get { return _height; }
            set { _height = value; }
        }

        /// <summary>
        /// The number of days of video that the NVR should record.
        /// </summary>
        public double DaysRecordingConfigured
        {
            get { return _daysRecordingConfigured; }
            set { _daysRecordingConfigured = value; }
        }

        /// <summary>
        /// The number of days of thumbnails that the Detect Image Processor should keep.
        /// </summary>
        public double DaysThumbnailRetention
        {
            get { return _daysThumbnailRetention; }
            set { _daysThumbnailRetention = value; }
        }

        /// <summary>
        /// The width of the thumbnail.
        /// </summary>
        public int ThumbnailWidth
        {
            get { return _thumbnailWidth; }
            set { _thumbnailWidth = value; }
        }

        /// <summary>
        /// The Height of the thumbnail.
        /// </summary>
        public int ThumbnailHeight
        {
            get { return _thumbnailHeight; }
            set { _thumbnailHeight = value; }
        }

        /// <summary>
        /// The number of seconds between each thumbnail frame.
        /// </summary>
        public double ThumbnailSecondsPerFrame
        {
            get { return _thumbnailSecondsPerFrame; }
            set { _thumbnailSecondsPerFrame = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// This is the GUID of the camera that this NVR is recording.  This camera cannot be removed 
        /// unless this entry is removed.
        /// </summary>
        private Guid _cameraGUID;

        /// <summary>
        /// If this is true then this NVR is recording this camera as the primary NVR.
        /// </summary>
        private bool _primary = false;

        /// <summary>
        /// If the camera is has a restreamer attached to it, then this is the URL of the restreamer.
        /// </summary>
        private string _streamURL = "";

        /// <summary>
        /// The Stream Profile that the NVR will use to record the camera.
        /// </summary>
        private string _streamProfile = "Quality";

        /// <summary>
        /// The Stream Type that the NVR will use to record the camera.
        /// </summary>
        private Camera.NVRStreamTypeEnum _streamType = Camera.NVRStreamTypeEnum.STREAM_TYPE_TCP;

        /// <summary>
        /// The Width the the NVR should record at.  Should be copied from the Stream Profile parameters.
        /// </summary>
        private int _width = 0;

        /// <summary>
        /// The Height the the NVR should record at.  Should be copied from the Stream Profile parameters.
        /// </summary>
        private int _height = 0;

        /// <summary>
        /// The number of days of video that the NVR should record.
        /// </summary>
        private double _daysRecordingConfigured = 7.0;

        /// <summary>
        /// The number of days of thumbnails that the Detect Image Processor should keep.
        /// </summary>
        private double _daysThumbnailRetention = 7.0;

        /// <summary>
        /// The width of the thumbnail.
        /// </summary>
        private int _thumbnailWidth = 320;

        /// <summary>
        /// The Height of the thumbnail.
        /// </summary>
        private int _thumbnailHeight = 240;

        /// <summary>
        /// The number of seconds between each thumbnail frame.
        /// </summary>
        private double _thumbnailSecondsPerFrame = 2.0;

        #endregion
    }
}
