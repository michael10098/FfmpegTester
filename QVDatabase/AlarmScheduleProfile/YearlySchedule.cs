using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase.AlarmScheduleProfile
{
    [Serializable]
    public class YearlySchedule : RepeatingSchedule
    {
        /// <summary>
        /// Create an empty YearlySchedule.
        /// </summary>
        public YearlySchedule() { }

        /// <summary>
        /// Used by the Clone function to return a deep copy of this object.
        /// </summary>
        /// <param name="other">The object that is being copied.</param>
        protected YearlySchedule(YearlySchedule other)
        {
            this.Name = other.Name;
            this.StartTime = other.StartTime;
            this.EndTime = other.EndTime;
            this.SchedulingRange = (Period)other.SchedulingRange.Clone();
            this.DayOfMonth = other.DayOfMonth;
            this.Month = other.Month;
        }

        /// <summary>
        /// The Clone function performs a deep copy of this object.
        /// </summary>
        /// <returns>The deep copy of the object.</returns>
        public override object Clone()
        {
            return new YearlySchedule(this);
        }

        /// <summary>
        /// Create a new Yearly schedule.
        /// </summary>
        /// <param name="name">The name of the schedule.</param>
        /// <param name="startTime">The start time of day.</param>
        /// <param name="endTime">The end time of day.</param>
        /// <param name="schedulingRange">The dates the schedule should be active.</param>
        /// <param name="dayOfMonth">The day of month when this schedule occurs.</param>
        /// <param name="month">The month when this schedule occurs.</param>
        public YearlySchedule(
            string name,
            DateTime startTime,
            DateTime endTime,
            Period schedulingRange,
            int dayOfMonth,
            int month)
        {
            this.Name = name;
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.SchedulingRange = schedulingRange;
            this.DayOfMonth = dayOfMonth;
            this.Month = month;
        }

        /// <summary>
        /// Test the date and time to see if it falls on this yearly schedule.
        /// </summary>
        /// <param name="dateTime">the date and time to test.</param>
        /// <returns></returns>
        public override bool TestDateTime(DateTime dateTime)
        {
            if (IsNightShift())
                return (IsOnCorrectDate(dateTime) && DateTimeIsInPeriod(dateTime) && TestNightShiftToday(dateTime)) ||
                       (IsOnCorrectDate(dateTime.AddDays(-1)) && DateTimeIsInPeriod(dateTime) && TestNightShiftTomorrow(dateTime));
            else
                return IsOnCorrectDate(dateTime) && DateTimeIsInPeriod(dateTime) && TestNoNightShift(dateTime);
        }

        /// <summary>
        /// Test the date to see if it falls on this yearly schedule.
        /// </summary>
        /// <param name="date">The date to test.</param>
        /// <returns></returns>
        public override bool TestDate(DateTime date)
        {
            return IsOnCorrectDate(date) && DateTimeIsInPeriod(date);
        }

        /// <summary>
        /// Tests to see if this date occurs on the month and day of month.
        /// </summary>
        /// <param name="date">The date to test.</param>
        /// <returns>True if the date is scheduled.</returns>
        private bool IsOnCorrectDate(DateTime date)
        {
            if (date.Month == Month && date.Day == DayOfMonth)
                return true;
            else
                return false;
        }

        #region Properties
        /// <summary>
        /// The day of the month that this schedule should occur.
        /// </summary>
        public int DayOfMonth
        {
            get { return _dayOfMonth; }
            set { _dayOfMonth = value; OnPropertyChanged("DayOfMonth"); }
        }

        /// <summary>
        /// The month number of the month that this schedule should occur.
        /// </summary>
        public int Month
        {
            get { return _month; }
            set { _month = value; OnPropertyChanged("Month"); }
        }
        #endregion

        /// <summary>
        /// The day of the month that this schedule should occur.
        /// </summary>
        private int _dayOfMonth = 1;

        /// <summary>
        /// The month number of the month that this schedule should occur.
        /// </summary>
        private int _month = 1;
    }
}
