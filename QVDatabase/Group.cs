using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace QVDatabase
{
    [Serializable]
    public class Group
    {
        public Group() { }

        public Group(
            string name,
            Guid gUID,
            UserOrGroupPermission userOrGroupPermission,
            ControllingSiteAdministratorEnum controllingSiteAdministrator)
        {
            _name = name;
            _gUID = gUID;
            _userOrGroupPermission = userOrGroupPermission;
            _controllingSiteAdministrator = controllingSiteAdministrator;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="group"></param>
        public Group(Group group)
        {
            _name = group._name;
            _gUID = group._gUID;
            _userOrGroupPermission = new UserOrGroupPermission(group.UserOrGroupPermission);
            _controllingSiteAdministrator = group._controllingSiteAdministrator;
        }

        #region Properties

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        /// <summary>
        /// The GUID of the Group.
        /// </summary>
        public Guid GUID
        {
            get { return _gUID; }
            set { _gUID = value; }
        }

        public UserOrGroupPermission UserOrGroupPermission
        {
            get { return _userOrGroupPermission; }
            set { _userOrGroupPermission = value; }
        }

        /// <summary>
        /// This is the controlling site-administrator for this group.
        /// </summary>
        public ControllingSiteAdministratorEnum ControllingSiteAdministrator
        {
            get { return _controllingSiteAdministrator; }
            set { _controllingSiteAdministrator = value; }
        }

        /// <summary>
        /// This enum contains the numbered Site-Administrator number for the group.
        /// This identifies which group the Site-Administrator can control.
        /// </summary>
        public enum ControllingSiteAdministratorEnum
        {
            [Description("No Site-Administrator")]
            CONTROLLING_SITE_ADMINISTRATOR_NONE,
            [Description("Site-Administrator Number 1")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_00,
            [Description("Site-Administrator Number 2")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_01,
            [Description("Site-Administrator Number 3")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_02,
            [Description("Site-Administrator Number 4")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_03,
            [Description("Site-Administrator Number 5")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_04,
            [Description("Site-Administrator Number 6")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_05,
            [Description("Site-Administrator Number 7")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_06,
            [Description("Site-Administrator Number 8")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_07,
            [Description("Site-Administrator Number 9")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_08,
            [Description("Site-Administrator Number 10")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_09,
            [Description("Site-Administrator Number 11")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_10,
            [Description("Site-Administrator Number 12")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_11,
            [Description("Site-Administrator Number 13")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_12,
            [Description("Site-Administrator Number 14")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_13,
            [Description("Site-Administrator Number 15")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_14,
            [Description("Site-Administrator Number 16")]
            CONTROLLING_SITE_ADMINISTRATOR_NUMBER_15
        }

        #endregion

        #region Private

        string _name;
        Guid _gUID = Guid.NewGuid();
        private UserOrGroupPermission _userOrGroupPermission =
            new UserOrGroupPermission();
        private ControllingSiteAdministratorEnum _controllingSiteAdministrator =
            ControllingSiteAdministratorEnum.CONTROLLING_SITE_ADMINISTRATOR_NONE;

        #endregion
    }
}
