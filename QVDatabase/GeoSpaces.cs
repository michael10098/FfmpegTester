using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class GeoSpaces
    {
        public GeoSpaces() { }

        public GeoSpaces(
            List<StimulusDefinition> stimulusDefinitions,
            List<GeoSpace> geoSpaceList)
        {
            _stimulusDefinitionList = stimulusDefinitions;
            _geoSpaceList = geoSpaceList;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="geoSpaces"></param>
        public GeoSpaces(GeoSpaces geoSpaces)
        {
            _stimulusDefinitionList = geoSpaces._stimulusDefinitionList.ConvertAll<StimulusDefinition>(x => new StimulusDefinition(x));
            _geoSpaceList = geoSpaces._geoSpaceList.ConvertAll<GeoSpace>(x => new GeoSpace(x));
        }

        public List<StimulusDefinition> StimulusDefinitions
        {
            get { return _stimulusDefinitionList; }
            set { _stimulusDefinitionList = value; }
        }

        public List<GeoSpace> GeoSpaceList
        {
            get { return _geoSpaceList; }
            set { _geoSpaceList = value; }
        }

        private List<StimulusDefinition> _stimulusDefinitionList =
            new List<StimulusDefinition>();
        private List<GeoSpace> _geoSpaceList = new List<GeoSpace>();
    }

    [Serializable]
    public class GeoSpace
    {
        public GeoSpace() { }

        public GeoSpace(
            String name,
            int priority,
            List<LatLng> geoPointList,
            GeoSpaceStimulus geoSpaceStimulus,
            GeoSpaceActions geoSpaceActions)
        {
            _name = name;
            _priority = priority;
            _geoPointList = geoPointList;
            _geoSpaceStimulus = geoSpaceStimulus;
            _geoSpaceActions = geoSpaceActions;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="geoSpace"></param>
        public GeoSpace(GeoSpace geoSpace)
        {
            _name = geoSpace._name;
            _priority = geoSpace._priority;
            _geoPointList = geoSpace._geoPointList.ConvertAll<LatLng>(x => new LatLng(x));
            _geoSpaceStimulus = new GeoSpaceStimulus(geoSpace.GeoSpaceStimulus);
            _geoSpaceActions = new GeoSpaceActions(geoSpace.GeoSpaceActions);
        }

        public String Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int Priority
        {
            get { return _priority; }
            set { _priority = value; }
        }

        public List<LatLng> GeoPointList
        {
            get { return _geoPointList; }
            set { _geoPointList = value; }
        }

        public GeoSpaceStimulus GeoSpaceStimulus
        {
            get { return _geoSpaceStimulus; }
            set { _geoSpaceStimulus = value; }
        }

        public GeoSpaceActions GeoSpaceActions
        {
            get { return _geoSpaceActions; }
            set { _geoSpaceActions = value; }
        }

        private String _name = "";
        private int _priority = 5;
        private List<LatLng> _geoPointList = new List<LatLng>();
        private GeoSpaceStimulus _geoSpaceStimulus = new GeoSpaceStimulus();
        private GeoSpaceActions _geoSpaceActions = new GeoSpaceActions();
    }
}
