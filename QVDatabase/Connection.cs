using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace QVDatabase
{
    /// <summary>
    /// This represents a connection between a device like an NVR, or Camera.
    /// </summary>
    [Serializable]
    public class Connection
    {
        public Connection() { }

        public Connection(
            Guid connectingTo,
            ConnectionTypeEnum connectionType,
            string description,
            double channel,
            double baselineRSSI,
            double baselineSNR,
            double tXRXSpeed)
        {
            _connectingTo = connectingTo;
            _connectionType = connectionType;
            _description = description;
            _channel = channel;
            _baselineRSSI = baselineRSSI;
            _baselineSNR = baselineSNR;
            _tXRXSpeed = tXRXSpeed;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="networkNodes"></param>
        public Connection(Connection connection)
        {
            _connectingTo = connection._connectingTo;
            _connectionType = connection._connectionType;
            _description = connection._description;
            _channel = connection._channel;
            _baselineRSSI = connection._baselineRSSI;
            _baselineSNR = connection._baselineSNR;
            _tXRXSpeed = connection._tXRXSpeed;
        }

        #region Properties

        /// <summary>
        /// This is the Guid of the device or node that this connection connects to.
        /// </summary>
        public Guid ConnectingTo
        {
            get { return _connectingTo; }
            set { _connectingTo = value; }
        }

        /// <summary>
        /// This is the type of connection.
        /// </summary>
        public ConnectionTypeEnum ConnectionType
        {
            get { return _connectionType; }
            set { _connectionType = value; }
        }

        /// <summary>
        /// This is a description of the connection.
        /// </summary>
        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        /// <summary>
        /// The channel of the connection.
        /// </summary>
        public double Channel
        {
            get { return _channel; }
            set { _channel = value; }
        }

        /// <summary>
        /// The RSSI of the connection.
        /// </summary>
        public double BaselineRSSI
        {
            get { return _baselineRSSI; }
            set { _baselineRSSI = value; }
        }

        /// <summary>
        /// The SNR of the connection.
        /// </summary>
        public double BaselineSNR
        {
            get { return _baselineSNR; }
            set { _baselineSNR = value; }
        }

        /// <summary>
        /// The speed of the connection.
        /// </summary>
        public double TXRXSpeed
        {
            get { return _tXRXSpeed; }
            set { _tXRXSpeed = value; }
        }

        #endregion

        public enum ConnectionTypeEnum
        {
            [Description("At60 GHz Wireless")]
            At60_GHz_Wireless,
            [Description("At80 GHz Wireless")]
            At80_GHz_Wireless,
            [Description("At24 GHz Wireless")]
            At_24GHz_Wireless,
            [Description("At5 GHz Wireless")]
            At_5GHz_Wireless,
            [Description("Wired Ethernet")]
            Wired_Ethernet,
            [Description("Wired Fiber Optic")]
            Wired_Fiber_Optic,
            [Description("VPN Tunnel")]
            VPN_Tunnel,
            [Description("Customer Owned Connection")]
            Customer_Owned_Connection
        }

        #region Private

        /// <summary>
        /// This is the Guid of the device or node that this connection connects to.
        /// </summary>
        Guid _connectingTo;

        /// <summary>
        /// This is the type of connection.
        /// </summary>
        ConnectionTypeEnum _connectionType;

        /// <summary>
        /// This is a description of the connection.
        /// </summary>
        string _description;

        /// <summary>
        /// The channel of the connection.
        /// </summary>
        double _channel;

        /// <summary>
        /// The RSSI of the connection.
        /// </summary>
        double _baselineRSSI;

        /// <summary>
        /// The SNR of the connection.
        /// </summary>
        double _baselineSNR;

        /// <summary>
        /// The speed of the connection.
        /// </summary>
        double _tXRXSpeed;

        #endregion
    }
}
