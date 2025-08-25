using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class Building : LatLng
    {
        public Building() {  }

        public Building(
            Guid gUID,
            string name,
            string address,
            List<string> buildingCameras,
            List<Guid> buildingCameraGUIDs,
            List<BuildingMap> buildingMaps,
            LatLng latLng)
        {
            _gUID = gUID;
            _name = name;
            _address = address;
            _buildingCameras = buildingCameras;
            _buildingCameraGUIDs = buildingCameraGUIDs;
            _buildingMaps = buildingMaps;
            _latitude = latLng.Latitude;
            _longitude = latLng.Longitude;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="building"></param>
        public Building(Building building)
        {
            _gUID = building._gUID;
            _name = building._name;
            _address = building._address;
            _buildingCameras = building._buildingCameras.ConvertAll<string>(x => x);
            _buildingCameraGUIDs = building._buildingCameraGUIDs.ConvertAll<Guid>(x => x);
            _buildingMaps = building._buildingMaps.ConvertAll<BuildingMap>(x => new BuildingMap(x));
            _latitude = building._latitude;
            _longitude = building._longitude;
        }

        public Guid GUID
        {
            get { return _gUID; }
            set { _gUID = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }

        /// <summary>
        /// Deprecated:  This was used to store a link to camera IP Addresses.
        /// BuildingCameraGUIDs should be used to store the links to the camera.
        /// </summary>
        public List<string> BuildingCameras
        {
            get { return _buildingCameras; }
            set { _buildingCameras = value; }
        }

        public List<Guid> BuildingCameraGUIDs
        {
            get { return _buildingCameraGUIDs; }
            set { _buildingCameraGUIDs = value; }
        }

        public List<BuildingMap> BuildingMaps
        {
            get { return _buildingMaps; }
            set { _buildingMaps = value; }
        }

        #region Private
        Guid _gUID = Guid.NewGuid();
        string _name;
        string _address;
        /// <summary>
        /// Deprecated:  This was used to store a link to camera IP Addresses.
        /// BuildingCameraGUIDs should be used to store the links to the camera.
        /// </summary>
        List<string> _buildingCameras = new List<string>();
        List<Guid> _buildingCameraGUIDs = new List<Guid>();
        List<BuildingMap> _buildingMaps = new List<BuildingMap>();
        #endregion
    }
}
