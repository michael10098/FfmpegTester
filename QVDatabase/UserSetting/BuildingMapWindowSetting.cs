using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;

namespace QVDatabase.UserSetting
{
    public class BuildingMapWindowSetting
    {
        public BuildingMapWindowSetting()
        {
            _buildingMapWindowRectangle = new Rectangle(0, 0, 640, 480);
            _isVisible = false;
        }

        public BuildingMapWindowSetting(
            Guid buildingGUID,
            Rectangle buildingMapWindowRectangle,
            bool isVisible)
        {
            _buildingGUID = buildingGUID;
            _buildingMapWindowRectangle = buildingMapWindowRectangle;
            _isVisible = IsVisible;
        }

        public Guid BuildingGUID
        {
            get { return _buildingGUID; }
            set { _buildingGUID = value; }
        }

        /// <summary>
        /// The Rectange of where this display windows should be place on the screen
        /// </summary>
        public Rectangle BuildingMapWindowRectangle
        {
            get { return _buildingMapWindowRectangle; }
            set { _buildingMapWindowRectangle = value; }
        }

        public bool IsVisible
        {
            get { return _isVisible; }
            set { _isVisible = value; }
        }

        /// <summary>
        /// This is the GUID of the building that this MapWindow is using.
        /// </summary>
        private Guid _buildingGUID;

        /// <summary>
        /// The Rectange of where this display windows should be place on the screen
        /// </summary>
        private Rectangle _buildingMapWindowRectangle = new Rectangle(0, 0, 640, 480);

        /// <summary>
        /// Is true if the map is visible
        /// </summary>
        private bool _isVisible;
    }
}
