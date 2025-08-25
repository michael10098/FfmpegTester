using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace QVDatabase
{
    [Serializable]
    public class BuildingMap
    {
        public BuildingMap() { }

        public BuildingMap(
            string name,
            string filename,
            List<MapLink> mapLinks)
        {
            _name = name;
            _filename = filename;
            _mapLinks = mapLinks;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="buildingMap"></param>
        public BuildingMap(BuildingMap buildingMap)
        {
            _name = buildingMap._name;
            _filename = buildingMap._filename;
            _mapLinks = buildingMap._mapLinks.ConvertAll<MapLink>(x => new MapLink(x));
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Filename
        {
            get { return _filename; }
            set { _filename = value; }
        }

        public List<MapLink> MapLinks
        {
            get { return _mapLinks; }
            set { _mapLinks = value; }
        }

        #region Private
        string _name;
        string _filename;
        List<MapLink> _mapLinks = new List<MapLink>();
        #endregion
    }

    public enum LinkTypeEnum
    {
        LINK_TYPE_CAMERA,
        LINK_TYPE_MAP
    }

    [Serializable]
    public class MapLink
    {
        public MapLink() { }

        public MapLink(
            string linkTo,
            LinkTypeEnum linkType,
            int xPos,
            int yPos,
            string backgroundColor)
        {
            _linkTo = linkTo;
            _linkType = linkType;
            _xPos = xPos;
            _yPos = yPos;
            _backgroundColor = backgroundColor;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="mapLink"></param>
        public MapLink(MapLink mapLink)
        {
            _linkTo = mapLink._linkTo;
            _linkType = mapLink._linkType;
            _xPos = mapLink._xPos;
            _yPos = mapLink._yPos;
            _backgroundColor = mapLink._backgroundColor;
        }

        public string LinkTo
        {
            get { return _linkTo; }
            set { _linkTo = value; }
        }

        public LinkTypeEnum LinkType
        {
            get { return _linkType; }
            set { _linkType = value; }
        }

        public int XPos
        {
            get { return _xPos; }
            set { _xPos = value; }
        }

        public int YPos
        {
            get { return _yPos; }
            set { _yPos = value; }
        }

        public string BackgroundColor
        {
            get { return _backgroundColor; }
            set { _backgroundColor = value; }
        }

        public enum LinkTypeEnum
        {
            LINK_TYPE_CAMERA,
            LINK_TYPE_MAP
        }

        #region Private
        string _linkTo;
        LinkTypeEnum _linkType;
        int _xPos;
        int _yPos;
        string _backgroundColor;
        #endregion
    }
}
