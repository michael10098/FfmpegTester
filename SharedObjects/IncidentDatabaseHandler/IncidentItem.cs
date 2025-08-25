using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.Serialization;
using System.Globalization;

namespace SharedObjects.IncidentDatabaseHandler
{
    /// <summary>
    /// This class is used to return the incident data.
    /// </summary>
    [Serializable]
    [DataContract]
    public class IncidentItem
    {
        public IncidentItem(
            Int64 iD,
            string path,
            Guid guid,
            string name,
            string version,
            string metadataFN,
            string folderPath,
            string folderName,
            string createdBy,
            Int64 startTime,
            Int64 endTime,
            Int64 createdOn,
            Int64 deletedOn)
        {
            ID = iD;
            Path = path;
            Guid = guid;
            Name = name;
            Version = version;
            MetadataFN = metadataFN;
            FolderPath = folderPath;
            FolderName = folderName;
            CreatedBy = createdBy;
            StartTime = startTime;
            EndTime = endTime;
            CreatedOn = createdOn;
            DeletedOn = deletedOn;
        }

        [DataMember]
        public Int64 ID { get; set; }
        [DataMember]
        public string Path { get; set; }
        [DataMember]
        public Guid Guid { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Version { get; set; }
        [DataMember]
        public string MetadataFN { get; set; }
        [DataMember]
        public string FolderPath { get; set; }
        [DataMember]
        public string FolderName { get; set; }
        [DataMember]
        public string CreatedBy { get; set; }
        [DataMember]
        public Int64 StartTime { get; set; }
        [DataMember]
        public Int64 EndTime { get; set; }
        [DataMember]
        public Int64 CreatedOn { get; set; }
        [DataMember]
        public Int64 DeletedOn { get; set; }
    }
}
