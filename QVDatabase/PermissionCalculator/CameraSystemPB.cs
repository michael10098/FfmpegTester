using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections;

namespace QVDatabase.PermissionCalculator
{
    public class CameraSystemPB
    {
        public CameraSystemPB(CameraSystem cameraSystemQV)
        {
            _cameraSystemQV = cameraSystemQV;
        }

        public void CalculateUserPermissions(string userName, string groupName, BitArray currentPermissionBitsValue)
        {
            // save the current permission bits
            _permissionBitsValue = new BitArray(currentPermissionBitsValue);

            // calculate the default permissions
            CameraOrSitePermission defaultPermission =
                _cameraSystemQV.Permissions.Find(x => x.SettingType == CameraOrSitePermission.SettingTypeEnum.SETTING_TYPE_DEFAULT);
            if (defaultPermission != null)
            {
                _permissionBitsValue = _permissionBitsValue.Or(PermissionCalculator.ToBitArray(defaultPermission.PermissionBitsAllow));
                _permissionBitsValue = _permissionBitsValue.And(PermissionCalculator.ToBitArray(defaultPermission.PermissionBitsDeny).Not());
            }

            // calculate the group permissions
            CameraOrSitePermission groupPermission =
                _cameraSystemQV.Permissions.Find(x => x.SettingType == CameraOrSitePermission.SettingTypeEnum.SETTING_TYPE_GROUP && x.UserOrGroupName == groupName);
            if (groupPermission != null)
            {
                _permissionBitsValue = _permissionBitsValue.Or(PermissionCalculator.ToBitArray(groupPermission.PermissionBitsAllow));
                _permissionBitsValue = _permissionBitsValue.And(PermissionCalculator.ToBitArray(groupPermission.PermissionBitsDeny).Not());
            }

            // calculate the user permissions
            CameraOrSitePermission userPermission =
                _cameraSystemQV.Permissions.Find(x => x.SettingType == CameraOrSitePermission.SettingTypeEnum.SETTING_TYPE_USER && x.UserOrGroupName == userName);
            if (userPermission != null)
            {
                _permissionBitsValue = _permissionBitsValue.Or(PermissionCalculator.ToBitArray(userPermission.PermissionBitsAllow));
                _permissionBitsValue = _permissionBitsValue.And(PermissionCalculator.ToBitArray(userPermission.PermissionBitsDeny).Not());
            }

            // see if this camera has live view permission
            _liveViewPermission = CameraOrSitePermission.GetPermissionBitValue(
                QVDatabase.CameraOrSitePermission.PermissionBitParameters[QVDatabase.CameraOrSitePermission.PermissionBitEnum.PERMISSION_LIVE_VIEW],
                _permissionBitsValue) != 0 ? true : false;
            // see if this camera has recorded view permission
            _recordedViewPermission = CameraOrSitePermission.GetPermissionBitValue(
                QVDatabase.CameraOrSitePermission.PermissionBitParameters[QVDatabase.CameraOrSitePermission.PermissionBitEnum.PERMISSION_RECORDED_VIEW],
                _permissionBitsValue) != 0 ? true : false;
        }

        public List<CameraSystemPB> GetCamerasWithLiveView()
        {
            // Just create a list.  This list will only be one item
            List<CameraSystemPB> cameraSystemPBs = new List<CameraSystemPB>();
            if (_liveViewPermission)
                cameraSystemPBs.Add(this);
            return cameraSystemPBs;
        }

        public List<CameraSystemPB> GetCamerasWithRecordedView()
        {
            // Just create a list.  This list will only be one item
            List<CameraSystemPB> cameraSystemPBs = new List<CameraSystemPB>();
            if (_recordedViewPermission)
                cameraSystemPBs.Add(this);
            return cameraSystemPBs;
        }

        public List<CameraSystemPB> GetCamerasWithLiveOrRecordedView()
        {
            // Just create a list.  This list will only be one item
            List<CameraSystemPB> cameraSystemPBs = new List<CameraSystemPB>();
            if (_liveViewPermission || _recordedViewPermission)
                cameraSystemPBs.Add(this);
            return cameraSystemPBs;
        }

        public List<CameraSystemPB> GetCamerasWithPermissionString(string permissionString)
        {
            // Just create a list.  This list will only be one item
            List<CameraSystemPB> cameraSystemPBs = new List<CameraSystemPB>();
            CameraOrSitePermission.PermissionBitEnum permissionBitEnum;
            if (Enum.TryParse(permissionString, out permissionBitEnum))
            {
                bool permissionBitValueBool = CameraOrSitePermission.GetPermissionBitValue(
                    QVDatabase.CameraOrSitePermission.PermissionBitParameters[permissionBitEnum],
                    _permissionBitsValue) != 0 ? true : false;
                if (permissionBitValueBool)
                    cameraSystemPBs.Add(this);
            }
            return cameraSystemPBs;
        }

        public bool LiveViewPermission
        {
            get { return _liveViewPermission; }
        }

        public bool RecordedViewPermission
        {
            get { return _recordedViewPermission; }
        }

        public CameraSystem CameraSystemQV
        {
            get { return _cameraSystemQV; }
        }

        private CameraSystem _cameraSystemQV;
        private BitArray _permissionBitsValue = new BitArray(QVDatabase.CameraOrSitePermission.PermissionBitSize);
        private bool _liveViewPermission = false;
        private bool _recordedViewPermission = false;
    }
}
