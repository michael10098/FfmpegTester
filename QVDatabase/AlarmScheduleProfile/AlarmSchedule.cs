using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using System.ComponentModel;

namespace QVDatabase.AlarmScheduleProfile
{
    /// <summary>
    /// This is the abstract class for an AlarmSchedule.  All of the schedules
    /// are subclassed from this class.
    /// </summary>
    [Serializable]
    public abstract class AlarmSchedule : INotifyPropertyChanged, ICloneable
    {
        /// <summary>
        /// This event occurs whenever any of the properties in the
        /// AlarmSchedule have changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// The Clone function performs a deep copy of this object.
        /// </summary>
        /// <returns>The deep copy of the object.</returns>
        public abstract object Clone();

        /// <summary>
        /// This function is called whenevery a property in the AlarmSchedule
        /// has changed.  It activates the PropertyChanged event if this event
        /// is attached.
        /// </summary>
        /// <param name="name"></param>
        protected void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(name));
        }
        
        /// <summary>
        /// Tests to see if this date and time are inside of the schedule.
        /// </summary>
        /// <param name="dateTime">The DateTime to test.</param>
        /// <returns></returns>
        public abstract bool TestDateTime(DateTime dateTime);

        /// <summary>
        /// Tests the date only to see if it falls inside of the schedule.
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public abstract bool TestDate(DateTime date);

        /// <summary>
        /// Test this time.  The time being tested is not part of a night shift.
        /// </summary>
        /// <param name="dateTime">The date and time to test.</param>
        /// <returns>True if this time is in the range.</returns>
        public bool TestNoNightShift(DateTime dateTime)
        {
            return dateTime.TimeOfDay >= StartTime.TimeOfDay && dateTime.TimeOfDay < EndTime.TimeOfDay;
        }

        /// <summary>
        /// Test this time.  The time being tested is part of a night shift and is for today.
        /// </summary>
        /// <param name="dateTime">The date and time to test.</param>
        /// <returns>True if this time is in the range.</returns>
        public bool TestNightShiftToday(DateTime dateTime)
        {
            return (dateTime.TimeOfDay >= StartTime.TimeOfDay && dateTime.TimeOfDay < DateTime.MaxValue.TimeOfDay);
        }

        /// <summary>
        /// Test this time.  The time being tested is part of the day shift and is for today.
        /// </summary>
        /// <param name="dateTime">The date and time to test.</param>
        /// <returns>True if this time is in the range.</returns>
        public bool TestNightShiftTomorrow(DateTime dateTime)
        {
            return (dateTime.TimeOfDay < EndTime.TimeOfDay);
        }

        /// <summary>
        /// Returns true if the time range goes into the next day.  This would indicate that we are a night shift.
        /// </summary>
        /// <returns>True if this time is a night shift.</returns>
        public bool IsNightShift()
        {
            return StartTime.TimeOfDay.Ticks > EndTime.TimeOfDay.Ticks;
        }

        /// <summary>
        /// Return the name of this.
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return _name;
        }

        #region Properties
        /// <summary>
        /// The name of the schedule.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged("Name"); }
        }

        /// <summary>
        /// The time of the day that we should start.
        /// </summary>
        public DateTime StartTime
        {
            get { return _startTime; }
            set { _startTime = value; OnPropertyChanged("StartTime"); }
        }

        /// <summary>
        /// The time of day that we should end.
        /// </summary>
        public DateTime EndTime
        {
            get { return _endTime; }
            set { _endTime = value; OnPropertyChanged("EndTime"); }
        }
        #endregion

        /// <summary>
        /// The name of this AlarmSchedule.
        /// </summary>
        private string _name;

        /// <summary>
        /// The start time.
        /// </summary>
        private DateTime _startTime = new DateTime(552877920000000000);

        /// <summary>
        /// The end time.
        /// </summary>
        private DateTime _endTime = new DateTime(552877920000000000);
    }
}
