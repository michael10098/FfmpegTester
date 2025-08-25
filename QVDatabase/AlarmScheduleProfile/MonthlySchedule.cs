using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase.AlarmScheduleProfile
{
    [Serializable]
    public class MonthlySchedule : RepeatingSchedule
    {
        /// <summary>
        /// Create an empty MonthlySchedule.
        /// </summary>
        public MonthlySchedule() { }

        /// <summary>
        /// Used by the Clone function to return a deep copy of this object.
        /// </summary>
        /// <param name="other">The object that is being copied.</param>
        protected MonthlySchedule(MonthlySchedule other)
        {
            this.Name = other.Name;
            this.StartTime = other.StartTime;
            this.EndTime = other.EndTime;
            this.SchedulingRange = (Period)other.SchedulingRange.Clone();
            this.DayOfMonth = other.DayOfMonth;
        }

        /// <summary>
        /// The Clone function performs a deep copy of this object.
        /// </summary>
        /// <returns>The deep copy of the object.</returns>
        public override object Clone()
        {
            return new MonthlySchedule(this);
        }

        /// <summary>
        /// Create a new Monthly schedule.
        /// </summary>
        /// <param name="name">The name of the schedule.</param>
        /// <param name="startTime">The start time of day.</param>
        /// <param name="endTime">The end time of day.</param>
        /// <param name="schedulingRange">The dates the schedule should be active.</param>
        /// <param name="dayOfMonth">The day of the month to activate this schedule.</param>
        public MonthlySchedule(
            string name,
            DateTime startTime,
            DateTime endTime,
            Period schedulingRange,
            int dayOfMonth)
        {
            this.Name = name;
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.SchedulingRange = schedulingRange;
            this.DayOfMonth = dayOfMonth;
        }

        /// <summary>
        /// Test the date and time to see if it falls on this monthly schedule.
        /// </summary>
        /// <param name="dateTime">the date and time to test.</param>
        /// <returns></returns>
        public override bool TestDateTime(DateTime dateTime)
        {
            if (IsNightShift())
            {
                return (IsOnCorrectDate(dateTime) && DateTimeIsInPeriod(dateTime) && TestNightShiftToday(dateTime)) ||
                       (IsOnCorrectDate(dateTime.AddDays(-1)) && DateTimeIsInPeriod(dateTime) && TestNightShiftTomorrow(dateTime));
            }
            else
                return IsOnCorrectDate(dateTime) && DateTimeIsInPeriod(dateTime) && TestNoNightShift(dateTime);
        }

        /// <summary>
        /// Test the date to see if it falls on this monthly schedule.
        /// </summary>
        /// <param name="date">The date to test.</param>
        /// <returns></returns>
        public override bool TestDate(DateTime date)
        {
            return IsOnCorrectDate(date) && DateTimeIsInPeriod(date);
        }

        /// <summary>
        /// Check a date to see if it falls on the day of the month.
        /// If the date.Day is greater than the end of the month and
        /// it is the last day in the month, then the schedule will occur.
        /// </summary>
        /// <param name="date">The date to test.</param>
        /// <returns></returns>
        private bool IsOnCorrectDate(DateTime date)
        {
            if (date.Day == DayOfMonth)
                return true;
            else if (date.Day == DateTime.DaysInMonth(date.Year, date.Month)
                              && DayOfMonth > date.Day)
                return true;
            else
                return false;
        }

        #region Properties
        /// <summary>
        /// The day of the month to activate this schedule.
        /// </summary>
        public int DayOfMonth
        {
            get { return _dayOfMonth; }
            set { _dayOfMonth = value; OnPropertyChanged("DayOfMonth"); }
        }
        #endregion

        /// <summary>
        /// The day of the month to activate this schedule.
        /// </summary>
        private int _dayOfMonth = 1;
    }
}
