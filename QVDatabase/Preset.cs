using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class Preset : LatLng
    {
        public Preset() { }

        public Preset(
            String name,
            uint presetID,
            LatLng latLng)
        {
            _name = name;
            _presetID = presetID;
            _latitude = latLng.Latitude;
            _longitude = latLng.Longitude;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="preset"></param>
        public Preset(Preset preset)
        {
            _name = preset._name;
            _presetID = preset._presetID;
            _latitude = preset._latitude;
            _longitude = preset._longitude;
        }

        #region Properties

        /// <summary>
        /// The name of this preset.
        /// </summary>
        public String Name
        {
            get { return _name; }
            set { _name = value; }
        }

        /// <summary>
        /// The preset ID.
        /// </summary>
        public uint PresetID
        {
            get { return _presetID; }
            set { _presetID = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// The name of this preset.
        /// </summary>
        private String _name;

        /// <summary>
        /// The preset ID.
        /// </summary>
        private uint _presetID = 0;

        #endregion
    }
}
