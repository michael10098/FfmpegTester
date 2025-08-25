using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class ApplianceLocation
    {
        public ApplianceLocation() { }

        public ApplianceLocation(string appliance1, string appliance2)
        {
            _appliance1 = appliance1;
            _appliance2 = appliance2;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="applianceLocation"></param>
        public ApplianceLocation(ApplianceLocation applianceLocation)
        {
            _appliance1 = applianceLocation._appliance1;
            _appliance2 = applianceLocation._appliance2;
        }

        #region Properties

        /// <summary>
        /// Location of appliance 1.
        /// </summary>
        public string Appliance1
        {
            get { return _appliance1; }
            set { _appliance1 = value; }
        }

        /// <summary>
        /// Location of appliance 2.
        /// </summary>
        public string Appliance2
        {
            get { return _appliance2; }
            set { _appliance2 = value; }
        }

        #endregion

        #region Private

        /// <summary>
        /// Location of appliance 1.
        /// </summary>
        private string _appliance1 = "";

        /// <summary>
        /// Location of appliance 2.
        /// </summary>
        private string _appliance2 = "";

        #endregion
    }
}
