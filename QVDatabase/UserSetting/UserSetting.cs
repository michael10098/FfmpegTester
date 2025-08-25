using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Xml.Serialization;
using System.Net;

using System.ComponentModel;

namespace QVDatabase.UserSetting
{
    public class UserSetting
    {
        /// <summary>
        /// The name of the user.
        /// Deprecated:  This was changed to be UserName.  This makes it more decriptive.
        /// </summary>
        public string User
        {
            get
            {
                // return null because this is a deprecated field
                return null;
            }
            set
            {
                // when reading, use this field to transfer it to UserName
                _userName = value;
            }
        }

        /// <summary>
        /// The name of the user.
        /// </summary>
        public string UserName
        {
            get { return _userName; }
            set { _userName = value; }
        }

        public Guid UserGuid
        {
            get { return _userGuid; }
            set { _userGuid = value; }
        }

        /// <summary>
        /// An array of MapWindowSetting.  This keeps track of how the map windows are 
        /// setup for the user.
        /// </summary>
        public MapWindowSetting[] MapWindowSettings
        {
            get { return _mapWindowSettings; }
            set { _mapWindowSettings = value; }
        }

        /// <summary>
        /// An array of DisplayWindowSetting.  This keeps track of how the display windows are
        /// setup for the user.
        /// </summary>
        public DisplayWindowSetting[] DisplayWindowSettings
        {
            get { return _displayWindowSettings; }
            set { _displayWindowSettings = value; }
        }

        /// <summary>
        /// An array of DisplayWindowSetting.  This keeps track of user defined PreConfigurations 
        /// that can be saved recalled by the user.
        /// </summary>
        public List<DisplayWindowSetting> DisplayWindowPreConfigurations
        {
            get { return _displayWindowPreConfigurations; }
            set { _displayWindowPreConfigurations = value; }
        }

        /// <summary>
        /// An array of AlarmWindowSetting.  This keeps track of how the alarm windows are
        /// setup for the user.
        /// </summary>
        public AlarmWindowSetting[] AlarmWindowSettings
        {
            get { return _alarmWindowSettings; }
            set { _alarmWindowSettings = value; }
        }

        /// <summary>
        /// A BuildingMapWindowSetting.  This keeps track of how the building map windows are
        /// setup when they are displayed to a user.
        /// </summary>
        public BuildingMapWindowSetting[] BuildingMapWindowSettings
        {
            get { return _buildingMapWindowSettings; }
            set { _buildingMapWindowSettings = value; }
        }

        public List<UserLocation> UserLocations
        {
            get { return _userLocations; }
            set { _userLocations = value; }
        }

        /// <summary>
        /// Is true if the user wants to display the camera coverage area.
        /// </summary>
        public bool DrawCameraCoverageArea
        {
            get { return _drawCameraCoverageArea; }
            set { _drawCameraCoverageArea = value; }
        }

        /// <summary>
        /// Is true if the user wants to display the geo space area.
        /// </summary>
        public bool DrawGeoSpaceArea
        {
            get { return _drawGeoSpaceArea; }
            set { _drawGeoSpaceArea = value; }
        }

        /// <summary>
        /// The center latitude of the map.
        /// </summary>
        public double MapCenterLatitude
        {
            get { return _mapCenterLatitude; }
            set { _mapCenterLatitude = value; }
        }

        /// <summary>
        /// The center longitude of the map.
        /// </summary>
        public double MapCenterLongitude
        {
            get { return _mapCenterLongitude; }
            set { _mapCenterLongitude = value; }
        }

        /// <summary>
        /// The range from the map.
        /// </summary>
        public double MapRange
        {
            get { return _mapRange; }
            set { _mapRange = value; }
        }

        /// <summary>
        /// This is the detect event timeout value.
        /// </summary>
        public int DetectEventTimeout
        {
            get { return _detectEventTimeout; }
            set { _detectEventTimeout = value; }
        }

        /// <summary>
        /// This is the potential detect event timeout value.
        /// </summary>
        public int PotentialDetectEventTimeout
        {
            get { return _potentialDetectEventTimeout; }
            set { _potentialDetectEventTimeout = value; }
        }

        public PTZTypeEnum PTZType
        {
            get { return _pTZType; }
            set { _pTZType = value; }
        }

        public string LastIncidentExportNameSelected
        {
            get { return _lastIncidentExportNameSelected; }
            set { _lastIncidentExportNameSelected = value; }
        }

        /// <summary>
        /// The name of the user.
        /// </summary>
        private string _userName;

        /// <summary>
        /// The Guid of the user.
        /// </summary>
        private Guid _userGuid;

        /// <summary>
        /// An array of MapWindowSetting.  This keeps track of how the map windows are 
        /// setup for the user.
        /// </summary>
        private MapWindowSetting[] _mapWindowSettings = new MapWindowSetting[0];

        /// <summary>
        /// An array of DisplayWindowSetting.  This keeps track of how the display windows are
        /// setup for the user.
        /// </summary>
        private DisplayWindowSetting[] _displayWindowSettings = new DisplayWindowSetting[0];

        /// <summary>
        /// An array of DisplayWindowSetting.  This keeps track of user defined PreConfigurations 
        /// that can be saved recalled by the user.
        /// </summary>
        private List<DisplayWindowSetting> _displayWindowPreConfigurations = new List<DisplayWindowSetting>();

        /// <summary>
        /// An array of AlarmWindowSetting.  This keeps track of how the alarm windows are
        /// setup for the user.
        /// </summary>
        private AlarmWindowSetting[] _alarmWindowSettings = new AlarmWindowSetting[0];

        /// <summary>
        /// A BuildingMapWindowSetting.  This keeps track of how the building map windows are
        /// setup when they are displayed to a user.
        /// </summary>
        private BuildingMapWindowSetting[] _buildingMapWindowSettings = new BuildingMapWindowSetting[0];

        /// <summary>
        /// An array of UserLocation.  This store all of the locations set by the user.
        /// </summary>
        private List<UserLocation> _userLocations = new List<UserLocation>();

        /// <summary>
        /// Is true if the user wants to display the camera coverage area.
        /// </summary>
        private bool _drawCameraCoverageArea = false;

        /// <summary>
        /// Is true if the user wants to display the geo space area.
        /// </summary>
        private bool _drawGeoSpaceArea = false;

        /// <summary>
        /// The center latitude of the map.
        /// </summary>
        private double _mapCenterLatitude = 37.747337896859293;

        /// <summary>
        /// The center longitude of the map.
        /// </summary>
        private double _mapCenterLongitude = -97.61884285501;

        /// <summary>
        /// The range from the map.
        /// </summary>
        private double _mapRange = 5171622.68026585;

        /// <summary>
        /// This is the detect event timeout value.
        /// </summary>
        private int _detectEventTimeout = 600;

        /// <summary>
        /// This is the potential detect event timeout value.
        /// </summary>
        private int _potentialDetectEventTimeout = 300;

        /// <summary>
        /// This is the PTZ type that the user has selected.
        /// </summary>
        private PTZTypeEnum _pTZType = PTZTypeEnum.PTZMouse;

        /// <summary>
        /// This is used to keep track of the last incident export name that was used by this user.
        /// </summary>
        private string _lastIncidentExportNameSelected = string.Empty;
    }

    /// <summary>
    /// These are the settings for the aspect ratio.
    /// </summary>
    public enum AspectRatioEnum
    {
        [Description("Normal")]
        Normal,
        [Description("Widescreen")]
        Widescreen,
        [Description("Panormic")]
        Panoramic,
        [Description("Hallwayscreen")]
        Hallwayscreen
    }

    /// <summary>
    /// These are the settings for the PTZ type that the use has set on LibClassicView form.
    /// </summary>
    public enum PTZTypeEnum
    {
        [Description("PTZ Mouse")]
        PTZMouse,
        [Description("PTZ Square")]
        PTZSquare,
        [Description("PTZ Point")]
        PTZPoint
    }
}
