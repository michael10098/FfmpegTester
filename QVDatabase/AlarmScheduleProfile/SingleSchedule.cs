using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase.AlarmScheduleProfile
{
    [Serializable]
    public class SingleSchedule : AlarmSchedule
    {
        /// <summary>
        /// Create an empty SingleSchedule.
        /// </summary>
        public SingleSchedule() { }

        /// <summary>
        /// Used by the Clone function to return a deep copy of this object.
        /// </summary>
        /// <param name="other">The object that is being copied.</param>
        protected SingleSchedule(SingleSchedule other)
        {
            this.Name = other.Name;
            this.StartTime = other.StartTime;
            this.EndTime = other.EndTime;
            this.Date = other.Date;
        }

        /// <summary>
        /// The Clone function performs a deep copy of this object.
        /// </summary>
        /// <returns>The deep copy of the object.</returns>
        public override object Clone()
        {
            return new SingleSchedule(this);
        }

        /// <summary>
        /// Create a new Single schedule.
        /// </summary>
        /// <param name="name">The name of the schedule.</param>
        /// <param name="startTime">The start time of day.</param>
        /// <param name="endTime">The end time of day.</param>
        /// <param name="date">The date when this schedule should happen.</param>
        public SingleSchedule(
            string name,
            DateTime startTime,
            DateTime endTime,
            DateTime date)
        {
            this.Name = name;
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.Date = date;
        }

        /// <summary>
        /// Test the date and time to see if it falls on this single schedule.
        /// </summary>
        /// <param name="dateTime">the date and time to test.</param>
        /// <returns></returns>
        public override bool TestDateTime(DateTime dateTime)
        {
            if (IsNightShift())
                return (Date == dateTime.Date && TestNightShiftToday(dateTime)) ||
                       (Date.AddDays(1) == dateTime.Date && TestNightShiftTomorrow(dateTime));
            else
                return Date == dateTime.Date && TestNoNightShift(dateTime);
        }

        /// <summary>
        /// Test the date to see if it falls on this single schedule.
        /// </summary>
        /// <param name="date">The date to test.</param>
        /// <returns></returns>
        public override bool TestDate(DateTime date)
        {
            return Date == date.Date;
        }

        #region Properties
        /// <summary>
        /// The date when this schedule should occur.
        /// </summary>
        public DateTime Date
        {
            get { return _date; }
            set { _date = value; OnPropertyChanged("Date"); }
        }
        #endregion

        /// <summary>
        /// The date when this schedule should occur.
        /// </summary>
        private DateTime _date = DateTime.Today;
    }
}
