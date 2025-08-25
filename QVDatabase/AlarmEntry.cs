using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Xml.Serialization;

namespace QVDatabase
{
    [Serializable]
    public class AlarmEntry
    {
        public AlarmEntry() { }

        public AlarmEntry(
            AlarmTypeEnum alarmType,
            int alarmPosition,
            int alarmPreset,
            string alarmSoundFile)
        {
            _alarmType = alarmType;
            _alarmPosition = alarmPosition;
            _alarmPreset = alarmPreset;
            _alarmSoundFile = alarmSoundFile;
        }

        public AlarmEntry(
            QVDatabase.AlarmEntry.AlarmTypeEnum alarmType)
        {
            _alarmType = alarmType;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="alarmEntry"></param>
        public AlarmEntry(AlarmEntry alarmEntry)
        {
            _alarmType = alarmEntry._alarmType;
            _alarmPosition = alarmEntry._alarmPosition;
            _alarmPreset = alarmEntry._alarmPreset;
            _alarmSoundFile = alarmEntry._alarmSoundFile;
        }

        public AlarmTypeEnum AlarmType
        {
            get { return _alarmType; }
            set { _alarmType = value; }
        }

        public int AlarmPosition
        {
            get { return _alarmPosition; }
            set { _alarmPosition = value; }
        }

        public int AlarmPreset
        {
            get { return _alarmPreset; }
            set { _alarmPreset = value; }
        }

        public string AlarmSoundFile
        {
            get { return _alarmSoundFile; }
            set { _alarmSoundFile = value; }
        }

        #region Private
        /// <summary>
        /// This is the type of alarm this alarm entry corresponds to.
        /// </summary>
        private AlarmTypeEnum _alarmType = AlarmTypeEnum.AlarmTypeMotionAnalytic1;

        /// <summary>
        /// This is the position in the alarm window where this camera should show up if an alarm occurs.
        /// </summary>
        private int _alarmPosition = -1;

        /// <summary>
        /// This is the preset that the camera should be positioned to when an alarm occurs.
        /// </summary>
        private int _alarmPreset = -1;

        /// <summary>
        /// This is the sound file that should be played when an alarm occurs on this camera.
        /// </summary>
        private string _alarmSoundFile = "";
        #endregion

        /// <summary>
        /// Alarm types.
        /// </summary>
        public enum AlarmTypeEnum
        {
            /// <summary>
            /// This is an Event type of alarm that is based on the cameras analytics.
            /// </summary>
            [Description("Unknown")]
            AlarmTypeUnknown,
            [Description("Motion analytic 1")]
            AlarmTypeMotionAnalytic1,
            [Description("Motion analytic 2")]
            AlarmTypeMotionAnalytic2,
            [Description("Motion analytic 3")]
            AlarmTypeMotionAnalytic3,
            [Description("Motion analytic 4")]
            AlarmTypeMotionAnalytic4,
            [Description("Motion analytic 5")]
            AlarmTypeMotionAnalytic5,
            [Description("BIO analytic 1")]
            AlarmTypeBioAnalytic1,
            [Description("BIO analytic 2")]
            AlarmTypeBioAnalytic2,
            [Description("BIO analytic 3")]
            AlarmTypeBioAnalytic3,
            [Description("BIO analytic 4")]
            AlarmTypeBioAnalytic4,
            [Description("BIO analytic 5")]
            AlarmTypeBioAnalytic5,
            [Description("Virtual tripwire analytic 1")]
            AlarmTypeVirtualTripwireAnalytic1,
            [Description("Virtual tripwire analytic 2")]
            AlarmTypeVirtualTripwireAnalytic2,
            [Description("Virtual tripwire analytic 3")]
            AlarmTypeVirtualTripwireAnalytic3,
            [Description("Virtual tripwire analytic 4")]
            AlarmTypeVirtualTripwireAnalytic4,
            [Description("Virtual tripwire analytic 5")]
            AlarmTypeVirtualTripwireAnalytic5,
            [Description("Tampering detected 1")]
            AlarmTypeTamperingDetected1,
            [Description("Tampering detected 2")]
            AlarmTypeTamperingDetected2,
            [Description("Tampering detected 3")]
            AlarmTypeTamperingDetected3,
            [Description("Tampering detected 4")]
            AlarmTypeTamperingDetected4,
            [Description("Tampering detected 5")]
            AlarmTypeTamperingDetected5,
            /// <summary>
            /// This is a Maintenance type of alarm that is produced from any other type of alarm.
            /// </summary>
            [Description("Other 1")]
            AlarmTypeOther1,
            [Description("Other 2")]
            AlarmTypeOther2,
            [Description("Other 3")]
            AlarmTypeOther3,
            [Description("Other 4")]
            AlarmTypeOther4,
            [Description("Other 5")]
            AlarmTypeOther5,
            [Description("Other 6")]
            AlarmTypeOther6,
            [Description("Other 7")]
            AlarmTypeOther7,
            /// <summary>
            /// This is an alarm type that is a bookmark
            /// </summary>
            [Description("Bookmark")]
            AlarmTypeBookmark,
            /// <summary>
            /// This is a Maintenance type of alarm that encompassas all the maintenance type alarms.
            /// </summary>
            [Description("Maintenance")]
            AlarmTypeMaintenance,
            /// <summary>
            /// This is a special type of alarm that designates a note on the timeline.
            /// </summary>
            [Description("Note")]
            AlarmNote
        }

        public enum AlarmMaintenanceTypeEnum
        {
            /// <summary>
            /// This is not a maintenance alarm
            /// </summary>
            [Description("Alarm maintenance none")]
            AlarmMaintenanceNone,
            /// <summary>
            /// This camera came offline.
            /// </summary>
            [Description("Alarm maintenance camera came offline")]
            AlarmMaintenanceCameraCameOffline,
            /// <summary>
            /// The camera came online.
            /// </summary>
            [Description("Alarm maintenance camera camer online")]
            AlarmMaintenanceCameraCameOnline,
            /// <summary>
            /// The camera possibly came offline.
            /// </summary>
            [Description("Alarm maintenance camera possibly came offline")]
            AlarmMaintenanceCameraPossibilyCameOffline,
            /// <summary>
            /// The video stream started.
            /// </summary>
            [Description("Alarm maintenance video stream started")]
            AlarmMaintenanceVideoStreamStarted,
            /// <summary>
            /// The video stream stopped.
            /// </summary>
            [Description("Alarm maintenance video stream stopped")]
            AlarmMaintenanceVideoStreamStopped
        }
    }
}
