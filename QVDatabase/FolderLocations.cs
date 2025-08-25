using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class FolderLocations
    {
        public FolderLocations() { }

        public FolderLocations(
            string incidentsFolder,
            List<IncidentFolderItem> incidentsFolderList)
        {
            _incidentsFolder = incidentsFolder;
            _incidentsFolderList.Clear();
            _incidentsFolderList.AddRange(incidentsFolderList);
        }

        /// <summary>
        /// Make a copy of this data
        /// </summary>
        /// <param name="folderLocations"></param>
        public FolderLocations(FolderLocations folderLocations)
        {
            _incidentsFolder = folderLocations._incidentsFolder;
            _incidentsFolderList.Clear();
            _incidentsFolderList.AddRange(folderLocations._incidentsFolderList);
        }

        #region Properties

        /// <summary>
        /// Location of the incidents folder.
        /// Note: This paramter is deprecated.  It is left here for backwards compatibility.  It may be removed in the future.
        /// When the IncidentFolderList is created, the value of this parameter will be copied as the first entry in this list.
        /// </summary>
        public string IncidentsFolder
        {
            get { return _incidentsFolder; }
            set { _incidentsFolder = value; }
        }

        /// <summary>
        /// Locations of each of the added incidents folders.
        /// </summary>
        public List<IncidentFolderItem> IncidentsFolderList
        {
            get { return _incidentsFolderList; }
            set { _incidentsFolderList = value; }
        }

        #endregion

        public class IncidentFolderItem
        {
            public IncidentFolderItem()
            {
            }

            public IncidentFolderItem(string name, string path)
            {
                _name = name;
                _path = path;
            }

            public string Name
            {
                get { return _name; }
                set { _name = value; }
            }

            public string Path
            {
                get { return _path; }
                set { _path = value; }
            }

            public override string ToString()
            {
                return _name;
            }

            private string _name = "";
            private string _path = "";
        }

        #region Private

        /// <summary>
        /// Location of the incidents folder.
        /// </summary>
        private string _incidentsFolder = "";

        /// <summary>
        /// Locations of each of the added incidents folders.
        /// </summary>
        private List<IncidentFolderItem> _incidentsFolderList = new List<IncidentFolderItem>();

        #endregion
    }
}
