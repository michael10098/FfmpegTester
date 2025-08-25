using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    /// <summary>
    /// Keeps track of a list of CameraSystem.
    /// </summary>
    [Serializable]
    public class CameraSystems : IPermissions
    {
        public CameraSystems() { }

        public CameraSystems(
            List<CameraSystem> cameraSystemList,
            List<Site> siteList,
            List<CameraOrSitePermission> permissions,
            GeoSpaces geoSpaces)
        {
            _cameraSystemList = cameraSystemList;
            _siteList = siteList;
            _permissions = permissions;
            _geoSpaces = geoSpaces;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="cameraSystems"></param>
        public CameraSystems(CameraSystems cameraSystems)
        {
            _cameraSystemList = cameraSystems._cameraSystemList.ConvertAll<CameraSystem>(x => new CameraSystem(x));
            _siteList = cameraSystems._siteList.ConvertAll<Site>(x => new Site(x));
            _permissions = cameraSystems._permissions.ConvertAll<CameraOrSitePermission>(x => new CameraOrSitePermission(x));
            _geoSpaces = new GeoSpaces(cameraSystems.GeoSpaces);
        }

        public void MakeDictionaries()
        {
            // clear out the dictionaries
            _cameraSystemDictionaryGUID.Clear();
            _cameraSystemDictionaryIPAddressAndVideoChannel.Clear();

            // process each camera system
            foreach (CameraSystem cameraSystem in _cameraSystemList)
            {
                _cameraSystemDictionaryGUID.Add(cameraSystem.CameraItem.GUID, cameraSystem);
                _cameraSystemDictionaryIPAddressAndVideoChannel.Add(
                    new Tuple<string, int>(cameraSystem.CameraItem.IPAddress,
                        cameraSystem.CameraItem.VideoChannel), cameraSystem);
            }

            Stack<Site> workStack = new Stack<Site>();

            foreach (Site site in _siteList)
                workStack.Push(site);

            while (workStack.Count > 0)
            {
                Site currentSite = workStack.Pop();

                // process each camera system
                foreach (CameraSystem cameraSystem in currentSite.CameraSystemList)
                {
                    _cameraSystemDictionaryGUID.Add(cameraSystem.CameraItem.GUID, cameraSystem);
                    _cameraSystemDictionaryIPAddressAndVideoChannel.Add(
                        new Tuple<string, int>(cameraSystem.CameraItem.IPAddress,
                            cameraSystem.CameraItem.VideoChannel), cameraSystem);
                }

                foreach (Site site in currentSite.SiteList)
                    workStack.Push(site);
            }
        }

        /// <summary>
        /// Returns a copy of the all camerasystem items.
        /// </summary>
        /// <returns></returns>
        public List<CameraSystem> GetAllCameraSystemList()
        {
            return _cameraSystemDictionaryGUID.Values.ToList<CameraSystem>();
        }

        /// <summary>
        /// Given the GUID, find the camera system that matches or return null.
        /// </summary>
        /// <param name="gUID"></param>
        /// <returns>Return the CameraSystem or null if cannot be found</returns>
        public CameraSystem FindCameraGUID(Guid gUID)
        {
            CameraSystem value;

            if (_cameraSystemDictionaryGUID.TryGetValue(gUID, out value) == true)
                return value;
            else
                return null;
        }

        /// <summary>
        /// Given the IPAddress and video channel, find the camera system that matches or return null.
        /// </summary>
        /// <param name="IPAddress"></param>
        /// <param name="videoChannel"></param>
        /// <returns>Return the CameraSystem or null if cannot be found</returns>
        public CameraSystem FindCameraSystemIPAddressAndVideoChannel(string iPAddress, int videoChannel)
        {
            CameraSystem value;

            if (_cameraSystemDictionaryIPAddressAndVideoChannel.TryGetValue(new Tuple<string, int>(iPAddress, videoChannel), out value) == true)
                return value;
            else
                return null;
        }

        #region Properties

        /// <summary>
        /// A list of CameraSystem that this CameraSystems contains.
        /// </summary>
        public List<CameraSystem> CameraSystemList
        {
            get { return _cameraSystemList; }
            set { _cameraSystemList = value; }
        }

        /// <summary>
        /// An array of Site items that this CameraSystems contains.
        /// </summary>
        public List<Site> SiteList
        {
            get { return _siteList; }
            set { _siteList = value; }
        }

        /// <summary>
        /// An array of settings for all the camera systems.
        /// </summary>
        public List<CameraOrSitePermission> Permissions
        {
            get { return _permissions; }
            set { _permissions = value; }
        }

        /// <summary>
        /// Gets the GeoSpaces
        /// </summary>
        public GeoSpaces GeoSpaces
        {
            get { return _geoSpaces; }
            set { _geoSpaces = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// A list of CameraSystem that this CameraSystems contains.
        /// </summary>
        private List<CameraSystem> _cameraSystemList = new List<CameraSystem>();

        /// <summary>
        /// An array of Site items that this CameraSystems contains.
        /// </summary>
        private List<Site> _siteList = new List<Site>();

        /// <summary>
        /// An array of settings for all the camera systems.
        /// </summary>
        private List<CameraOrSitePermission> _permissions = new List<CameraOrSitePermission>();

        private GeoSpaces _geoSpaces = new GeoSpaces();

        /// <summary>
        /// This dictionary is used to quickly find camera systems by using the GUID.
        /// </summary>
        [NonSerialized]
        private Dictionary<Guid, CameraSystem> _cameraSystemDictionaryGUID = new Dictionary<Guid, CameraSystem>();
        [NonSerialized]
        private Dictionary<Tuple<string, int>, CameraSystem> _cameraSystemDictionaryIPAddressAndVideoChannel =
            new Dictionary<Tuple<string, int>, CameraSystem>();

        #endregion
    }
}
