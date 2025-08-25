using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Collections.ObjectModel;

namespace QVDatabase.AlarmScheduleProfile
{
    /// <summary>
    /// This is one alarm profile.  It has schedules inside of it that will be
    /// used for testing times.
    /// </summary>
    [Serializable]
    public class AlarmScheduleProfile : INotifyPropertyChanged, ICloneable
    {
        /// <summary>
        /// This event occurs whenever any of the properties in the
        /// AlarmSchedule have changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Create an empty AlarmScheduleProfile.
        /// </summary>
        public AlarmScheduleProfile()
        {
            _alarmScheduleList = new ObservableCollection<AlarmSchedule>();
            _alarmScheduleList.CollectionChanged += 
                new System.Collections.Specialized.NotifyCollectionChangedEventHandler(_alarmScheduleList_CollectionChanged);
        }

        /// <summary>
        /// Used by the Clone function to return a deep copy of this object.
        /// </summary>
        /// <param name="other">The object that is being copied.</param>
        protected AlarmScheduleProfile(AlarmScheduleProfile other)
        {
            this.Name = other.Name;
            this.AlarmScheduleList = 
                new ObservableCollection<AlarmSchedule>(other.AlarmScheduleList.Select(x => (AlarmSchedule)x.Clone()));
        }

        /// <summary>
        /// The Clone function performs a deep copy of this object.
        /// </summary>
        /// <returns>The deep copy of the object.</returns>
        public object Clone()
        {
            return new AlarmScheduleProfile(this);
        }

        /// <summary>
        /// Create an AlarmScheduleProfile.
        /// </summary>
        /// <param name="name">The name of the profile.</param>
        /// <param name="alarmScheduleList">A list of AlarmSchedules.</param>
        public AlarmScheduleProfile(string name, List<AlarmSchedule> alarmScheduleList)
        {
            this.Name = name;
            this.AlarmScheduleList = new ObservableCollection<AlarmSchedule>(alarmScheduleList);
        }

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
        /// An event to indicate that the AlarmSchduleList has changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event args.</param>
        void _alarmScheduleList_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged("AlarmScheduleList");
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
        /// The name of the profile.
        /// </summary>
        public string Name 
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged("Name"); }
        }

        /// <summary>
        /// A list of AlarmSchedules.
        /// </summary>
        public ObservableCollection<AlarmSchedule> AlarmScheduleList
        {
            get { return _alarmScheduleList; }
            set 
            {
                _alarmScheduleList = value;
                _alarmScheduleList.CollectionChanged +=
                    new System.Collections.Specialized.NotifyCollectionChangedEventHandler(_alarmScheduleList_CollectionChanged);
                OnPropertyChanged("AlarmScheduleList");
            }
        }
        #endregion

        /// <summary>
        /// Tests the dateTime against all of the schedules and returns a
        /// list of schedules that match.  An empty list is return if none of the schedules match.
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public List<AlarmSchedule> TestDateTime(DateTime dateTime)
        {
            List<AlarmSchedule> alarmScheduleList = new List<AlarmSchedule>();
            foreach (AlarmSchedule schedule in _alarmScheduleList)
            {
                if (schedule.TestDateTime(dateTime))
                    alarmScheduleList.Add(schedule);
            }
            return alarmScheduleList;
        }

        /// <summary>
        /// The name of the profile.
        /// </summary>
        private string _name;

        /// <summary>
        /// A list of AlarmSchedules.
        /// </summary>
        private ObservableCollection<AlarmSchedule> _alarmScheduleList;
    }
}
