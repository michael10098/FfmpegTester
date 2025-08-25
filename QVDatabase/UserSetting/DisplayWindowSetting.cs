using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;

namespace QVDatabase.UserSetting
{
    public class DisplayWindowSetting
    {
        public DisplayWindowSetting()
        {
            _index = 0;
            _name = string.Empty;
            _visible = false;
            _displayWindowRectangle = new Rectangle();
            _paneLayout = PaneLayouts.GetDefaultPane();
            _aspectRatioState = AspectRatioEnum.Normal;
        }

        public DisplayWindowSetting(
            int index,
            string name,
            bool visible,
            Rectangle displayWindowRectangle,
            PaneLayout paneLayout,
            AspectRatioEnum aspectRatioState)
        {
            _index = index;
            _name = name;
            _visible = visible;
            _displayWindowRectangle = displayWindowRectangle;
            _paneLayout = paneLayout;
            _aspectRatioState = aspectRatioState;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="displayWindowSetting"></param>
        public DisplayWindowSetting(
            DisplayWindowSetting displayWindowSetting)
        {
            this._index = displayWindowSetting._index;
            this._name = displayWindowSetting._name;
            this._visible = displayWindowSetting._visible;
            this._displayWindowRectangle =
                new Rectangle(
                    displayWindowSetting._displayWindowRectangle.X,
                    displayWindowSetting._displayWindowRectangle.Y,
                    displayWindowSetting._displayWindowRectangle.Width,
                    displayWindowSetting._displayWindowRectangle.Height);
            this._paneLayout = new PaneLayout(displayWindowSetting._paneLayout);
            this._aspectRatioState = displayWindowSetting._aspectRatioState;
            this._panePositions = displayWindowSetting._panePositions.Select(x => new PanePosition(x.Position, x.CameraGUID)).ToList();
        }

        /// <summary>
        /// This is the index of the event window
        /// </summary>
        public int Index
        {
            get { return _index; }
            set { _index = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        /// <summary>
        /// Is true if this display viewer is visible
        /// </summary>
        public bool Visible
        {
            get { return _visible; }
            set { _visible = value; }
        }

        /// <summary>
        /// The Rectange of where this display windows should be place on the screen
        /// </summary>
        public Rectangle DisplayWindowRectangle
        {
            get { return _displayWindowRectangle; }
            set { _displayWindowRectangle = value; }
        }

        /// <summary>
        /// The PaneLayout that contains how the panes in this display window are configured.
        /// </summary>
        public PaneLayout PaneLayout
        {
            get { return _paneLayout; }
            set { _paneLayout = value; }
        }

        public List<PanePosition> PanePositions
        {
            get { return _panePositions; }
            set { _panePositions = value; }
        }

        public AspectRatioEnum AspectRatioState
        {
            get { return _aspectRatioState; }
            set { _aspectRatioState = value; }
        }

        public override string ToString()
        {
            return _name;
        }

        private int _index = 0;
        private string _name = string.Empty;
        private bool _visible = false;
        /// <summary>
        /// The Rectange of where this display windows should be place on the screen
        /// </summary>
        private Rectangle _displayWindowRectangle = new Rectangle();
        /// <summary>
        /// The PaneLayout that contains how the panes in this display window are configured.
        /// </summary>
        private PaneLayout _paneLayout;
        private List<PanePosition> _panePositions = new List<PanePosition>();
        private AspectRatioEnum _aspectRatioState;
    }
}
