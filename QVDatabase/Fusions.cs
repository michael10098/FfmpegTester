using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel;

namespace QVDatabase
{
    [Serializable]
    public class Fusions
    {
        public Fusions() { }

        public Fusions(List<Fusion> fusionList)
        {
            _fusionList = fusionList;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="fusions"></param>
        public Fusions(Fusions fusions)
        {
            _fusionList = fusions._fusionList.ConvertAll<Fusion>(x => new Fusion(x));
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
            _fusionDictionaryGUID.Clear();
            _fusionDictionaryIPAddress.Clear();
            _fusionDictionaryCameraGuid.Clear();

            // process each Fusion in the system
            foreach (Fusion fusion in _fusionList)
            {
                // make the dictionaries for the Fusion
                fusion.MakeDictionaries(cameraSystems);

                _fusionDictionaryGUID.Add(fusion.GUID, fusion);
                _fusionDictionaryIPAddress.Add(fusion.IPAddress, fusion);

                foreach (FusionCameraParameters fusionCameraParameters in fusion.FusionCameraParametersList)
                {
                    // find the camera system that applies to this Camera Guid
                    CameraSystem cameraSystem = cameraSystems.FindCameraGUID(
                        fusionCameraParameters.CameraGUID);
                    // did we find the cameraSystem
                    if (cameraSystem != null)
                    {
                        Guid cameraGuid = cameraSystem.CameraItem.GUID;
                        // see if the CameraSystem is already contained in the dictionary
                        if (_fusionDictionaryCameraGuid.ContainsKey(cameraGuid) == false)
                            // add an entry
                            _fusionDictionaryCameraGuid.Add(cameraGuid, new List<FusionAndFusionCameraParameters>());
                        List<FusionAndFusionCameraParameters> fusionCameraParametersList = new List<FusionAndFusionCameraParameters>();
                        // we should always get a value because the code above add one if it does not exist
                        if (_fusionDictionaryCameraGuid.TryGetValue(cameraGuid, out fusionCameraParametersList))
                            // add the FusionCameraParameters to the list
                            fusionCameraParametersList.Add(new FusionAndFusionCameraParameters(fusion, fusionCameraParameters));
                    }
                }
            }
        }

        /// <summary>
        /// find an Fusion that has a GUID
        /// </summary>
        /// <param name="gUID"></param>
        /// <returns></returns>
        public Fusion FindFusionGUID(Guid gUID)
        {
            Fusion foundFusion = null;
            if (_fusionDictionaryGUID.TryGetValue(gUID, out foundFusion) == true)
                return foundFusion;
            else
                return null;
        }

        /// <summary>
        /// Find an Fusion that has iPAddress.  Or null if none found.
        /// </summary>
        /// <param name="iPAddress"></param>
        /// <returns></returns>
        public Fusion FindFusionIPAddress(string iPAddress)
        {
            Fusion foundFusion = null;
            if (iPAddress != null && _fusionDictionaryIPAddress.TryGetValue(iPAddress, out foundFusion) == true)
                return foundFusion;
            else
                return null;
        }

        /// <summary>
        /// This function looks up the cameraGUID and finds all of the Fusions that are streaming this camera.
        /// </summary>
        /// <param name="cameraSystem"></param>
        /// <returns>A FusionCameraParameter list.  Or null if it was not found.</FusionCameraParameter></returns>
        public List<FusionAndFusionCameraParameters> FindFusionCameraParametersListForCameraGuid(Guid cameraGUID)
        {
            List<FusionAndFusionCameraParameters> foundFusionCameraParametersList = null;
            if (_fusionDictionaryCameraGuid.TryGetValue(cameraGUID, out foundFusionCameraParametersList) == true)
                return foundFusionCameraParametersList;
            else
                return null;
        }

        /// <summary>
        /// With a given cameraGUID, this function will find the primary and secondary Fusion and return it.
        /// If no primary Fusion is found, then fusionPri is null.
        /// If no secondary Fusion is found, then fusionSec is null.
        /// </summary>
        /// <param name="cameraGUID">The camera Guid to find the Fusions for.</param>
        /// <param name="fusionPri">The primary Fusion or null.</param>
        /// <param name="fusionSec">The secondary Fusion or null.</param>
        /// <returns></returns>
        public void GetFusionPrimaryAndFusionSecondary(Guid cameraGUID, out Fusion fusionPri, out Fusion fusionSec)
        {
            fusionPri = null;
            fusionSec = null;
            List<FusionAndFusionCameraParameters> fusionCameraParameters =
                FindFusionCameraParametersListForCameraGuid(cameraGUID);
            if (fusionCameraParameters != null)
            {
                // see if we found a primary Fusion
                FusionAndFusionCameraParameters fusionAndFusionCameraParametersPri =
                    fusionCameraParameters.Find(x => x.FusionCameraParametersItem.Primary == true);
                if (fusionAndFusionCameraParametersPri != null)
                    fusionPri = fusionAndFusionCameraParametersPri.FusionItem;

                // see if we found a secondary Fusion
                FusionAndFusionCameraParameters fusionAndFusionCameraParametersSec =
                    fusionCameraParameters.Find(x => x.FusionCameraParametersItem.Primary == false);
                if (fusionAndFusionCameraParametersSec != null)
                    fusionSec = fusionAndFusionCameraParametersSec.FusionItem;
            }
        }

        /// <summary>
        /// This function finds out if the Fusion is streaming this camera as a primary or secondary.
        /// It returns true if it finds this information.
        /// It returns false if it does not find that this Fusion is streaming primary or secondary.
        /// </summary>
        /// <param name="cameraGUID">The camera guid to look for the primary or secondary Fusion.</param>
        /// <param name="fusion">The Fusion.</param>
        /// <param name="isPri">
        /// Is set to true if this Fusion is streaming this camera as primary.
        /// Is set to false if this Fusion is streaming this camera as secondary.
        /// </param>
        /// <returns>Returns true if it finds that this Fusion is streaming this Camera as primary or secondary.</returns>
        public bool IsFusionStreamingCameraAsPrimary(Guid cameraGUID, Guid fusionGUID, out bool isPri)
        {
            isPri = true;

            // find out who is streaming this camera
            List<FusionAndFusionCameraParameters> fusionCameraParametersFromQVDatabaseList =
                FindFusionCameraParametersListForCameraGuid(cameraGUID);
            if (fusionCameraParametersFromQVDatabaseList != null)
            {
                // see if an Fusion is streaming this camera with a primary and secondary Fusion
                foreach (FusionAndFusionCameraParameters fusionCameraParamers in fusionCameraParametersFromQVDatabaseList)
                {
                    if (fusionCameraParamers.FusionItem.GUID == fusionGUID)
                    {
                        isPri = fusionCameraParamers.FusionCameraParametersItem.Primary;
                        return true;
                    }
                }
            }
            return false;
        }

        public List<Fusion> FusionList
        {
            get { return _fusionList; }
            set { _fusionList = value; }
        }

        /// <summary>
        /// This is used to combine an entry in the database that combines the Fusion and the FusionCameraParmeters together.
        /// </summary>
        public class FusionAndFusionCameraParameters
        {
            public FusionAndFusionCameraParameters(
                Fusion fusion,
                FusionCameraParameters fusionCameraParameters)
            {
                FusionItem = fusion;
                FusionCameraParametersItem = fusionCameraParameters;
            }

            public Fusion FusionItem;
            public FusionCameraParameters FusionCameraParametersItem;
        }

        /// <summary>
        /// This is used to combine an entry in the database that combines the CameraSystem and the FusionCameraParmeters together.
        /// </summary>
        public class CameraSystemAndFusionCameraParameters
        {
            public CameraSystemAndFusionCameraParameters(
                CameraSystem cameraSystem,
                FusionCameraParameters fusionCameraParameters)
            {
                CameraSystemItem = cameraSystem;
                FusionCameraParametersItem = fusionCameraParameters;
            }

            /// <summary>
            /// Make a copy of this data.
            /// </summary>
            /// <param name="groups"></param>
            public CameraSystemAndFusionCameraParameters(CameraSystemAndFusionCameraParameters cameraSystemAndFusionCameraParameters)
            {
                CameraSystemItem = new CameraSystem(cameraSystemAndFusionCameraParameters.CameraSystemItem);
                FusionCameraParametersItem = new FusionCameraParameters(cameraSystemAndFusionCameraParameters.FusionCameraParametersItem);
            }

            public CameraSystem CameraSystemItem;
            public FusionCameraParameters FusionCameraParametersItem;
        }

        private List<Fusion> _fusionList = new List<Fusion>();

        /// <summary>
        /// This dictionary is used to quickly find Fusions by using the IPAddress.
        /// </summary>
        [NonSerialized]
        private Dictionary<string, Fusion> _fusionDictionaryIPAddress = new Dictionary<string, Fusion>();
        [NonSerialized]
        private Dictionary<Guid, Fusion> _fusionDictionaryGUID = new Dictionary<Guid, Fusion>();
        [NonSerialized]
        private Dictionary<Guid, List<FusionAndFusionCameraParameters>> _fusionDictionaryCameraGuid =
            new Dictionary<Guid, List<FusionAndFusionCameraParameters>>();
    }

    [Serializable]
    public class Fusion : LatLng
    {
        public Fusion() { }

        public Fusion(
            Guid gUID,
            String name,
            String iPAddress,
            FusionTypeEnum fusionType,
            List<FusionCameraParameters> fusionCameraParametersList,
            LatLng latLng)
        {
            _gUID = gUID;
            _name = name;
            _iPAddress = iPAddress;
            _fusionCameraParametersList = fusionCameraParametersList;
            _latitude = latLng.Latitude;
            _longitude = latLng.Longitude;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="fusion"></param>
        public Fusion(Fusion fusion)
        {
            _gUID = fusion._gUID;
            _name = fusion._name;
            _iPAddress = fusion._iPAddress;
            _fusionCameraParametersList = fusion._fusionCameraParametersList.ConvertAll<FusionCameraParameters>(x => new FusionCameraParameters(x));
            _latitude = fusion._latitude;
            _longitude = fusion._longitude;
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
            _cameraSystemAndFusionCameraParametersList.Clear();

            foreach (FusionCameraParameters fusionCameraParameters in _fusionCameraParametersList)
            {
                // find the camera system that applies to this Camera Guid
                CameraSystem cameraSystem = cameraSystems.FindCameraGUID(
                    fusionCameraParameters.CameraGUID);
                // did we find the cameraSystem
                if (cameraSystem != null)
                    _cameraSystemAndFusionCameraParametersList.Add(new Fusions.CameraSystemAndFusionCameraParameters(cameraSystem, fusionCameraParameters));
            }
        }

        /// <summary>
        /// This gets a list of CameraSystem and FusionCameraParameters.  It is used for fast lookup.
        /// </summary>
        public List<Fusions.CameraSystemAndFusionCameraParameters> GetCameraSystemAndFusionCameraParameterList()
        {
            return _cameraSystemAndFusionCameraParametersList;
        }

        #region Properties

        /// <summary>
        /// The GUID of the Fusion.
        /// </summary>
        public Guid GUID
        {
            get { return _gUID; }
            set { _gUID = value; }
        }

        /// <summary>
        /// The name of the Fusion.
        /// </summary>
        public String Name
        {
            get { return _name; }
            set { _name = value; }
        }

        /// <summary>
        /// The address of the Fusion.
        /// </summary>
        public String IPAddress
        {
            get { return _iPAddress; }
            set { _iPAddress = value; }
        }

        /// <summary>
        /// The type of Fusion.
        /// </summary>
        public FusionTypeEnum FusionType
        {
            get { return _fusionType; }
            set { _fusionType = value; }
        }

        /// <summary>
        /// This is a list of cameras that this Fusion should be streaming.
        /// </summary>
        public List<FusionCameraParameters> FusionCameraParametersList
        {
            get { return _fusionCameraParametersList; }
            set { _fusionCameraParametersList = value; }
        }

        #endregion

        public enum FusionTypeEnum
        {
            [Description("Leverage")]
            FUSION_TYPE_LEVERAGE,
        }

        #region Private

        /// <summary>
        /// The GUID of the Fusion.
        /// </summary>
        private Guid _gUID = Guid.NewGuid();

        /// <summary>
        /// The name of the camera.
        /// </summary>
        private String _name;

        /// <summary>
        /// The address of the fusion.
        /// </summary>
        private String _iPAddress;

        /// <summary>
        /// The type of Fusion.
        /// </summary>
        private FusionTypeEnum _fusionType = FusionTypeEnum.FUSION_TYPE_LEVERAGE;

        /// <summary>
        /// This is a list of cameras that this Fusion should be streaming.
        /// </summary>
        private List<FusionCameraParameters> _fusionCameraParametersList = new List<FusionCameraParameters>();

        /// <summary>
        /// This is a list of CameraSystem and FusionCameraParameters.  It is used for fast lookup.
        /// </summary>
        [NonSerialized]
        private List<Fusions.CameraSystemAndFusionCameraParameters> _cameraSystemAndFusionCameraParametersList =
            new List<Fusions.CameraSystemAndFusionCameraParameters>();

        #endregion
    }
}
