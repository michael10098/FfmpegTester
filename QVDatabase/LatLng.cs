using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class LatLng
    {
        /// <summary>
        /// Creates an empty LatLng.
        /// </summary>
        public LatLng()
        {
            _latitude = 0;
            _longitude = 0;
        }

        /// <summary>
        /// Given a string in the format "33.293, -117.223". This string
        /// will be split and saved as an actual latitude and longitude
        /// value.
        /// </summary>
        /// <param name="latLngString"></param>
        public LatLng(String latLngString)
        {
            String[] strArray = latLngString.Split(',');
            if (strArray.Length == 2)
            {
                // see if this string is in a deg-minute-compass format
                if ((strArray[0].Contains("N") || strArray[0].Contains("S")) &&
                    (strArray[1].Contains("W") || strArray[1].Contains("E")))
                {
                    String[] strArrayLat2;
                    strArrayLat2 = strArray[0].Split('°');
                    if (strArrayLat2.Length == 2)
                    {
                        String[] strArrayLat3;
                        strArrayLat3 = strArrayLat2[1].Split('\"');
                        if (strArrayLat3[1] == "N")
                        {
                            double temp = 0;
                            double.TryParse(strArrayLat2[0], out temp);
                            _latitude = temp;
                            temp = 0;
                            double.TryParse(strArrayLat3[0], out temp);
                            _latitude += temp / 60;
                        }
                        else if (strArrayLat3[1] == "S")
                        {
                            double temp = 0;
                            double.TryParse(strArrayLat2[0], out temp);
                            _latitude = -temp;
                            temp = 0;
                            double.TryParse(strArrayLat3[0], out temp);
                            _latitude += -temp / 60;
                        }
                    }

                    String[] strArrayLon2;
                    strArrayLon2 = strArray[1].Split('°');
                    if (strArrayLon2.Length == 2)
                    {
                        String[] strArrayLon3;
                        strArrayLon3 = strArrayLon2[1].Split('\"');
                        if (strArrayLon3[1] == "E")
                        {
                            double temp = 0;
                            double.TryParse(strArrayLon2[0], out temp);
                            _longitude = temp;
                            temp = 0;
                            double.TryParse(strArrayLon3[0], out temp);
                            _longitude += temp / 60;
                        }
                        else if (strArrayLon3[1] == "W")
                        {
                            double temp = 0;
                            double.TryParse(strArrayLon2[0], out temp);
                            _longitude = -temp;
                            temp = 0;
                            double.TryParse(strArrayLon3[0], out temp);
                            _longitude += -temp / 60;
                        }
                    }
                }
                else
                {
                    double.TryParse(strArray[0], out _latitude);
                    double.TryParse(strArray[1], out _longitude);
                }
            }
        }

        /// <summary>
        /// Given the actual latitude and longitude save it.
        /// </summary>
        /// <param name="latitude"></param>
        /// <param name="longitude"></param>
        public LatLng(double latitude, double longitude)
        {
            _latitude = latitude;
            _longitude = longitude;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="latLng"></param>
        public LatLng(LatLng latLng)
        {
            _latitude = latLng._latitude;
            _longitude = latLng._longitude;
        }

        public double Latitude
        {
            get { return _latitude; }
            set { _latitude = value; }
        }

        #region Properties

        public double Longitude
        {
            get { return _longitude; }
            set { _longitude = value; }
        }

        public LatLng GetLatLng()
        {
            return new LatLng(_latitude, _longitude);
        }

        #endregion

        /// <summary>
        /// Given another LatLng point, this function returns true if the latitude and longitude
        /// are equal.
        /// </summary>
        /// <param name="latLng"></param>
        /// <returns></returns>
        public bool GetLatLngEqual(LatLng latLng)
        {
            return
                latLng._latitude == _latitude &&
                latLng._longitude == _longitude;
        }

        public bool IsLatLngZero()
        {
            return (_latitude == 0 && _longitude == 0);
        }

        public string GetLatLngString()
        {
            return string.Format("{0}, {1}", _latitude, _longitude);
        }

        public override string ToString()
        {
            return string.Format("{0}, {1}", _latitude, _longitude);
        }

        #region Private

        /// <summary>
        /// The Latitude of this LatLng.
        /// </summary>
        protected double _latitude;

        /// <summary>
        /// The Longitude of this LatLng.
        /// </summary>
        protected double _longitude;

        #endregion
    }
}
