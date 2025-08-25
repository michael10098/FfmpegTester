using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class NTPServers
    {
        public NTPServers() { }

        public NTPServers(List<string> nTPServerList)
        {
            _nTPServerList = nTPServerList;
        }

        /// <summary>
        /// Make a copy of the data.
        /// </summary>
        /// <param name="users"></param>
        public NTPServers(NTPServers nTPServers)
        {
            _nTPServerList = nTPServers._nTPServerList.ConvertAll<string>(x => x);
        }

        #region Properties

        public List<string> NTPServerList
        {
            get { return _nTPServerList; }
            set { _nTPServerList = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// An array of Site items that belong to this site
        /// </summary>
        private List<string> _nTPServerList = new List<string>();

        #endregion
    }
}
