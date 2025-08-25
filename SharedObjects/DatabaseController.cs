using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Quartz;
using Quartz.Impl;
using Quartz.Impl.Triggers;
using System.Data.Odbc;
using System.Diagnostics;
using System.Data.SQLite;
using SharedObjects;

namespace SharedObjects
{
    /// <summary>
    /// This class handles an ODBC connection to a database.  It makes sure the 
    /// connection stays alive.  If it finds the connection is dead, then it saves 
    /// the data to the SQLite file type database.  Once the ODBC connection is restored, 
    /// it will move all the data from the SQLite connection to the ODBC connection.
    /// This makes sure that data is never lost.
    /// </summary>
    public class DatabaseController
    {
        /// <summary>
        /// When the ODBC connection is lost, this is the number of minutes 
        /// that elapse before the connection is checked.
        /// </summary>
        const int MINUTES_TO_RETRY_BAD_ODBC_CONNECTION = 5;
        /// <summary>
        /// This is the number of days to retain data in the SQLite connection.
        /// After x days data is deleted permanently.
        /// </summary>
        const int MAX_NUMBER_DAYS_TO_KEEP_IN_SQLITE = 3;
        /// <summary>
        /// This is the number of minutes before a check is made to see if there
        /// is any data that is in the SQLite connection that needs to be moved
        /// to ODBC connection if the ODBC connection is back up and running.
        /// </summary>
        const int MINUTES_TO_CHECK_SQLITE = 5;

        /// <summary>
        /// This event is called if an error occurs in the handling of the database 
        /// and connections.
        /// </summary>
        public event EventHandler<DatabaseErrorArgs> DatabaseErrorEvent;
        /// <summary>
        /// This event is called to give information about how the database and 
        /// connections are running.
        /// </summary>
        public event EventHandler<DatabaseInfoArgs> DatabaseInfoEvent;

        /// <summary>
        /// EventArgs used to report database errors.
        /// </summary>
        public class DatabaseErrorArgs : EventArgs
        {
            public DatabaseErrorArgs(
                Exception exceptionError,
                string errorMessage)
            {
                ExceptionError = exceptionError;
                ErrorMessage = errorMessage;
            }

            public Exception ExceptionError;
            public string ErrorMessage;
        }

        /// <summary>
        /// EventArgs used to report information.
        /// </summary>
        public class DatabaseInfoArgs : EventArgs
        {
            public DatabaseInfoArgs(
                InfoMessageEnum infoMessageEnum,
                string infoMessage)
            {
                InfoMessageEnum = infoMessageEnum;
                InfoMessage = infoMessage;
            }

            public InfoMessageEnum InfoMessageEnum;
            public string InfoMessage;
        }

        /// <summary>
        /// An enumeration about the different information messages.
        /// </summary>
        public enum InfoMessageEnum
        {
            /// <summary>
            /// The SQLite connection is open.
            /// </summary>
            INFO_SQLITE_OPEN,
            /// <summary>
            /// The SQLite connection is closed.
            /// </summary>
            INFO_SQLITE_CLOSED,
            /// <summary>
            /// Failed to open the SQLite connection.
            /// </summary>
            INFO_SQLITE_FAILED_TO_OPEN,
            /// <summary>
            /// The ODBC connection is open.
            /// </summary>
            INFO_ODBC_OPEN,
            /// <summary>
            /// The ODBC connection is closed
            /// </summary>
            INFO_ODBC_CLOSED,
            /// <summary>
            /// Failed to open the ODBC connection.
            /// </summary>
            INFO_ODBC_FAILED_TO_OPEN,
            /// <summary>
            /// Inserted data to the ODBC connection.
            /// </summary>
            INFO_INSERT_TO_ODBC,
            /// <summary>
            /// Processing SQLite data that was saved because the ODBC connection was lost.
            /// </summary>
            INFO_PROCESSING_SQLITE,
            /// <summary>
            /// Inserted data to the SQLite connection.
            /// </summary>
            INFO_INSERT_TO_SQLITE,
            /// <summary>
            /// Deleted records from SQLite because the ODBC connection has been closed for x number of days.
            /// </summary>
            INFO_DELETED_OLD_RECORDS_IN_SQLITE
        }

        /// <summary>
        /// Start the database controller.
        /// </summary>
        /// <param name="scheduler">
        /// A Quartz scheduler must be passed to this to handle 
        /// scheduling of jobs.
        /// </param>
        /// <param name="uniqueName">
        /// This must be a unique name that is used for each database controller.
        /// This is used for some of the names of filename and jobs.
        /// </param>
        public DatabaseController(
            IScheduler scheduler, string uniqueName)
        {
            _scheduler = scheduler;
            _uniqueName = uniqueName;

            _odbcConnection.StateChange += new System.Data.StateChangeEventHandler(_odbcConnection_StateChange);

            OpenSQLiteCheckJob();
        }

        /// <summary>
        /// Called to open or reopen the database connections.
        /// This function can be called multiple times to change the
        /// ODBC database connection.
        /// </summary>
        /// <param name="odbcConnectionString">The ODBC connection string.</param>
        public void OpenAllConnections(
            string odbcConnectionString)
        {
            if (odbcConnectionString != _odbcConnectionString)
            {
                _odbcConnectionString = odbcConnectionString;
                // try to open the SQLite database
                OpenSQLiteDatabase();
                // reopen the database
                OpenConnectionJob(
                    _odbcConnectionString,
                    false);
            }
        }

        /// <summary>
        /// Creates a new connection that can be used to Query the database.
        /// </summary>
        /// <returns>The ODBC connection.  This must be destroyed later on.</returns>
        public OdbcConnection CloneConnection()
        {
            OdbcConnection odbcConnection = null;

            lock (_odbcConnectionLock)
            {
                if (_odbcConnectionOpenedOk)
                {
                    odbcConnection = new OdbcConnection(_odbcConnectionString);
                }
            }
            return odbcConnection;
        }

        /// <summary>
        /// This is a public function that is used to pass SQL Non Query commands to the 
        /// database.
        /// </summary>
        /// <param name="sql">The SQL to process.</param>
        public void ExecuteNonQueryJobOnDatabase(string sql)
        {
            // create a job that executes the non query.
            AddAnExecuteNonQueryJob(sql, false);
        }

        /// <summary>
        /// Gets the unique name that was assigned to this DatabaseController.
        /// This is used to name the SQLite filename and to name jobs that are
        /// created.
        /// </summary>
        public string UniqueName
        {
            get { return _uniqueName; }
        }

        /// <summary>
        /// Gets the connection string that is currently being used to connect to the
        /// ODBC connection.
        /// </summary>
        public string OdbcConnectionString
        {
            get { return _odbcConnectionString; }
        }

        /// <summary>
        /// Gets the status of the ODBC connection.  Returns true if the connection was
        /// opened ok.
        /// </summary>
        public bool OdbcConnectionOpenedOk
        {
            get { return _odbcConnectionOpenedOk; }
        }

        /// <summary>
        /// Gets the status of the SQLite connection.  Returns true if the conneciton was
        /// opened ok.
        /// </summary>
        public bool SQLiteConnectionOpenedOk
        {
            get { return _sQLiteConnectionOpenedOk; }
        }

        /// <summary>
        /// Is an event from the ODBC connection that indicates that the state of the connection
        /// has changed.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void _odbcConnection_StateChange(object sender, System.Data.StateChangeEventArgs e)
        {
            bool status = false;
            bool reportStatus = false;
            if (e.CurrentState == System.Data.ConnectionState.Open)
            {
                lock (_odbcConnectionLock)
                {
                    _odbcConnectionOpenedOk = true;
                    _odbcConnectionProblemReported = false;
                    status = true;
                    reportStatus = true;
                }
            }
            else if (e.CurrentState == System.Data.ConnectionState.Broken ||
                e.CurrentState == System.Data.ConnectionState.Closed)
            {
                lock (_odbcConnectionLock)
                {
                    _odbcConnectionOpenedOk = false;
                    // start a job that will try to open the database at a later time
                    OpenConnectionJob(_odbcConnectionString, true);
                    reportStatus = true;
                }
            }

            if (reportStatus == true)
            {
                ReportInfo(
                    (status == true) ? InfoMessageEnum.INFO_ODBC_OPEN : InfoMessageEnum.INFO_ODBC_CLOSED,
                    "Tried to open the ODBC connection");
            }
        }

        /// <summary>
        /// Open the SQLite database.
        /// </summary>
        private void OpenSQLiteDatabase()
        {
            bool status = false;
            if (_sQLiteConnectionOpenedOk == false)
            {
                try
                {
                    _sQLiteConnection.ConnectionString = "URI=file:" + SharedFunctions.GetProgramDataPath() + "TemporaryData_" + _uniqueName + ".sqlite";
                    _sQLiteConnection.Open();
                    string sql = "CREATE TABLE IF NOT EXISTS ExecuteNonQueryFIFO (Date REAL, SequenceId INT, Command TEXT, PRIMARY KEY(Date, SequenceId));";
                    using (SQLiteCommand command = new SQLiteCommand(sql, _sQLiteConnection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // turn on WAL
                    string sqlWAL =
                        "PRAGMA journal_mode=WAL;";
                    using (SQLiteCommand command = new SQLiteCommand(sqlWAL, _sQLiteConnection))
                    {
                        // this try is to catch an exception if the column already exists
                        try
                        {
                            command.ExecuteNonQuery();
                        }
                        catch (Exception ex)
                        {
                            // do nothing
                        }
                    }

                    _sQLiteConnectionOpenedOk = true;
                    status = true;
                }
                catch (Exception ex)
                {
                    ReportError(ex, "Could not open or create SQLite TemporaryData_" + _uniqueName + ".sqlite file " + ex.Message);
                    ReportInfo(InfoMessageEnum.INFO_SQLITE_FAILED_TO_OPEN, "Failed to open the SQLite database");
                }
            }
            else // _sQLiteConnectionOpenedOk is true
            {
                status = true;
            }

            ReportInfo(
                (status == true) ? InfoMessageEnum.INFO_SQLITE_OPEN : InfoMessageEnum.INFO_SQLITE_CLOSED,
                "Tried to open SQLite database");
        }

        /// <summary>
        /// Opens a job that will try to connect to an ODBC connection.  If a job already exists, then 
        /// that job is rescheduled to a new time.
        /// </summary>
        /// <param name="connectionString">The connection string to use to connect to the ODBC connection.</param>
        /// <param name="delayed">
        /// If delayed is true, then the scheduling of the job is delayed by 
        /// MINUTES_TO_RETRY_BAD_ODBC_CONNECTION.
        /// </param>
        private void OpenConnectionJob(
            string connectionString,
            bool delayed)
        {
            string jobName = "OpenConnectionJ_" + _uniqueName;
            string triggerName = "OpenConnectionT_" + _uniqueName;

            JobDetailImpl jobDetail = new JobDetailImpl(jobName, "DatabaseController", typeof(ExecuteConnectionJob));
            jobDetail.JobDataMap.Put("DatabaseController", this);
            jobDetail.JobDataMap.Put("ConnectionString", connectionString);
            DateTimeOffset dateTimeOffset = new DateTimeOffset(DateTime.Now);
            if (delayed == true)
                dateTimeOffset = dateTimeOffset.AddMinutes(MINUTES_TO_RETRY_BAD_ODBC_CONNECTION);
            SimpleTriggerImpl trigger = new SimpleTriggerImpl(triggerName, "DatabaseController", dateTimeOffset);
            // we should ignore the misfires and try to execute this job again
            trigger.MisfireInstruction = Quartz.MisfireInstruction.IgnoreMisfirePolicy;

            // Start a new job that will open a database connection.
            // This is alot of code, however, it is used to reschedule a job atomically.
            IDictionary<IJobDetail, Quartz.Collection.ISet<ITrigger>> triggersAndJobs = new Dictionary<IJobDetail, Quartz.Collection.ISet<ITrigger>>();
            Quartz.Collection.ISet<ITrigger> triggers = new Quartz.Collection.HashSet<ITrigger>();
            triggers.Add(trigger);
            triggersAndJobs.Add(jobDetail, triggers);
            _scheduler.ScheduleJobs(triggersAndJobs, true);
        }

        /// <summary>
        /// This is a job that tries to open the ODBC connection.
        /// </summary>
        private class ExecuteConnectionJob : IJob
        {
            public void Execute(IJobExecutionContext context)
            {
                DatabaseController databaseController = context.MergedJobDataMap["DatabaseController"] as DatabaseController;
                string connectionString = context.MergedJobDataMap["ConnectionString"] as string;
                databaseController.OpenDatabase(connectionString);
            }
        }

        /// <summary>
        /// This is called by the ExecuteConnectionJob.  It tries to connect to the ODBC connection.
        /// </summary>
        /// <param name="connectionString">The connection string to use.</param>
        private void OpenDatabase(string connectionString)
        {
            lock (_odbcConnectionLock)
            {
                // mark weather the connection string is blank
                _odbcConnectionStringIsBlank = (connectionString == "") ? true : false;

                try
                {
                    // close the database in case it was opened
                    _odbcConnection.Close();

                    // try to open the newly specified connection string
                    if (connectionString != "")
                    {
                        _odbcConnection.ConnectionString = connectionString;
                        _odbcConnection.Open();
                    }
                }
                catch (Exception ex)
                {
                    ReportError(ex, ex.Message);
                    if (_odbcConnectionProblemReported == false)
                    {
                        ReportInfo(InfoMessageEnum.INFO_ODBC_FAILED_TO_OPEN, "Failed to open the ODBC connection");
                        _odbcConnectionProblemReported = true;
                    }
                    // start a job that will try to open the database at a later time
                    OpenConnectionJob(connectionString, true);
                }
            }
        }

        /// <summary>
        /// Opens a job that checks the SQLite database for old entries and 
        /// to check for an open connection.
        /// </summary>
        private void OpenSQLiteCheckJob()
        {
            string jobName = "SQLiteCheckJ_" + _uniqueName;
            string triggerName = "SQLiteCheckT_" + _uniqueName;

            JobDetailImpl jobDetail = new JobDetailImpl(jobName, "DatabaseController", typeof(ExecuteSQLiteCheckJob));
            jobDetail.JobDataMap.Put("DatabaseController", this);

            TimeSpan offsetAndInterval = new TimeSpan(0, 0, MINUTES_TO_CHECK_SQLITE, 0);
            DateTimeOffset startTime = new DateTimeOffset(DateTime.Now);
            startTime = startTime.Add(offsetAndInterval);
            SimpleTriggerImpl trigger = new SimpleTriggerImpl(
                triggerName,
                "DatabaseController",
                startTime,
                null,
                SimpleTriggerImpl.RepeatIndefinitely,
                offsetAndInterval);
            // we should ignore the misfires and try to execute this job again
            trigger.MisfireInstruction = Quartz.MisfireInstruction.IgnoreMisfirePolicy;
            _scheduler.ScheduleJob(jobDetail, trigger);
        }

        /// <summary>
        /// This is a job that checks to see if the SQLite connection has old records and
        /// also checks to see if there are entries in the SQLite connection that need to be moved
        /// to the ODBC connection.
        /// </summary>
        private class ExecuteSQLiteCheckJob : IJob
        {
            public void Execute(IJobExecutionContext context)
            {
                DatabaseController databaseController = context.MergedJobDataMap["DatabaseController"] as DatabaseController;
                databaseController.CheckSQLiteForOldRecords();
                databaseController.GetSQLiteEntryAndStartJobToProcessIt();
            }
        }

        /// <summary>
        /// Check the SQLite database for old records and remove them.
        /// </summary>
        private void CheckSQLiteForOldRecords()
        {
            try
            {
                if (_sQLiteConnectionOpenedOk == false)
                    throw new Exception("Could not check for old records.  SQLite connection is not open.");
                lock (_sQLiteConnection)
                {
                    // try to get the first row
                    using (SQLiteCommand command =
                        new SQLiteCommand("DELETE FROM ExecuteNonQueryFIFO WHERE Date < julianday('now', '-" + 
                            MAX_NUMBER_DAYS_TO_KEEP_IN_SQLITE + " days');", _sQLiteConnection))
                    {
                        int recordsDeleted = command.ExecuteNonQuery();
                        if (recordsDeleted > 0)
                        {
                            ReportInfo(
                                InfoMessageEnum.INFO_DELETED_OLD_RECORDS_IN_SQLITE,
                                "Deleted " + recordsDeleted + " records in the SQLite connection.  This is because the ODBC is closed for " +
                                MAX_NUMBER_DAYS_TO_KEEP_IN_SQLITE + " days.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ReportError(ex, "Could delete old data from SQLite " + ex.Message);
            }
        }

        /// <summary>
        /// Get the next entry in the SQLite database and process it.
        /// </summary>
        private void GetSQLiteEntryAndStartJobToProcessIt()
        {
            string commandToExecute = "";
            bool foundCommandToExecute = false;
            try
            {
                if (_sQLiteConnectionOpenedOk == false)
                    throw new Exception("Could not get SQLite entry.  SQLite connection is not open.");
                lock (_sQLiteConnection)
                {
                    // try to get the first row
                    using (SQLiteCommand command =
                        new SQLiteCommand("SELECT * FROM ExecuteNonQueryFIFO ORDER BY Date ASC, SequenceId ASC LIMIT 1;", _sQLiteConnection))
                    {
                        SQLiteDataReader dataReader = command.ExecuteReader();
                        if (dataReader.Read() == true)
                        {
                            commandToExecute = dataReader["Command"] as string;
                            object date = dataReader["Date"];
                            object sequenceId = dataReader["SequenceId"];
                            dataReader.Close();
                            // delete this row
                            using (SQLiteCommand command2 =
                                new SQLiteCommand("DELETE FROM ExecuteNonQueryFIFO WHERE Date = @date AND SequenceId = @sequenceId;", _sQLiteConnection))
                            {
                                command2.Parameters.AddWithValue("@date", date);
                                command2.Parameters.AddWithValue("@sequenceId", sequenceId);
                                int rowsAffected = command2.ExecuteNonQuery();

                                // since this is not atonomous, we will check the rows affected to make sure this is the thread that deleted
                                // this row.  Otherwise we assume another thread deleted the row and let it process the command.
                                if (rowsAffected == 1)
                                {
                                    ReportInfo(InfoMessageEnum.INFO_PROCESSING_SQLITE, "Processing SQLite " + sequenceId);
                                    foundCommandToExecute = true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ReportError(ex, "Could get the next SQLite command to execute " + ex.Message);
            }

            if (foundCommandToExecute == true)
            {
                // add the next command to execute
                AddAnExecuteNonQueryJob(commandToExecute, true);
            }
        }

        /// <summary>
        /// Adds an ExecuteNonQuery job.
        /// If more than x number of jobs are already on the queue, then report an error.
        /// </summary>
        /// <param name="sql">The SQL to process.</param>
        /// <param name="sQLiteEntry">
        /// This indicates that this job is for an entry that came from and SQLite database.
        /// If true, the job should get the next SQLite entry and create a new job for that entry.
        /// </param>
        private void AddAnExecuteNonQueryJob(
            string sql,
            bool sQLiteEntry)
        {
            string groupName = "DatabaseController_" + _uniqueName;

            string guid = Guid.NewGuid().ToString();
            JobDetailImpl jobDetail = new JobDetailImpl("ExecuteNonQueryJ_" + guid, groupName, typeof(ExecuteNonQueryJob));
            jobDetail.JobDataMap.Put("DatabaseController", this);
            jobDetail.JobDataMap.Put("SQL", sql);
            jobDetail.JobDataMap.Put("SQLiteEntry", sQLiteEntry);

            SimpleTriggerImpl trigger = new SimpleTriggerImpl("ExecuteNonQueryT_" + guid, groupName);
            // if this job is not being placed into an SQLite database then give it a higher priority
            if (sQLiteEntry == false)
                trigger.Priority = 6;
            _scheduler.ScheduleJob(jobDetail, trigger);
        }

        /// <summary>
        /// This is a job that executes a non query on the ODBC connection.
        /// If the ODBC connection is closed, then it places the SQL command into the
        /// SQLite database.
        /// </summary>
        private class ExecuteNonQueryJob : IJob
        {
            public void Execute(IJobExecutionContext context)
            {
                DatabaseController databaseController = context.MergedJobDataMap["DatabaseController"] as DatabaseController;
                string sql = context.MergedJobDataMap["SQL"] as string;
                bool? sQLiteEntryQ = context.MergedJobDataMap["SQLiteEntry"] as bool?;
                bool sQLiteEntry = (bool)sQLiteEntryQ;
                bool destroy = true;

                if (databaseController.ProcessExecuteNonQuery(sql, out destroy) == false)
                {
                    // if this command should be destroyed, then do not save it in the SQLite database.
                    if (destroy == false)
                    {
                        // save the command in the SQLite database
                        try
                        {
                            if (databaseController._sQLiteConnectionOpenedOk == false)
                                throw new Exception("Could not insert an SQLite entry.  SQLite connection is not open.");
                            lock (databaseController._sQLiteConnection)
                            {
                                using (SQLiteCommand command =
                                    new SQLiteCommand("INSERT INTO ExecuteNonQueryFIFO VALUES(julianday('now'), @sequenceId, @sql);",
                                        databaseController._sQLiteConnection))
                                {
                                    lock (databaseController._sQLiteSequenceIdLock)
                                    {
                                        command.Parameters.AddWithValue("@sequenceId", databaseController._sQLiteSequenceId++);
                                        databaseController.ReportInfo(
                                            InfoMessageEnum.INFO_INSERT_TO_SQLITE,
                                            "Insert to SQLite connection " + databaseController._sQLiteSequenceId);
                                    }
                                    command.Parameters.AddWithValue("@sql", sql);
                                    if (command.ExecuteNonQuery() != 1)
                                        throw new Exception("Could not insert an SQLite entry.");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            databaseController.ReportError(ex, "Could not insert into SQLite databsae " + ex.Message);
                        }
                    }
                }
                else // we were successful in storing this record to the database
                {
                    databaseController.ReportInfo(
                        InfoMessageEnum.INFO_INSERT_TO_ODBC,
                        "Saving to ODBC " + ((sQLiteEntry == true) ? "SQLite record" : "Non SQLite record"));
                    // see if this record came from an SQLite database
                    if (sQLiteEntry == true)
                        // get the next SQLite record and process it
                        databaseController.GetSQLiteEntryAndStartJobToProcessIt();
                }
            }
        }

        /// <summary>
        /// Try to execute a non query on a database.
        /// </summary>
        /// <param name="sql">The sql statement to execute.</param>
        /// <param name="destroy">
        /// This is true if this query should not be saved 
        /// for later use if a failure occurs in executing it.
        /// </param>
        /// <returns>Returns true if successful.</returns>
        private bool ProcessExecuteNonQuery(
            string sql,
            out bool destroy)
        {
            bool successfulConnection = false;
            destroy = true;

            try
            {
                lock (_odbcConnectionLock)
                {
                    // if the connection string is blank then destroy this query
                    destroy = _odbcConnectionStringIsBlank;
                    // see if the database is opened ok
                    if (_odbcConnectionOpenedOk == true)
                    {
                        using (OdbcCommand odbcCommand = new OdbcCommand(sql, _odbcConnection))
                        {
                            odbcCommand.ExecuteNonQuery();
                        }
                        successfulConnection = true;
                    }
                    else
                        successfulConnection = false;
                }
            }
            // the InvalidOperationException occurs when the connection is lost.
            catch (InvalidOperationException ex)
            {
                ReportError(ex, ex.Message);
                successfulConnection = false;
            }
            // report all other errors
            catch (Exception ex)
            {
                ReportError(ex, ex.Message);
                // the connection was ok, however there was an error processing the SQL statement
                successfulConnection = true;
            }

            return successfulConnection;
        }

        /// <summary>
        /// This function reports an exception error in the handling of the database.
        /// </summary>
        /// <param name="exceptionError">The exeption that occured.</param>
        /// <param name="errorMessage">A message about the error.</param>
        private void ReportError(Exception exceptionError, string errorMessage)
        {
            if (DatabaseErrorEvent != null)
                DatabaseErrorEvent(this, new DatabaseErrorArgs(exceptionError, errorMessage));
        }

        /// <summary>
        /// This function reports information about the handling of the database information.
        /// </summary>
        /// <param name="infoMessageEnum">The info message enumeragion.</param>
        /// <param name="infoMessage">A message about the information.</param>
        private void ReportInfo(
            InfoMessageEnum infoMessageEnum,
            string infoMessage)
        {
            if (DatabaseInfoEvent != null)
                DatabaseInfoEvent(this, new DatabaseInfoArgs(infoMessageEnum, infoMessage));
        }

        /// <summary>
        /// The scheduler that Quarts uses.  This is used to schedule jobs.
        /// </summary>
        private IScheduler _scheduler;
        /// <summary>
        /// A unique name that is used to name the filenames and job names.
        /// </summary>
        private string _uniqueName;
        /// <summary>
        /// The ODBC connection handler.
        /// </summary>
        private OdbcConnection _odbcConnection = new OdbcConnection();
        /// <summary>
        /// A lock used whenever the _odbcConnection is changed.
        /// </summary>
        private object _odbcConnectionLock = new object();
        /// <summary>
        /// The connection string that is used to connect to the database.
        /// </summary>
        private string _odbcConnectionString = "";
        /// <summary>
        /// Is true if the database is opened ok.
        /// Must only be modified inside a _odbcConnection lock statement.
        /// </summary>
        private bool _odbcConnectionOpenedOk = false;
        /// <summary>
        /// Is true if there was a connection problem and the problem was already reported.
        /// Must only be modified inside a _odbcConnection lock statement.
        /// </summary>
        private bool _odbcConnectionProblemReported = false;
        /// <summary>
        /// Is true if the database connection string is blank.
        /// Must only be modified inside a _odbcConnection lock statement.
        /// </summary>
        private bool _odbcConnectionStringIsBlank = true;
        /// <summary>
        /// A sequence number that is used by the SQLite database.  A sequence 
        /// number is used in case multiple entries are placed in the SQLite database
        /// that have the exact same date.
        /// </summary>
        private int _sQLiteSequenceId = 0;
        /// <summary>
        /// This lock is used to lock the _sQLiteSequenceId whenever it is changed.
        /// </summary>
        private object _sQLiteSequenceIdLock = new object();
        /// <summary>
        /// This is the SQLite connection.
        /// </summary>
        private SQLiteConnection _sQLiteConnection = new SQLiteConnection();
        /// <summary>
        /// This is used to indicate that the SQLite database connection was opened ok.
        /// Once opened, it is assumed to be always true.
        /// </summary>
        private bool _sQLiteConnectionOpenedOk = false;
    }
}
