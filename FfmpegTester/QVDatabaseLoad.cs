using QVDatabase;

namespace FfmpegTester
{
    public class QVDatabaseLoad
    {
        public event EventHandler LoadedNewQVDatabase;

        public QVDatabaseLoad()
        {
            _loadQVDatabase = new LoadQVDatabase();
            lock (_loadQVDatabase.QVDatabaseLock)
            {
                _loadQVDatabase.LoadedSignedQVDatabaseFromFileEvent += _loadQVDatabase_LoadedSignedQVDatabaseFromFileEvent;
                string exceptionErrorMessage;
//                string databasePath = AppDataValues.GetAppDataValues(null, new string[] { "DatabasePath" })[0];
                string databasePath = "..\\RIV_DEMO_CURRENT\\";
                _filenameUnsigned = Path.Combine(
                    databasePath,
                    "LeverageQuickViewData.xml");
                _filenameSigned = Path.Combine(
                    databasePath,
                    "VMSData",
                    "LeverageQuickViewData_Signed.xml");
                _folderUserSetting = Path.Combine(
                    databasePath,
                    "UserSetting");
                bool databaseLoadedOk;
                _loadQVDatabase.LoadQVDatabaseFromFile(
                    _filenameUnsigned,
                    false,
                    _filenameSigned,
                    true,
                    _folderUserSetting,
                    out databaseLoadedOk,
                    out exceptionErrorMessage);
            }
        }

        private void _loadQVDatabase_LoadedSignedQVDatabaseFromFileEvent(object? sender, LoadQVDatabase.LoadedQVDatabaseFromFileEventArgs e)
        {
            if (e.LoadedOk)
            {
                LoadedNewQVDatabase?.Invoke(sender, new EventArgs());
            }
        }

        /// <summary>
        /// This function will serialize the QVDatabase to a string.  
        /// </summary>
        /// <returns>The XML data as a string.</returns>
        public async Task<string> SerializeQVDatabaseToStringAsync()
        {
            Task<string> task;
            lock (_loadQVDatabase.QVDatabaseLock)
            {
                task = _loadQVDatabase.SerializeQVDatabaseToStringAsync(_loadQVDatabase.QVDatabaseAccess);
            }
            return await task;
        }

        /// <summary>
        /// This is used to lock the database before GetQVDatabaseAccess is used.
        /// </summary>
        /// <returns></returns>
        public object QVDatabaseLock
        {
            get { return _loadQVDatabase.QVDatabaseLock; }
        }

        /// <summary>
        /// Gets access to the QVDatabase.  
        /// GetQVDatabaseLock must be used to lock the database first.
        /// </summary>
        /// <returns></returns>
        public Database QVDatabaseAccess
        {
            get { return _loadQVDatabase.QVDatabaseAccess; }
        }

        /// <summary>
        /// Get the name of the unsigned metadata file.
        /// </summary>
        public string FilenameUnsigned { get { return _filenameUnsigned; } }
        /// <summary>
        /// Get the name of the signed metadata file.
        /// </summary>
        public string FilenameSigned { get { return _filenameSigned; } }
        /// <summary>
        /// Get the name of the user setting file.
        /// </summary>
        public string FolderUserSetting { get { return _folderUserSetting; } }

        private QVDatabase.LoadQVDatabase _loadQVDatabase;
        private string _filenameUnsigned;
        private string _filenameSigned;
        private string _folderUserSetting;
    }
}
