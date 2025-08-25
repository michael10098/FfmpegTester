using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;

namespace QVDatabase
{
    /// <summary>
    /// Controls the default, user, and group settings for a camera or site.
    /// </summary>
    [Serializable]
    public class CameraOrSitePermission
    {
        /// <summary>
        /// This is the total size of all of the permistiuon bits
        /// </summary>
        public const int PermissionBitSize = 64;

        public CameraOrSitePermission() { }

        /// <summary>
        /// Sets us a new permission that is for the user or group name and the setting type.
        /// </summary>
        /// <param name="userOrGroupName">The user or group name.</param>
        /// <param name="settingType">The setting type.  Or type of permission.</param>
        public CameraOrSitePermission(
            string userOrGroupName,
            SettingTypeEnum settingType,
            BitArray permissionBitsDeny,
            BitArray permissionBitsAllow)
        {
            _userOrGroupName = userOrGroupName;
            _settingType = settingType;
            _permissionBitsDeny = new BitArray(permissionBitsDeny);
            _permissionBitsAllow = new BitArray(permissionBitsAllow);
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="cameraOrSitePermission"></param>
        public CameraOrSitePermission(CameraOrSitePermission cameraOrSitePermission)
        {
            _userOrGroupName = cameraOrSitePermission._userOrGroupName;
            _settingType = cameraOrSitePermission._settingType;
            _permissionBitsDeny = new BitArray(cameraOrSitePermission._permissionBitsDeny);
            _permissionBitsAllow = new BitArray(cameraOrSitePermission._permissionBitsAllow);
        }

        /// <summary>
        /// Gets the permission bits for a permission bit parameter call parameter.
        /// Uses the permission bits in permissionBitsValue.
        /// Returns the permission bits for the parameter.
        /// </summary>
        /// <param name="parameter">The permission bit parameter to use.</param>
        /// <param name="permissionBitsValue">A bit array of permission bits.</param>
        /// <returns>
        /// Returns the bits as an integer.  A bool will be 0 or 1.  
        /// A value will be the value of the bits.
        /// </returns>
        static public int GetPermissionBitValue(
            QVDatabase.CameraOrSitePermission.PermissionBitParameter parameter,
            BitArray permissionBitsValue)
        {
            BitArray value = parameter.GetValue(permissionBitsValue);
            int[] valueInt = new int[1];
            value.CopyTo(valueInt, 0);
            return valueInt[0];
        }

        /// <summary>
        /// This is an enumeration of each permission bit.
        /// </summary>
        public enum PermissionBitEnum
        {
            PERMISSION_LIVE_VIEW,
            PERMISSION_RECORDED_VIEW,
            PERMISSION_INCIDENT_EXPORT,
            PERMISSION_ACTIONER,
            PERMISSION_STREAM_PROFILE_00,
            PERMISSION_STREAM_PROFILE_01,
            PERMISSION_STREAM_PROFILE_02,
            PERMISSION_STREAM_TYPE_00,
            PERMISSION_STREAM_TYPE_01,
            PERMISSION_STREAM_TYPE_02,
            PERMISSION_CAMERA_EVENT,
            PERMISSION_RESERVED1,
            PERMISSION_NVR_EVENT,
            PERMISSION_NVR_MAINTENANCE,
            PERMISSION_PTZ_PRIORITY_00,
            PERMISSION_PTZ_PRIORITY_01,
            PERMISSION_PTZ_PRIORITY_02,
            PERMISSION_PTZ_PRIORITY_03,
            PERMISSION_ALARM_SCHEDULE_PROFILE_00,
            PERMISSION_ALARM_SCHEDULE_PROFILE_01,
            PERMISSION_ALARM_SCHEDULE_PROFILE_02,
            PERMISSION_CAMERA_MICROPHONE_DEACTIVATED,
            PERMISSION_CAMERA_SPEAKER_DEACTIVATED,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_00,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_01,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_02,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_03,
            PERMISSION_ALARM_SCHEDULE_PROFILE_03
        }

        /// <summary>
        /// The assigned names of each permission bit
        /// </summary>
        static public Dictionary<PermissionBitEnum, PermissionBitParameter> PermissionBitParameters = new Dictionary<PermissionBitEnum, PermissionBitParameter>
        {
            {PermissionBitEnum.PERMISSION_LIVE_VIEW,
                new PermissionBitParameter(new PermissionBitEnum[] {PermissionBitEnum.PERMISSION_LIVE_VIEW}, "Live View Permission", false)},
            {PermissionBitEnum.PERMISSION_RECORDED_VIEW,
                new PermissionBitParameter(new PermissionBitEnum[] {PermissionBitEnum.PERMISSION_RECORDED_VIEW}, "Recorded View Permission", false)},
            {PermissionBitEnum.PERMISSION_INCIDENT_EXPORT,
                new PermissionBitParameter(new PermissionBitEnum[] {PermissionBitEnum.PERMISSION_INCIDENT_EXPORT}, "Incident Export Permission", false)},
            {PermissionBitEnum.PERMISSION_ACTIONER,
                new PermissionBitParameter(new PermissionBitEnum[] {PermissionBitEnum.PERMISSION_ACTIONER}, "Actioner Permission", false)},
            {PermissionBitEnum.PERMISSION_PTZ_PRIORITY_00,
                new PermissionBitParameter(new PermissionBitEnum[] {
                    PermissionBitEnum.PERMISSION_PTZ_PRIORITY_00,
                    PermissionBitEnum.PERMISSION_PTZ_PRIORITY_01,
                    PermissionBitEnum.PERMISSION_PTZ_PRIORITY_02,
                    PermissionBitEnum.PERMISSION_PTZ_PRIORITY_03},
                    "PTZ Priority", true)},
            {PermissionBitEnum.PERMISSION_STREAM_PROFILE_00, 
                new PermissionBitParameter(new PermissionBitEnum[] {
                    PermissionBitEnum.PERMISSION_STREAM_PROFILE_00,
                    PermissionBitEnum.PERMISSION_STREAM_PROFILE_01,
                    PermissionBitEnum.PERMISSION_STREAM_PROFILE_02},
                    "Stream Profile", true)},
            {PermissionBitEnum.PERMISSION_STREAM_TYPE_00, 
                new PermissionBitParameter(new PermissionBitEnum[] {
                    PermissionBitEnum.PERMISSION_STREAM_TYPE_00,
                    PermissionBitEnum.PERMISSION_STREAM_TYPE_01,
                    PermissionBitEnum.PERMISSION_STREAM_TYPE_02},
                    "Stream Type", true)},
            {PermissionBitEnum.PERMISSION_CAMERA_EVENT,
                new PermissionBitParameter(new PermissionBitEnum[] {PermissionBitEnum.PERMISSION_CAMERA_EVENT}, "Camera Event", true)},
            {PermissionBitEnum.PERMISSION_CAMERA_MICROPHONE_DEACTIVATED,
                new PermissionBitParameter(new PermissionBitEnum[] {PermissionBitEnum.PERMISSION_CAMERA_MICROPHONE_DEACTIVATED}, "Microphone Deactivated", true)},
            {PermissionBitEnum.PERMISSION_CAMERA_SPEAKER_DEACTIVATED, 
                new PermissionBitParameter(new PermissionBitEnum[] {PermissionBitEnum.PERMISSION_CAMERA_SPEAKER_DEACTIVATED}, "Speaker Deactivated", true)},
            {PermissionBitEnum.PERMISSION_NVR_EVENT, 
                new PermissionBitParameter(new PermissionBitEnum[] {PermissionBitEnum.PERMISSION_NVR_EVENT}, "NVR Event", true)},
            {PermissionBitEnum.PERMISSION_NVR_MAINTENANCE, 
                new PermissionBitParameter(new PermissionBitEnum[] {PermissionBitEnum.PERMISSION_NVR_MAINTENANCE}, "NVR Maintenance", true)},
            {PermissionBitEnum.PERMISSION_ALARM_SCHEDULE_PROFILE_00, 
                new PermissionBitParameter(new PermissionBitEnum[] {
                    PermissionBitEnum.PERMISSION_ALARM_SCHEDULE_PROFILE_00,
                    PermissionBitEnum.PERMISSION_ALARM_SCHEDULE_PROFILE_01,
                    PermissionBitEnum.PERMISSION_ALARM_SCHEDULE_PROFILE_02,
                    PermissionBitEnum.PERMISSION_ALARM_SCHEDULE_PROFILE_03},
                    "Alarm Schedule Profile", true)},
            {PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_00, 
                new PermissionBitParameter(new PermissionBitEnum[] {
                    PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_00,
                    PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_01,
                    PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_02,
                    PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_03},
                    "Site-Administrator Number", true)}
        };

        /// <summary>
        /// Used to keep track of the names of each permission bit
        /// </summary>
        public class PermissionBitParameter
        {
            public PermissionBitParameter(PermissionBitEnum[] permissionBitLocations, string name, bool systemAdministratorControl)
            {
                _permissionBitLocations = permissionBitLocations;
                _name = name;
                _systemAdministratorControl = systemAdministratorControl;
            }

            public PermissionBitEnum[] PermissionBitLocations
            {
                get { return _permissionBitLocations; }
                set { _permissionBitLocations = value; }
            }

            public string Name
            {
                get { return _name; }
                set { _name = value; }
            }

            public bool SystemAdministratorControl
            {
                get { return _systemAdministratorControl; }
                set { _systemAdministratorControl = value; }
            }

            public override string ToString()
            {
                return _name;
            }

            /// <summary>
            /// Get the value from the permissionBits.
            /// </summary>
            /// <param name="permissionBits">The permission bits to get the value from.</param>
            /// <returns>Return the value inside the permissionBits.</returns>
            public BitArray GetValue(BitArray permissionBits)
            {
                BitArray value = new BitArray(_permissionBitLocations.Count());
                for (int i = 0; i < _permissionBitLocations.Count(); i++)
                    value[i] = permissionBits[(int)_permissionBitLocations[i]];
                return value;
            }

            /// <summary>
            /// Sets the permissionBits to the value in valueInt.
            /// </summary>
            /// <param name="permissionBits">The permission bits to set.</param>
            /// <param name="valueInt">The value to set the permission bits to.</param>
            public void SetValue(ref BitArray permissionBits, BitArray value)
            {
                for (int i = 0; i < _permissionBitLocations.Count(); i++)
                    permissionBits[(int)_permissionBitLocations[i]] = value[i];
            }

            PermissionBitEnum[] _permissionBitLocations;
            string _name;
            bool _systemAdministratorControl;
        }

        #region Properties

        public string UserOrGroupName
        {
            get { return _userOrGroupName; }
            set { _userOrGroupName = value; }
        }

        public SettingTypeEnum SettingType
        {
            get { return _settingType; }
            set { _settingType = value; }
        }

        public long PermissionBitsDeny
        {
            get 
            {
                int[] p = new int[2];
                _permissionBitsDeny.CopyTo(p, 0);
                return (long)((uint)p[0] | (((ulong)p[1]) << 32));
            }
            set
            {
                int[] set = new int[2];
                set[0] = (int)(value & 0xffffffff);
                set[1] = (int)(value >> 32);
                BitArray setBits = new BitArray(set);
                int[] clear = new int[2];
                clear[0] = 0;
                clear[1] = 0;
                BitArray clearBits = new BitArray(clear);
                // clear the corresponding permission bits
                _permissionBitsDeny.And(clearBits);
                // set the corresponding permission bits
                _permissionBitsDeny.Or(setBits);
            }
        }

        public long PermissionBitsAllow
        {
            get 
            {
                int[] p = new int[2];
                _permissionBitsAllow.CopyTo(p, 0);
                return (long)((uint)p[0] | (((ulong)p[1]) << 32));
            }
            set
            {
                int[] set = new int[2];
                set[0] = (int)(value & 0xffffffff);
                set[1] = (int)(value >> 32);
                BitArray setBits = new BitArray(set);
                int[] clear = new int[2];
                clear[0] = 0;
                clear[1] = 0;
                BitArray clearBits = new BitArray(clear);
                // clear the corresponding permission bits
                _permissionBitsAllow.And(clearBits);
                // set the corresponding permission bits
                _permissionBitsAllow.Or(setBits);
            }
        }

        /// <summary>
        /// Gets a copy of the PermissionBitsDeny.
        /// </summary>
        /// <returns></returns>
        public BitArray GetPermissionBitsDeny()
        {
            return new BitArray(_permissionBitsDeny);
        }

        /// <summary>
        /// Gets a copy of the PermissionBitsAllow.
        /// </summary>
        /// <returns></returns>
        public BitArray GetPermissionBitsAllow()
        {
            return new BitArray(_permissionBitsAllow);
        }

        #endregion

        #region Private

        string _userOrGroupName = "";
        SettingTypeEnum _settingType = SettingTypeEnum.SETTING_TYPE_DEFAULT;
        BitArray _permissionBitsDeny = new BitArray(PermissionBitSize);
        BitArray _permissionBitsAllow = new BitArray(PermissionBitSize);

        #endregion

        public enum SettingTypeEnum
        {
            SETTING_TYPE_DEFAULT,
            SETTING_TYPE_USER,
            SETTING_TYPE_GROUP
        }
    }
}
