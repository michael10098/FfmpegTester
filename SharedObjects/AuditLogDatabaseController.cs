using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Quartz;
using Quartz.Impl;

namespace SharedObjects
{
    /// <summary>
    /// The AuditLogDatabaseController is used to log events to the audit log.  Once created, the 
    /// OpenAllConnections function should be called to set up the ODBC connection.
    /// Every ClassicView object should register with this class by calling the 
    /// ConnectClassicView function.  When the ClassicView is not needed, it should be deregistered
    /// with this class by calleding DisconnectClassicView.
    /// </summary>
    public class AuditLogDatabaseController : DatabaseController
    {
        /// <summary>
        /// Initialize the AutitLogDatabaseController.
        /// </summary>
        /// <param name="scheduler">The scheduler that will be used to schedule jobs.</param>
        public AuditLogDatabaseController(IScheduler scheduler)
            : base(scheduler, "AuditLog")
        {
        }

        protected void InsertGeneralLog(
            DateTime dateTime, Guid guid, string logType, string userName, string sourcePCIP, string operation)
        {
            // prepare the insert statement
            string sql =
                "INSERT [dbo].[General Log] ([Datetime], [General Log ID], [Log Type], [User Name], [Source PC IP], [Operation]) VALUES ('" +
                dateTime.ToString("yyyyMMdd HH:mm:ss.fff") +
                "', 0x" +
                guid.ToString("N") +
                ", N'" +
                logType +
                "', N'" +
                userName +
                "', N'" +
                sourcePCIP +
                "', N'" +
                operation +
                "')";
            ExecuteNonQueryJobOnDatabase(sql);
        }

        protected void InsertLogTypeViewVisibilityChanged(
            Guid guid,
            bool isVisible)
        {
            // prepare the insert statement
            int isVisibleNum = isVisible == true ? 1 : 0;
            string sql =
                "INSERT [dbo].[Log Type View Visibility Changed] ([General Log ID], [Is Visible]) VALUES (0x" +
                guid.ToString("N") +
                ", " +
                isVisibleNum +
                ")";
            ExecuteNonQueryJobOnDatabase(sql);
        }

        protected void InsertLogTypeWindowName(
            Guid guid,
            string windowHeader,
            string windowType,
            string windowView)
        {
            // prepare the insert statement
            string sql =
                "INSERT [dbo].[Log Type Window Name] ([General Log ID], [Window Header], [Window Type], [Window View]) VALUES (0x" +
                guid.ToString("N") +
                ", N'" +
                windowHeader +
                "', N'" +
                windowType +
                "', N'" +
                windowView +
                "')";
            ExecuteNonQueryJobOnDatabase(sql);
        }

        protected void InsertLogTypeDisplayLayoutChanged(
            Guid guid,
            uint oldColumns, uint oldRows, bool oldLeftPaneView,
            uint newColumns, uint newRows, bool newLeftPaneView)
        {
            // prepare the insert statement
            int oldLeftPaneViewNum = oldLeftPaneView == true ? 1 : 0;
            int newLeftPaneViewNum = newLeftPaneView == true ? 1 : 0;
            string sql =
                "INSERT [dbo].[Log Type Display Layout Changed] (" +
                "[General Log ID], " +
                "[Old Columns], [Old Rows], [Old Left Pane View], " +
                "[New Columns], [New Rows], [New Left Pane View]" +
                ") VALUES (0x" +
                guid.ToString("N") +
                ", " +
                oldColumns +
                ", " +
                oldRows +
                ", " +
                oldLeftPaneViewNum +
                ", " +
                newColumns +
                ", " +
                newRows +
                ", " +
                newLeftPaneViewNum +
                ")";
            ExecuteNonQueryJobOnDatabase(sql);
        }

        protected void InsertLogTypePane(
            Guid guid,
            string cameraID, string cameraName, int paneIDx)
        {
            // prepare the insert statement
            string sql =
                "INSERT [dbo].[Log Type Pane] (" +
                "[General Log ID], " +
                "[Camera ID], [Camera Name], [Pane IDx]" +
                ") VALUES (0x" +
                guid.ToString("N") +
                ", N'" +
                cameraID +
                "', N'" +
                cameraName +
                "', " +
                paneIDx +
                ")";
            ExecuteNonQueryJobOnDatabase(sql);
        }

        protected void InsertLogTypeMoved(
            Guid guid,
            int oldPaneID)
        {
            // prepare the insert statement
            string sql =
                "INSERT [dbo].[Log Type Moved] (" +
                "[General Log ID], " +
                "[Old Pane ID]" +
                ") VALUES (0x" +
                guid.ToString("N") +
                ", " +
                oldPaneID +
                ")";
            ExecuteNonQueryJobOnDatabase(sql);
        }

        protected void InsertLogTypeVideoStreamStatus(
            Guid guid,
            string streamProfile,
            string streamType)
        {
            // prepare the insert statement
            string sql =
                "INSERT [dbo].[Log Type Video Stream Status] (" +
                "[General Log ID], " +
                "[Stream Profile], [Stream Type]" +
                ") VALUES (0x" +
                guid.ToString("N") +
                ", N'" +
                streamProfile +
                "', N'" +
                streamType +
                "')";
            ExecuteNonQueryJobOnDatabase(sql);
        }

        protected void InsertLogTypePreset(
            Guid guid,
            uint preset)
        {
            // prepare the insert statement
            string sql =
                "INSERT [dbo].[Log Type Preset] (" +
                "[General Log ID], [Preset]" +
                ") VALUES (0x" +
                guid.ToString("N") +
                ", " +
                preset +
                ")";
            ExecuteNonQueryJobOnDatabase(sql);
        }

        protected void InsertLogTypeLogin(
            Guid guid,
            bool login)
        {
            // prepare the insert statement
            int loginNum = login == true ? 1 : 0;
            string sql =
                "INSERT [dbo].[Log Type Login] ([General Log ID], [Login]) VALUES (0x" +
                guid.ToString("N") +
                ", " +
                loginNum +
                ")";
            ExecuteNonQueryJobOnDatabase(sql);
        }

        protected void InsertLogTypeSnapshot(
            Guid guid,
            string completeFilename)
        {
            // prepare the insert statement
            string sql =
                "INSERT [dbo].[Log Type Snapshot] ([General Log ID], [Complete Filename]) VALUES (0x" +
                guid.ToString("N") +
                ", N'" +
                completeFilename +
                "')";
            ExecuteNonQueryJobOnDatabase(sql);
        }

        protected void InsertLogTypeRecordedVideo(
            Guid guid,
            DateTime startTime,
            long duration)
        {
            // prepare the insert statement
            string sql =
                "INSERT [dbo].[Log Type Recorded Video] ([General Log ID], [Start Time], [Duration]) VALUES (0x" +
                guid.ToString("N") +
                ", '" +
                startTime.ToString("yyyyMMdd HH:mm:ss.fff") +
                "', " +
                duration +
                ")";
            ExecuteNonQueryJobOnDatabase(sql);
        }

        protected void InsertLogTypeIncident(
            Guid guid,
            string name,
            string path,
            string iD,
            string createdBy,
            DateTime startTime,
            DateTime endTime,
            string[] cameraIDs,
            string[] cameraNames)
        {
            // prepare the insert statement
            string sql =
                "INSERT [dbo].[Log Type Incident] ([General Log ID], [Name], [Path], [ID], [Created By], [Start Time], [End Time], [Camera IDs], [Camera Names]) VALUES (0x" +
                guid.ToString("N") +
                ", N'" +
                name +
                "', N'" +
                path +
                "', N'" +
                iD +
                "', N'" +
                createdBy +
                "', '" +
                startTime.ToString("yyyyMMdd HH:mm:ss.fff") +
                "', '" +
                endTime.ToString("yyyyMMdd HH:mm:ss.fff") +
                "', N'";
            bool first = false;
            foreach (string cameraID in cameraIDs)
            {
                if (first == false)
                {
                    first = true;
                    sql += cameraID;
                }
                else
                    sql += ", " + cameraID;
            }
            sql += "', N'";
            first = false;
            foreach (string cameraName in cameraNames)
            {
                if (first == false)
                {
                    first = true;
                    sql += cameraName;
                }
                else
                    sql += ", " + cameraName;
            }
            sql += "')";
            ExecuteNonQueryJobOnDatabase(sql);
        }

        protected void InsertLogTypeIncidentTransfer(
            Guid guid,
            string volumeName,
            string[] incidentIDs,
            string[] incidentNames)
        {
            // prepare the insert statement
            string sql =
                "INSERT [dbo].[Log Type Incident Transfer] ([General Log ID], [Volume Name], [Incident IDs], [Incident Names]) VALUES (0x" +
                guid.ToString("N") +
                ", N'" +
                volumeName +
                "', N'";
            bool first = false;
            foreach (string incidentID in incidentIDs)
            {
                if (first == false)
                {
                    first = true;
                    sql += incidentID;
                }
                else
                    sql += ", " + incidentID;
            }
            sql += "', N'";
            first = false;
            foreach (string incidentName in incidentNames)
            {
                if (first == false)
                {
                    first = true;
                    sql += incidentName;
                }
                else
                    sql += ", " + incidentName;
            }
            sql += "')";
            ExecuteNonQueryJobOnDatabase(sql);
        }

        /// <summary>
        /// The username of the person logged into QuickView.
        /// </summary>
        public string UserName
        {
            get { return _userName; }
            set { _userName = value; }
        }

        /// <summary>
        /// The IP Address of the QuickView machine.
        /// </summary>
        public string SourcePCIP
        {
            get { return _sourcePCIP; }
            set { _sourcePCIP = value; }
        }

        string _userName = "";
        string _sourcePCIP = "";
    }
}
