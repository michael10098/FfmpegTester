using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace QVDatabase
{
    [Serializable]
    public class NetworkNodes
    {
        public NetworkNodes() { }

        public NetworkNodes(
            List<NetworkNode> networkNodeList)
        {
            _networkNodeList = networkNodeList;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="networkNodes"></param>
        public NetworkNodes(NetworkNodes networkNodes)
        {
            _networkNodeList = networkNodes._networkNodeList.ConvertAll<NetworkNode>(x => new NetworkNode(x));
        }

        public List<NetworkNode> NetworkNodeList
        {
            get { return _networkNodeList; }
            set { _networkNodeList = value; }
        }

        private List<NetworkNode> _networkNodeList = new List<NetworkNode>();
    }

    [Serializable]
    public class NetworkNode : LatLng
    {
        public NetworkNode() { }

        public NetworkNode(
            Guid gUID,
            string name,
            string description,
            string manufacturer,
            string model,
            string serialNumber,
            string firmwareRevision,
            string iPAddress,
            string username,
            string password,
            NetworkNodeTypeEnum networkNodeType,
            List<Connection> connectingNodeList,
            List<Connection> connectingDeviceList,
            LatLng latLng)
        {
            _gUID = gUID;
            _name = name;
            _description = description;
            _manufacturer = manufacturer;
            _model = model;
            _serialNumber = serialNumber;
            _firmwareRevision = firmwareRevision;
            _iPAddress = iPAddress;
            _username = username;
            _password = password;
            _networkNodeType = networkNodeType;
            _connectingNodeList = connectingNodeList;
            _connectingDeviceList = connectingDeviceList;
            _latitude = latLng.Latitude;
            _longitude = latLng.Longitude;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="networkNode"></param>
        public NetworkNode(NetworkNode networkNode)
        {
            _gUID = networkNode._gUID;
            _name = networkNode._name;
            _description = networkNode._description;
            _manufacturer = networkNode._manufacturer;
            _model = networkNode._model;
            _serialNumber = networkNode._serialNumber;
            _firmwareRevision = networkNode._firmwareRevision;
            _iPAddress = networkNode._iPAddress;
            _username = networkNode._username;
            _password = networkNode._password;
            _networkNodeType = networkNode._networkNodeType;
            _connectingNodeList = networkNode._connectingNodeList;
            _connectingDeviceList = networkNode._connectingDeviceList;
            _latitude = networkNode._latitude;
            _longitude = networkNode._longitude;
        }

        public string GetPassword()
        {
            return _password;
        }

        public void SetPassword(string password)
        {
            _password = password;
        }

        #region Properties

        /// <summary>
        /// The GUID of this network node
        /// </summary>
        public Guid GUID
        {
            get { return _gUID; }
            set { _gUID = value; }
        }

        /// <summary>
        /// The name of the NetworkNode.
        /// </summary>
        public String Name
        {
            get { return _name; }
            set { _name = value; }
        }

        /// <summary>
        /// The description of the network node.
        /// </summary>
        public String Description
        {
            get { return _description; }
            set { _description = value; }
        }

        /// <summary>
        /// The Manufacture of the device.
        /// </summary>
        public String Manufacturer
        {
            get { return _manufacturer; }
            set { _manufacturer = value; }
        }

        /// <summary>
        /// The Model of the device.
        /// </summary>
        public string Model
        {
            get { return _model; }
            set { _model = value; }
        }

        /// <summary>
        /// The serial number of the device.
        /// </summary>
        public string SerialNumber
        {
            get { return _serialNumber; }
            set { _serialNumber = value; }
        }

        /// <summary>
        /// The firmware revision of the device.
        /// </summary>
        public string FirmwareRevision
        {
            get { return _firmwareRevision; }
            set { _firmwareRevision = value; }
        }

        /// <summary>
        /// The IP address of the network node.
        /// </summary>
        public String IPAddress
        {
            get { return _iPAddress; }
            set { _iPAddress = value; }
        }

        /// <summary>
        /// The NetworkNode username
        /// </summary>
        public string Username
        {
            get { return _username; }
            set { _username = value; }
        }

        public string PasswordHash
        {
            get { return Cryptography.HashEncrypt(_password, Database.p, Database.s); }
            set { _password = Cryptography.HashDecrypt(value, Database.p, Database.s); }
        }

        public NetworkNodeTypeEnum NetworkNodeType
        {
            get { return _networkNodeType; }
            set { _networkNodeType = value; }
        }

        /// <summary>
        /// This is a list of Guids of the nodes that this node connects to.
        /// </summary>
        public List<Connection> ConnectingNodeList
        {
            get { return _connectingNodeList; }
            set { _connectingNodeList = value; }
        }

        /// <summary>
        /// This is a list of Guids that are connecting devices.  These devices 
        /// would include NVRs, and Cameras.
        /// </summary>
        public List<Connection> ConnectingDeviceList
        {
            get { return _connectingDeviceList; }
            set { _connectingDeviceList = value; }
        }

        public enum NetworkNodeTypeEnum
        {
            [Description("Generic")]
            NETWORK_NODE_TYPE_0,
            [Description("Firetide")]
            NETWORK_NODE_TYPE_1,
            [Description("Mikrotik")]
            NETWORK_NODE_TYPE_2,
            [Description("Siklu")]
            NETWORK_NODE_TYPE_3,
            [Description("BridgeWave")]
            NETWORK_NODE_TYPE_4,
            [Description("Ubiquiti")]
            NETWORK_NODE_TYPE_5,
            [Description("Cellular")]
            NETWORK_NODE_TYPE_6,
            [Description("Layer3 Switch")]
            NETWORK_NODE_TYPE_7,
            [Description("Layer2 Switch")]
            NETWORK_NODE_TYPE_8,
            [Description("Unmanaged Switch")]
            NETWORK_NODE_TYPE_9,
            [Description("Customer Owned Switch")]
            NETWORK_NODE_TYPE_10,
            [Description("Router")]
            NETWORK_NODE_TYPE_11,
            [Description("VPN Router")]
            NETWORK_NODE_TYPE_12,
            [Description("Managed UPS")]
            NETWORK_NODE_TYPE_13,
        };

        #endregion

        #region Private

        /// <summary>
        /// The GUID of this network node
        /// </summary>
        private Guid _gUID = Guid.NewGuid();

        /// <summary>
        /// The name of the network node.
        /// </summary>
        private String _name;

        /// <summary>
        /// The Manufacture of the device.
        /// </summary>
        private String _manufacturer;

        /// <summary>
        /// The Model of the device.
        /// </summary>
        private string _model;

        /// <summary>
        /// The serial number of the device.
        /// </summary>
        private string _serialNumber;

        /// <summary>
        /// The firmware revision of the device.
        /// </summary>
        private string _firmwareRevision;

        /// <summary>
        /// The description of the network node.
        /// </summary>
        private String _description;

        /// <summary>
        /// The IP address of the network node.
        /// </summary>
        private String _iPAddress;

        /// <summary>
        /// The NetworkNode username
        /// </summary>
        private string _username = "";

        /// <summary>
        /// The NetworkNode password
        /// </summary>
        private string _password = "";

        /// <summary>
        /// The type of network node.
        /// </summary>
        private NetworkNodeTypeEnum _networkNodeType = NetworkNodeTypeEnum.NETWORK_NODE_TYPE_0;

        /// <summary>
        /// This is a list of Guids of the nodes that this node connects to.
        /// </summary>
        private List<Connection> _connectingNodeList = new List<Connection>();

        /// <summary>
        /// This is a list of Guids that are connecting devices.  These devices 
        /// would include NVRs, and Cameras.
        /// </summary>
        private List<Connection> _connectingDeviceList = new List<Connection>();

        #endregion
    }
}
