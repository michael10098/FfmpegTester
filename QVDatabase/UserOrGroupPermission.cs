using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Collections;

namespace QVDatabase
{
    /// <summary>
    /// Controls the default, user, and group settings for a camera or site.
    /// </summary>
    [Serializable]
    public class UserOrGroupPermission
    {
        /// <summary>
        /// This is the total size of all of the permistiuon bits
        /// </summary>
        public const int PermissionBitSize = 64;

        public UserOrGroupPermission() { }

        public UserOrGroupPermission(long permissionBits)
        {
            _permissionBits = permissionBits;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="userOrGroupPermission"></param>
        public UserOrGroupPermission(UserOrGroupPermission userOrGroupPermission)
        {
            _permissionBits = userOrGroupPermission._permissionBits;
        }

        #region Properties

        public long PermissionBits
        {
            get { return _permissionBits; }
            set { _permissionBits = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// This is an enumeration of each permission bit.
        /// A change was made where the new Incident Folder Export and Read bits were added.
        /// The enumeration is not continuous, so changes had to be made to the code to account for this.
        /// The PermissionBitParameter had to have an index field so that it could place these fields into
        /// a continuous order.
        /// </summary>
        public enum PermissionBitEnum
        {
            PERMISSION_ADMINISTRATOR,
            PERMISSION_DETECT_EVENT_MANAGER,
            PERMISSION_INCIDENT_VIEWER,
            PERMISSION_NVR_STATUS_VIEWER,
            PERMISSION_INCIDENT_FOLDER_READ_00,
            PERMISSION_INCIDENT_FOLDER_READ_01,
            PERMISSION_INCIDENT_FOLDER_READ_02,
            PERMISSION_INCIDENT_FOLDER_READ_03,
            PERMISSION_INCIDENT_FOLDER_READ_04,
            PERMISSION_INCIDENT_FOLDER_READ_05,
            PERMISSION_INCIDENT_FOLDER_READ_06,
            PERMISSION_INCIDENT_FOLDER_READ_07,
            PERMISSION_INCIDENT_FOLDER_READ_08,
            PERMISSION_INCIDENT_FOLDER_READ_09,
            PERMISSION_INCIDENT_FOLDER_EXPORT_00,
            PERMISSION_INCIDENT_FOLDER_EXPORT_01,
            PERMISSION_INCIDENT_FOLDER_EXPORT_02,
            PERMISSION_INCIDENT_FOLDER_EXPORT_03,
            PERMISSION_INCIDENT_FOLDER_EXPORT_04,
            PERMISSION_INCIDENT_FOLDER_EXPORT_05,
            PERMISSION_INCIDENT_FOLDER_EXPORT_06,
            PERMISSION_INCIDENT_FOLDER_EXPORT_07,
            PERMISSION_INCIDENT_FOLDER_EXPORT_08,
            PERMISSION_INCIDENT_FOLDER_EXPORT_09,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_00,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_01,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_02,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_03,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_04,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_05,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_06,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_07,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_08,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_09,
            PERMISSION_INCIDENT_FOLDER_READ_10,
            PERMISSION_INCIDENT_FOLDER_READ_11,
            PERMISSION_INCIDENT_FOLDER_READ_12,
            PERMISSION_INCIDENT_FOLDER_READ_13,
            PERMISSION_INCIDENT_FOLDER_READ_14,
            PERMISSION_INCIDENT_FOLDER_READ_15,
            PERMISSION_INCIDENT_FOLDER_EXPORT_10,
            PERMISSION_INCIDENT_FOLDER_EXPORT_11,
            PERMISSION_INCIDENT_FOLDER_EXPORT_12,
            PERMISSION_INCIDENT_FOLDER_EXPORT_13,
            PERMISSION_INCIDENT_FOLDER_EXPORT_14,
            PERMISSION_INCIDENT_FOLDER_EXPORT_15,
            PERMISTION_INCIDENT_EXPORT_EVERYWHERE,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_10,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_11,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_12,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_13,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_14,
            PERMISSION_SITE_ADMINISTRATOR_NUMBER_15,
            PERMISSION_CAMERAS_ALLOWED_00,
            PERMISSION_CAMERAS_ALLOWED_01,
            PERMISSION_CAMERAS_ALLOWED_02,
            /// <summary>
            /// The user is an ALPR Administrator.
            /// </summary>
            PERMISSION_ALPR_ADMINISTRATOR,
            /// <summary>
            /// The user can search the ALPR database.
            /// </summary>
            PERMISSION_ALPR_SEARCH,
            /// <summary>
            /// The user can receive ALPR alerts.
            /// We are no longer using this bit but we are researching it for future usage.
            /// </summary>
            PERMISSION_ALPR_ALERT,
            /// <summary>
            /// The user can manage the Plates of Interest lists in the ALPR database.
            /// </summary>
            PERMISSION_ALPR_LISTMGMT
        }

        /// <summary>
        /// This function gets a specified range of PermissionBitParameters.
        /// Note: is is assumed that all the parameters passed to this function are correct.  No 
        /// parameter checking is done here.
        /// </summary>
        /// <param name="startEnum">The starting Permission Bit.</param>
        /// <param name="endEnum">The ending Permission bit.</param>
        /// <returns>A list of PermissionBitParameter.</returns>
        static public List<PermissionBitParameter> GetAllPermissionBitParameters(
            PermissionBitEnum startEnum,
            PermissionBitEnum endEnum)
        {
            int start = PermissionBitParameters.First(x => x.PermissionBit == startEnum).Index;
            int end = PermissionBitParameters.First(x => x.PermissionBit == endEnum).Index;
            List<PermissionBitParameter> parameters = PermissionBitParameters.Where(x => x.Index >= start && x.Index <= end).ToList();

            return parameters;
        }

        /// <summary>
        /// Returns a count of the permistion bit paramters from startEnum to endEnum
        /// </summary>
        /// <param name="startEnum"></param>
        /// <param name="endEnum"></param>
        /// <returns></returns>
        static public int GetCountOfPermissionBitParameters(
            PermissionBitEnum startEnum,
            PermissionBitEnum endEnum)
        {
            int start = PermissionBitParameters.First(x => x.PermissionBit == startEnum).Index;
            int end = PermissionBitParameters.First(x => x.PermissionBit == endEnum).Index;
            return (end - start + 1);
        }

        /// <summary>
        /// Givin a permissionBit, this function finds a PermissionBitParameter.  If not, it will return a null.
        /// </summary>
        /// <param name="permissionBit">The PermissionBitEnum to find.</param>
        /// <returns>The PermissionBitParameter or null.</returns>
        static public PermissionBitParameter FindPermissionBitParameter(
            PermissionBitEnum permissionBit)
        {
            foreach (PermissionBitParameter permissionBitParameter in PermissionBitParameters)
            {
                if (permissionBitParameter.PermissionBit == permissionBit)
                    return permissionBitParameter;
            }
            return null;
        }

        /// <summary>
        /// The assigned names of each permission bit.
        /// A change was made where the new Incident Folder Export and Read bits were added.
        /// The enumeration is not continuous, so changes had to be made to the code to account for this.
        /// An index field was added so that it could place these fields into
        /// a continuous order.  In other part of the code that access this structure.
        /// </summary>
        static public List<PermissionBitParameter> PermissionBitParameters = new List<PermissionBitParameter>
        {
            {new PermissionBitParameter(0, PermissionBitEnum.PERMISSION_ADMINISTRATOR, 1, "System Administrator", true, null)},
            {new PermissionBitParameter(1, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_00, 1, "Site-Administrator Number 1", true, null)},
            {new PermissionBitParameter(2, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_01, 1, "Site-Administrator Number 2", true, null)},
            {new PermissionBitParameter(3, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_02, 1, "Site-Administrator Number 3", true, null)},
            {new PermissionBitParameter(4, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_03, 1, "Site-Administrator Number 4", true, null)},
            {new PermissionBitParameter(5, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_04, 1, "Site-Administrator Number 5", true, null)},
            {new PermissionBitParameter(6, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_05, 1, "Site-Administrator Number 6", true, null)},
            {new PermissionBitParameter(7, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_06, 1, "Site-Administrator Number 7", true, null)},
            {new PermissionBitParameter(8, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_07, 1, "Site-Administrator Number 8", true, null)},
            {new PermissionBitParameter(9, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_08, 1, "Site-Administrator Number 9", true, null)},
            {new PermissionBitParameter(10, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_09, 1, "Site-Administrator Number 10", true, null)},
            {new PermissionBitParameter(11, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_10, 1, "Site-Administrator Number 11", true, null)},
            {new PermissionBitParameter(12, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_11, 1, "Site-Administrator Number 12", true, null)},
            {new PermissionBitParameter(13, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_12, 1, "Site-Administrator Number 13", true, null)},
            {new PermissionBitParameter(14, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_13, 1, "Site-Administrator Number 14", true, null)},
            {new PermissionBitParameter(15, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_14, 1, "Site-Administrator Number 15", true, null)},
            {new PermissionBitParameter(16, PermissionBitEnum.PERMISSION_SITE_ADMINISTRATOR_NUMBER_15, 1, "Site-Administrator Number 16", true, null)},
            {new PermissionBitParameter(17, PermissionBitEnum.PERMISSION_DETECT_EVENT_MANAGER, 1, "Detect Event Manager", false, null)},
            {new PermissionBitParameter(18, PermissionBitEnum.PERMISSION_INCIDENT_VIEWER, 1, "Incident Viewer", false, null)},
            {new PermissionBitParameter(19, PermissionBitEnum.PERMISTION_INCIDENT_EXPORT_EVERYWHERE, 1, "Incident Export Everywhere", true, 
                "Warning: Setting this bit is a security risk.  \r\nThis may allow incident video to be exported outside the system.")},
            {new PermissionBitParameter(20, PermissionBitEnum.PERMISSION_NVR_STATUS_VIEWER, 1, "NVR Status Viewer", true, null)},
            {new PermissionBitParameter(21, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_00, 1, "IF Read 1", true, null)},
            {new PermissionBitParameter(22, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_01, 1, "IF Read 2", true, null)},
            {new PermissionBitParameter(23, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_02, 1, "IF Read 3", true, null)},
            {new PermissionBitParameter(24, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_03, 1, "IF Read 4", true, null)},
            {new PermissionBitParameter(25, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_04, 1, "IF Read 5", true, null)},
            {new PermissionBitParameter(26, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_05, 1, "IF Read 6", true, null)},
            {new PermissionBitParameter(27, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_06, 1, "IF Read 7", true, null)},
            {new PermissionBitParameter(28, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_07, 1, "IF Read 8", true, null)},
            {new PermissionBitParameter(29, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_08, 1, "IF Read 9", true, null)},
            {new PermissionBitParameter(30, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_09, 1, "IF Read 10", true, null)},
            {new PermissionBitParameter(31, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_10, 1, "IF Read 11", true, null)},
            {new PermissionBitParameter(32, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_11, 1, "IF Read 12", true, null)},
            {new PermissionBitParameter(33, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_12, 1, "IF Read 13", true, null)},
            {new PermissionBitParameter(34, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_13, 1, "IF Read 14", true, null)},
            {new PermissionBitParameter(35, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_14, 1, "IF Read 15", true, null)},
            {new PermissionBitParameter(36, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_READ_15, 1, "IF Read 16", true, null)},
            {new PermissionBitParameter(37, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_00, 1, "IF Export 1", true, null)},
            {new PermissionBitParameter(38, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_01, 1, "IF Export 2", true, null)},
            {new PermissionBitParameter(39, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_02, 1, "IF Export 3", true, null)},
            {new PermissionBitParameter(40, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_03, 1, "IF Export 4", true, null)},
            {new PermissionBitParameter(41, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_04, 1, "IF Export 5", true, null)},
            {new PermissionBitParameter(42, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_05, 1, "IF Export 6", true, null)},
            {new PermissionBitParameter(43, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_06, 1, "IF Export 7", true, null)},
            {new PermissionBitParameter(44, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_07, 1, "IF Export 8", true, null)},
            {new PermissionBitParameter(45, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_08, 1, "IF Export 9", true, null)},
            {new PermissionBitParameter(46, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_09, 1, "IF Export 10", true, null)},
            {new PermissionBitParameter(47, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_10, 1, "IF Export 11", true, null)},
            {new PermissionBitParameter(48, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_11, 1, "IF Export 12", true, null)},
            {new PermissionBitParameter(49, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_12, 1, "IF Export 13", true, null)},
            {new PermissionBitParameter(50, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_13, 1, "IF Export 14", true, null)},
            {new PermissionBitParameter(51, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_14, 1, "IF Export 15", true, null)},
            {new PermissionBitParameter(52, PermissionBitEnum.PERMISSION_INCIDENT_FOLDER_EXPORT_15, 1, "IF Export 16", true, null)},
            {new PermissionBitParameter(53, PermissionBitEnum.PERMISSION_CAMERAS_ALLOWED_00, 3, "Cameras allowed", true, null)},
            {new PermissionBitParameter(54, PermissionBitEnum.PERMISSION_ALPR_ADMINISTRATOR, 1, "ALPR Admin.", false, null)},
            {new PermissionBitParameter(55, PermissionBitEnum.PERMISSION_ALPR_SEARCH, 1, "ALPR Search", false, null)},
            {new PermissionBitParameter(56, PermissionBitEnum.PERMISSION_ALPR_ALERT, 1, "ALPR Alert", false, null)},
            {new PermissionBitParameter(57, PermissionBitEnum.PERMISSION_ALPR_LISTMGMT, 1, "ALPR List Mgmt.", false, null)},
        };

        /// <summary>
        /// Used to keep track of the names of each permission bit
        /// </summary>
        public class PermissionBitParameter
        {
            public PermissionBitParameter(
                int index,
                PermissionBitEnum permissionBit,
                int numberOfBits,
                string name,
                bool systemAdministratorControl,
                string warnIfSet)
            {
                _index = index;
                _permissionBit = permissionBit;
                _numberOfBits = numberOfBits;
                _name = name;
                _systemAdministratorControl = systemAdministratorControl;
                _warnIfSet = warnIfSet;
            }

            /// <summary>
            /// This index is used to get a range of permission bits from the PermissionBitParameters
            /// </summary>
            public int Index
            {
                get { return _index; }
            }

            public PermissionBitEnum PermissionBit
            {
                get { return _permissionBit; }
                set { _permissionBit = value; }
            }

            public int NumberOfBits
            {
                get { return _numberOfBits; }
                set { _numberOfBits = value; }
            }

            public string Name
            {
                get { return _name; }
                set { _name = value; }
            }

            public bool SystemAdministratorControl
            {
                get { return _systemAdministratorControl; }
                set { value = _systemAdministratorControl; }
            }

            public string WarnIfSet
            {
                get { return _warnIfSet; }
                set { value = _warnIfSet; }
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
                BitArray value = new BitArray(_numberOfBits);
                for (int i = 0; i < _numberOfBits; i++)
                    value[i] = permissionBits[i + (int)_permissionBit];
                return value;
            }

            /// <summary>
            /// Sets the permissionBits to the value in valueInt.
            /// </summary>
            /// <param name="permissionBits">The permission bits to set.</param>
            /// <param name="valueInt">The value to set the permission bits to.</param>
            public void SetValue(ref BitArray permissionBits, BitArray value)
            {
                for (int i = 0; i < _numberOfBits; i++)
                    permissionBits[i + (int)_permissionBit] = value[i];
            }

            int _index;
            PermissionBitEnum _permissionBit;
            int _numberOfBits;
            string _name;
            bool _systemAdministratorControl;
            string _warnIfSet;
        }

        public enum CamerasAllowedEnum
        {
            [Description("---")]
            CAMERAS_ALLOWED_NA,
            [Description("2")]
            CAMERAS_ALLOWED_2,
            [Description("4")]
            CAMERAS_ALLOWED_4,
            [Description("8")]
            CAMERAS_ALLOWED_8,
            [Description("12")]
            CAMERAS_ALLOWED_12,
            [Description("16")]
            CAMERAS_ALLOWED_16,
            [Description("24")]
            CAMERAS_ALLOWED_24,
            [Description("UNL")]
            CAMERAS_ALLOWED_UNLIMITED,
        };

        long _permissionBits;

        #endregion
    }
}
