using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class Buildings
    {
        public Buildings() { }

        public Buildings(List<Building> buildingList)
        {
            _buildingList = buildingList;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="buildings"></param>
        public Buildings(Buildings buildings)
        {
            _buildingList = buildings._buildingList.ConvertAll<Building>(x => new Building(x));
        }

        public List<Building> BuildingList
        {
            get { return _buildingList; }
            set { _buildingList = value; }
        }

        #region Private
        List<Building> _buildingList = new List<Building>();
        #endregion
    }
}
