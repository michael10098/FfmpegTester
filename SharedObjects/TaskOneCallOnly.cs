using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Threading;

namespace SharedObjects
{
    /// <summary>
    /// This class has a function called OneCallOnly.
    /// This function makes sure that functionToCall is called only one call at a time by a task.
    /// When a second call is made to the functionToCall using OneCallOnly, it will make sure that
    /// the last call is completed before it calls the functionToCall again.  This is all done in
    /// background tasks.  
    /// </summary>
    /// <typeparam name="T">The type that will be return from the functionToCall.</typeparam>
    public class TaskOneCallOnly<T>
    {
        /// <summary>
        /// This calls functionToCall only one at a time.
        /// </summary>
        /// <param name="functionToCallAsync">The function to call.  It has a return type of T.</param>
        /// <param name="exception">This action is called if an exception occurs in the call to functionToCall.</param>
        /// <returns>A task to wait on.</returns>
        internal async Task OneCallOnlyAsync(
            Func<Task<T>> functionToCallAsync,
            Action<Exception, string> exception)
        {
            _cts?.Cancel();
            using (CancellationTokenSource cts = new CancellationTokenSource())
            {
                _cts = cts;
                Task<T> previousTask = _latestTask;
                if (previousTask != null)
                {
                    try
                    {
                        await previousTask;
                    }
                    catch (Exception ex)
                    {
                        exception(ex, "AddIncidentAsync exception in previousTask");
                    }
                }
                try
                {
                    Task<T> newTask = functionToCallAsync();
                    _latestTask = newTask;
                    await newTask;
                }
                catch (Exception ex)
                {
                    exception(ex, "AddIncidentAsync exception in newTask");
                }
                if (_cts == cts)
                    _cts = null;
            }
        }

        CancellationTokenSource _cts = null;
        Task<T> _latestTask = null;
    }
}
