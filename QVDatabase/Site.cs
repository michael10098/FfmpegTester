using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class Site : IPermissions
    {
        public Site() { }

        public Site(
            string name,
            SiteTypeEnum siteType,
            List<CameraSystem> cameraSystemList,
            List<CameraOrSitePermission> permissions,
            List<Site> siteList)
        {
            _name = name;
            _siteType = siteType;
            _cameraSystemList = cameraSystemList;
            _permissions = permissions;
            _siteList = siteList;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="site"></param>
        public Site(Site site)
        {
            _name = site._name;
            _siteType = site._siteType;
            _cameraSystemList = site._cameraSystemList.ConvertAll<CameraSystem>(x => new CameraSystem(x));
            _permissions = site._permissions.ConvertAll<CameraOrSitePermission>(x => new CameraOrSitePermission(x));
            _siteList = site._siteList.ConvertAll<Site>(x => new Site(x));
        }

        #region Properties

        public String Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public SiteTypeEnum SiteType
        {
            get { return _siteType; }
            set { _siteType = value; }
        }

        public List<CameraSystem> CameraSystemList
        {
            get { return _cameraSystemList; }
            set { _cameraSystemList = value; }
        }

        /// <summary>
        /// An array of settings for this site.
        /// </summary>
        public List<CameraOrSitePermission> Permissions
        {
            get { return _permissions; }
            set { _permissions = value; }
        }

        public List<Site> SiteList
        {
            get { return _siteList; }
            set { _siteList = value; }
        }

        #endregion

        public enum SiteTypeEnum
        {
            SITE_TYPE_DOWNTOWN,
            SITE_TYPE_BUSINESSPARK,
            SITE_TYPE_HOSPITAL,
            SITE_TYPE_PARK,
            SITE_TYPE_SCHOOL,
            SITE_TYPE_INTERVIEW,
        }

        #region Private

        /// <summary>
        /// The name of the site.
        /// </summary>
        private String _name;

        /// <summary>
        /// The type of the site
        /// </summary>
        private SiteTypeEnum _siteType = SiteTypeEnum.SITE_TYPE_DOWNTOWN;

        /// <summary>
        /// An array of CameraSystem items that belong to this site
        /// </summary>
        private List<CameraSystem> _cameraSystemList = new List<CameraSystem>();

        /// <summary>
        /// An array of settings for this site.
        /// </summary>
        private List<CameraOrSitePermission> _permissions = new List<CameraOrSitePermission>();

        /// <summary>
        /// An array of Site items that belong to this site
        /// </summary>
        private List<Site> _siteList = new List<Site>();

        #endregion
    }
}
