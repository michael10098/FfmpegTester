using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Collections.ObjectModel;

namespace QVDatabase.AlarmScheduleProfile
{
    /// <summary>
    /// Contains a list of AlarmScheduleProfiles.  This list should be an array of 7 in length.
    /// Any AlarmScheduleProfile that is not used is null in this array.
    /// </summary>
    [Serializable]
    public class AlarmScheduleProfiles : INotifyPropertyChanged, ICloneable
    {
        /// <summary>
        /// This event occurs whenever any of the properties in the
        /// AlarmSchedule have changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Create an AlarmSchduleProfiles.
        /// </summary>
        public AlarmScheduleProfiles() 
        {
            this.AlarmScheduleProfileArray = new ObservableCollection<AlarmScheduleProfile>();
        }

        /// <summary>
        /// Create an AlarmScheduleProfiles with an AlarmScheduleProfile array of 
        /// alarmScheduleProfileSize.
        /// </summary>
        /// <param name="alarmScheduleProfileArraySize">The size of the AlarmScheduleProfile array.</param>
        public AlarmScheduleProfiles(int alarmScheduleProfileArraySize)
        {
            // create an array of alarmScheduleProfileArraySize entries.
            AlarmScheduleProfile[] alarmScheduleProfileArray =
                new AlarmScheduleProfile[alarmScheduleProfileArraySize];
            // set the ObservableCollection to this array
            this.AlarmScheduleProfileArray = new ObservableCollection<AlarmScheduleProfile>(
                alarmScheduleProfileArray);
        }

        /// <summary>
        /// Used by the Clone function to return a deep copy of this object.
        /// </summary>
        /// <param name="other">The object that is being copied.</param>
        protected AlarmScheduleProfiles(AlarmScheduleProfiles other)
        {
            this.AlarmScheduleProfileArray = 
                new ObservableCollection<AlarmScheduleProfile>(other.AlarmScheduleProfileArray.Select(x => (x != null ? (AlarmScheduleProfile)x.Clone() : null)).ToArray());
        }

        /// <summary>
        /// The Clone function performs a deep copy of this object.
        /// </summary>
        /// <returns>The deep copy of the object.</returns>
        public object Clone()
        {
            return new AlarmScheduleProfiles(this);
        }

        /// <summary>
        /// Sets up the AlarmScheduleProfileArray.  This array should always
        /// be 7 items.
        /// </summary>
        /// <param name="alarmScheduleProfileArray">An array of AlarmScheduleProfiles.</param>
        public AlarmScheduleProfiles(AlarmScheduleProfile[] alarmScheduleProfileArray)
        {
            this.AlarmScheduleProfileArray = new ObservableCollection<AlarmScheduleProfile>(alarmScheduleProfileArray);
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
        /// Indicates that the AlarmScheduleProfileArray has changed.
        /// </summary>
        /// <param name="sender">The sender that made the change.</param>
        /// <param name="e">The event that contains notification args.</param>
        void _alarmScheduleProfileArray_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged("AlarmScheduleProfileArray");
        }

        #region Properties
        /// <summary>
        /// The AlarmScheduleProfileArray.  This array is an ObservableCollection.  This makes
        /// it possible to get notifications when any of the elements change.
        /// </summary>
        public ObservableCollection<AlarmScheduleProfile> AlarmScheduleProfileArray
        {
            get { return _alarmScheduleProfileArray; }
            set 
            {
                _alarmScheduleProfileArray = value;
                _alarmScheduleProfileArray.CollectionChanged += 
                    new System.Collections.Specialized.NotifyCollectionChangedEventHandler(_alarmScheduleProfileArray_CollectionChanged);
                OnPropertyChanged("AlarmScheduleProfileArray");
            }
        }
        #endregion

        /// <summary>
        /// The AlarmScheduleProfileArray.  This array is an ObservableCollection.  This makes
        /// it possible to get notifications when any of the elements change.
        /// </summary>
        private ObservableCollection<AlarmScheduleProfile> _alarmScheduleProfileArray;
    }
}
