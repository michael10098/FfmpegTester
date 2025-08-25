using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;

namespace QVDatabase.UserSetting
{
    public class AlarmWindowSetting
    {
        public AlarmWindowSetting()
        {
            _index = 0;
            _visible = false;
            _alarmWindowRectangle = new Rectangle();
            _paneLayout = PaneLayouts.GetDefaultPane();
            _aspectRatioState = AspectRatioEnum.Normal;
        }

        public AlarmWindowSetting(
            int index,
            bool visible,
            Rectangle alarmWindowRectangle,
            PaneLayout paneLayout,
            AspectRatioEnum aspectRatioState)
        {
            _index = index;
            _visible = visible;
            _alarmWindowRectangle = alarmWindowRectangle;
            _paneLayout = paneLayout;
            _aspectRatioState = aspectRatioState;
        }

        /// <summary>
        /// This is the index of the event window
        /// </summary>
        public int Index
        {
            get { return _index; }
            set { _index = value; }
        }

        /// <summary>
        /// Is true if this alarm viewer is visible
        /// </summary>
        public bool Visible
        {
            get { return _visible; }
            set { _visible = value; }
        }

        /// <summary>
        /// The Rectange of where this alarm windows should be place on the screen
        /// </summary>
        public Rectangle AlarmWindowRectangle
        {
            get { return _alarmWindowRectangle; }
            set { _alarmWindowRectangle = value; }
        }

        /// <summary>
        /// The PaneLayout that contains how the panes in this alarm window are configured.
        /// </summary>
        public PaneLayout PaneLayout
        {
            get { return _paneLayout; }
            set { _paneLayout = value; }
        }

        public AspectRatioEnum AspectRatioState
        {
            get { return _aspectRatioState; }
            set { _aspectRatioState = value; }
        }

        private int _index = 0;
        private bool _visible = false;
        /// <summary>
        /// The Rectange of where this alarm windows should be place on the screen
        /// </summary>
        private Rectangle _alarmWindowRectangle = new Rectangle();
        /// <summary>
        /// The PaneLayout that contains how the panes in this alarm window are configured.
        /// </summary>
        private PaneLayout _paneLayout;
        private AspectRatioEnum _aspectRatioState;
    }
}
