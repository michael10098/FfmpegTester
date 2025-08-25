using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase.AlarmScheduleProfile
{
    [Serializable]
    public abstract class RepeatingSchedule : AlarmSchedule
    {
        /// <summary>
        /// This is called by the SchedulingRange event so that it can report that a change occurred in the ScheduleingRange.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void _schedulingRange_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            OnPropertyChanged(e.PropertyName);
        }

        /// <summary>
        /// Test the date and time to see if it is in this scheduling range.  Account for the night shift and add one
        /// day to the test.
        /// </summary>
        /// <param name="dateTime">The date and time to test.</param>
        /// <returns></returns>
        protected bool DateTimeIsInPeriod(DateTime dateTime)
        {
            if (IsNightShift())
                // if we are in the night shift then add one more day to the range
                return dateTime >= SchedulingRange.StartDate && dateTime < SchedulingRange.EndDate.AddDays(1);
            else
                return dateTime >= SchedulingRange.StartDate && dateTime < SchedulingRange.EndDate;
        }

        /// <summary>
        /// Test the date only to see if it is in this scheduling range.
        /// </summary>
        /// <param name="date">The date to test.</param>
        /// <returns></returns>
        protected bool DateIsInPeriod(DateTime date)
        {
            return date >= SchedulingRange.StartDate && date <= SchedulingRange.EndDate;
        }

        #region Properties
        /// <summary>
        /// The range of dates when this schedule is active.
        /// </summary>
        public Period SchedulingRange
        {
            get { return _schedulingRange; }
            set 
            {
                _schedulingRange = value;
                OnPropertyChanged("SchedulingRange");
                // set up to receive a PropertyChanged event whenever the SchedulingRange has changed.
                _schedulingRange.PropertyChanged += new System.ComponentModel.PropertyChangedEventHandler(_schedulingRange_PropertyChanged);
            }
        }
        #endregion

        /// <summary>
        /// The range of dates when this schedule is active.
        /// </summary>
        private Period _schedulingRange = new Period();
    }
}
