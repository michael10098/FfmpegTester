using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.ObjectModel;

namespace QVDatabase.AlarmScheduleProfile
{
    [Serializable]
    public class WeeklySchedule : RepeatingSchedule
    {
        /// <summary>
        /// Create an empty WeeklySchedule.
        /// </summary>
        public WeeklySchedule() { }

        /// <summary>
        /// Used by the Clone function to return a deep copy of this object.
        /// </summary>
        /// <param name="other">The object that is being copied.</param>
        protected WeeklySchedule(WeeklySchedule other)
        {
            this.Name = other.Name;
            this.StartTime = other.StartTime;
            this.EndTime = other.EndTime;
            this.SchedulingRange = (Period)other.SchedulingRange.Clone();
            this.Days = 
                new ObservableCollection<DayOfWeek>(other.Days.Select(x => x).ToList());
        }

        /// <summary>
        /// The Clone function performs a deep copy of this object.
        /// </summary>
        /// <returns>The deep copy of the object.</returns>
        public override object Clone()
        {
            return new WeeklySchedule(this);
        }

        /// <summary>
        /// Create a new WeeklySchedule.
        /// </summary>
        /// <param name="name">The name of the schedule.</param>
        /// <param name="startTime">The start time of day.</param>
        /// <param name="endTime">The end time of day.</param>
        /// <param name="schedulingRange">The dates the schedule should be active.</param>
        /// <param name="days">The days of the week that this schedule should occur.</param>
        public WeeklySchedule(
            string name,
            DateTime startTime,
            DateTime endTime,
            Period schedulingRange,
            List<DayOfWeek> days)
        {
            this.Name = name;
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.SchedulingRange = schedulingRange;
            this.Days = new ObservableCollection<DayOfWeek>(days);
        }

        /// <summary>
        /// Test the date and time to see if it falls on this weekly schedule.
        /// </summary>
        /// <param name="dateTime">the date and time to test.</param>
        /// <returns></returns>
        public override bool TestDateTime(DateTime dateTime)
        {
            if (IsNightShift())
                return (_days.Contains(dateTime.DayOfWeek) && DateTimeIsInPeriod(dateTime) && TestNightShiftToday(dateTime)) ||
                       (_days.Contains(dateTime.AddDays(-1).DayOfWeek) && DateTimeIsInPeriod(dateTime) && TestNightShiftTomorrow(dateTime));
            else
                return _days.Contains(dateTime.DayOfWeek) && DateTimeIsInPeriod(dateTime) && TestNoNightShift(dateTime);
        }

        /// <summary>
        /// Test the date to see if it falls on this weekly schedule.
        /// </summary>
        /// <param name="date">The date to test.</param>
        /// <returns></returns>
        public override bool TestDate(DateTime date)
        {
            return _days.Contains(date.DayOfWeek) && DateIsInPeriod(date);
        }

        /// <summary>
        /// This is called when the Days have changed.  It is used to indicate through a
        /// PropertyChanged event that a change occured.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void _days_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged("Days");
        }

        #region Properties
        /// <summary>
        /// A collection of week days that indicate when this schedule should occur.
        /// </summary>
        public ObservableCollection<DayOfWeek> Days
        {
            get { return _days; }
            set 
            {
                _days = value;
                _days.CollectionChanged += 
                    new System.Collections.Specialized.NotifyCollectionChangedEventHandler(_days_CollectionChanged);
                OnPropertyChanged("Days");
            }
        }
        #endregion

        /// <summary>
        /// A collection of week days that indicate when this schedule should occur.
        /// </summary>
        private ObservableCollection<DayOfWeek> _days = new ObservableCollection<DayOfWeek>();
    }
}
