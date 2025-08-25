using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class Users
    {
        public Users() { }

        public Users(List<User> userList)
        {
            _userList = userList;
        }

        /// <summary>
        /// Make a copy of the data.
        /// </summary>
        /// <param name="users"></param>
        public Users(Users users)
        {
            _userList = users._userList.ConvertAll<User>(x => new User(x));
        }

        public void MakeDictionaries()
        {
            // clear out the dictionaries
            _userDictionaryGUID.Clear();

            // process each user
            foreach (User user in _userList)
            {
                _userDictionaryGUID.Add(user.GUID, user);
            }
        }

        /// <summary>
        /// Given the GUID, find the user that matches or return null.
        /// </summary>
        /// <param name="gUID"></param>
        /// <returns>Return the user or null if cannot be found</returns>
        public User FindUserGUID(Guid gUID)
        {
            User value;

            if (_userDictionaryGUID.TryGetValue(gUID, out value) == true)
                return value;
            else
                return null;
        }

        #region Properties

        public List<User> UserList
        {
            get { return _userList; }
            set { _userList = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// An array of Site items that belong to this site
        /// </summary>
        private List<User> _userList = new List<User>();

        /// <summary>
        /// This dictionary is used to quickly find users by using the GUID.
        /// </summary>
        [NonSerialized]
        private Dictionary<Guid, User> _userDictionaryGUID = new Dictionary<Guid, User>();

        #endregion
    }
}
