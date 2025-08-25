using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedObjects.IncidentDatabaseHandler
{
    /// <summary>
    /// This is the response to an IncidentSearchRequest.
    /// </summary>
    [Serializable]
    public class IncidentSearchResponse
    {
        /// <summary>
        /// Creates a IncidentSearchRequest.
        /// </summary>
        /// <param name="incidentItems"></param>
        public IncidentSearchResponse(
            Guid requestGuid,
            IncidentItem[] incidentItems,
            int limit,
            int offset)
        {
            RequestGuid = requestGuid;
            IncidentItems = incidentItems;
            Limit = limit;
            Offset = offset;
        }

        /// <summary>
        /// This is the Guid of the request.
        /// </summary>
        public Guid RequestGuid { get; set; }
        /// <summary>
        /// This is a list of IncidentItems that are returned in the response.
        /// </summary>
        public IncidentItem[] IncidentItems { get; set; }
        public int Limit { get; set; }
        public int Offset { get; set; }
    }
}
