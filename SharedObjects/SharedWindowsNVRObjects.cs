using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SharedObjects
{
    public class SharedWindowsNVRObjects
    {
        [Serializable]
        public class WindowsNVRConfiguration
        {
            public override string ToString()
            {
                return
                    "CompanyInfo = " + CompanyInfo + "\n" +
                    "Description = " + Description + "\n" +
                    "ProcessorID = " + ProcessorID + "\n" +
                    "MaxCameraCount = " + MaxCameraCount + "\n" +
                    "CameraCount = " + CameraCount + "\n";
            }

            /// <summary>
            /// Returns true if the max number of Quick View clients have been exceeded
            /// </summary>
            /// <returns></returns>
            public bool CameraCountExceeded()
            {
                return CameraCount > MaxCameraCount;
            }

            public string CompanyInfo = "Leverage Information Systems";
            public string Description = "";
            public string ProcessorID = "";
            public int MaxCameraCount = 0;
            public int CameraCount = 0;
            // This is the token that contains the license for QuickView and ClassicView
            public byte[] LicenseTokenOriginal;
            public byte[] LicenseTokenSigned;
        }
    }
}
