using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Xml.Serialization;
using System.Net;
using System.Windows.Forms;
using QVDatabase;

using System.ComponentModel;

namespace SharedObjects
{
    public class SettingTypes
    {
        [Serializable]
        public class QuickViewMachine
        {
            public QuickViewMachine(
                String userName,
                string machineName,
                Guid machineGUID,
                string machineIP,
                string version,
                string detectApplianceVersion,
                bool vMSAvailable,
                bool serviceAvailable)
            {
                _userName = userName;
                _machineName = machineName;
                _machineGUID = machineGUID;
                _machineIP = machineIP;
                _version = version;
                _detectApplianceVersion = detectApplianceVersion;
                _vMSAvailable = vMSAvailable;
                _serviceAvailable = serviceAvailable;
            }

            /// <summary>
            /// Use this for making a deep copy of this object.
            /// </summary>
            /// <param name="origional"></param>
            public QuickViewMachine(QuickViewMachine origional)
            {
                _userName = origional._userName;
                _machineName = origional._machineName;
                _machineGUID = origional._machineGUID;
                _machineIP = origional._machineIP;
                _version = origional._version;
                _detectApplianceVersion = origional._detectApplianceVersion;
                _vMSAvailable = origional._vMSAvailable;
                _serviceAvailable = origional._serviceAvailable;
            }

            /// <summary>
            /// This is the user that is logged into the QuickView machine.
            /// </summary>
            public String UserName
            {
                get { return _userName; }
                set { _userName = value; }
            }

            /// <summary>
            /// This is the name of the machine where QuickView is running.
            /// </summary>
            public String MachineName
            {
                get { return _machineName; }
            }

            /// <summary>
            /// This is the Guid of the machine that is running QuickView.
            /// </summary>
            public Guid MachineGuid
            {
                get { return _machineGUID; }
            }

            /// <summary>
            /// This is the IP of the machine that is running QuickView.
            /// </summary>
            public string MachineIP
            {
                get { return _machineIP; }
                set { _machineIP = value; }
            }

            /// <summary>
            /// This is the version of the QuickView software.
            /// </summary>
            public String Version
            {
                get { return _version; }
                set { _version = value; }
            }

            /// <summary>
            /// This is the version of the detect appliance software that is running on this system.
            /// </summary>
            public String DetectApplianceVersion
            {
                get { return _detectApplianceVersion; }
                set { _detectApplianceVersion = value; }
            }

            public bool VMSAvailable
            {
                get { return _vMSAvailable; }
                set { _vMSAvailable = value; }
            }

            public bool ServiceAvailable
            {
                get { return _serviceAvailable; }
                set { _serviceAvailable = value; }
            }

            public override string ToString()
            {
                return _userName + " - " + _machineName + " - " + _machineGUID.ToString() + " - " + _machineIP + " - " + _version + " - " + _detectApplianceVersion + " - " + _vMSAvailable + " - " + _serviceAvailable;
            }

            /// <summary>
            /// This is the user that is logged into the QuickView machine.
            /// </summary>
            private String _userName;

            /// <summary>
            /// This is the name of the machine where QuickView is running.
            /// </summary>
            private String _machineName;

            /// <summary>
            /// This is the Guid of the machine that is running QuickView.
            /// </summary>
            private Guid _machineGUID;

            /// <summary>
            /// This is the IP of the machine that is running QuickView.
            /// </summary>
            private string _machineIP;

            /// <summary>
            /// This is the version of the QuickView software.
            /// </summary>
            private String _version = "";

            /// <summary>
            /// This is the version of the detect appliance software that is running on this system.
            /// </summary>
            private String _detectApplianceVersion = "";

            /// <summary>
            /// This is true if the VMS is available on this machine.
            /// </summary>
            private bool _vMSAvailable;

            /// <summary>
            /// This is true if the Service is available on this machine.
            /// </summary>
            private bool _serviceAvailable;
        }

        public enum CameraOnlineStateEnum
        {
            Unknown,
            Online,
            Offline,
            PossiblyOffline
        }

        [Serializable]
        public class CameraOnlineStatus
        {
            public CameraOnlineStatus(Guid cameraGUID, CameraOnlineStateEnum cameraOnlineState)
            {
                _cameraGUID = cameraGUID;
                _cameraOnlineState = cameraOnlineState;
            }

            public Guid CameraGUID
            {
                get { return _cameraGUID; }
                set { _cameraGUID = value; }
            }

            public CameraOnlineStateEnum CameraOnlineState
            {
                get { return _cameraOnlineState; }
                set { _cameraOnlineState = value; }
            }

            private Guid _cameraGUID;
            private CameraOnlineStateEnum _cameraOnlineState;
        }
    }
}
