using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel;

namespace QVDatabase
{
    /// <summary>
    /// This is stored under the Fusion and is used to keep track of the parameters
    /// that are used to record a camera by an Fusion.  The CameraGUID points to the camera
    /// that this applies to.
    /// </summary>
    [Serializable]
    public class FusionCameraParameters
    {
        public FusionCameraParameters() { }

        public FusionCameraParameters(
            Guid cameraGUID,
            bool primary,
            string streamProfile,
            QVDatabase.Camera.FusionStreamTypeEnum streamType)
        {
            _cameraGUID = cameraGUID;
            _primary = primary;
            _streamProfile = streamProfile;
            _streamType = streamType;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="camera"></param>
        public FusionCameraParameters(FusionCameraParameters fusionCameraParameters)
        {
            _cameraGUID = fusionCameraParameters._cameraGUID;
            _primary = fusionCameraParameters._primary;
            _streamProfile = fusionCameraParameters._streamProfile;
            _streamType = fusionCameraParameters._streamType;
        }

        #region Parameters

        /// <summary>
        /// This is the GUID of the camera that this Fusion is recording.  This camera cannot be removed 
        /// unless this entry is removed.
        /// </summary>
        public Guid CameraGUID
        {
            get { return _cameraGUID; }
            set { _cameraGUID = value; }
        }

        /// <summary>
        /// If this is true then this Fusion is recording this camera as the primary Fusion.
        /// </summary>
        public bool Primary
        {
            get { return _primary; }
            set { _primary = value; }
        }

        /// <summary>
        /// The Stream Profile that the Fusion will use to stream the camera.
        /// </summary>
        public string StreamProfile
        {
            get { return _streamProfile; }
            set { _streamProfile = value; }
        }

        /// <summary>
        /// The Stream Type that the Fusion will use to stream the camera.
        /// </summary>
        public QVDatabase.Camera.FusionStreamTypeEnum StreamType
        {
            get { return _streamType; }
            set { _streamType = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// This is the GUID of the camera that this Fusion is recording.  This camera cannot be removed 
        /// unless this entry is removed.
        /// </summary>
        private Guid _cameraGUID;

        /// <summary>
        /// If this is true then this Fusion is recording this camera as the primary Fusion.
        /// </summary>
        private bool _primary = false;

        /// <summary>
        /// The Stream Profile that the Fusion will use to stream the camera.
        /// </summary>
        private string _streamProfile = "Quality";

        /// <summary>
        /// The Stream Type that the Fusion will use to stream the camera.
        /// </summary>
        private QVDatabase.Camera.FusionStreamTypeEnum _streamType = QVDatabase.Camera.FusionStreamTypeEnum.STREAM_TYPE_TCP;

        #endregion
    }
}
