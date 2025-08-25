using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections;

namespace QVDatabase.PermissionCalculator
{
    public class CameraSystemsPB
    {
        public CameraSystemsPB(CameraSystems cameraSystemsQV)
        {
            _cameraSystemsQV = cameraSystemsQV;
            _cameraSystemPBs = _cameraSystemsQV.CameraSystemList.Select(x => new CameraSystemPB(x)).ToList();
            _sitePBs = _cameraSystemsQV.SiteList.Select(x => new SitePB(x)).ToList();
        }

        public void CalculateUserPermissions(string userName, string groupName)
        {
            // zero out the permission bits
            _permissionBitsValue.SetAll(false);

            // calculate the default permissions
            CameraOrSitePermission defaultPermission =
                _cameraSystemsQV.Permissions.Find(x => x.SettingType == CameraOrSitePermission.SettingTypeEnum.SETTING_TYPE_DEFAULT);
            if (defaultPermission != null)
            {
                _permissionBitsValue = _permissionBitsValue.Or(PermissionCalculator.ToBitArray(defaultPermission.PermissionBitsAllow));
                _permissionBitsValue = _permissionBitsValue.And(PermissionCalculator.ToBitArray(defaultPermission.PermissionBitsDeny).Not());
            }

            // calculate the group permissions
            CameraOrSitePermission groupPermission =
                _cameraSystemsQV.Permissions.Find(x => x.SettingType == CameraOrSitePermission.SettingTypeEnum.SETTING_TYPE_GROUP && x.UserOrGroupName == groupName);
            if (groupPermission != null)
            {
                _permissionBitsValue = _permissionBitsValue.Or(PermissionCalculator.ToBitArray(groupPermission.PermissionBitsAllow));
                _permissionBitsValue = _permissionBitsValue.And(PermissionCalculator.ToBitArray(groupPermission.PermissionBitsDeny).Not());
            }

            // calculate the user permissions
            CameraOrSitePermission userPermission =
                _cameraSystemsQV.Permissions.Find(x => x.SettingType == CameraOrSitePermission.SettingTypeEnum.SETTING_TYPE_USER && x.UserOrGroupName == userName);
            if (userPermission != null)
            {
                _permissionBitsValue = _permissionBitsValue.Or(PermissionCalculator.ToBitArray(userPermission.PermissionBitsAllow));
                _permissionBitsValue = _permissionBitsValue.And(PermissionCalculator.ToBitArray(userPermission.PermissionBitsDeny).Not());
            }

            // update all of the cameras with their permissions
            _cameraSystemPBs.ForEach(x => x.CalculateUserPermissions(userName, groupName, _permissionBitsValue));

            // update all of the sites with their permissions
            _sitePBs.ForEach(x => x.CalculateUserPermissions(userName, groupName, _permissionBitsValue));
        }

        public List<CameraSystemPB> GetCamerasWithLiveView()
        {
            // Just create a list.
            List<CameraSystemPB> cameraSystemPBs = new List<CameraSystemPB>();
            _cameraSystemPBs.ForEach(x => cameraSystemPBs.AddRange(x.GetCamerasWithLiveView()));
            _sitePBs.ForEach(x => cameraSystemPBs.AddRange(x.GetCamerasWithLiveView()));
            return cameraSystemPBs;
        }

        public List<CameraSystemPB> GetCamerasWithRecordedView()
        {
            // Just create a list.
            List<CameraSystemPB> cameraSystemPBs = new List<CameraSystemPB>();
            _cameraSystemPBs.ForEach(x => cameraSystemPBs.AddRange(x.GetCamerasWithRecordedView()));
            _sitePBs.ForEach(x => cameraSystemPBs.AddRange(x.GetCamerasWithRecordedView()));
            return cameraSystemPBs;
        }

        public List<CameraSystemPB> GetCamerasWithLiveOrRecordedView()
        {
            // Just create a list.
            List<CameraSystemPB> cameraSystemPBs = new List<CameraSystemPB>();
            _cameraSystemPBs.ForEach(x => cameraSystemPBs.AddRange(x.GetCamerasWithLiveOrRecordedView()));
            _sitePBs.ForEach(x => cameraSystemPBs.AddRange(x.GetCamerasWithLiveOrRecordedView()));
            return cameraSystemPBs;
        }
        public List<CameraSystemPB> GetCamerasWithPermissionString(string permissionString)
        {
            // Just create a list.
            List<CameraSystemPB> cameraSystemPBs = new List<CameraSystemPB>();
            _cameraSystemPBs.ForEach(x => cameraSystemPBs.AddRange(x.GetCamerasWithPermissionString(permissionString)));
            _sitePBs.ForEach(x => cameraSystemPBs.AddRange(x.GetCamerasWithPermissionString(permissionString)));
            return cameraSystemPBs;
        }

        private CameraSystems _cameraSystemsQV;
        private List<CameraSystemPB> _cameraSystemPBs = new List<CameraSystemPB>();
        private List<SitePB> _sitePBs = new List<SitePB>();
        private BitArray _permissionBitsValue = new BitArray(QVDatabase.CameraOrSitePermission.PermissionBitSize);
    }
}
