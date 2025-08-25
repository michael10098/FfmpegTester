using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class GlobalLocations
    {
        public GlobalLocations() { }

        public GlobalLocations(List<GlobalLocation> globalLocationList)
        {
            _globalLocationList = globalLocationList;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="globalLocations"></param>
        public GlobalLocations(GlobalLocations globalLocations)
        {
            _globalLocationList = globalLocations._globalLocationList.ConvertAll<GlobalLocation>(x => new GlobalLocation(x));
        }

        #region Properties

        /// <summary>
        /// A list of GlobalLocation that this GlobalLocations contains.
        /// </summary>
        public List<GlobalLocation> GlobalLocationList
        {
            get { return _globalLocationList; }
            set { _globalLocationList = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// A list of GlobalLocation that this GlobalLocations contains.
        /// </summary>
        private List<GlobalLocation> _globalLocationList = new List<GlobalLocation>();

        #endregion
    }
}
