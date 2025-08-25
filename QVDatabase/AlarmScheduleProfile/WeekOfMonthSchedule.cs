using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase.AlarmScheduleProfile
{
    [Serializable]
    public class WeekOfMonthSchedule : RepeatingSchedule
    {
        /// <summary>
        /// Create an empty WeekOfMonthSchedule.
        /// </summary>
        public WeekOfMonthSchedule() { }

        /// <summary>
        /// Used by the Clone function to return a deep copy of this object.
        /// </summary>
        /// <param name="other">The object that is being copied.</param>
        protected WeekOfMonthSchedule(WeekOfMonthSchedule other)
        {
            this.Name = other.Name;
            this.StartTime = other.StartTime;
            this.EndTime = other.EndTime;
            this.SchedulingRange = (Period)other.SchedulingRange.Clone();
            this.WeekOfMonth = other.WeekOfMonth;
            this.WeekDay = other.WeekDay;
        }

        /// <summary>
        /// The Clone function performs a deep copy of this object.
        /// </summary>
        /// <returns>The deep copy of the object.</returns>
        public override object Clone()
        {
            return new WeekOfMonthSchedule(this);
        }

        /// <summary>
        /// Create a new WeekOfMonthSchdule.
        /// </summary>
        /// <param name="name">The name of the schedule.</param>
        /// <param name="startTime">The start time of day.</param>
        /// <param name="endTime">The end time of day.</param>
        /// <param name="schedulingRange">The dates the schedule should be active.</param>
        /// <param name="weekOfMonth">The week in the month when this schedule should occur.</param>
        /// <param name="weekDay">The day of the week that this schedule occurs.</param>
        public WeekOfMonthSchedule(
            string name,
            DateTime startTime,
            DateTime endTime,
            Period schedulingRange,
            int weekOfMonth,
            DayOfWeek weekDay)
        {
            this.Name = name;
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.SchedulingRange = schedulingRange;
            this.WeekOfMonth = weekOfMonth;
            this.WeekDay = weekDay;
        }

        /// <summary>
        /// Test the date and time to see if it falls on this weekly schedule.
        /// </summary>
        /// <param name="dateTime">the date and time to test.</param>
        /// <returns></returns>
        public override bool TestDateTime(DateTime dateTime)
        {
            if (IsNightShift())
                return (_weekDay == dateTime.DayOfWeek && TestDayOfMonth(dateTime) &&
                        DateTimeIsInPeriod(dateTime) && TestNightShiftToday(dateTime)) ||
                       (_weekDay == dateTime.AddDays(-1).DayOfWeek && TestDayOfMonth(dateTime.AddDays(-1)) &&
                        DateTimeIsInPeriod(dateTime) && TestNightShiftTomorrow(dateTime));
            else
                return _weekDay == dateTime.DayOfWeek && TestDayOfMonth(dateTime) &&
                       DateTimeIsInPeriod(dateTime) && TestNoNightShift(dateTime);
        }

        /// <summary>
        /// Test the date to see if it falls on this weekly schedule.
        /// </summary>
        /// <param name="date">The date to test.</param>
        /// <returns></returns>
        public override bool TestDate(DateTime date)
        {
            return _weekDay == date.DayOfWeek && TestDayOfMonth(date) && DateIsInPeriod(date);
        }

        /// <summary>
        /// Tests instance to see if it falls on this day of the month.
        /// </summary>
        /// <param name="instance"></param>
        /// <returns></returns>
        private bool TestDayOfMonth(
            DateTime instance)
        {
            // Change to first day of the month
            DateTime dayOfMonth = instance.AddDays(1 - instance.Day);

            // Find first dayOfWeek of this month;
            if (dayOfMonth.DayOfWeek > _weekDay)
            {
                dayOfMonth = dayOfMonth.AddDays(7 - (int)dayOfMonth.DayOfWeek + (int)_weekDay);
            }
            else
            {
                dayOfMonth = dayOfMonth.AddDays((int)_weekDay - (int)dayOfMonth.DayOfWeek);
            }

            // add 7 days per occurance
            dayOfMonth = dayOfMonth.AddDays(7 * (_weekOfMonth - 1));

            return dayOfMonth == instance;
        }

        #region Properties
        /// <summary>
        /// The week in the month when this schedule should occur.
        /// </summary>
        public int WeekOfMonth
        {
            get { return _weekOfMonth; }
            set { _weekOfMonth = value; OnPropertyChanged("WeekOfMonth"); }
        }

        /// <summary>
        /// The week day in the week when the schedule should occur.
        /// </summary>
        public DayOfWeek WeekDay
        {
            get { return _weekDay; }
            set { _weekDay = value; OnPropertyChanged("WeekDay"); }
        }
        #endregion

        /// <summary>
        /// The week in the month when this schedule should occur.
        /// </summary>
        private int _weekOfMonth = 1;

        /// <summary>
        /// The week day in the week when the schedule should occur.
        /// </summary>
        private DayOfWeek _weekDay = DayOfWeek.Wednesday;
    }
}
