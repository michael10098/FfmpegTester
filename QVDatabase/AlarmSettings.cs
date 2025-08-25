using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class AlarmSettings
    {
        public AlarmSettings() { }

        public AlarmSettings(
            int cameraPresetLockoutTime,
            List<AlarmWindow> alarmWindowList)
        {
            _cameraPresetLockoutTime = cameraPresetLockoutTime;
            _alarmWindowList = alarmWindowList;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="alarmEntry"></param>
        public AlarmSettings(AlarmSettings alarmSettings)
        {
            _cameraPresetLockoutTime = alarmSettings._cameraPresetLockoutTime;
            _alarmWindowList = alarmSettings._alarmWindowList.ConvertAll<AlarmWindow>(x => new AlarmWindow(x));
        }

        #region Properties

        /// <summary>
        /// This is the default lockout time.  When an alarm occurs, the
        /// system actions the camera to a preset.  Then it times for this
        /// many seconds before actioning the camera to an alarm again.
        /// </summary>
        public int CameraPresetLockoutTime
        {
            get { return _cameraPresetLockoutTime; }
            set { _cameraPresetLockoutTime = value; }
        }

        /// <summary>
        /// This is a list of alarm windows.
        /// </summary>
        public List<AlarmWindow> AlarmWindowList
        {
            get { return _alarmWindowList; }
            set { _alarmWindowList = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// This is the default lockout time.  When an alarm occurs, the
        /// system actions the camera to a preset.  Then it times for this
        /// many seconds before actioning the camera to an alarm again.
        /// </summary>
        private int _cameraPresetLockoutTime = 600;

        /// <summary>
        /// This is a list of alarm windows.
        /// </summary>
        private List<AlarmWindow> _alarmWindowList = new List<AlarmWindow>();

        #endregion
    }

    [Serializable]
    public class AlarmWindow
    {
        public AlarmWindow() { }

        /// <summary>
        /// This is the name of the alarm window.
        /// </summary>
        public AlarmWindow(string name)
        {
            _name = name;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="alarmEntry"></param>
        public AlarmWindow(AlarmWindow alarmWindow)
        {
            _name = alarmWindow._name;
        }

        #region Properties

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// This is the name of the alarm window.
        /// </summary>
        private string _name;
        
        #endregion
    }
}
