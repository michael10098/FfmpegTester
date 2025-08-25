using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class MapSettings
    {
        public MapSettings() { }

        public MapSettings(
            MapTypeEnum mapType,
            string eSRIUrl,
            object[] openLayersUrlsParam)
        {
            _mapType = mapType;
            _eSRIUrl = eSRIUrl;
            _openLayersUrlsParam = openLayersUrlsParam;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="mapSettings"></param>
        public MapSettings(MapSettings mapSettings)
        {
            _mapType = mapSettings._mapType;
            _eSRIUrl = mapSettings._eSRIUrl;
            _openLayersUrlsParam = new object[mapSettings._openLayersUrlsParam.Count()];
            Array.Copy(mapSettings._openLayersUrlsParam, _openLayersUrlsParam, mapSettings._openLayersUrlsParam.Count());
        }

        public enum MapTypeEnum
        {
            MAP_TYPE_GOOGLE_MAPS,
            MAP_TYPE_OPEN_LAYERS,
            MAP_TYPE_ESRI
        }

        #region Properties

        public MapTypeEnum MapType
        {
            get { return _mapType; }
            set { _mapType = value; }
        }

        public string ESRIUrl
        {
            get { return _eSRIUrl; }
            set { _eSRIUrl = value; }
        }

        public object[] OpenLayersUrlsParam
        {
            get { return _openLayersUrlsParam; }
            set { _openLayersUrlsParam = value; }
        }

        #endregion

        #region Private

        private MapTypeEnum _mapType = MapTypeEnum.MAP_TYPE_GOOGLE_MAPS;
        string _eSRIUrl = "https://js.arcgis.com";
        object[] _openLayersUrlsParam = 
        {
            "http://a.tile.openstreetmap.org/${z}/${x}/${y}.png",
            "http://b.tile.openstreetmap.org/${z}/${x}/${y}.png",
            "http://c.tile.openstreetmap.org/${z}/${x}/${y}.png"
        };

        #endregion
    }
}
