using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    /// <summary>
    /// This is used to define a global location.
    /// </summary>
    [Serializable]
    public class GlobalLocation
    {
        public GlobalLocation()
        {
            _location = "";
            _latitude = 0;
            _longitude = 0;
            _range = 0;
            _tilt = 0;
            _heading = 0;
        }

        public GlobalLocation(
            string location,
            double latitude,
            double longitude,
            double range,
            double tilt,
            double heading)
        {
            _location = location;
            _latitude = latitude;
            _longitude = longitude;
            _range = range;
            _tilt = tilt;
            _heading = heading;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="globalLocation"></param>
        public GlobalLocation(GlobalLocation globalLocation)
        {
            _location = globalLocation._location;
            _latitude = globalLocation._latitude;
            _longitude = globalLocation._longitude;
            _range = globalLocation._range;
            _tilt = globalLocation._tilt;
            _heading = globalLocation._heading;
        }

        #region Properties

        public string Location
        {
            get { return _location; }
            set { _location = value; }
        }

        public double Latitude
        {
            get { return _latitude; }
            set { _latitude = value; }
        }

        public double Longitude
        {
            get { return _longitude; }
            set { _longitude = value; }
        }

        public double Range
        {
            get { return _range; }
            set { _range = value; }
        }

        public double Tilt
        {
            get { return _tilt; }
            set { _tilt = value; }
        }

        public double Heading
        {
            get { return _heading; }
            set { _heading = value; }
        }

        #endregion

        #region Private

        private string _location;
        private double _latitude;
        private double _longitude;
        private double _range;
        private double _tilt;
        private double _heading;

        #endregion
    }
}
