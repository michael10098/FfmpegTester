using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class OdbcLocations
    {
        public OdbcLocations() { }

        public OdbcLocations(
            string odbcConnectionAuditLog)
        {
            _odbcConnectionAuditLog = odbcConnectionAuditLog;
        }

        /// <summary>
        /// Make a copy of this data
        /// </summary>
        /// <param name="OdbcLocations"></param>
        public OdbcLocations(OdbcLocations odbcLocations)
        {
            _odbcConnectionAuditLog = odbcLocations._odbcConnectionAuditLog;
        }

        #region Properties

        /// <summary>
        /// Odbc connection string for all audit log Odbc connections.
        /// This database includes the audit log tables.
        /// </summary>
        public string OdbcConnectionAuditLog
        {
            get { return _odbcConnectionAuditLog; }
            set { _odbcConnectionAuditLog = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// Odbc connection string for all audit log Odbc connections.
        /// This database includes the audit log tables.
        /// </summary>
        private string _odbcConnectionAuditLog = "";

        #endregion
    }
}
