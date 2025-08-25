using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class Groups
    {
        public Groups() { }

        public Groups(List<Group> groupList)
        {
            _groupList = groupList;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="groups"></param>
        public Groups(Groups groups)
        {
            _groupList = groups._groupList.ConvertAll<Group>(x => new Group(x));
        }

        #region Properties

        public List<Group> GroupList
        {
            get { return _groupList; }
            set { _groupList = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// An array of Site items that belong to this site
        /// </summary>
        private List<Group> _groupList = new List<Group>();

        #endregion
    }
}
