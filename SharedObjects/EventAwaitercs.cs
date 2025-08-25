using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SharedObjects
{
    /// <summary>
    /// This function is designed so that if you are calling a function and expect to get a response back through an event, it will wait 
    /// for the event to occur.  The Awaiter function is the main function that does this.
    /// </summary>
    /// <typeparam name="TEventArgs">This is the events EventArgs type.</typeparam>
    public class EventAwaiter<TEventArgs>
    {
        /// <summary>
        /// Gets the 
        /// </summary>
        public TEventArgs CurEventArgs
        {
            get { return _curEventArgs; }
        }
        private TaskCompletionSource<TEventArgs> _eventArrived = new TaskCompletionSource<TEventArgs>();
        private TEventArgs _curEventArgs;
        private Func<bool> _conditionCheck;

        /// <summary>
        /// This starts an event awaiter.
        /// </summary>
        /// <param name="callTask">An action that is a task.</param>
        /// <param name="conditionCheck">The condition to check.</param>
        /// <param name="subscribe">An action where the event needs to subscribe.</param>
        /// <param name="unsubscribe">An Action were the event needs to unsubscribe.</param>
        /// <param name="ct">A cancellation to cancel this task.  Use CancellationToken.none if it is not needed.</param>
        /// <param name="timeout">The amount of time for the event to happen.</param>
        /// <returns></returns>
        async public Task<TEventArgs> AwaiterAsync(
            Action callTask,
            Func<bool> conditionCheck,
            Action<EventHandler<TEventArgs>> subscribe,
            Action<EventHandler<TEventArgs>> unsubscribe,
            CancellationToken ct,
            int timeout)
        {
            _conditionCheck = conditionCheck;
            subscribe(Subscription);
            try
            {
                callTask();
                Task delayTask;
                    delayTask = Task.Delay(timeout, ct);
                Task eventTask = _eventArrived.Task;
                await Task.WhenAny(new Task[] { delayTask, eventTask });
                if (eventTask.IsCompleted)
                    return _eventArrived.Task.Result;
                else
                {
                    if (delayTask.IsCanceled)
                        throw new OperationCanceledException();
                    else
                        throw new TimeoutException();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                unsubscribe(Subscription);
            }
        }

        private EventHandler<TEventArgs> Subscription => (s, e) =>
        {
            _curEventArgs = e;
            if (_conditionCheck())
                _eventArrived.TrySetResult(e);
        };
    }
}
