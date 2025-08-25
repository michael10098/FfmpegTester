using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Diagnostics;

namespace SharedObjects
{
    /// <summary>
    /// This class is used act as a server and wait for connections.
    /// When a connection is made, all data is sent to the ReceiveDataEvent.
    /// Currently Send functions are not used.  The may be used in the future.
    /// </summary>
    public class AsynchronousSocket
    {
        /// <summary>
        /// AsynchronousSocketTrace provides a method to trace what is happening inside
        /// this class.
        /// </summary>
        public TraceSwitch AsynchronousSocketTrace =
            new TraceSwitch("AsynchronousSocket", "Trace the AsynchronousSocket");

        /// <summary>
        /// Creates an AsynchronousSocket object
        /// </summary>
        public AsynchronousSocket()
        {
        }

        #region Delegates
        /// <summary>
        /// This is a delegate used to notify the user that data was received on the socket.
        /// </summary>
        /// <param name="stateObject"></param>
        public delegate void ReceiveDataEventHandler(
            StateObject stateObject);
        #endregion

        #region Events
        /// <summary>
        /// This event is invoked every time data is received from the socket.
        /// </summary>
        public event ReceiveDataEventHandler ReceiveDataEvent;
        #endregion

        /// <summary>
        /// Start listening on the given host and port
        /// </summary>
        /// <param name="port">The port to listen on.</param>
        /// <returns>True if successful.</returns>
        public bool StartListening(
            int port)
        {
            bool success = false;

            // Establish the local endpoint for the socket.
            // The DNS name of the computer
            // running the listener is "host.contoso.com".
            IPEndPoint localEndPoint = new IPEndPoint(IPAddress.Any, port);

            // Create a TCP/IP socket.
            Socket listener = new Socket(AddressFamily.InterNetwork,
                SocketType.Stream, ProtocolType.Tcp);

            // set the receive buffer size for later allocation of buffers
            _receiveBufferSize = listener.ReceiveBufferSize;

            // Bind the socket to the local endpoint and listen for incoming connections.
            try
            {
                listener.Bind(localEndPoint);
                listener.Listen(100);

                // Start an asynchronous socket to listen for connections.
                Trace.WriteLineIf(AsynchronousSocketTrace.TraceInfo,
                    "Waiting for a connection...");
                listener.BeginAccept(
                    new AsyncCallback(AcceptCallback),
                    listener);
                success = true;
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(AsynchronousSocketTrace.TraceInfo,
                    ex.ToString());
            }

            return success;
        }

        private void AcceptCallback(IAsyncResult ar)
        {
            // Get the socket that handles the client request.
            Socket listener = (Socket)ar.AsyncState;
            Socket handler = null;
            bool endAcceptOk = false;
            try
            {
                handler = listener.EndAccept(ar);
                endAcceptOk = true;
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(AsynchronousSocketTrace.TraceInfo,
                    ex.ToString());
            }

            // see if the end accept was ok
            if (endAcceptOk == true)
            {
                Trace.WriteLineIf(AsynchronousSocketTrace.TraceInfo,
                    "Client connected endpoint = " + handler.RemoteEndPoint);

                // Create the state object.
                StateObject state = new StateObject(_receiveBufferSize);
                state.WorkSocket = handler;
                try
                {
                    handler.BeginReceive(state.Buffer, 0, state.BufferSize, 0,
                        new AsyncCallback(ReadCallback), state);
                }
                catch (Exception ex)
                {
                    Trace.WriteLineIf(AsynchronousSocketTrace.TraceInfo,
                        ex.ToString());
                }
            }

            try
            {
                // wait for another connection
                listener.BeginAccept(
                    new AsyncCallback(AcceptCallback),
                    listener);
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(AsynchronousSocketTrace.TraceInfo,
                    ex.ToString());
            }
        }

        private void ReadCallback(IAsyncResult ar)
        {
            String content = String.Empty;

            // Retrieve the state object and the handler socket
            // from the asynchronous state object.
            StateObject stateObject = (StateObject)ar.AsyncState;
            Socket handler = stateObject.WorkSocket;

            int bytesRead = 0;
            bool endReceiveOk = false;
            try
            {
                // Read data from the client socket. 
                bytesRead = handler.EndReceive(ar);
                endReceiveOk = true;
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(AsynchronousSocketTrace.TraceInfo,
                    ex.ToString());
            }

            // If bytesRead is greater than zero then data has arrived.
            // if bytesRead is equal to zero then the socket has closed.
            if (bytesRead > 0 && endReceiveOk == true)
            {
                // incicate how many bytes were read
                stateObject.BytesRead = bytesRead;
                Trace.WriteLineIf(AsynchronousSocketTrace.TraceInfo,
                    "Receive " + bytesRead + " bytes from endpoint = " + handler.RemoteEndPoint);
                // send an event indicating data has been received
                if (ReceiveDataEvent != null)
                {
                    ReceiveDataEvent.Invoke(stateObject);
                }

                try
                {
                    // Not all data received. Get more.
                    handler.BeginReceive(stateObject.Buffer, 0, stateObject.BufferSize, 0,
                        new AsyncCallback(ReadCallback), stateObject);
                }
                catch (Exception ex)
                {
                    Trace.WriteLineIf(AsynchronousSocketTrace.TraceInfo,
                        ex.ToString());
                }
            }
        }

        /// <summary>
        /// Send data back to the socket.
        /// </summary>
        /// <param name="handler">The socket to send data to.</param>
        /// <param name="data">The data to send.</param>
        public void Send(Socket handler, String data)
        {
            // Convert the string data to byte data using ASCII encoding.
            byte[] byteData = Encoding.ASCII.GetBytes(data);

            try
            {
                // Begin sending the data to the remote device.
                handler.BeginSend(byteData, 0, byteData.Length, 0,
                    new AsyncCallback(SendCallback), handler);
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(AsynchronousSocketTrace.TraceInfo,
                    ex.ToString());
            }
        }

        private void SendCallback(IAsyncResult ar)
        {
            try
            {
                // Retrieve the socket from the state object.
                Socket handler = (Socket)ar.AsyncState;

                // Complete sending the data to the remote device.
                int bytesSent = handler.EndSend(ar);
                Trace.WriteLineIf(AsynchronousSocketTrace.TraceInfo,
                    "Sent " + bytesSent + " bytes to endpoint = " + handler.RemoteEndPoint);
            }
            catch (Exception ex)
            {
                Trace.WriteLineIf(AsynchronousSocketTrace.TraceInfo,
                    ex.ToString());
            }
        }

        /// <summary>
        /// State object for reading client data asynchronously
        /// </summary>
        public class StateObject
        {
            /// <summary>
            /// Creates a new state object
            /// </summary>
            /// <param name="bufferSize">The size of the buffer that will be used for the socket.</param>
            public StateObject(
                int bufferSize)
            {
                BufferSize = bufferSize;
                Buffer = new byte[BufferSize];
            }

            /// <summary>
            /// Client  socket.
            /// </summary>
            public Socket WorkSocket = null;
            /// <summary>
            /// Size of receive buffer.
            /// </summary>
            public int BufferSize;
            /// <summary>
            /// Receive buffer.
            /// </summary>
            public byte[] Buffer = null;
            /// <summary>
            /// How many bytes were read.
            /// </summary>
            public int BytesRead;
            /// <summary>
            /// An object that stores the state of the StateObject.
            /// </summary>
            public object State;
        }

        int _receiveBufferSize = 0;
    }
}
