using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QVDatabase.UserSetting
{
    /// <summary>
    /// This class defines a Pane Position.  It is used by the 
    /// DisplayWindowSetting, and AlarmWindowSetting to save the layout of the cameras
    /// in each pane position.
    /// </summary>
    public class PanePosition
    {
        public PanePosition()
        {
            _position = -1;
            _cameraGUID = Guid.Empty;
        }

        public PanePosition(int position, Guid cameraGUID)
        {
            _position = position;
            _cameraGUID = cameraGUID;
        }

        /// <summary>
        /// The position in the PaneLayout where this camera should appear.
        /// </summary>
        public int Position
        {
            get { return _position; }
            set { _position = value; }
        }

        /// <summary>
        /// The IP Address of the camera that is placed in this position.
        /// </summary>
        public Guid CameraGUID
        {
            get { return _cameraGUID; }
            set { _cameraGUID = value; }
        }

        private int _position;
        private Guid _cameraGUID;
    }
}
