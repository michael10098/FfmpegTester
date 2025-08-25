namespace FfmpegTester
{
    public static class Log4NetFunctions
    {
        public static void Start()
        {
            // start up the logging system
            // see if a path exists to the ProgramData
            String path = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) +
                "\\LeverageIS\\FusionManager";
            if (Directory.Exists(path) == false)
                // create the folder if it does not exist
                Directory.CreateDirectory(path);

            // setup the log4net logging system
            log4net.Layout.PatternLayout layout = new log4net.Layout.PatternLayout
            {
                ConversionPattern = "%utcdate{yyyy-MM-dd HH:mm:ss.fff} [%t] %-5p %c <%x> - %m - %F:%L%n"
            };
            layout.ActivateOptions();

            log4net.Appender.RollingFileAppender? appender = new log4net.Appender.RollingFileAppender
            {
                Name = "ALL_MSGS",
                File = Path.Combine(path, "Logs", "FMLogFile-All.log"),
                MaxFileSize = 10000000,
                MaxSizeRollBackups = 10,
                AppendToFile = true,
                RollingStyle = log4net.Appender.RollingFileAppender.RollingMode.Size,
                StaticLogFileName = true,
                Layout = layout
            };
            appender.ActivateOptions();

            log4net.Repository.Hierarchy.Hierarchy hierarchy =
                (log4net.Repository.Hierarchy.Hierarchy)log4net.LogManager.GetRepository();
            hierarchy.Root.AddAppender(appender);

#if DEBUG
            // in debug mode, log level all
            hierarchy.Root.Level = log4net.Core.Level.All;
#else
            // in non debug mode, log level info
            // TODO: 9879 change this back to info for the real release.
            hierarchy.Root.Level = log4net.Core.Level.All;
#endif

            log4net.Config.BasicConfigurator.Configure(hierarchy);
        }
    }
}
