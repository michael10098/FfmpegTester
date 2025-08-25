using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class User
    {
        public User() { }

        public User(
            Guid gUID,
            string name,
            UserTypeEnum userType,
            byte[] passwordHash,
            UserOrGroupPermission userOrGroupPermission,
            string groupReference,
            Guid groupGUIDReference,
            string alarmEmail)
        {
            _gUID = gUID;
            _userName = name;
            _userType = userType;
            _passwordHash = passwordHash;
            _userOrGroupPermission = userOrGroupPermission;
            _groupReference = groupReference;
            _groupGUIDReference = groupGUIDReference;
            _alarmEmail = alarmEmail;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="user"></param>
        public User(User user)
        {
            _gUID = user._gUID;
            _userName = user._userName;
            _userType = user._userType;
            _passwordHash = new byte[user._passwordHash.Count()];
            Array.Copy(user._passwordHash, _passwordHash, user._passwordHash.Count());
            _userOrGroupPermission = new UserOrGroupPermission(user._userOrGroupPermission);
            _groupReference = user._groupReference;
            _groupGUIDReference = user._groupGUIDReference;
            _alarmEmail = user._alarmEmail;
        }

        /// <summary>
        /// This is true if the GroupGUIDReference parameter has been modified.
        /// Reference 000001: Once we get to this version of code or higher for all customers, this code should be removed because it will not be need anymore.
        /// </summary>
        /// <returns></returns>
        public bool IsGroupGUIDReferenceModified()
        {
            return _isGroupGuidReferenceModified;
        }

        #region Properties

        /// <summary>
        /// The GUID of the user.
        /// </summary>
        public Guid GUID
        {
            get { return _gUID; }
            set { _gUID = value; }
        }

        public string UserName
        {
            get { return _userName; }
            set { _userName = value; }
        }

        public UserTypeEnum UserType
        {
            get { return _userType; }
            set { _userType = value; }
        }

        /// <summary>
        /// The hashed password for the user.
        /// </summary>
        public byte[] PasswordHash
        {
            get { return _passwordHash; }
            set { _passwordHash = value; }
        }

        public UserOrGroupPermission UserOrGroupPermission
        {
            get { return _userOrGroupPermission; }
            set { _userOrGroupPermission = value; }
        }

        /// <summary>
        /// This is a reference to the group that this user belongs to.
        /// If the user does not belong to a group, then this is null.
        /// </summary>
        // Reference 000001: Obsolete this parameter later on when every customer has upgraded to this code version or beyond.
        // [Obsolete("Use the GroupGUIDReference instead.", true)]
        public string GroupReference
        {
            get { return _groupReference; }
            set { _groupReference = value; }
        }

        /// <summary>
        /// This is a Guid reference to the group that this user belongs to.
        /// </summary>
        public Guid GroupGUIDReference
        {
            get { return _groupGUIDReference; }
            set 
            {
                _groupGUIDReference = value;
                /// Reference 000001: Once we get to this version of code or higher for all customers, this code should be removed because it will not be need anymore.
                _isGroupGuidReferenceModified = true;
            }
        }

        public string AlarmEmail
        {
            get { return _alarmEmail; }
            set { _alarmEmail = value; }
        }

        #endregion

        public enum UserTypeEnum
        {
            USER_TYPE_REGULAR,
            USER_TYPE_ACTIVE_DIRECTORY
        }

        #region Private

        /// <summary>
        /// The GUID of the user.
        /// </summary>
        private Guid _gUID = Guid.NewGuid();

        string _userName;
        UserTypeEnum _userType = UserTypeEnum.USER_TYPE_REGULAR;
        /// <summary>
        /// The hashed password for the user.
        /// </summary>
        private byte[] _passwordHash = new byte[] { };
        private UserOrGroupPermission _userOrGroupPermission =
            new UserOrGroupPermission();
        string _groupReference = string.Empty;
        Guid _groupGUIDReference = Guid.Empty;
        /// Reference 000001: Once we get to this version of code or higher for all customers, this code should be removed because it will not be need anymore.
        bool _isGroupGuidReferenceModified = false;
        string _alarmEmail = "";

        #endregion
    }
}
