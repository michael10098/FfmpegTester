using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedObjects.IncidentDatabaseHandler
{
    /// <summary>
    /// This is a Incident search request message.
    /// </summary>
    [Serializable]
    public class IncidentSearchRequest
    {
        /// <summary>
        /// Creates a IncidentSearchRequest.
        /// </summary>
        /// <param name="requestGuid"></param>
        /// <param name="folderPaths"></param>
        /// <param name="findString"></param>
        /// <param name="dateFrom"></param>
        /// <param name="dateTo"></param>
        /// <param name="limit"></param>
        /// <param name="offset"></param>
        public IncidentSearchRequest(
            Guid requestGuid,
            string[] folderPaths,
            string findString,
            DateTime dateFrom,
            DateTime dateTo,
            int limit,
            int offset)
        {
            RequestGuid = requestGuid;
            FolderPaths = folderPaths;
            FindString = findString;
            DateFrom = dateFrom;
            DateTo = dateTo;
            Limit = limit;
            Offset = offset;
        }

        /// <summary>
        /// This is the Guid of the request.
        /// </summary>
        public Guid RequestGuid { get; set; }
        /// <summary>
        /// This is all of the Inciden Folder Paths that the user belongs to.
        /// </summary>
        public string[] FolderPaths { get; set; }
        /// <summary>
        /// This contains the keywords to be searched.  It uses those keywords 
        /// to search the Name and CreatedBy column in the database.
        /// </summary>
        public string FindString { get; set; }
        /// <summary>
        /// This searches the date from.
        /// If it is DateTime.MinValue, then this field will not be used in the search.
        /// </summary>
        public DateTime DateFrom { get; set; }
        /// <summary>
        /// This searches the date to.
        /// If it is DateTime.MaxValue, then this field will not be used in the search.
        /// </summary>
        public DateTime DateTo { get; set; }
        /// <summary>
        /// This is the limit of the records to retrieve.
        /// </summary>
        public int Limit { get; set; }
        /// <summary>
        /// This is the offset of the records to retrieve.
        /// </summary>
        public int Offset { get; set; }
    }
}
