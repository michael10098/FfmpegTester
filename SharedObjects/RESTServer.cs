using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.Threading;
using log4net;

namespace SharedObjects
{
    /// <summary>
    /// This class implements a REST server.
    /// </summary>
    public class RESTServer : IDisposable
    {
        ILog _log = LogManager.GetLogger(typeof(RESTServer));

        /// <summary>
        /// Starts a REST server.  
        /// </summary>
        /// <param name="prefixes">
        /// These are the prefixes that are used to open the network traffic.
        /// Normally there is just one prefix.  An example would be "http://*:8123/".
        /// This would open the communications for port 8123.
        /// </param>
        /// <param name="sessionAction">
        /// This is the action taken when the session gets an incoming request.
        /// </param>
        /// <param name="exceptionAction">
        /// If an exception occurs within one of the tasks or the sessionAction, then the exception 
        /// will be reported in this action.
        /// </param>
        public RESTServer(
            string[] prefixes,
            Action<HttpListenerContext> sessionAction,
            Action<Exception> exceptionAction)
        {
            _sessionAction = sessionAction;
            _exceptionAction = exceptionAction;

            _cts = new CancellationTokenSource();
            CancellationToken ct = _cts.Token;

            _listener = new HttpListener();
            foreach (string prefix in prefixes)
                _listener.Prefixes.Add(prefix);
            _listener.Start();

            Task.Run(() => {
                while (true)
                {
                    if (ct.IsCancellationRequested) return;

                    try
                    {
                        NonblockingListener();
                    }
                    catch (Exception ex)
                    {
                        _log.Error("NonblockingListener exception", ex);
                        Exception ex2 = new Exception("NonblockingListener exception", ex);
                        _exceptionAction(ex2);
                    }
                }
            }, ct);
        }

        public void Dispose()
        {
            if (_disposed == false)
            {
                _disposed = true;

                _cts.Cancel();
                _listener.Close();
            }
        }

        private void NonblockingListener()
        {
            IAsyncResult result = _listener.BeginGetContext(ListenerCallback, _listener);
            result.AsyncWaitHandle.WaitOne();
        }

        private void ListenerCallback(IAsyncResult result)
        {
            CancellationToken ct = _cts.Token;
            if (ct.IsCancellationRequested) return;

            _listener = (HttpListener)result.AsyncState;

            HttpListenerContext context = null;
            try
            {
                context = _listener.EndGetContext(result);
            }
            catch (Exception ex)
            {
                _log.Error("EndGetContext exception", ex);
                Exception ex2 = new Exception("EndGetContext exception", ex);
                _exceptionAction(ex2);
            }

            if (context != null)
            {
                try
                {
                    //processing code
                    _sessionAction(context);
                }
                catch (Exception ex)
                {
                    _log.Error("sessionAction exception", ex);
                    Exception ex2 = new Exception("sessionAction exception", ex);
                    _exceptionAction(ex2);
                }
            }
        }

        private bool _disposed = false;
        private HttpListener _listener;
        private CancellationTokenSource _cts;
        private Action<HttpListenerContext> _sessionAction;
        private Action<Exception> _exceptionAction;
    }
}
