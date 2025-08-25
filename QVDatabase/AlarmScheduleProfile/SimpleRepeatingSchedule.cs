using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase.AlarmScheduleProfile
{
    [Serializable]
    public class SimpleRepeatingSchedule : RepeatingSchedule
    {
        /// <summary>
        /// Create an empty SimpleRepeatingSchedule.
        /// </summary>
        public SimpleRepeatingSchedule() { }

        /// <summary>
        /// Used by the Clone function to return a deep copy of this object.
        /// </summary>
        /// <param name="other">The object that is being copied.</param>
        protected SimpleRepeatingSchedule(SimpleRepeatingSchedule other)
        {
            this.Name = other.Name;
            this.StartTime = other.StartTime;
            this.EndTime = other.EndTime;
            this.SchedulingRange = (Period)other.SchedulingRange.Clone();
            this.DaysBetween = other.DaysBetween;
        }

        /// <summary>
        /// The Clone function performs a deep copy of this object.
        /// </summary>
        /// <returns>The deep copy of the object.</returns>
        public override object Clone()
        {
            return new SimpleRepeatingSchedule(this);
        }

        /// <summary>
        /// Create a new SimpleRepeatingSchedule.
        /// </summary>
        /// <param name="name">The name of the schedule.</param>
        /// <param name="startTime">The start time of day.</param>
        /// <param name="endTime">The end time of day.</param>
        /// <param name="schedulingRange">The dates the schedule should be active.</param>
        /// <param name="daysBetween">
        /// The number of days before the next occurance of this schedule.
        /// The parameter startTime controlls the first day in the occurrance.
        /// </param>
        public SimpleRepeatingSchedule(
            string name,
            DateTime startTime,
            DateTime endTime,
            Period schedulingRange,
            int daysBetween)
        {
            this.Name = name;
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.SchedulingRange = schedulingRange;
            this.DaysBetween = daysBetween;
        }

        /// <summary>
        /// Test the date and time to see if hits the repeating schedule.
        /// </summary>
        /// <param name="dateTime">The Date and time to test.</param>
        /// <returns></returns>
        public override bool TestDateTime(DateTime dateTime)
        {
            if (IsNightShift())
                return (DateIsValidForSchedule(dateTime) && DateTimeIsInPeriod(dateTime) && TestNightShiftToday(dateTime)) ||
                       (DateIsValidForSchedule(dateTime.AddDays(-1)) && DateTimeIsInPeriod(dateTime) && TestNightShiftTomorrow(dateTime));
            else
                return DateIsValidForSchedule(dateTime) && DateTimeIsInPeriod(dateTime) && TestNoNightShift(dateTime);
        }

        /// <summary>
        /// Test the date to see if it hits the repeating schedule.
        /// </summary>
        /// <param name="date">The date to test.</param>
        /// <returns></returns>
        public override bool TestDate(DateTime date)
        {
            return DateIsValidForSchedule(date) && DateIsInPeriod(date);
        }

        /// <summary>
        /// Check to see if this date is valid for this schedule.
        /// </summary>
        /// <param name="date">The date to check.</param>
        /// <returns>True if the date is valid.</returns>
        private bool DateIsValidForSchedule(DateTime date)
        {
            int daysBetweenFirstAndCheckDate
                = (int)date.Subtract(SchedulingRange.StartDate).TotalDays;
            return daysBetweenFirstAndCheckDate % DaysBetween == 0;
        }

        #region Properties
        /// <summary>
        /// The number of days between each scheduled date.
        /// StartTime controls the first date in this occurrance.
        /// </summary>
        public int DaysBetween
        {
            get
            {
                return _daysBetween;
            }
            set
            {
                if (value <= 0) throw new ArgumentException(
                    "The days between appointments must be at least one.");

                _daysBetween = value;
                OnPropertyChanged("DaysBetween");
            }
        }
        #endregion

        /// <summary>
        /// The number of days between each scheduled date.
        /// StartTime controls the first date in this occurrance.
        /// </summary>
        private int _daysBetween = 7;
    }
}
