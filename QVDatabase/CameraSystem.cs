using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace QVDatabase
{
    [Serializable]
    public class CameraSystem : IPermissions
    {
        public CameraSystem() { }

        public CameraSystem(
            Camera cameraItem,
            List<Preset> presetList,
            List<LatLng> cameraCoverageList,
            List<CameraOrSitePermission> permissions,
            List<AlarmEntry> alarmEntryList)
        {
            _cameraItem = cameraItem;
            _presetList = presetList;
            _cameraCoverageList = cameraCoverageList;
            _permissions = permissions;
            _alarmEntryList = alarmEntryList;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="cameraSystem"></param>
        public CameraSystem(CameraSystem cameraSystem)
        {
            _cameraItem = new Camera(cameraSystem._cameraItem);
            _presetList = cameraSystem._presetList.ConvertAll<Preset>(x => new Preset(x));
            _cameraCoverageList = cameraSystem._cameraCoverageList.ConvertAll<LatLng>(x => new LatLng(x));
            _permissions = cameraSystem._permissions.ConvertAll<CameraOrSitePermission>(x => new CameraOrSitePermission(x));
            _alarmEntryList = cameraSystem._alarmEntryList.ConvertAll<AlarmEntry>(x => new AlarmEntry(x));
        }

        public override string ToString()
        {
            return _cameraItem.ToString();
        }

        #region Properties

        /// <summary>
        /// The camera that this CameraSystem belongs to.
        /// </summary>
        public Camera CameraItem
        {
            get { return _cameraItem; }
            set { _cameraItem = value; }
        }

        /// <summary>
        /// A list of Presets that this CameraSystem uses.
        /// </summary>
        public List<Preset> PresetList
        {
            get { return _presetList; }
            set { _presetList = value; }
        }

        /// <summary>
        /// An array of points that define the camera coverage area
        /// </summary>
        public List<LatLng> CameraCoverageList
        {
            get { return _cameraCoverageList; }
            set { _cameraCoverageList = value; }
        }

        /// <summary>
        /// An array of settings for this camera.
        /// </summary>
        public List<CameraOrSitePermission> Permissions
        {
            get { return _permissions; }
            set { _permissions = value; }
        }

        public List<AlarmEntry> AlarmEntryList
        {
            get { return _alarmEntryList; }
            set { _alarmEntryList = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// The camera that this CameraSystem belongs to.
        /// </summary>
        private Camera _cameraItem;

        /// <summary>
        /// A list of Presets that this CameraSystem uses.
        /// </summary>
        private List<Preset> _presetList = new List<Preset>();

        /// <summary>
        /// An array of points that define the camera coverage area
        /// </summary>
        private List<LatLng> _cameraCoverageList = new List<LatLng>();

        /// <summary>
        /// An array of settings for this camera.
        /// </summary>
        private List<CameraOrSitePermission> _permissions = new List<CameraOrSitePermission>();

        /// <summary>
        /// An array of alarm entries for this camera.
        /// </summary>
        private List<AlarmEntry> _alarmEntryList = new List<AlarmEntry>();

        #endregion
    }
}
