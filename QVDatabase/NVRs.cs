using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace QVDatabase
{
    [Serializable]
    public class NVRs
    {
        public NVRs() { }

        public NVRs(List<NVR> nVRList)
        {
            _nVRList = nVRList;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="nVRs"></param>
        public NVRs(NVRs nVRs)
        {
            _nVRList = nVRs._nVRList.ConvertAll<NVR>(x => new NVR(x));
        }

        /// <summary>
        /// Make the dictionaries for fast lookup.
        /// The CameraSystems must be passed to this function with its MakeDictionaries already process.
        /// This is because it is used to quickly lookup cameras.
        /// </summary>
        /// <param name="cameraSystems"></param>
        public void MakeDictionaries(CameraSystems cameraSystems)
        {
            // clear out the dictionaries
            _nVRDictionaryGUID.Clear();
            _nVRDictionaryIPAddress.Clear();
            _nVRDictionaryCameraGuid.Clear();

            // process each NVR in the system
            foreach (NVR nVR in _nVRList)
            {
                // make the dictionaries for the NVR
                nVR.MakeDictionaries(cameraSystems);

                _nVRDictionaryGUID.Add(nVR.GUID, nVR);
                _nVRDictionaryIPAddress.Add(nVR.IPAddress, nVR);

                foreach (NVRCameraParameters nVRCameraParameters in nVR.NVRCameraParametersList)
                {
                    // find the camera system that applies to this Camera Guid
                    CameraSystem cameraSystem = cameraSystems.FindCameraGUID(
                        nVRCameraParameters.CameraGUID);
                    // did we find the cameraSystem
                    if (cameraSystem != null)
                    {
                        Guid cameraGuid = cameraSystem.CameraItem.GUID;
                        // see if the CameraSystem is already contained in the dictionary
                        if (_nVRDictionaryCameraGuid.ContainsKey(cameraGuid) == false)
                            // add an entry
                            _nVRDictionaryCameraGuid.Add(cameraGuid, new List<NVRAndNVRCameraParameters>());
                        List<NVRAndNVRCameraParameters> nVRCameraParametersList = new List<NVRAndNVRCameraParameters>();
                        // we should always get a value because the code above add one if it does not exist
                        if (_nVRDictionaryCameraGuid.TryGetValue(cameraGuid, out nVRCameraParametersList))
                            // add the NVRCameraParameters to the list
                            nVRCameraParametersList.Add(new NVRAndNVRCameraParameters(nVR, nVRCameraParameters));
                    }
                }
            }
        }

        /// <summary>
        /// find an NVR that has a GUID
        /// </summary>
        /// <param name="gUID"></param>
        /// <returns></returns>
        public NVR FindNVRGUID(Guid gUID)
        {
            NVR foundNVR = null;
            if (_nVRDictionaryGUID.TryGetValue(gUID, out foundNVR) == true)
                return foundNVR;
            else
                return null;
        }

        /// <summary>
        /// Find an NVR that has iPAddress.  Or null if none found.
        /// </summary>
        /// <param name="iPAddress"></param>
        /// <returns></returns>
        public NVR FindNVRIPAddress(string iPAddress)
        {
            NVR foundNVR = null;
            if (iPAddress != null && _nVRDictionaryIPAddress.TryGetValue(iPAddress, out foundNVR) == true) 
            return foundNVR;
            else
                return null;
        }

        /// <summary>
        /// This function looks up the cameraGUID and finds all of the NVRs that are recording this camera.
        /// </summary>
        /// <param name="cameraSystem"></param>
        /// <returns>A NVRCameraParameter list.  Or null if it was not found.</NVRCameraParameter></returns>
        public List<NVRAndNVRCameraParameters> FindNVRCameraParametersListForCameraGuid(Guid cameraGUID)
        {
            List<NVRAndNVRCameraParameters> foundNVRCameraParametersList = null;
            if (_nVRDictionaryCameraGuid.TryGetValue(cameraGUID, out foundNVRCameraParametersList) == true)
                return foundNVRCameraParametersList;
            else
                return null;
        }

        /// <summary>
        /// With a given cameraGUID, this function will find the primary and secondary NVR and return it.
        /// If no primary NVR is found, then nVRPri is null.
        /// If no secondary NVR is found, then nVRSec is null.
        /// </summary>
        /// <param name="cameraGUID">The camera Guid to find the NVRs for.</param>
        /// <param name="nVRPri">The primary NVR or null.</param>
        /// <param name="nVRSec">The secondary NVR or null.</param>
        /// <returns></returns>
        public void GetNVRPrimaryAndNVRSecondary(Guid cameraGUID, out NVR nVRPri, out NVR nVRSec)
        {
            nVRPri = null;
            nVRSec = null;
            List<NVRAndNVRCameraParameters> nVRCameraParameters =
                FindNVRCameraParametersListForCameraGuid(cameraGUID);
            if (nVRCameraParameters != null)
            {
                // see if we found a primary NVR
                NVRAndNVRCameraParameters nVRAndNVRCameraParametersPri =
                    nVRCameraParameters.Find(x => x.NVRCameraParametersItem.Primary == true);
                if (nVRAndNVRCameraParametersPri != null)
                    nVRPri = nVRAndNVRCameraParametersPri.NVRItem;

                // see if we found a secondary NVR
                NVRAndNVRCameraParameters nVRAndNVRCameraParametersSec =
                    nVRCameraParameters.Find(x => x.NVRCameraParametersItem.Primary == false);
                if (nVRAndNVRCameraParametersSec != null)
                    nVRSec = nVRAndNVRCameraParametersSec.NVRItem;
            }
        }

        /// <summary>
        /// This function takes a camera Guid and returns the longest DaysRecordingConfigured for all the NVRs that
        /// record the camera.
        /// </summary>
        /// <param name="cameraGUID"></param>
        /// <returns></returns>
        public double GetLongestDaysRecordingConfigured(Guid cameraGUID)
        {
            double longestNVRDaysRecordingConfigured = 0;

            // get the list of NVRs that are recording this camera
            List<NVRAndNVRCameraParameters> nVRCameraParametersList =
                FindNVRCameraParametersListForCameraGuid(cameraGUID);
            // see if we retrieved the list ok
            if (nVRCameraParametersList != null)
            {
                // go through each of the NVRCameraParameters
                foreach (NVRAndNVRCameraParameters nVRCameraParameters in nVRCameraParametersList)
                {
                    // get the NVR that is recording the most amount of days and use that number for the days recording configured
                    if (longestNVRDaysRecordingConfigured < nVRCameraParameters.NVRCameraParametersItem.DaysRecordingConfigured)
                        longestNVRDaysRecordingConfigured = nVRCameraParameters.NVRCameraParametersItem.DaysRecordingConfigured;
                }
            }
            return longestNVRDaysRecordingConfigured;
        }

        /// <summary>
        /// This function finds out if the NVR is recording this camera as a primary or secondary.
        /// It returns true if it finds this information.
        /// It returns false if it does not find that this NVR is recording primary or secondary.
        /// </summary>
        /// <param name="cameraGUID">The camera guid to look for the primary or secondary NVR.</param>
        /// <param name="nVR">The NVR.</param>
        /// <param name="isPri">
        /// Is set to true if this NVR is recording this camera as primary.
        /// Is set to false if this NVR is recording this camera as secondary.
        /// </param>
        /// <returns>Returns true if it finds that this NVR is recording this Camera as primary or secondary.</returns>
        public bool IsNVRRecordingCameraAsPrimary(Guid cameraGUID, Guid nVRGUID, out bool isPri)
        {
            isPri = true;

            // find out who is recording this camera
            List<NVRAndNVRCameraParameters> nVRCameraParametersFromQVDatabaseList =
                FindNVRCameraParametersListForCameraGuid(cameraGUID);
            if (nVRCameraParametersFromQVDatabaseList != null)
            {
                // see if an NVR is recording this camera with a primary and secondary NVR
                foreach (NVRAndNVRCameraParameters nVRCameraParamers in nVRCameraParametersFromQVDatabaseList)
                {
                    if (nVRCameraParamers.NVRItem.GUID == nVRGUID)
                    {
                        isPri = nVRCameraParamers.NVRCameraParametersItem.Primary;
                        return true;
                    }
                }
            }
            return false;
        }

        public List<NVR> NVRList
        {
            get { return _nVRList; }
            set { _nVRList = value; }
        }

        /// <summary>
        /// This is used to combine an entry in the database that combines the NVR and the NVRCameraParmeters together.
        /// </summary>
        public class NVRAndNVRCameraParameters
        {
            public NVRAndNVRCameraParameters(
                NVR nVR,
                NVRCameraParameters nVRCameraParameters)
            {
                NVRItem = nVR;
                NVRCameraParametersItem = nVRCameraParameters;
            }

            public NVR NVRItem;
            public NVRCameraParameters NVRCameraParametersItem;
        }

        /// <summary>
        /// This is used to combine an entry in the database that combines the CameraSystem and the NVRCameraParmeters together.
        /// </summary>
        public class CameraSystemAndNVRCameraParameters
        {
            public CameraSystemAndNVRCameraParameters(
                CameraSystem cameraSystem,
                NVRCameraParameters nVRCameraParameters)
            {
                CameraSystemItem = cameraSystem;
                NVRCameraParametersItem = nVRCameraParameters;
            }

            /// <summary>
            /// Make a copy of this data.
            /// </summary>
            /// <param name="groups"></param>
            public CameraSystemAndNVRCameraParameters(CameraSystemAndNVRCameraParameters cameraSystemAndNVRCameraParameters)
            {
                CameraSystemItem = new CameraSystem(cameraSystemAndNVRCameraParameters.CameraSystemItem);
                NVRCameraParametersItem = new NVRCameraParameters(cameraSystemAndNVRCameraParameters.NVRCameraParametersItem);
            }
            
            public CameraSystem CameraSystemItem;
            public NVRCameraParameters NVRCameraParametersItem;
        }

        private List<NVR> _nVRList = new List<NVR>();

        /// <summary>
        /// This dictionary is used to quickly find NVRs by using the IPAddress.
        /// </summary>
        [NonSerialized]
        private Dictionary<string, NVR> _nVRDictionaryIPAddress = new Dictionary<string, NVR>();
        [NonSerialized]
        private Dictionary<Guid, NVR> _nVRDictionaryGUID = new Dictionary<Guid, NVR>();
        [NonSerialized]
        private Dictionary<Guid, List<NVRAndNVRCameraParameters>> _nVRDictionaryCameraGuid =
            new Dictionary<Guid, List<NVRAndNVRCameraParameters>>();
    }

    [Serializable]
    public class NVR : LatLng
    {
        public NVR() { }

        public NVR(
            Guid gUID,
            String name,
            String iPAddress,
            String dIPIPAddress,
            NVRTypeEnum nVRType,
            List<NVRCameraParameters> nVRCameraParametersList,
            LatLng latLng)
        {
            _gUID = gUID;
            _name = name;
            _iPAddress = iPAddress;
            _dIPIPAddress = dIPIPAddress;
            _nVRType = nVRType;
            _nVRCameraParametersList = nVRCameraParametersList;
            _latitude = latLng.Latitude;
            _longitude = latLng.Longitude;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="nVR"></param>
        public NVR(NVR nVR)
        {
            _gUID = nVR._gUID;
            _name = nVR._name;
            _iPAddress = nVR._iPAddress;
            _dIPIPAddress = nVR._dIPIPAddress;
            _nVRType = nVR._nVRType;
            _nVRCameraParametersList = nVR._nVRCameraParametersList.ConvertAll<NVRCameraParameters>(x => new NVRCameraParameters(x));
            _latitude = nVR._latitude;
            _longitude = nVR._longitude;
        }

        /// <summary>
        /// Make the dictionaries for fast lookup.
        /// The CameraSystems must be passed to this function with its MakeDictionaries already process.
        /// This is because it is used to quickly lookup cameras.
        /// </summary>
        /// <param name="cameraSystems"></param>
        public void MakeDictionaries(CameraSystems cameraSystems)
        {
            // clear out the dictionaries
            _cameraSystemAndNVRCameraParametersList.Clear();

            foreach (NVRCameraParameters nVRCameraParameters in _nVRCameraParametersList)
            {
                // find the camera system that applies to this Camera Guid
                CameraSystem cameraSystem = cameraSystems.FindCameraGUID(
                    nVRCameraParameters.CameraGUID);
                // did we find the cameraSystem
                if (cameraSystem != null)
                    _cameraSystemAndNVRCameraParametersList.Add(new NVRs.CameraSystemAndNVRCameraParameters(cameraSystem, nVRCameraParameters));
            }
        }

        /// <summary>
        /// This gets a list of CameraSystem and NVRCameraParameters.  It is used for fast lookup.
        /// </summary>
        public List<NVRs.CameraSystemAndNVRCameraParameters> GetCameraSystemAndNVRCameraParameterList()
        {
            return _cameraSystemAndNVRCameraParametersList;
        }

        #region Properties

        /// <summary>
        /// The GUID of the NVR.
        /// </summary>
        public Guid GUID
        {
            get { return _gUID; }
            set { _gUID = value; }
        }

        /// <summary>
        /// The name of the NVR.
        /// </summary>
        public String Name
        {
            get { return _name; }
            set { _name = value; }
        }

        /// <summary>
        /// The address of the NVR.
        /// </summary>
        public String IPAddress
        {
            get { return _iPAddress; }
            set { _iPAddress = value; }
        }

        /// <summary>
        /// The address of the Detect Image Processor (DIP).
        /// </summary>
        public String DIPIPAddress
        {
            get { return _dIPIPAddress; }
            set { _dIPIPAddress = value; }
        }

        /// <summary>
        /// The type of NVR.
        /// </summary>
        public NVRTypeEnum NVRType
        {
            get { return _nVRType; }
            set { _nVRType = value; }
        }

        /// <summary>
        /// This is a list of cameras that this NVR should be recording.
        /// </summary>
        public List<NVRCameraParameters> NVRCameraParametersList
        {
            get { return _nVRCameraParametersList; }
            set { _nVRCameraParametersList = value; }
        }

        #endregion

        public enum NVRTypeEnum
        {

            [Description("Leverage")]
            NVR_TYPE_LEVERAGE,
            [Description("Leverage Windows")]
            NVR_TYPE_LEVERAGE_WINDOWS,
            [Description("Indigo Vision")]
            NVR_TYPE_INDIGO_VISION,
            [Description("Samsung NVR")]
            NVR_TYPE_SAMSUNG
        }
        
        #region Private

        /// <summary>
        /// The GUID of the NVR.
        /// </summary>
        private Guid _gUID = Guid.NewGuid();

        /// <summary>
        /// The name of the camera.
        /// </summary>
        private String _name;

        /// <summary>
        /// The address of the camera.
        /// </summary>
        private String _iPAddress;

        /// <summary>
        /// The address of the Detect Image Processor (DIP).
        /// </summary>
        private String _dIPIPAddress;

        /// <summary>
        /// The type of NVR.
        /// </summary>
        private NVRTypeEnum _nVRType = NVRTypeEnum.NVR_TYPE_LEVERAGE;

        /// <summary>
        /// This is a list of cameras that this NVR should be recording.
        /// </summary>
        private List<NVRCameraParameters> _nVRCameraParametersList = new List<NVRCameraParameters>();

        /// <summary>
        /// This is a list of CameraSystem and NVRCameraParameters.  It is used for fast lookup.
        /// </summary>
        [NonSerialized]
        private List<NVRs.CameraSystemAndNVRCameraParameters> _cameraSystemAndNVRCameraParametersList =
            new List<NVRs.CameraSystemAndNVRCameraParameters>();

        #endregion
    }
}
