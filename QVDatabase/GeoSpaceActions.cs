using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class GeoSpaceActions
    {
        public GeoSpaceActions() { }

        public GeoSpaceActions(
            List<GeoSpaceAction> geoSpaceActionList)
        {
            _geoSpaceActionList = geoSpaceActionList;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="geoSpaceActions"></param>
        public GeoSpaceActions(GeoSpaceActions geoSpaceActions)
        {
            _geoSpaceActionList = geoSpaceActions._geoSpaceActionList.ConvertAll<GeoSpaceAction>(x => new GeoSpaceAction(x));
        }

        /// <summary>
        /// Finds the GeoSpaceAction entry and returns it.  If it does not exist then return null.
        /// </summary>
        /// <param name="GUID">The Guid of the entry to find</param>
        /// <returns></returns>
        public GeoSpaceAction FindGeoSpaceActionEntry(Guid cameraGUID)
        {
            return _geoSpaceActionList.Find(
                delegate(GeoSpaceAction entry)
                {
                    return entry.CameraGUID == cameraGUID;
                });
        }

        public List<GeoSpaceAction> GeoSpaceActionList
        {
            get { return _geoSpaceActionList; }
            set { _geoSpaceActionList = value; }
        }

        private List<GeoSpaceAction> _geoSpaceActionList = new List<GeoSpaceAction>();
    }

    [Serializable]
    public class GeoSpaceAction
    {
        public GeoSpaceAction() { }

        public GeoSpaceAction(
            String iPAddress,
            Guid cameraGUID,
            String cameraName,
            uint cameraPresetID)
        {
            _ipAddress = iPAddress;
            _cameraGUID = cameraGUID;
            _cameraName = cameraName;
            _cameraPresetID = cameraPresetID;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="geoSpaceAction"></param>
        public GeoSpaceAction(GeoSpaceAction geoSpaceAction)
        {
            _ipAddress = geoSpaceAction._ipAddress;
            _cameraGUID = geoSpaceAction._cameraGUID;
            _cameraPresetID = geoSpaceAction._cameraPresetID;
        }

        /// <summary>
        /// Deprecated:  This was used to store a link to IP Addresses of the camera link.
        /// CameraGUID should be used to store the link to the camera.
        /// </summary>
        public String IPAddress
        {
            get { return _ipAddress; }
            set { _ipAddress = value; }
        }

        public Guid CameraGUID
        {
            get { return _cameraGUID; }
            set { _cameraGUID = value; }
        }

        /// <summary>
        /// Sets the name of the camera.  Used for display in a ListBox.
        /// </summary>
        /// <param name="cameraName">The name of the camera.</param>
        public void SetCameraName(String cameraName)
        {
            _cameraName = cameraName;
        }

        public uint CameraPresetID
        {
            get { return _cameraPresetID; }
            set { _cameraPresetID = value; }
        }

        /// <summary>
        /// Clears out this GeoSpaceAction item.
        /// </summary>
        public void Clear()
        {
            _ipAddress = "";
            _cameraGUID = Guid.Empty;
            _cameraPresetID = 0;
        }

        public override string ToString()
        {
            String str = "";

            if (_cameraGUID == Guid.Empty)
                str = String.Format("Unused");
            else
            {
                if (_cameraName != "")
                    str += _cameraName;
                else
                    str += String.Format("Camera {0} unknown", _cameraGUID);
                if (_cameraPresetID == 0)
                    str += " - No Preset";
                else
                    str += String.Format(" - Preset {0}", _cameraPresetID);
            }

            return str;
        }

        /// <summary>
        /// Deprecated:  This was used to store a link to IP Addresses of the camera link.
        /// CameraGUID should be used to store the link to the camera.
        /// </summary>
        private String _ipAddress = "";
        private Guid _cameraGUID = Guid.Empty;
        private String _cameraName = "";
        private uint _cameraPresetID = 0;
    }

    [Serializable]
    public class GeoSpaceStimulus
    {
        public GeoSpaceStimulus() { }

        public GeoSpaceStimulus(
            List<StimulusEntry> stimulus)
        {
            _stimulus = stimulus;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="geoSpaceStimulus"></param>
        public GeoSpaceStimulus(GeoSpaceStimulus geoSpaceStimulus)
        {
            _stimulus = geoSpaceStimulus._stimulus.ConvertAll<StimulusEntry>(x => new StimulusEntry(x));
        }

        private static StimulusEntry[] allStimulus =
        {
            new StimulusEntry(StimulusTypeEnum.STIMULUS_911CALL, true),
            new StimulusEntry(StimulusTypeEnum.STIMULUS_CAMERA_ALARM, true),
            new StimulusEntry(StimulusTypeEnum.STIMULUS_GUNSHOT, true),
            new StimulusEntry(StimulusTypeEnum.STIMULUS_TRAFFIC_STOP, true),
            new StimulusEntry(StimulusTypeEnum.STIMULUS_MOUSE_CLICK, true)
        };
        public static GeoSpaceStimulus GeoSpaceStimulusAll =
            new GeoSpaceStimulus(new List<StimulusEntry>(allStimulus));

        /// <summary>
        /// Is a dictionary of the values of each Stimulus
        /// </summary>
        public List<StimulusEntry> Stimulus
        {
            get { return _stimulus; }
            set { _stimulus = value; }
        }

        /// <summary>
        /// Finds the Stimulus entry and returns it.  If it does not exist then return null.
        /// </summary>
        /// <param name="stimulus"></param>
        /// <returns></returns>
        public StimulusEntry FindStimulusEntry(StimulusTypeEnum stimulus)
        {
            return _stimulus.Find(
                delegate(StimulusEntry entry)
                {
                    return entry.Stimulus == stimulus;
                });
        }

        private List<StimulusEntry> _stimulus =
            new List<StimulusEntry>();
    }

    [Serializable]
    public class StimulusEntry
    {
        public StimulusEntry() { }

        public StimulusEntry(
            StimulusTypeEnum stimulus,
            bool stimulusValue)
        {
            _stimulus = stimulus;
            _stimulusValue = stimulusValue;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="stimulusEntry"></param>
        public StimulusEntry(StimulusEntry stimulusEntry)
        {
            _stimulus = stimulusEntry._stimulus;
            _stimulusValue = stimulusEntry._stimulusValue;
        }

        public StimulusTypeEnum Stimulus
        {
            get { return _stimulus; }
            set { _stimulus = value; }
        }

        public bool StimulusValue
        {
            get { return _stimulusValue; }
            set { _stimulusValue = value; }
        }

        public void SetStimulusDefinition(StimulusDefinition stimulusDefinition)
        {
            _stimulusDefinition = stimulusDefinition;
        }

        public override string ToString()
        {
            if (_stimulusDefinition != null)
                return _stimulusDefinition.StimulusName;
            else
                return "Unknown Stimulus Name";
        }

        private StimulusTypeEnum _stimulus;
        private bool _stimulusValue;

        [NonSerialized]
        StimulusDefinition _stimulusDefinition = null;
    }

    /// <summary>
    /// A definition for one stimulus.  There is only one entry for each
    /// StimulusType in the StimulusDefinition list.
    /// </summary>
    [Serializable]
    public class StimulusDefinition
    {
        public StimulusDefinition()
        {
        }

        public StimulusDefinition(
            StimulusTypeEnum stimulus,
            String stimulusName,
            int priority)
        {
            _stimulus = stimulus;
            _stimulusName = stimulusName;
            _priority = priority;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="stimulusDefinition"></param>
        public StimulusDefinition(StimulusDefinition stimulusDefinition)
        {
            _stimulus = stimulusDefinition._stimulus;
            _stimulusName = stimulusDefinition._stimulusName;
            _priority = stimulusDefinition._priority;
        }

        public StimulusTypeEnum Stimulus
        {
            get { return _stimulus; }
            set { _stimulus = value; }
        }

        public String StimulusName
        {
            get { return _stimulusName; }
            set { _stimulusName = value; }
        }

        public int Priority
        {
            get { return _priority; }
            set { _priority = value; }
        }

        public override string ToString()
        {
            return _stimulusName;
        }

        private StimulusTypeEnum _stimulus;
        private String _stimulusName;
        private int _priority;
    }

    /// <summary>
    /// Defines the different types of stimulus.
    /// </summary>
    public enum StimulusTypeEnum
    {
        STIMULUS_NONE,
        STIMULUS_911CALL,
        STIMULUS_CAMERA_ALARM,
        STIMULUS_GUNSHOT,
        STIMULUS_TRAFFIC_STOP,
        STIMULUS_MOUSE_CLICK
    }
}
