using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SharedObjects
{
    /// <summary>
    /// These InterviewRoomSerializable structures are passed between the VMS and the Detect appliance.
    /// </summary>
    public class InterviewRoomSerializable
    {
        /// <summary>
        /// Keeps track of all the interviews that are conducted on all the machines.
        /// </summary>
        [Serializable]
        public class InterviewAllMachineStatus
        {
            /// <summary>
            /// This is a list of the interview machines.
            /// </summary>
            public List<InterviewMachineStatus> InterviewMachineList
            {
                get { return _interviewMachineList; }
                set { _interviewMachineList = value; }
            }

            private List<InterviewMachineStatus> _interviewMachineList =
                new List<InterviewMachineStatus>();
        }

        /// <summary>
        /// Keeps track of all the interviews that are conducted on a machine.
        /// </summary>
        [Serializable]
        public class InterviewMachineStatus
        {
            public InterviewMachineStatus(
                Guid machineGuid,
                string interviewUserName)
            {
                _machineGuid = machineGuid;
                _interviewUserName = interviewUserName;
            }

            public Guid MachineGuid
            {
                get { return _machineGuid; }
                set { _machineGuid = value; }
            }

            /// <summary>
            /// This is the user that is doing the interview.
            /// </summary>
            public string InterviewUserName
            {
                get { return _interviewUserName; }
                set { _interviewUserName = value; }
            }

            /// <summary>
            /// This is the list of interview rooms
            /// </summary>
            public List<InterviewRoomStatus> InterviewRoomList
            {
                get { return _interviewRoomList; }
                set { _interviewRoomList = value; }
            }

            private Guid _machineGuid;
            private string _interviewUserName;

            private List<InterviewRoomStatus> _interviewRoomList =
                new List<InterviewRoomStatus>();
        }

        /// <summary>
        /// Keeps track of one interview room.
        /// </summary>
        [Serializable]
        public class InterviewRoomStatus
        {
            public InterviewRoomStatus(
                bool inProgress,
                string interviewSiteName,
                string interviewName,
                string interviewFolderName,
                DateTime? startTime,
                DateTime? endTime,
                int alarmNoteChangeCount)
            {
                _inProgress = inProgress;
                _interviewSiteName = interviewSiteName;
                _interviewName = interviewName;
                _interviewFolderName = interviewFolderName;
                _startTime = startTime;
                _endTime = endTime;
                _alarmNoteChangeCount = alarmNoteChangeCount;
            }

            /// <summary>
            /// This value is true if the interview is in progress in this interview room.
            /// </summary>
            public bool InProgress
            {
                get { return _inProgress; }
                set { _inProgress = value; }
            }

            /// <summary>
            /// This is the site that the interview is happening in.
            /// </summary>
            public string InterviewSiteName
            {
                get { return _interviewSiteName; }
                set { _interviewSiteName = value; }
            }

            /// <summary>
            /// This is the name of the interview that was assigned by the user.
            /// </summary>
            public string InterviewName
            {
                get { return _interviewName; }
                set { _interviewName = value; }
            }

            /// <summary>
            /// This is the name of the folder that will be used to save the interview.
            /// </summary>
            public string InterviewFolderName
            {
                get { return _interviewFolderName; }
                set { _interviewFolderName = value; }
            }

            public DateTime? StartTime
            {
                get { return _startTime; }
                set { _startTime = value; }
            }

            public DateTime? EndTime
            {
                get { return _endTime; }
                set { _endTime = value; }
            }

            public int AlarmNoteChangeCount
            {
                get { return _alarmNoteChangeCount; }
                set { _alarmNoteChangeCount = value; }
            }

            private bool _inProgress;
            private string _interviewSiteName;
            private string _interviewName;
            private string _interviewFolderName;
            private DateTime? _startTime = null;
            private DateTime? _endTime = null;
            private int _alarmNoteChangeCount = 0;
        }

        /// <summary>
        /// Keeps track of the in progress status of one interview room.
        /// </summary>
        [Serializable]
        public class InterviewRoomStatusChange
        {
            public InterviewRoomStatusChange(
                InterviewRoomStatus interviewRoomStatus)
            {
                _interviewRoomStatus = interviewRoomStatus;
            }

            /// <summary>
            /// This is the the interview room that is changing its in progress state.
            /// </summary>
            public InterviewRoomStatus InterviewRoomStatus
            {
                get { return _interviewRoomStatus; }
                set { _interviewRoomStatus = value; }
            }
            
            private InterviewRoomStatus _interviewRoomStatus;
        }
    }
}
