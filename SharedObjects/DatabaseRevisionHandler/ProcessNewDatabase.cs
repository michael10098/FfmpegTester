using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SharedObjects.DatabaseRevisionHandler
{
    /// <summary>
    /// This message indicates that a new database is ready to be loaded.
    /// </summary>
    [Serializable]
    public class ProcessNewDatabase
    {
        public ProcessNewDatabase(
            Guid approvalUserGuid,
            DateTime approvalUserData)
        {
            ApprovalUserGuid = approvalUserGuid;
            ApprovalUserDate = approvalUserData;
        }

        public Guid ApprovalUserGuid { get; set; }

        public DateTime ApprovalUserDate { get; set; }
    }
}
