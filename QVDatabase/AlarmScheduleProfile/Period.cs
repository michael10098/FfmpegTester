using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace QVDatabase.AlarmScheduleProfile
{
    [Serializable]
    public class Period : INotifyPropertyChanged, ICloneable
    {
        /// <summary>
        /// This event occurs whenever any of the properties in the
        /// Period have changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Create an empty Period.
        /// </summary>
        public Period() { }

        /// <summary>
        /// Used by the Clone function to return a deep copy of this object.
        /// </summary>
        /// <param name="other">The object that is being copied.</param>
        protected Period(Period other)
        {
            this.StartDate = other.StartDate;
            this.EndDate = other.EndDate;
        }

        /// <summary>
        /// The Clone function performs a deep copy of this object.
        /// </summary>
        /// <returns>The deep copy of the object.</returns>
        public virtual object Clone()
        {
            return new Period(this);
        }

        /// <summary>
        /// Create a new Period.  startDate must be greater than endDate.
        /// </summary>
        /// <param name="startDate">The start of the period.</param>
        /// <param name="endDate">The end of the period.</param>
        public Period(DateTime startDate, DateTime endDate)
        {
            this.StartDate = StartDate;
            this.EndDate = EndDate;

            if (StartDate > EndDate)
            {
                throw new ArgumentException("The start date may not be after the end date.");
            }
        }

        /// <summary>
        /// If the PropertyChanged event is registerd, the Invoke it.
        /// </summary>
        /// <param name="name">The name of the property that changed.</param>
        protected void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(name));
        }

        #region Properties
        /// <summary>
        /// The StartDate in this period.
        /// </summary>
        public DateTime StartDate
        {
            get { return _startDate; }
            set { _startDate = value; OnPropertyChanged("StartDate"); }
        }

        /// <summary>
        /// The EndDate in this period.
        /// </summary>
        public DateTime EndDate
        {
            get { return _endDate; }
            set { _endDate = value; OnPropertyChanged("EndDate"); }
        }
        #endregion

        /// <summary>
        /// The StartDate in this period.
        /// </summary>
        private DateTime _startDate = DateTime.Now;

        /// <summary>
        /// The EndDate in this period.
        /// </summary>
        private DateTime _endDate = DateTime.Now;
    }
}
