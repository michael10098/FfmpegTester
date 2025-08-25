using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Globalization;
using Quartz;
using Quartz.Impl;
using Quartz.Impl.Triggers;

namespace SharedObjects
{
    /// <summary>
    /// The GeneralLogger is used to quickly log records into a file that are date stamped and 
    /// contain the status, type, version, title, and information.
    /// </summary>
    public class GeneralLogger : IDisposable
    {
        /// <summary>
        /// This event is triggered when we want to gather all the log data from all devices before we send out all the
        /// logging information for the day.
        /// </summary>
        public EventHandler GatherAllLogDataEvent;

        /// <summary>
        /// This event is triggered when we want to process all the log data that was processed during the GatherAllLogDataEvent.
        /// </summary>
        public EventHandler ProcessAllLogDataEvent;

        /// <summary>
        /// This event is triggered when we want to reset all the log data that was processed during the GatherAllLogDataEvent.
        /// </summary>
        public EventHandler ResetAllLogDataEvent;

        /// <summary>
        /// Create a GenerlLogger for use as a flat file logger.
        /// </summary>
        /// <param name="fileName">The filename of the where to store the General log.</param>
        /// <param name="reapLog">The amount of time that an entry will stay in the log before it is removed.</param>
        public GeneralLogger(
            IScheduler scheduler,
            string fileName,
            TimeSpan reapLog,
            int backupsToKeep)
        {
            _scheduler = scheduler;
            _fileName = fileName;
            _reapLog = reapLog;
            _backupsToKeep = backupsToKeep;

            lock (_fsLock)
            {
                // this function can throw an exception.  For now it is caught by the general exception handler
                OpenFileStream();
            }

            // schedule a job to activate the GatherAllLogDataEvent event
            string guid = Guid.NewGuid().ToString();
            JobDetailImpl jobDetailGatherAll = new JobDetailImpl("GatherAllLogDataJ_" + guid, "GeneralLoggerDailyNotification", typeof(GatherAllLogDataJob));
            // any parameter that needs to be sent to the job.
            jobDetailGatherAll.JobDataMap.Put("GeneralLogger", this);
            // fire every day at 15 minutes past midnight
            // uncomment the DEBUG code below if testing the send of the general logs
//#if DEBUG
//            SimpleTriggerImpl triggerGatherAll = new SimpleTriggerImpl("GatherAllLogDataT_" + guid, "GeneralLoggerDailyNotification", new DateTimeOffset(DateTime.Now.AddMinutes(1)));
//#else
            CronTriggerImpl triggerGatherAll = new CronTriggerImpl("GatherAllLogDataT_" + guid, "GeneralLoggerDailyNotification", "0 15 0 ? * *");
//#endif
            // we should ignore the misfires and try to execute this job again
            triggerGatherAll.MisfireInstruction = Quartz.MisfireInstruction.IgnoreMisfirePolicy;
            Quartz.Collection.HashSet<ITrigger> triggersGatherAll = new Quartz.Collection.HashSet<ITrigger>() { triggerGatherAll };
            _scheduler.ScheduleJob(jobDetailGatherAll, triggersGatherAll, true);

            // schedule a job to activate the ProcessAllLogDataEvent event
            JobDetailImpl jobDetailProcessAll = new JobDetailImpl("ProcessAllLogDataJ_" + guid, "GeneralLoggerDailyNotification", typeof(ProcessAllLogDataJob));
            // any parameter that needs to be sent to the job.
            jobDetailProcessAll.JobDataMap.Put("GeneralLogger", this);
            // fire every day at 18 minutes past midnight
            // uncomment the DEBUG code below if testing the send of the general logs
//#if DEBUG
//            SimpleTriggerImpl triggerProcessAll = new SimpleTriggerImpl("ProcessAllLogDataT_" + guid, "GeneralLoggerDailyNotification", new DateTimeOffset(DateTime.Now.AddMinutes(2)));
//#else
            CronTriggerImpl triggerProcessAll = new CronTriggerImpl("ProcessAllLogDataT_" + guid, "GeneralLoggerDailyNotification", "0 18 0 ? * *");
//#endif
            // we should ignore the misfires and try to execute this job again
            triggerProcessAll.MisfireInstruction = Quartz.MisfireInstruction.IgnoreMisfirePolicy;
            Quartz.Collection.HashSet<ITrigger> triggersProcessAll = new Quartz.Collection.HashSet<ITrigger>() { triggerProcessAll };
            _scheduler.ScheduleJob(jobDetailProcessAll, triggersProcessAll, true);

            // schedule a job to activate the ResetAllLogDataEvent event
            JobDetailImpl jobDetailResetAll = new JobDetailImpl("ResetAllLogDataJ_" + guid, "GeneralLoggerDailyNotification", typeof(ResetAllLogDataJob));
            // any parameter that needs to be sent to the job.
            jobDetailResetAll.JobDataMap.Put("GeneralLogger", this);
            // fire every day at 19 minutes past midnight
            // uncomment the DEBUG code below if testing the send of the general logs
//#if DEBUG
//            SimpleTriggerImpl triggerResetAll = new SimpleTriggerImpl("ResetAllLogDataT_" + guid, "GeneralLoggerDailyNotification", new DateTimeOffset(DateTime.Now.AddMinutes(3)));
//#else
            CronTriggerImpl triggerResetAll = new CronTriggerImpl("ResetAllLogDataT_" + guid, "GeneralLoggerDailyNotification", "0 19 0 ? * *");
//#endif
            // we should ignore the misfires and try to execute this job again
            triggerResetAll.MisfireInstruction = Quartz.MisfireInstruction.IgnoreMisfirePolicy;
            Quartz.Collection.HashSet<ITrigger> triggersResetAll = new Quartz.Collection.HashSet<ITrigger>() { triggerResetAll };
            _scheduler.ScheduleJob(jobDetailResetAll, triggersResetAll, true);

            // schedule a job to process General Logger Daily Notification
            JobDetailImpl jobDetailNotify = new JobDetailImpl("GeneralLoggerDailyNotificationJ_" + guid, "GeneralLoggerDailyNotification", typeof(GeneralLoggerDailyNotificationJob));
            // any parameter that needs to be sent to the job.
            jobDetailNotify.JobDataMap.Put("GeneralLogger", this);
            // fire every day at 20 minutes past midnight
            // uncomment the DEBUG code below if testing the send of the general logs
//#if DEBUG
//            SimpleTriggerImpl triggerNotify = new SimpleTriggerImpl("GeneralLoggerDailyNotificationT_" + guid, "GeneralLoggerDailyNotification", new DateTimeOffset(DateTime.Now.AddMinutes(4)));
//#else
            CronTriggerImpl triggerNotify = new CronTriggerImpl("GeneralLoggerDailyNotificationT_" + guid, "GeneralLoggerDailyNotification", "0 20 0 ? * *");
//#endif
            // we should ignore the misfires and try to execute this job again
            triggerNotify.MisfireInstruction = Quartz.MisfireInstruction.IgnoreMisfirePolicy;
            Quartz.Collection.HashSet<ITrigger> triggersNotify = new Quartz.Collection.HashSet<ITrigger>() { triggerNotify };
            _scheduler.ScheduleJob(jobDetailNotify, triggersNotify, true);
        }

        // Public implementation of Dispose pattern callable by consumers. 
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // Protected implementation of Dispose pattern. 
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            if (disposing)
            {
                // Free any other managed objects here. 
                Shutdown();
            }

            // Free any unmanaged objects here. 
            //
            _disposed = true;
        }

        /// <summary>
        /// Stop the General Logger.
        /// </summary>
        /// <returns>Returns true if the file was closed ok.</returns>
        public void Shutdown()
        {
            lock (_fsLock)
            {
                // this function can throw an exception.  For now if it throws, let the general exception handler report it
                CloseFileStream();
            }
        }

        /// <summary>
        /// Record one record in the file log and email if if the "Email" field is set.
        /// </summary>
        /// <param name="generalLoggerRecord">The record to record and send.</param>
        /// <returns>True if the record was successfully logged in the log file.</returns>
        public bool GeneralLoggerRecordEntry(GeneralLoggerRecord generalLoggerRecord)
        {
            bool loggedOk = true;

            // lock the _fs and record this in the log.
            lock (_fsLock)
            {
                try
                {
                    if (_fs != null)
                    {
                        DateTime currentTime = DateTime.UtcNow;
                        // check to see if we need to create a new file for recording
                        CheckForNewFile(currentTime);

                        _sw.Write(generalLoggerRecord.ToString());
                    }
                }
                catch (Exception ex)
                {
                    loggedOk = false;
                }
            }

            // if an email needs to be sent, the email it
            if (generalLoggerRecord.Email == true)
            {
                // prepare the one record in a list
                List<GeneralLoggerRecord> generalLoggerRecords = new List<GeneralLoggerRecord>();
                generalLoggerRecords.Add(generalLoggerRecord);
                // send the record in an email if it needs to be emailed
                SendEmailRecords(generalLoggerRecords, false, false);
            }

            return loggedOk;
        }

        /// <summary>
        /// Prepare and send an email with the records that are defined in the from and to date and times.
        /// The lowestStatusToSend contains the lowest status that will be put in the email.
        /// </summary>
        /// <param name="from">From date.</param>
        /// <param name="to">To date.</param>
        /// <param name="lowestStatusToFind">The lowest status to be found.</param>
        public void GeneralLoggerDailyEmail()
        {
            // search for the records to send
            List<GeneralLoggerRecord> records = GeneralLoggerSearch(
                DateTime.UtcNow.AddDays(-1),
                DateTime.UtcNow,
                GeneralLoggerStatus.Warn,
                true);
            // send the records send only records that are warnings and above
            SendEmailRecords(records, true, false);

            // search for all the records in the day
            List<GeneralLoggerRecord> recordsForDay = GeneralLoggerSearch(
                DateTime.UtcNow.AddDays(-1),
                DateTime.UtcNow,
                GeneralLoggerStatus.Debug,
                false);

            // send the records send only records that are for today
            SendEmailRecords(recordsForDay, false, true);
        }


        /// <summary>
        /// Look through all the records to find the date to and from.
        /// Filter out all the records that are below the lowestStatusToFind.
        /// </summary>
        /// <param name="from">From date.</param>
        /// <param name="to">To date.</param>
        /// <param name="lowestStatusToFind">The lowest status to be found.</param>
        public List<GeneralLoggerRecord> GeneralLoggerSearch(
            DateTime from, 
            DateTime to,
            GeneralLoggerStatus lowestStatusToFind,
            bool includeDaily)
        {
            List<GeneralLoggerRecord> recordsFound = new List<GeneralLoggerRecord>();
            string line;

            // the fields below will fill in a GeneralLoggerRecord
            int recordVersion = 1;
            DateTime recordTime = new DateTime();
            GeneralLoggerStatus recordStatus = GeneralLoggerStatus.Info;
            GeneralLoggerType recordType = GeneralLoggerType.Alarm;
            string recordTitle = "";
            string recordInformation = "";

            string extension = Path.GetExtension(_fileName);
            string fileWithoutExtension = Path.GetFileNameWithoutExtension(_fileName);
            string path = Path.GetDirectoryName(
                Path.GetFullPath(_fileName));

            // interate through each backup file
            foreach (string currentFile in Directory.EnumerateFiles(path, fileWithoutExtension + "_*" + extension))
            {
                // find records in file.
                try
                {
                    FileStream fs = new FileStream(currentFile, FileMode.Open, FileAccess.Read, FileShare.Read);
                    StreamReader sr = new StreamReader(fs);

                    long positionFrom = BinarySearch(from, sr);
                    long positionTo = BinarySearch(to, sr);

                    if (positionFrom != positionTo)
                    {
                        // set the beginning position in the file
                        sr.SetPosition(positionFrom);

                        while (sr.GetPosition() <= positionTo && (line = sr.ReadLine()) != null)
                        {
                            GeneralLoggerRecord generalLoggerRecord =
                                ParseLine(line);
                            if (generalLoggerRecord != null && 
                                (generalLoggerRecord.GeneralLoggerStatus >= lowestStatusToFind ||
                                 generalLoggerRecord.Daily == true && includeDaily == true))
                                recordsFound.Add(generalLoggerRecord);
                        }
                    }
                }
                catch
                {
                }
            }

            lock (_fsLock)
            {
                try
                {
                    long positionFrom = BinarySearch(from, _sr);
                    long positionTo = BinarySearch(to, _sr);

                    if (positionFrom != positionTo)
                    {
                        // set the beginning position in the file
                        _sr.SetPosition(positionFrom);

                        while (_sr.GetPosition() <= positionTo && (line = _sr.ReadLine()) != null)
                        {
                            GeneralLoggerRecord generalLoggerRecord =
                                ParseLine(line);
                            if (generalLoggerRecord != null && generalLoggerRecord.GeneralLoggerStatus >= lowestStatusToFind)
                                recordsFound.Add(generalLoggerRecord);
                        }
                    }

                    // seek to the end so other areas of code can append to this file
                    _fs.Seek(0, SeekOrigin.End);
                }
                catch
                {
                }
            }

            return recordsFound;
        }

        private class GatherAllLogDataJob : IJob
        {
            public void Execute(IJobExecutionContext context)
            {
                GeneralLogger generalLogger = context.MergedJobDataMap["GeneralLogger"] as GeneralLogger;
                // if anyone is connected to the event, then call them with Invoke
                if (generalLogger.GatherAllLogDataEvent != null)
                    generalLogger.GatherAllLogDataEvent.Invoke(
                        generalLogger,
                        new EventArgs());
            }
        }

        private class ProcessAllLogDataJob : IJob
        {
            public void Execute(IJobExecutionContext context)
            {
                GeneralLogger generalLogger = context.MergedJobDataMap["GeneralLogger"] as GeneralLogger;
                // if anyone is connected to the event, then call them with Invoke
                if (generalLogger.ProcessAllLogDataEvent != null)
                    generalLogger.ProcessAllLogDataEvent.Invoke(
                        generalLogger,
                        new EventArgs());
            }
        }

        private class ResetAllLogDataJob : IJob
        {
            public void Execute(IJobExecutionContext context)
            {
                GeneralLogger generalLogger = context.MergedJobDataMap["GeneralLogger"] as GeneralLogger;
                // if anyone is connected to the event, then call them with Invoke
                if (generalLogger.ResetAllLogDataEvent != null)
                    generalLogger.ResetAllLogDataEvent.Invoke(
                        generalLogger,
                        new EventArgs());
            }
        }

        private class GeneralLoggerDailyNotificationJob : IJob
        {
            public void Execute(IJobExecutionContext context)
            {
                GeneralLogger generalLogger = context.MergedJobDataMap["GeneralLogger"] as GeneralLogger;
                // Send out an email that contains all of the warnings and failures for the day
                generalLogger.GeneralLoggerDailyEmail();
            }
        }

        /// <summary>
        /// Send all the records in GeneralLoggerRecords.
        /// </summary>
        /// <param name="generalLoggerRecords">The records to send.</param>
        /// <param name="dailyStatus">This report contains all the end of day status log entries.</param>
        /// <param name="dailyAllRecords">This report contains all the records that were logged during the day.</param>
        private void SendEmailRecords(
            List<GeneralLoggerRecord> generalLoggerRecords,
            bool dailyStatus,
            bool dailyAllRecords)
        {
            if (WhoToEmail != "")
            {
                string subject = "";
                string body;
                string bgColor = "#ffffff";
                string statusText = "Info";
                string recordString = "";

                // are we sending out a daily status log report or a single log report
                if (dailyAllRecords == false)
                {
                    if (dailyStatus == true)
                        subject = "Daily status log report - " + SystemName + " - " + SystemGuid;
                    else
                        subject = "Single log report - " + SystemName + " - " + SystemGuid;

                    // set the status to the lowest status
                    GeneralLoggerStatus status = GeneralLoggerStatus.None;

                    // find the record with the highest status
                    foreach (GeneralLoggerRecord generalLoggerRecord in generalLoggerRecords)
                    {
                        if (generalLoggerRecord.GeneralLoggerStatus > status)
                            status = generalLoggerRecord.GeneralLoggerStatus;
                    }

                    // set the highest status that was seen in the records
                    switch (status)
                    {
                        case GeneralLoggerStatus.None:
                            bgColor = "#7f7f7f";
                            statusText = "None";
                            break;
                        case GeneralLoggerStatus.Debug:
                            bgColor = "#00ff00";
                            statusText = "Debug";
                            break;
                        case GeneralLoggerStatus.Info:
                            bgColor = "#00ff00";
                            statusText = "Info";
                            break;
                        case GeneralLoggerStatus.Warn:
                            bgColor = "#ffff00";
                            statusText = "Warn";
                            break;
                        case GeneralLoggerStatus.Fail:
                            bgColor = "#ff0000";
                            statusText = "Fail";
                            break;
                    }

                    body = "<html>\n<head>\n<meta http-equiv=\"content-type\" content=\"text/html; charset=ISO-8859-1\">";
                    body += "</head>\n<body bgcolor=\"#FFFFFF\" text=\"#000000\">\n";
                    // see if this contains only one record
                    if (generalLoggerRecords.Count == 1)
                        // set the title to this one record
                        body += generalLoggerRecords[0].Title;
                    body += ":<br>\n<table cellpadding=\"2\" cellspacing=\"2\" border=\"1\" height=\"33\"\nwidth=\"417\">\n<tbody>\n<tr>";
                    body += "<td align=\"center\" bgcolor=\"";
                    body += bgColor;
                    body += "\" valign=\"top\"><big><big><big><big><big><b>";
                    body += statusText;
                    body += "</b><b><br></b></big></big></big></big></big></td>\n</tr>\n</tbody>\n</table>\n<br>\n</body>\n</html>";
                }
                else
                {
                    subject = "Daily all logs report - " + SystemName + " - " + SystemGuid;
                    body = "";
                }

                // find the records
                foreach (GeneralLoggerRecord generalLoggerRecord in generalLoggerRecords)
                {
                    // add each record that needs to be sent
                    recordString += generalLoggerRecord.ToString();
                }

                MemoryStream attachmentStream = new MemoryStream();
                byte[] byteArray = System.Text.Encoding.UTF8.GetBytes(recordString);
                attachmentStream.Write(byteArray, 0, byteArray.Length);
                attachmentStream.Seek(0, SeekOrigin.Begin);

                EmailController.SendEmailAsync(
                    WhoToEmail,
                    subject,
                    true,
                    body,
                    "GeneralLogPart.csv",
                    attachmentStream);
            }
        }

        /// <summary>
        /// This function does a binary search through a StreamReader to find the timeToFind time value.
        /// It does this search using O(log n).
        /// </summary>
        /// <param name="timeToFind">The time to look for in the file.</param>
        /// <param name="sr">The StreamReader that is connected to the file to search in.</param>
        /// <returns>Returns the position of where the record was found in the file</returns>
        private long BinarySearch(
            DateTime timeToFind,
            StreamReader sr)
        {
            long beginPosition = 0;
            long endPosition = 0;
            long halfPosition = 0;
            long atPosition = 0;
            long lastAtPosition = 0;
            bool stop = false;
            DateTime? dateTime = null;

            // record the end position of the file
            sr.BaseStream.Seek(0, SeekOrigin.End);
            endPosition = sr.BaseStream.Position;

            // do this until we are told to stop
            while (stop == false)
            {
                // find a position that is half way
                halfPosition = (endPosition - beginPosition) / 2 + beginPosition;

                // back up to the nearest \n
                sr.SetPosition(halfPosition);
                int b;
                int index = 0;
                while ((b = sr.Peek()) != '\n')
                {
                    // back up one byte
                    index++;
                    // see if we have backed up to the beginning of the file
                    if (halfPosition - index < 0)
                        // break out of the loop if this happens
                        break;
                    // set the stream reader to the new position
                    sr.SetPosition(halfPosition - index);
                }
                // set the stream reader to the beinning of the line that was just found
                sr.SetPosition(halfPosition - index + 1);

                // see if we have used the same position twice
                atPosition = sr.GetPosition();
                if (lastAtPosition == atPosition)
                    // we have made it to the same position twice so stop
                    stop = true;
                else
                    // record the last position
                    lastAtPosition = atPosition;

                // read the line
                string line = sr.ReadLine();
                // parse the date only in this file
                dateTime = ParseDate(line);
                // did we parse the date ok?
                if (dateTime != null)
                {
                    // do we have to go down on the end position
                    if (timeToFind < dateTime)
                        endPosition = halfPosition;
                    // do we have to go up on the begin position
                    else if (timeToFind > dateTime)
                        beginPosition = halfPosition;
                    else
                        // if the timeToFind is equal to the dateTime then stop
                        stop = true;
                }
                else
                    // an invalid date was found
                    // The file is invalid or corrupt.  So for now just stop.
                    stop = true;
            }
            // return the position
            return atPosition;
        }

        /// <summary>
        /// Parse one line and return the date
        /// </summary>
        /// <param name="line">The line to parse</param>
        /// <returns>The date calculated on the line or null.</returns>
        private DateTime? ParseDate(
            string line)
        {
            DateTime? ret = null;
            DateTime recordTime = DateTime.UtcNow;

            string[] tokens = line.Split(',');
            // keeps track of the parsing of the record to see if this is a good record
            bool goodRecord = true;

            // should be at least 1 tokens
            if (tokens.Length >= 1)
            {
                if (DateTime.TryParse(tokens[0], null, DateTimeStyles.RoundtripKind, out recordTime) == false)
                {
                    if (DateTime.TryParse(tokens[1], null, DateTimeStyles.RoundtripKind, out recordTime) == false)
                        goodRecord = false;
                }
            }
            else
                goodRecord = false;
            if (goodRecord == true)
                return recordTime;
            else
                return null;
        }

        /// <summary>
        /// Parse one line and if it is a good record, return the record
        /// </summary>
        /// <param name="line">The line to parse.</param>
        /// <returns>
        /// Returns a GeneralLoggerRecord that contains the data on the line.  
        /// Or null if the line could not be parsed.
        /// </returns>
        private GeneralLoggerRecord ParseLine(
            string line)
        {
            int recordVersion = 1;
            DateTime recordTime = new DateTime();
            Guid recordSystemGUID = new Guid();
            Guid recordDeviceGUID = new Guid();
            bool recordEmail = false;
            bool recordDaily = false;
            GeneralLoggerStatus recordStatus = GeneralLoggerStatus.None;
            GeneralLoggerType recordType = GeneralLoggerType.Alarm;
            string recordTitle = "";
            string recordInformation = "";

            string[] tokens = line.Split(',');
            // keeps track of the parsing of the record to see if this is a good record
            bool goodRecord = true;
            bool version2OrGreater = false;

            // should be at least 8 tokens
            if (tokens.Length >= 8)
            {
                // Check to see if this is version 1.  Version 2 and on has the version number as the first field.
                if (DateTime.TryParse(tokens[0], null, DateTimeStyles.RoundtripKind, out recordTime) == false)
                {
                    // see if this is version 2 or greater
                    if (int.TryParse(tokens[0], out recordVersion) == true)
                        version2OrGreater = true;
                    else
                        goodRecord = false;
                }
                // test the date
                if (goodRecord == true)
                {
                    if (version2OrGreater == false)
                    {
                        if (bool.TryParse(tokens[1], out recordEmail) == false)
                            goodRecord = false;
                        if (bool.TryParse(tokens[2], out recordDaily) == false)
                            goodRecord = false;
                        if (Enum.TryParse<GeneralLoggerStatus>(tokens[3], out recordStatus) == false)
                            goodRecord = false;
                        if (Enum.TryParse<GeneralLoggerType>(tokens[4], out recordType) == false)
                            goodRecord = false;
                        if (int.TryParse(tokens[5], out recordVersion) == false)
                            goodRecord = false;
                        recordTitle = tokens[6];

                        // add all the rest of the tokens to the recordInformation
                        for (int i = 7; i < tokens.Length; i++)
                        {
                            // determine if a comma needs to be added between the token or this is the last token
                            if (i < (tokens.Length - 1))
                                recordInformation += tokens[i] + ",";
                            else
                                recordInformation += tokens[i];
                        }
                    }
                    else // this is version 2 or greater
                    {
                        if (DateTime.TryParse(tokens[1], null, DateTimeStyles.RoundtripKind, out recordTime) == false)
                            goodRecord = false;
                        if (Guid.TryParse(tokens[2], out recordSystemGUID) == false)
                            goodRecord = false;
                        if (Guid.TryParse(tokens[3], out recordDeviceGUID) == false)
                            goodRecord = false;
                        if (bool.TryParse(tokens[4], out recordEmail) == false)
                            goodRecord = false;
                        if (bool.TryParse(tokens[5], out recordDaily) == false)
                            goodRecord = false;
                        if (Enum.TryParse<GeneralLoggerStatus>(tokens[6], out recordStatus) == false)
                            goodRecord = false;
                        if (Enum.TryParse<GeneralLoggerType>(tokens[7], out recordType) == false)
                            goodRecord = false;
                        recordTitle = tokens[8];

                        // add all the rest of the tokens to the recordInformation
                        for (int i = 9; i < tokens.Length; i++)
                        {
                            // determine if a comma needs to be added between the token or this is the last token
                            if (i < (tokens.Length - 1))
                                recordInformation += tokens[i] + ",";
                            else
                                recordInformation += tokens[i];
                        }
                    }
                }
            }
            else
                goodRecord = false;
            if (goodRecord == true)
            {
                if (recordVersion == 1)
                    return new GeneralLoggerRecordVer1(
                        recordTime,
                        recordEmail,
                        recordDaily,
                        recordStatus,
                        recordType,
                        recordTitle,
                        recordInformation);
                else if(recordVersion == 2)
                    return new GeneralLoggerRecordVer2(
                        recordTime,
                        recordSystemGUID,
                        recordDeviceGUID,
                        recordEmail,
                        recordDaily,
                        recordStatus,
                        recordType,
                        recordTitle,
                        recordInformation);
                else
                    return null;
            }
            else
                return null;
        }

        /// <summary>
        /// Opens a new filestream.
        /// </summary>
        private void OpenFileStream()
        {
            // open the file stream
            lock (_fsLock)
            {
                try
                {
                    _fs = new FileStream(_fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read);
                    _sw = new StreamWriter(_fs);
                    _sr = new StreamReader(_fs);
                    _sw.AutoFlush = true;
                    // find the first entry
                    GetDateOfFirstEntry();
                    // seek to the end of the file
                    _fs.Seek(0, SeekOrigin.End);
                }
                catch
                {
                    // something went wrong.  Indicate that the _fs is not open
                    _fs = null;
                    _sr = null;
                    _sw = null;
                }
            }
        }

        /// <summary>
        /// Close the filestream;
        /// </summary>
        private void CloseFileStream()
        {
            lock (_fsLock)
            {
                // close the current file
                if (_fs != null)
                {
                    _fs.Dispose();
                    _fs = null;
                    _sr = null;
                    _sw = null;
                }
            }
        }

        /// <summary>
        /// Gets the date of the first entry.
        /// This function assumes the _fsLock is already locked.
        /// </summary>
        private void GetDateOfFirstEntry()
        {
            string firstLine = "";

            // seek to the start of the file
            _sr.SetPosition(0);
            // create a stream reader and read the first line
            firstLine = _sr.ReadLine();

            if (firstLine != null)
            {
                // get the date field
                DateTime? testDateTime = null;
                testDateTime = ParseDate(firstLine);
                if (testDateTime != null)
                    // record the date time
                    _dateOfFirstEntry = (DateTime)testDateTime;
                else
                    // the date and time could not be read so make it the oldest date so we spawn a new file
                    _dateOfFirstEntry = new DateTime(0);
            }
            else
                // the first line could not be read this was probable because this is a new file so get the UtcNow.
                _dateOfFirstEntry = DateTime.UtcNow;
        }

        /// <summary>
        /// Check to see if we need to spawn of this file and start a new one.
        /// This function assumes the _fsLock is already locked.
        /// </summary>
        private void CheckForNewFile(DateTime currentTime)
        {
            // do we need to spawn off this file?
            if ((currentTime - _dateOfFirstEntry) > _reapLog)
            {
                // close the current file
                CloseFileStream();

                // get the count of the last file
                string extension = Path.GetExtension(_fileName);
                string fileWithoutExtension = Path.GetFileNameWithoutExtension(_fileName);
                string path = Path.GetDirectoryName(
                    Path.GetFullPath(_fileName));
                int backupNumber = 0;
                int currentBackupNumber;
                List<string> fileList = new List<string>();

                // interate through each backup file to find the highest one
                foreach (string currentFile in Directory.EnumerateFiles(path, fileWithoutExtension + "_*" + extension))
                {
                    // keep a list of old files so we can delete them later
                    fileList.Add(currentFile);

                    string backupNumberString;
                    // remove the path
                    backupNumberString = Path.GetFileName(currentFile);
                    // remove everything except for the backup number
                    backupNumberString = backupNumberString.Replace(fileWithoutExtension + "_", "");
                    backupNumberString = backupNumberString.Replace(extension, "");
                    // get the backup number
                    if (int.TryParse(backupNumberString, out currentBackupNumber))
                    {
                        // find the highest backup number
                        if (currentBackupNumber > backupNumber)
                            backupNumber = currentBackupNumber;
                    }
                }
                backupNumber++;

                // move the present file into a backup file
                string toFileName = 
                    Path.Combine(path, fileWithoutExtension + "_" + backupNumber + extension);
                File.Move(_fileName, toFileName);
                fileList.Add(toFileName);

                // delete the old files
                if (fileList.Count > _backupsToKeep)
                {
                    for (int i = 0; i < fileList.Count - _backupsToKeep; i++)
                    {
                        string fileToRemove = fileList[i];
                        // We do a try catch here because this file could be open for reading during a search
                        // In that case we will skip it and delete it the next time through here.
                        try
                        {
                            File.Delete(fileToRemove);
                        }
                        catch
                        {
                        }
                    }
                }

                // open a new file stream
                OpenFileStream();
            }
        }

        /// <summary>
        /// Gets or sets the SystemName.  This will be used to report the system name when an email is sent.
        /// Since mulitple threads access this, a lock mechanism is used.
        /// </summary>
        public string SystemName
        {
            get
            {
                string temp;
                lock (_systemName)
                    temp = _systemName;
                return temp; 
            }
            set 
            {
                lock (_systemName)
                    _systemName = value; 
            }
        }

        /// <summary>
        /// Get or set the SystemGuid.  This wil be used to report the system name when an email is sent.
        /// Since mulitple threads access this, a lock mechanism is used.
        /// </summary>
        public Guid SystemGuid
        {
            get 
            {
                Guid temp;
                lock (_systemGuidLock)
                    temp = _systemGuid;
                return temp; 
            }
            set
            {
                lock (_systemGuidLock)
                    _systemGuid = value; 
            }
        }

        /// <summary>
        /// Gets or sets who to email.  This will be the email address of the person who should get an email when the log requires an email.
        /// Since mulitple threads access this, a lock mechanism is used.
        /// </summary>
        public string WhoToEmail
        {
            get
            {
                string temp;
                lock (_whoToEmail)
                    temp = _whoToEmail;
                return temp; 
            }
            set 
            {
                lock (_whoToEmail)
                    _whoToEmail = value; 
            }
        }

        /// <summary>
        /// This class is used to store a General Logger record into a file.
        /// </summary>
        public abstract class GeneralLoggerRecord
        {
            /// <summary>
            /// The version of this General Logger record.
            /// </summary>
            public int Version
            {
                get { return _version; }
                set { _version = value; }
            }

            /// <summary>
            /// The time the record was made.
            /// </summary>
            public DateTime Time
            {
                get { return _time; }
                set { _time = value; }
            }

            public Guid SystemGUID
            {
                get { return _systemGUID; }
                set { _systemGUID = value; }
            }

            public Guid DeviceGUID
            {
                get { return _deviceGUID; }
                set { _deviceGUID = value; }
            }

            /// <summary>
            /// If true, then an email should be sent when this entry is logged.
            /// </summary>
            public bool Email
            {
                get { return _email; }
                set { _email = value; }
            }

            /// <summary>
            /// If true, then this record is sent in the daily status email.
            /// </summary>
            public bool Daily
            {
                get { return _daily; }
                set { _daily = value; }
            }

            /// <summary>
            /// The status of why the record was made.
            /// </summary>
            internal GeneralLoggerStatus GeneralLoggerStatus
            {
                get { return _generalLoggerStatus; }
                set { _generalLoggerStatus = value; }
            }

            /// <summary>
            /// The type of General Logger record.
            /// </summary>
            internal GeneralLoggerType GeneralLoggerType
            {
                get { return _generalLoggerType; }
                set { _generalLoggerType = value; }
            }

            public string Title
            {
                get { return _title; }
                set { _title = value; }
            }

            /// <summary>
            /// The additional information that applies to this record type.
            /// </summary>
            public string Information
            {
                get { return _information; }
                set { _information = value; }
            }

            int _version;
            DateTime _time;
            Guid _systemGUID;
            Guid _deviceGUID;
            bool _email;
            bool _daily;
            GeneralLoggerStatus _generalLoggerStatus;
            GeneralLoggerType _generalLoggerType;
            string _title;
            string _information;
        }

        /// <summary>
        /// This class is used to store a General Logger record into a file.
        /// This defines how Version 1 of the 
        /// </summary>
        public class GeneralLoggerRecordVer1 : GeneralLoggerRecord
        {
            public GeneralLoggerRecordVer1(
                DateTime time,
                bool email,
                bool daily,
                GeneralLoggerStatus generalLoggerStatus,
                GeneralLoggerType generalLoggerType,
                string title,
                string information)
            {
                Version = 1;
                Time = time;
                Email = email;
                Daily = daily;
                GeneralLoggerStatus = generalLoggerStatus;
                GeneralLoggerType = generalLoggerType;
                Title = title;
                Information = information;
            }

            public override string ToString()
            {
                return Time.ToString("yyyy-MM-ddTHH:mm:ss.fffZ") + "," +
                    Email + "," +
                    Daily + "," +
                    Enum.GetName(typeof(GeneralLoggerStatus), GeneralLoggerStatus) + "," +
                    Enum.GetName(typeof(GeneralLoggerType), GeneralLoggerType) + "," +
                    Version.ToString() + "," +
                    Title + "," +
                    Information + "\r\n";
            }
        }

        /// <summary>
        /// This class is used to store a General Logger record into a file.
        /// This defines how Version 2 of the 
        /// </summary>
        public class GeneralLoggerRecordVer2 : GeneralLoggerRecord
        {
            public GeneralLoggerRecordVer2(
                DateTime time,
                Guid systemGUID,
                Guid deviceGUID,
                bool email,
                bool daily,
                GeneralLoggerStatus generalLoggerStatus,
                GeneralLoggerType generalLoggerType,
                string title,
                string information)
            {
                Version = 2;
                Time = time;
                SystemGUID = systemGUID;
                DeviceGUID = deviceGUID;
                Email = email;
                Daily = daily;
                GeneralLoggerStatus = generalLoggerStatus;
                GeneralLoggerType = generalLoggerType;
                Title = title;
                Information = information;
            }

            public override string ToString()
            {
                return
                    Version.ToString() + "," +
                    Time.ToString("yyyy-MM-ddTHH:mm:ss.fffZ") + "," +
                    SystemGUID + "," +
                    DeviceGUID + "," +
                    Email + "," +
                    Daily + "," +
                    Enum.GetName(typeof(GeneralLoggerStatus), GeneralLoggerStatus) + "," +
                    Enum.GetName(typeof(GeneralLoggerType), GeneralLoggerType) + "," +
                    Title + "," +
                    Information + "\r\n";
            }
        }

        /// <summary>
        /// The status of the log record.
        /// </summary>
        public enum GeneralLoggerStatus
        {
            None,
            Debug,
            Info,
            Warn,
            Fail
        }

        /// <summary>
        /// The type of log record.
        /// </summary>
        public enum GeneralLoggerType
        {
            Alarm,
            NVR,
            Network,
            UserLogin,
            Version,
            NTP
        }

        // Flag: Has Dispose already been called? 
        private bool _disposed = false;

        /// <summary>
        /// The scheduler is used to schedule jobs.
        /// </summary>
        private IScheduler _scheduler;

        /// <summary>
        /// This is used to lock the filestream so that multiple threads can use the file stream.
        /// </summary>
        private object _fsLock = new object();

        /// <summary>
        /// The FileStream that is used to manipulate the file.
        /// Since the scheduler can come in and remove old records, this must be locked by the _fsLock.
        /// </summary>
        private FileStream _fs = null;

        /// <summary>
        /// The StreamWriter that is used to manipulate the file.
        /// Since the scheduler can come in and remove old records, this must be locked by the _fslock.
        /// </summary>
        private StreamWriter _sw = null;

        /// <summary>
        /// The StreamReader that is used to manipulate the file.
        /// Since the scheduler can come in and remove old records, this must be locked by the _fslock.
        /// </summary>
        private StreamReader _sr = null;

        /// <summary>
        /// The name of the system.
        /// </summary>
        private string _systemName = "";

        /// <summary>
        /// The name of the System Guid.
        /// </summary>
        private Guid _systemGuid = Guid.NewGuid();

        /// <summary>
        /// This is used to lock the SystemGuid whenever it is accessed.
        /// </summary>
        private object _systemGuidLock = new object();

        /// <summary>
        /// The name of the file that is used to store the log information.
        /// </summary>
        private string _fileName = "";

        /// <summary>
        /// The email address of who should be emailed when an entry is logged.
        /// </summary>
        private string _whoToEmail = "";

        /// <summary>
        /// The number of backup files to keep.
        /// </summary>
        private int _backupsToKeep;

        /// <summary>
        /// The amount of time in days of how long to keep data in the log.
        /// </summary>
        private TimeSpan _reapLog;

        /// <summary>
        /// The date of the first entry in the log.
        /// </summary>
        private DateTime _dateOfFirstEntry;
    }
}
