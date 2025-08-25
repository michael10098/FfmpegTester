using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SharedObjects
{
    /// <summary>
    /// This is used to share an incident that occured with Shot Spotter with other clients.
    /// </summary>
    [Serializable]
    public class ShotSpotterIncident
    {
        public override string ToString()
        {
            return
                IncidentID + ", " +
                IncidentLatitude + ", " +
                IncidentLongitude + ", " +
                IncidentType + ", " +
                IncidentAddress + ", " +
                IncidentLocationX + ", " +
                IncidentLocationY + ", " +
                IncidentTime;
        }

        public int IncidentID;
        public double IncidentLatitude;
        public double IncidentLongitude;
        public int IncidentType;
        public string IncidentAddress;
        public double IncidentLocationX;
        public double IncidentLocationY;
        public string IncidentTime;
    }

}
