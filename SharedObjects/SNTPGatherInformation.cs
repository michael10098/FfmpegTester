using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;

using Quartz;
using Quartz.Impl;
using Quartz.Impl.Triggers;

using QVDatabase;

namespace SharedObjects
{
    /// <summary>
    /// Given a list of NTPServers, this class will schedule itself to poll one of the 
    /// good NTP servers every 15 minutes and set this computer to the time that is given 
    /// by the NTP server.
    /// </summary>
    public class SNTPGatherInformation : IDisposable
    {
        /// <summary>
        /// This event is used to report the results of an SNTP poll.
        /// </summary>
        public EventHandler<SNTPResultEventArg> SNTPResultEvent;

        /// <summary>
        /// Starts the SNTPGatherInformation functionality.  A call to the SetupSNTPMonitor 
        /// function must be made to start polling NTP servers.
        /// </summary>
        /// <param name="scheduler"></param>
        public SNTPGatherInformation(IScheduler scheduler)
        {
            _scheduler = scheduler;

            // setup all the alarms that need to be monitored
            StartSNTPMonitoring();
        }

        /// <summary>
        /// This shuts down the SNMPGatherInformation.
        /// </summary>
        public void Dispose()
        {
            // remove all alarms
            StopSNTPMonitoring();
        }

        /// <summary>
        /// This starts the process of polling the SNTP servers.
        /// </summary>
        /// <param name="nTPServers"></param>
        public void SetupSNTPMonitoring(NTPServers nTPServers)
        {
            // update the NTP Servers that can be used plus force a new look for a good NTP Server to poll
            lock (_nTPDataLock)
            {
                _nTPServers = nTPServers;
                _sNTPInformation.NTPServerToPoll = "";
            }
        }

        /// <summary>
        /// return a copy of all the SNTP information and reset the counters to 0
        /// </summary>
        public SNTPInformation GatherAllLogData()
        {
            SNTPInformation sNTPInformation;

            lock (_nTPDataLock)
            {
                sNTPInformation = new SNTPInformation(_sNTPInformation);
                _sNTPInformation.NTPServerGoodPollCount = 0;
                _sNTPInformation.NTPServerBadPollCount = 0;
            }
            return sNTPInformation;
        }

        private void StartSNTPMonitoring()
        {
            // start the job that calls the SNTP monitor
            // schedule a job to activate the PollSNMPServers event
            string guid = _jobGuid.ToString();
            JobDetailImpl jobDetailPollSNMPServers = new JobDetailImpl("PollSNMPServersJ_" + guid, "SNTPHandler", typeof(PollSNMPServersJob));
            // any parameter that needs to be sent to the job.
            jobDetailPollSNMPServers.JobDataMap.Put("SNTPHandler", this);
            // fire every day every 15 minutes
            CronTriggerImpl triggerPollSNMPServers = new CronTriggerImpl("PollSNMPServersT_" + guid, "SNTPHandler", "0 0/15 * * * ?");
            // we should ignore the misfires and try to execute this job again
            triggerPollSNMPServers.MisfireInstruction = Quartz.MisfireInstruction.IgnoreMisfirePolicy;
            _scheduler.ScheduleJob(jobDetailPollSNMPServers, triggerPollSNMPServers);
        }

        private void StopSNTPMonitoring()
        {
            // tell the scheduler to no longer trigger the PollSNMPServers event
            string guid = _jobGuid.ToString();
            TriggerKey triggerKey = new TriggerKey("PollSNMPServersT_" + guid, "SNTPHandler");
            _scheduler.UnscheduleJob(triggerKey);
        }

        private class PollSNMPServersJob : IJob
        {
            public void Execute(IJobExecutionContext context)
            {
                SNTPGatherInformation nTPHandler = context.MergedJobDataMap["SNTPHandler"] as SNTPGatherInformation;
                string results = "";
                bool success = false;

                // start gathering SNTPData here

                // this will contain the SNTP client that was successfully polled.
                SharedObjects.SNTPClient sNTPClientSuccess = null;

                lock (nTPHandler._nTPDataLock)
                {
                    // see if we need to find an NTP server
                    if (nTPHandler._sNTPInformation.NTPServerToPoll == "")
                    {
                        foreach (string nTPServer in nTPHandler._nTPServers.NTPServerList)
                        {
                            SharedObjects.SNTPClient sNTPClient =
                                new SNTPClient(nTPServer);
                            try
                            {
                                sNTPClient.Connect(5000, true);
                                // mark the SNTP client that we were successful in polling
                                sNTPClientSuccess = sNTPClient;
                                // we have a good connection mark that this is the one we will poll
                                nTPHandler._sNTPInformation.NTPServerToPoll = nTPServer;
                                results += nTPServer + " Success, ";
                                // break out of this foreach loop
                                break;
                            }
                            catch (Exception ex) 
                            {
                                results += nTPServer + " Failed " + ex.Message + ", ";
                            }
                        }
                    }
                    else
                    {
                        SharedObjects.SNTPClient sNTPClient =
                            new SNTPClient(nTPHandler._sNTPInformation.NTPServerToPoll);
                        try
                        {
                            // try to connect
                            sNTPClient.Connect(5000, true);
                            // mark the SNTP client that we were successful in polling
                            sNTPClientSuccess = sNTPClient;
                            results += nTPHandler._sNTPInformation.NTPServerToPoll + " SuccessR, ";
                        }
                        catch (Exception ex)
                        {
                            results += nTPHandler._sNTPInformation.NTPServerToPoll + " FailedR " + ex.Message + ", ";
                            // we didn't have a successful connect.  So try all the SNTP servers again
                            nTPHandler._sNTPInformation.NTPServerToPoll = "";
                        }
                    }

                    // see if we were successful in polling the NTP server
                    if (sNTPClientSuccess != null)
                    {
                        success = true;
                        nTPHandler._sNTPInformation.NTPServerGoodPollCount++;
                    }
                    else
                    {
                        success = false;
                        nTPHandler._sNTPInformation.NTPServerBadPollCount++;
                    }

                    if (nTPHandler.SNTPResultEvent != null)
                    {
                        // raise an event to indicate the results of this SNTP server poll
                        EventHandler<SNTPResultEventArg> temp = nTPHandler.SNTPResultEvent;
                        nTPHandler.SNTPResultEvent.BeginInvoke(
                            nTPHandler, 
                            new SNTPResultEventArg(success, nTPHandler._sNTPInformation.NTPServerToPoll, results), 
                            nTPHandler.CallbackSNTPResultEvent, 
                            temp);
                    }
                }
            }
        }

        private void CallbackSNTPResultEvent(IAsyncResult result)
        {
            EventHandler<SNTPResultEventArg> temp =
                result.AsyncState as EventHandler<SNTPResultEventArg>;
            temp.EndInvoke(result);
        }

        public class SNTPInformation
        {
            public SNTPInformation() { }

            public SNTPInformation(
                string nTPServerToPoll,
                int nTPServerGoodPollCount,
                int nTPServerBadPollCount)
            {
                _nTPServerToPoll = nTPServerToPoll;
                _nTPServerGoodPollCount = nTPServerGoodPollCount;
                _nTPServerBadPollCount = nTPServerBadPollCount;
            }

            public SNTPInformation(SNTPInformation sNTPInformation)
            {
                _nTPServerToPoll = sNTPInformation._nTPServerToPoll;
                _nTPServerGoodPollCount = sNTPInformation._nTPServerGoodPollCount;
                _nTPServerBadPollCount = sNTPInformation._nTPServerBadPollCount;
            }

            public string NTPServerToPoll
            {
                get { return _nTPServerToPoll; }
                set { _nTPServerToPoll = value; }
            }

            public int NTPServerGoodPollCount
            {
                get { return _nTPServerGoodPollCount; }
                set { _nTPServerGoodPollCount = value; }
            }

            public int NTPServerBadPollCount
            {
                get { return _nTPServerBadPollCount; }
                set { _nTPServerBadPollCount = value; }
            }

            /// <summary>
            /// The NTP server that had a successful poll.
            /// Because this can be used by multiple threads, the _nTPDataLock should be used.
            /// </summary>
            private string _nTPServerToPoll = "";

            /// <summary>
            /// The count of good polls of the NTP server.
            /// Because this can be used by multiple threads, the _nTPDataLock should be used.
            /// </summary>
            private int _nTPServerGoodPollCount = 0;

            /// <summary>
            /// The count of bad polls of the NTP server.
            /// Because this can be used by multiple threads, the _nTPDataLock should be used.
            /// </summary>
            private int _nTPServerBadPollCount = 0;
        }

        /// <summary>
        /// This event arg is used to report back the results of a poll of the NTP servers.
        /// </summary>
        public class SNTPResultEventArg : EventArgs
        {
            /// <summary>
            /// Sets up the SNTPResultEventArg.
            /// </summary>
            /// <param name="results"></param>
            public SNTPResultEventArg(
                bool success,
                string nTPServerToPoll,
                string results)
            {
                Success = success;
                NTPServerToPoll = nTPServerToPoll;
                Results = results;
            }

            public bool Success;
            public string NTPServerToPoll;
            public string Results;
        }

        private IScheduler _scheduler;

        /// <summary>
        /// Use this lock when accessing _nTPServers and _nTPServerToPoll.
        /// </summary>
        private object _nTPDataLock = new object();

        /// <summary>
        /// A list of NTP servers that can be used.
        /// Because this can be used by multiple threads, the _nTPDataLock should be used.
        /// </summary>
        private NTPServers _nTPServers;

        /// <summary>
        /// Information about the status of the SNTP poller.
        /// Because this can be used by multiple threads, the _nTPDataLock should be used.
        /// </summary>
        private SNTPInformation _sNTPInformation = new SNTPInformation();

        Guid _jobGuid = Guid.NewGuid();
    }
}
