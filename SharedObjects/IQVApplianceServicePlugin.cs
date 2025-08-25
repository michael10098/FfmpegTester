using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using QVDatabase;
using Quartz;

namespace SharedObjects
{
    /// <summary>
    /// This defines the structure of the QVApplianceService plugins.
    /// It is used for plugins that are customer specific additions to the code.
    /// </summary>
    public interface IQVApplianceServicePlugin : IDisposable
    {
        /// <summary>
        /// This returns the name of this plugin.
        /// </summary>
        string PluginName { get; }

        /// <summary>
        /// This executes the plugin.
        /// </summary>
        /// <param name="databasePath">The path to the database.</param>
        /// <param name="loadQVDatabase">The already opened QVDatabase.</param>
        /// <param name="scheduler">The already opened scheduler.</param>
        void Execute(
            string databasePath,
            LoadQVDatabase loadQVDatabase,
            IScheduler scheduler);
    }
}
