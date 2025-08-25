using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class PrivacyMask
    {
        public PrivacyMask() { }

        public PrivacyMask(double xPos, double yPos, double width, double height)
        {
            _xPos = xPos;
            _yPos = yPos;
            _width = width;
            _height = height;
        }

        #region Properties

        public double XPos
        {
            get { return _xPos; }
            set { _xPos = value; }
        }

        public double YPos
        {
            get { return _yPos; }
            set { _yPos = value; }
        }

        public double Width
        {
            get { return _width; }
            set { _width = value; }
        }

        public double Height
        {
            get { return _height; }
            set { _height = value; }
        }

        #endregion

        #region Private

        private double _xPos;

        private double _yPos;

        private double _width;

        private double _height;

        #endregion
    }
}
