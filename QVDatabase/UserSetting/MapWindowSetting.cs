using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;

namespace QVDatabase.UserSetting
{
    public class MapWindowSetting
    {
        public MapWindowSetting()
        {
            _mapWindowRectangle = new Rectangle();
        }

        public MapWindowSetting(Rectangle mapWindowRectangle)
        {
            _mapWindowRectangle = mapWindowRectangle;
        }

        /// <summary>
        /// The Rectange of where this map should be placed on the screen.
        /// </summary>
        public Rectangle MapWindowRectangle
        {
            get { return _mapWindowRectangle; }
            set { _mapWindowRectangle = value; }
        }

        /// <summary>
        /// The Rectange of where this map should be placed on the screen.
        /// </summary>
        private Rectangle _mapWindowRectangle;
    }
}
