using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks;

namespace QVDatabase
{
    public class LoadQVDatabase : IDisposable
    {
        // This is the public/private key used to sign the XML Database
        const string PublicPrivateKey =
            "<RSAKeyValue><Modulus>0bNh78M00zAnCUYkPUzdjUX8rnleJlC7OthdtABsinCWiNGpTalyiYYILnjjspeJIU4VpM1PLS/fZhbhEOf+Uc1HY+mbM8JT4w4LzMpFuutbw/BEFu4TxFG3oPdKoJR0yGnBnfHftx/IdjURF9pvhh8yGE52ypOYhlz8lvs3T2E=</Modulus><Exponent>AQAB</Exponent><P>3mLzphR3lvUkcYCrxjXQ3BtGa1f3Jh6dkNHTW/4ubAh+ZAmzsO/K9Sr4tQwkhLFpZ776c1aLcylS1hv6ydW/Vw==</P><Q>8WWQf1jz4fsEhMBN5Kp09GkkLt4fs5EltSgeDqyZ0bbW5S4eJBBtsp8puqNWOOzZa0HocQWKX/v4EaGCZHEMBw==</Q><DP>t1HKl7V3f7FFAWuYLiRer5KsUgCJc5r5OFA/cy3tBpFZ3w1AWzLQk5mAu33u/JNi2GrN+hX1jlEaP/WAnrDcsQ==</DP><DQ>ekuMIxg7pjb3mRGb5Mb+rXw+2oep490bD2YdpC2JWBebU0xD9N1l1eKQz39EhV5o38/qJKg77FjI2pXKa3xiLQ==</DQ><InverseQ>j8S6sWvHvLDNfbG0nEtiEVToKpeOT8dfOakNe2zqJoQxFHXJPolINIdje30rUJbT4kc8uQ8KnY4uk8jEADZN1w==</InverseQ><D>iRU03qHDdJMz0ZIyuof3BRVNW1knvPBllNBAYR0t10pGfeZhQM2WfGRMEOUiJGt/T3BWIce9DJMQ/RHTy1N9IhlayTjbnOSs9sf65QzPLECBqnrg6BhsT2q3c30AOVJlh38r1WzChVA3x9duOmDOQ6oZOQvFrYdpTOMWfu1EBWk=</D></RSAKeyValue>";

        public LoadQVDatabase()
        {
            _fileWatcherHandlerSigned.FileChangedEvent += _fileWatcherHandlerSigned_FileChangedEvent;
            _fileWatcherHandlerUnsigned.FileChangedEvent += _fileWatcherHandlerUnsigned_FileChangedEvent;
            _fileWatcherHandlerUserSetting.FileChangedEvent += _fileWatcherHandlerUserSetting_FileChangedEvent;
        }

        public void Dispose()
        {
            UnlockUnsignedFileLock();
            _fileWatcherHandlerSigned.Dispose();
            _fileWatcherHandlerUnsigned.Dispose();
            _fileWatcherHandlerUserSetting.Dispose();
        }

        /// <summary>
        /// Get the QVDatabase.  Must lock QVDatabase every time this variable is accessed.
        /// </summary>
        public QVDatabase.Database QVDatabaseAccess
        {
            get { return _qVDatabase; }
        }

        /// <summary>
        /// This object must be locked whenver QVDatabase is accessed.
        /// </summary>
        public object QVDatabaseLock
        {
            get { return _qVDatabaseLock; }
        }

        /// <summary>
        /// This event indicates that the signed database was just loaded from the file.
        /// </summary>
        public event EventHandler<LoadedQVDatabaseFromFileEventArgs> LoadedSignedQVDatabaseFromFileEvent;

        /// <summary>
        /// This event indicates that the signed file has changed.  It is triggered from the file watcher.
        /// </summary>
        public event EventHandler <QVDatabaseFileChangedArgs> SignedQVDatabaseFileChangedEvent;

        /// <summary>
        /// This event indicates that the unsigned file has changed by a maintainer.  It is triggered from the file watcher.
        /// </summary>
        public event EventHandler<QVDatabaseFileChangedArgs> UnsignedQVDatabaseFileChangedEvent;

        /// <summary>
        /// This event indicates that a UserSetting file has changed by a maintainer.  It is triggered from the file watcher.
        /// </summary>
        public event EventHandler<QVDatabaseFileChangedArgs> UserSettingFileChangedEvent;

        private void _fileWatcherHandlerSigned_FileChangedEvent(object sender, FileWatcherHandler.FileChangedArgs e)
        {
            if (e.Filename == _fileNameSigned)
            {
                // the database file has changed
                // reload it if the _automaticLoadDatabaseChanges is true
                if (_automaticLoadDatabaseChanges == true)
                {
                    bool databaseLoadedOk;
                    bool usingBackupDatabase;
                    string exceptionErrorMessage;
                    lock (QVDatabaseLock)
                    {
                        LoadQVDatabaseFromFile(
                            _fileNameUnsigned,
                            false,
                            _fileNameSigned,
                            true,
                            _backupFilename,
                            string.Empty,
                            out databaseLoadedOk,
                            out usingBackupDatabase,
                            out exceptionErrorMessage);
                    }
                }

                // send an event to indicate that the QV database file has changed
                SignedQVDatabaseFileChangedEvent?.Invoke(this, new QVDatabaseFileChangedArgs(_fileNameSigned));
            }
        }

        private void _fileWatcherHandlerUnsigned_FileChangedEvent(object sender, FileWatcherHandler.FileChangedArgs e)
        {
            if (e.Filename == _fileNameUnsigned)
            {
                // send an event to indicate that the QV database file has changed
                UnsignedQVDatabaseFileChangedEvent?.Invoke(this, new QVDatabaseFileChangedArgs(_fileNameUnsigned));
            }
        }

        private void _fileWatcherHandlerUserSetting_FileChangedEvent(object sender, FileWatcherHandler.FileChangedArgs e)
        {
            UserSettingFileChangedEvent?.Invoke(this, new QVDatabaseFileChangedArgs(e.Filename));
        }

        /// <summary>
        /// This is used to load a database that does not require loading a backup database.
        /// </summary>
        /// <param name="filename">The filename of the database.</param>
        /// <param name="automaticLoadDatabaseChanges">
        /// If true, actives a filewatcher that will reload the database if the database 
        /// file has changed.</param>
        /// <param name="lockFileForWrite">This locks the file so that we can write to it but prevent others from writing to it.</param>
        /// <param name="databaseLoadedOk">
        /// This is true if the database was loaded ok.  
        /// If we are using the backup or not and we failed to load, this is false.</param>
        /// <param name="exceptionErrorMessage">This is the exception message if there was a problem loading the database.</param>
        /// <param name="folderUserSetting">If this is non empty, then it starts watching the UserSetting folder that is listed in this folder.</param>
        /// <returns>True if successful in loading the filename.  False if the filename is not loaded correctly.</returns>
        public void LoadQVDatabaseFromFile(
            string filenameUnsigned,
            bool lockUnsignedFileForWrite,
            string filenameSigned,
            bool automaticLoadDatabaseChanges,
            string folderUserSetting,
            out bool databaseLoadedOk,
            out string exceptionErrorMessage)
        {
            bool usingBackupDatabase;
            LoadQVDatabaseFromFile(
                filenameUnsigned,
                lockUnsignedFileForWrite,
                filenameSigned,
                automaticLoadDatabaseChanges,
                "",
                folderUserSetting,
                out databaseLoadedOk,
                out usingBackupDatabase,
                out exceptionErrorMessage);
        }

        /// <summary>
        /// This loads a database and uses a backup database if there is a failure to load.
        /// </summary>
        /// <param name="filename">The filename of the database.</param>
        /// <param name="automaticLoadDatabaseChanges">
        /// If true, actives a filewatcher that will reload the database if the database 
        /// file has changed.</param>
        /// <param name="lockFileForWrite">This locks the file so that we can write to it but prevent others from writing to it.</param>
        /// <param name="backupFilename">
        /// This is the backup filename to use if the filename cannot be loaded.
        /// When the filename is loaded successfully, a copy is saved to the backupFilename.</param>
        /// <param name="databaseLoadedOk">
        /// This is true if the database was loaded ok.  
        /// If we are using the backup or not and we failed to load, this is false.</param>
        /// <param name="usingBackupDatabase">This is true if the backupFilename was loaded ok.</param>
        /// <param name="exceptionErrorMessage">This is the exception message if there was a problem loading the database.</param>
        /// <param name="folderUserSetting">If this is non empty, then it starts watching the UserSetting folder that is listed in this folder.</param>
        /// <returns>True if successful in loading the filename.  False if the filename is not loaded correctly.</returns>
        public void LoadQVDatabaseFromFile(
            string filenameUnsigned,
            bool lockUnsignedFileForWrite,
            string filenameSigned,
            bool automaticLoadDatabaseChanges,
            string backupFilename,
            string folderUserSetting,
            out bool databaseLoadedOk,
            out bool usingBackupDatabase,
            out string exceptionErrorMessage)
        {
            _fileNameUnsigned = filenameUnsigned;
            _fileNameSigned = filenameSigned;
            _folderUserSetting = folderUserSetting;
            _automaticLoadDatabaseChanges = automaticLoadDatabaseChanges;
            _backupFilename = backupFilename;

            // open the database
            bool loadedOk = false;
            lock (QVDatabaseLock)
            {
                loadedOk = LoadQVDatabaseFile(
                    filenameUnsigned,
                    lockUnsignedFileForWrite,
                    filenameSigned,
                    out exceptionErrorMessage);

                // see if we should try to use the backup of this database
                if (_backupFilename != "")
                {
                    // see if the file was loaded ok
                    if (loadedOk)
                    {
                        // save the backup
                        string error;
                        SaveQVDatabaseToUnsignedFile(
                            _backupFilename,
                            out error,
                            _qVDatabase);

                        _databaseLoadedOk = true;
                        _usingBackupDatabase = false;
                    }
                    else
                    {
                        bool backupLoadedOk = false;
                        string exceptionErrorMessageForBackup = "";
                        backupLoadedOk = LoadQVDatabaseFile(
                            _backupFilename,
                            lockUnsignedFileForWrite,
                            string.Empty,
                            out exceptionErrorMessageForBackup);

                        if (backupLoadedOk == true)
                        {
                            _databaseLoadedOk = false;
                            _usingBackupDatabase = true;
                        }
                        else
                        {
                            exceptionErrorMessage += "\r\nBackup did not load - " + exceptionErrorMessageForBackup;
                            _databaseLoadedOk = false;
                            _usingBackupDatabase = false;
                        }
                    }
                }
                else
                {
                    if (loadedOk == true)
                    {
                        _databaseLoadedOk = true;
                        _usingBackupDatabase = false;
                    }
                    else
                    {
                        _databaseLoadedOk = false;
                        _usingBackupDatabase = false;
                    }
                }
                                
                // make the dictionaries for fast access
                _qVDatabase.MakeDictionaries();

                // reorganize the database for obsolete fields
                FinishReorganizeQVDatabase(_qVDatabase);
                
                // announce that the database has changed
                LoadedSignedQVDatabaseFromFileEvent?.Invoke(this, new LoadedQVDatabaseFromFileEventArgs(filenameSigned, loadedOk, exceptionErrorMessage));

                // only start the file watchers if we loaded ok
                if (loadedOk == true)
                {
                    // Are we using the filenameSigned
                    if (_fileNameSigned != string.Empty)
                    {
                        // monitor the signed database for changes
                        string currentFilePath = Path.GetDirectoryName(_fileNameSigned);
                        _fileWatcherHandlerSigned.Setup(
                            currentFilePath,
                            Path.GetFileName(_fileNameSigned));
                    }

                    if (_fileNameUnsigned != string.Empty)
                    {
                        // monitor the unsigned database for changes
                        string currentFilePath = Path.GetDirectoryName(_fileNameUnsigned);
                        _fileWatcherHandlerUnsigned.Setup(
                            currentFilePath,
                            Path.GetFileName(_fileNameUnsigned));
                    }

                    if (_folderUserSetting != string.Empty)
                    {
                        // monitor the UserSetting folder for changes
                        // make sure the UserSetting folder is created
                        if (Directory.Exists(_folderUserSetting) == false)
                            Directory.CreateDirectory(_folderUserSetting);
                        // start monitoring this folder for changes
                        _fileWatcherHandlerUserSetting.Setup(
                            _folderUserSetting,
                            "user_*.xml");
                    }
                }
            }

            // set the exception error message
            _exceptionErrorMessage = exceptionErrorMessage;

            // return the indicators to show if the database loaded ok.
            databaseLoadedOk = _databaseLoadedOk;
            usingBackupDatabase = _usingBackupDatabase;
        }

        /// <summary>
        /// This function will save the QVDatabase to a file that is not signed.  
        /// This function is used only by the VMS Viewer to save the database.
        /// The next step after saving is the approval.  To approve, a "Load New Database" message
        /// is sent to the Detect Appliance.  The Detect Appliance calls the SignQVDatabase to create a signed database.
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="error"></param>
        /// <param name="qVDatabase"></param>
        /// <returns></returns>
        public bool SaveQVDatabaseToUnsignedFile(
            string filenameUnsigned,
            out string error,
            QVDatabase.Database qVDatabase)
        {
            bool savedOk = false;
            XmlSerializer serializer = GetSerializerForQVDatabase();
            error = "";

            try
            {
                if (_fileStreamUnsigned == null)
                    _fileStreamUnsigned = new FileStream(filenameUnsigned, FileMode.OpenOrCreate, FileAccess.Write);
                _fileStreamUnsigned.SetLength(0);
                serializer.Serialize(_fileStreamUnsigned, qVDatabase);

                savedOk = true;
            }
            catch (Exception ex)
            {
                // a problem has occured with saving the file
                if (ex.GetType() == typeof(IOException))
                    error = String.Format("Error saving unsigned file. {0}", ex.Message);
                else if (ex.GetType() == typeof(UnauthorizedAccessException))
                    error = String.Format("Error Saving unsigned file.  This unsigned file is read only. {0}", ex.Message);
                else if (ex.GetType() == typeof(InvalidOperationException))
                    error = String.Format("Error serializing unsigned file. {0}", ex.Message);
            }
            finally
            {
                if (_fileStreamUnsigned != null)
                {
                    _fileStreamUnsigned.Close();
                    _fileStreamUnsigned = null;
                }
            }

            return savedOk;
        }

        /// <summary>
        /// This function will save the QVDatabase to a file that is is signed.  
        /// This function is used only by the Detect Appliance to save the database.
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="error"></param>
        /// <param name="qVDatabase"></param>
        /// <returns></returns>
        public bool SaveQVDatabaseToSignedFile(
            string filenameUnsigned,
            string filenameSigned,
            out string error,
            QVDatabase.Database qVDatabase)
        {
            bool savedOk = false;
            error = string.Empty;

            try
            {
                SaveDatabaseFileWithSignature(
                    filenameSigned,
                    qVDatabase);

                savedOk = true;
            }
            catch (Exception ex)
            {
                // a problem has occured with saving the file
                if (ex.GetType() == typeof(IOException))
                    error = String.Format("Error saving signed file. {0}", ex.Message);
                else if (ex.GetType() == typeof(UnauthorizedAccessException))
                    error = String.Format("Error Saving signed file.  This signed file is read only. {0}", ex.Message);
                else if (ex.GetType() == typeof(InvalidOperationException))
                    error = String.Format("Error serializing signed file. {0}", ex.Message);
            }

            return savedOk;
        }

        /// <summary>
        /// This function will serialize the QVDatabase to a string.  
        /// </summary>
        /// <param name="qVDatabase">The database to serialize from.</param>
        /// <returns>The XML data as a string.</returns>
        public async Task<string> SerializeQVDatabaseToStringAsync(QVDatabase.Database qVDatabase)
        {
            XmlSerializer serializer = GetSerializerForQVDatabase();
            using (MemoryStream ms = new MemoryStream())
            {
                serializer.Serialize(ms, qVDatabase);
                ms.Position = 0;
                using (StreamReader sr = new StreamReader(ms))
                    return (await sr.ReadToEndAsync());
            }
        }

        /// <summary>
        /// If the FileStream is open, then close it.  This what if the FileStream is locked, it will be unlocked.
        /// </summary>
        public void UnlockUnsignedFileLock()
        {
            if (_fileStreamUnsigned != null)
            {
                _fileStreamUnsigned.Close();
                _fileStreamUnsigned = null;
            }
        }

        private bool LoadQVDatabaseFile(
            string filenameUnsigned,
            bool lockUnsignedFileForWrite,
            string filenameSigned,
            out string exceptionErrorMessage)
        {
            object test = null;
            exceptionErrorMessage = "";
            bool loadedOk = true;
            FileStream fileStream = null;

            if (lockUnsignedFileForWrite == true)
            {
                // see if the unsigned data file does not exist
                if (Task.Run<Exists.ExistsResult>(async () => await Exists.FileExistsAsync(filenameUnsigned, 10000)).Result.Exists == false)
                {
                    // the unsigned database does not exist
                    exceptionErrorMessage = filenameUnsigned + " does not exist";
                    loadedOk = false;
                }
                else
                {
                    // try to lock the unsigned file
                    try
                    {
                        // wait for the unsigned file to load
                        _fileStreamUnsigned = WaitForFile(filenameUnsigned, true);
                    }
                    catch (Exception ex)
                    {
                        // if the filestream is open, then close the filestream
                        if (_fileStreamUnsigned != null)
                        {
                            _fileStreamUnsigned.Close();
                            _fileStreamUnsigned = null;
                        }
                        // a problem has occured with locking the file
                        exceptionErrorMessage = filenameUnsigned + " failed to lock Exception Message: " + ex.Message;
                        if (ex.InnerException != null)
                            exceptionErrorMessage += " Inner Exception Message: " + ex.InnerException.Message;

                        // see if an IOException error occurred.  If so, we assume that someone else is editing the database.
                        if (ex is IOException)
                            exceptionErrorMessage += "\r\nCould not lock the QuickView Database.  Someone else is editing the database.";
                        loadedOk = false;
                    }
                }
            }

            // see if the load is ok so far
            // if it is then open the signed database file
            if (loadedOk == true)
            {
                string filenameToLoad;
                bool fileIsSigned = false;
                // if the filenameSigned is empty then use the filenameUnsigned.
                // this would happen if we are loading the backup database
                if (filenameSigned == string.Empty)
                    filenameToLoad = filenameUnsigned;
                else
                {
                    filenameToLoad = filenameSigned;
                    fileIsSigned = true;
                }
                // try to load the file
                try
                {
                    // only check the file if it should have a signature.
                    // if a backup file is loading for the NVR, then there is no signature, so it will not be checked.
                    if (fileIsSigned == true)
                    {
                        // check the signature of the file
                        LoadXMLDatabaseFileAndVerifySignature(
                            filenameToLoad,
                            out _qVDatabase);
                    }
                    else
                    {
                        XmlSerializer serializer = GetSerializerForQVDatabase();
                        fileStream = WaitForFile(filenameToLoad, false);
                        BeginReorganizeQVDatabase();
                        test = serializer.Deserialize(fileStream) as QVDatabase.Database;

                        if (test != null)
                            _qVDatabase = test as QVDatabase.Database;
                    }
                }
                catch (Exception ex)
                {
                    // if the filestream is open, then close the filestream
                    if (_fileStreamUnsigned != null)
                    {
                        _fileStreamUnsigned.Close();
                        _fileStreamUnsigned = null;
                    }

                    // a problem has occured with loading the file
                    exceptionErrorMessage = filenameToLoad + " failed to open Exception Message: " + ex.Message;
                    if (ex.InnerException != null)
                        exceptionErrorMessage += " Inner Exception Message: " + ex.InnerException.Message;
                    loadedOk = false;
                }
                finally
                {
                    // make sure to always close the fileStream
                    if (fileStream != null)
                        fileStream.Close();
                }
            }

            return loadedOk;
        }

        /// <summary>
        /// This function is used for serializing the QVDatabase.
        /// It provides a serializer that knows about all of the subclassed items.
        /// </summary>
        /// <returns></returns>
        private XmlSerializer GetSerializerForQVDatabase()
        {
            // make up a list of all the classes that are subclassed.
            // This way the serializer knows how to serialize the subclasses
            List<Type> subClasses = new List<Type>();
            subClasses.Add(typeof(AlarmScheduleProfile.MonthlySchedule));
            subClasses.Add(typeof(AlarmScheduleProfile.SimpleRepeatingSchedule));
            subClasses.Add(typeof(AlarmScheduleProfile.SingleSchedule));
            subClasses.Add(typeof(AlarmScheduleProfile.WeeklySchedule));
            subClasses.Add(typeof(AlarmScheduleProfile.YearlySchedule));

            // return the serializer
            XmlSerializer serializer = new XmlSerializer(typeof(QVDatabase.Database), subClasses.ToArray());

            serializer.UnknownElement += new XmlElementEventHandler(serializer_UnknownElement);

            return serializer;
        }

        void serializer_UnknownElement(object sender, XmlElementEventArgs e)
        {
            if (e.ObjectBeingDeserialized is Camera)
            {
                Camera camera = e.ObjectBeingDeserialized as Camera;
                // get an entry in the temp
                TempCameraObsoleteFields tempCameraObsoleteFields;
                if (_tempCameraObsoleteFieldsDictionary.TryGetValue(camera, out tempCameraObsoleteFields) == false)
                {
                    tempCameraObsoleteFields = new TempCameraObsoleteFields();
                    _tempCameraObsoleteFieldsDictionary.Add(camera, tempCameraObsoleteFields);
                }
                Guid guid;
                string innerText = e.Element.InnerText;
                switch (e.Element.Name)
                {
                    case "NVRIPAddress":
                        tempCameraObsoleteFields.NVRIPAddress = innerText;
                        break;
                    case "NVRGUID":
                        if (Guid.TryParse(innerText, out guid))
                            tempCameraObsoleteFields.NVRGUID = guid;
                        else
                            tempCameraObsoleteFields.NVRGUID = Guid.Empty;
                        break;
                    case "NVRGUIDSec":
                        if (Guid.TryParse(innerText, out guid))
                            tempCameraObsoleteFields.NVRGUIDSec = guid;
                        else
                            tempCameraObsoleteFields.NVRGUIDSec = Guid.Empty;
                        break;
                    case "NVRStreamURL":
                        tempCameraObsoleteFields.NVRStreamURL = innerText;
                        break;
                    case "NVRStreamProfile":
                        tempCameraObsoleteFields.NVRStreamProfile = innerText;
                        break;
                    case "NVRStreamType":
                        object o = Enum.Parse(typeof(Camera.NVRStreamTypeEnum), innerText);
                        Camera.NVRStreamTypeEnum? nVRStreamType = o as Camera.NVRStreamTypeEnum?;
                        if (nVRStreamType != null)
                            tempCameraObsoleteFields.NVRStreamType = (Camera.NVRStreamTypeEnum)nVRStreamType;
                        else
                            tempCameraObsoleteFields.NVRStreamType = Camera.NVRStreamTypeEnum.STREAM_TYPE_TCP;
                        break;
                    case "NVRWidth":
                        int width;
                        if (int.TryParse(innerText, out width))
                            tempCameraObsoleteFields.NVRWidth = width;
                        else
                            tempCameraObsoleteFields.NVRWidth = 0;
                        break;
                    case "NVRHeight":
                        int height;
                        if (int.TryParse(innerText, out height))
                            tempCameraObsoleteFields.NVRHeight = height;
                        else
                            tempCameraObsoleteFields.NVRHeight = 0;
                        break;
                    case "NVRDaysRecordingConfigured":
                        double daysRecordingConfigured;
                        if (double.TryParse(innerText, out daysRecordingConfigured))
                            tempCameraObsoleteFields.NVRDaysRecordingConfigured = daysRecordingConfigured;
                        else
                            tempCameraObsoleteFields.NVRDaysRecordingConfigured = 0;
                        break;
                }
            }
        }

        /// <summary>
        /// This is the starting function to start reorganizing the QVDatabsae.
        /// The FinishReorganizeQVDatabase will finish up the reorganizing.
        /// After this funciton is called, the database should be loaded.
        /// During the load, serializer_UnknownElement will be called for fields
        /// that are Obsolete.  All of the saved fields will be used to 
        /// reorganize the database.
        /// </summary>
        private void BeginReorganizeQVDatabase()
        {
            // clear out the list
            _tempCameraObsoleteFieldsDictionary.Clear();
        }

        /// <summary>
        /// This is the finishing function to finigh reorganizing the QVDatabsae.
        /// The FinishReorganizeQVDatabase will finish up the reorganizing.
        /// After this funciton is called, the database should be loaded.
        /// During the load, serializer_UnknownElement will be called for fields
        /// that are Obsolete.  All of the saved fields will be used to 
        /// reorganize the database.
        /// </summary>
        private void FinishReorganizeQVDatabase(Database qVDatabase)
        {
            List<CameraSystem> allCameraSystems = qVDatabase.CameraSystems.GetAllCameraSystemList();
            // after reorganizing the database, if callMakeDictionaries is true then a call should be made to the NVR.MakeDictionaries.
            bool callMakeDictionaries = false;

            foreach (KeyValuePair<Camera, TempCameraObsoleteFields> tempCameraObsoleteFieldsPair in _tempCameraObsoleteFieldsDictionary)
            {
                // Note: the field NVRIPAddres that is under the Cameras has been deprecated for a long time
                // so this code is unlikely to be used.  It is here just in case we run across a very old database.
                if (tempCameraObsoleteFieldsPair.Value.NVRIPAddress != null)
                {
                    NVR nVR = qVDatabase.NVRs.FindNVRIPAddress(tempCameraObsoleteFieldsPair.Value.NVRIPAddress);
                    if (nVR != null)
                    {
                        // Deprecated:  The NVRIPAddress is no longer used.  So record the Guid and make the NVRIPAddress empty.
                        if (tempCameraObsoleteFieldsPair.Value.NVRGUID == Guid.Empty)
                            tempCameraObsoleteFieldsPair.Value.NVRGUID = nVR.GUID;
                    }
                }

                if (tempCameraObsoleteFieldsPair.Value.NVRGUID != Guid.Empty)
                {
                    // find this NVR for the primary
                    NVR nVR2 = qVDatabase.NVRs.FindNVRGUID(tempCameraObsoleteFieldsPair.Value.NVRGUID);
                    if (nVR2 != null)
                    {
                        nVR2.NVRCameraParametersList.Add(
                            new NVRCameraParameters(
                                tempCameraObsoleteFieldsPair.Key.GUID,
                                true,
                                tempCameraObsoleteFieldsPair.Value.NVRStreamURL,
                                tempCameraObsoleteFieldsPair.Value.NVRStreamProfile,
                                tempCameraObsoleteFieldsPair.Value.NVRStreamType,
                                tempCameraObsoleteFieldsPair.Value.NVRWidth,
                                tempCameraObsoleteFieldsPair.Value.NVRHeight,
                                tempCameraObsoleteFieldsPair.Value.NVRDaysRecordingConfigured,
                                7.0,
                                320,
                                240,
                                2.0));
                        callMakeDictionaries = true;
                    }

                    // find this NVR for the secondary
                    NVR nVR3 = qVDatabase.NVRs.FindNVRGUID(tempCameraObsoleteFieldsPair.Value.NVRGUIDSec);
                    if (nVR3 != null)
                    {
                        nVR3.NVRCameraParametersList.Add(
                            new NVRCameraParameters(
                                tempCameraObsoleteFieldsPair.Key.GUID,
                                false,
                                tempCameraObsoleteFieldsPair.Value.NVRStreamURL,
                                tempCameraObsoleteFieldsPair.Value.NVRStreamProfile,
                                tempCameraObsoleteFieldsPair.Value.NVRStreamType,
                                tempCameraObsoleteFieldsPair.Value.NVRWidth,
                                tempCameraObsoleteFieldsPair.Value.NVRHeight,
                                tempCameraObsoleteFieldsPair.Value.NVRDaysRecordingConfigured,
                                7.0,
                                320,
                                240,
                                2.0));
                        callMakeDictionaries = true;
                    }
                }
            }

            // This code is here for backwards compatibility.
            // Reference 000001: Once we get to this version of code or higher for all customers, this code should be removed along with the User.GroupReference parameter.
            foreach (User user in qVDatabase.Users.UserList)
            {
                if (user.IsGroupGUIDReferenceModified() == false)
                {
                    Group group = qVDatabase.Groups.GroupList.Find(x => x.Name == user.GroupReference);
                    if (group != null)
                        user.GroupGUIDReference = group.GUID;
                }
            }

            // see if the MakeDictionaries needs to be called because the NVRCameraParameterList has changed
            if (callMakeDictionaries == true)
                // remake the dictionaries
                qVDatabase.NVRs.MakeDictionaries(qVDatabase.CameraSystems);
        }


        private Dictionary<Camera, string> _nvrValues =
            new Dictionary<Camera, string>();

        #region Properties

        /// <summary>
        /// This is true if the database was loaded ok.
        /// </summary>
        public bool DatabaseLoadedOk
        {
            get { return _databaseLoadedOk; }
        }

        /// <summary>
        /// This is true if we are using the backup database.
        /// </summary>
        public bool UsingBackupDatabase
        {
            get { return _usingBackupDatabase; }
        }
        
        #endregion

        public class LoadedQVDatabaseFromFileEventArgs : EventArgs
        {
            public LoadedQVDatabaseFromFileEventArgs(string filename, bool loadedOk, string exceptionErrorMessage)
            {
                _filename = filename;
                _loadedOk = loadedOk;
                _exceptionErrorMessage = exceptionErrorMessage;
            }

            public string Filename
            {
                get { return _filename; }
                set { _filename = value; }
            }

            public bool LoadedOk
            {
                get { return _loadedOk; }
                set { _loadedOk = value; }
            }

            public string ExceptionErrorMessage
            {
                get { return _exceptionErrorMessage; }
                set { _exceptionErrorMessage = value; }
            }

            private string _filename;
            private bool _loadedOk;
            private string _exceptionErrorMessage;
        }

        public class QVDatabaseFileChangedArgs : EventArgs
        {
            public QVDatabaseFileChangedArgs(string filename)
            {
                _filename = filename;
            }

            public string Filename
            {
                get { return _filename; }
                set { _filename = value; }
            }

            private string _filename;
        }

        /// <summary>
        /// Blocks until the file is not locked any more.
        /// </summary>
        /// <param name="fullPath"></param>
        /// <returns>
        /// Returns the open FileStream.  This FileStream must be
        /// disposed after it is used.
        /// </returns>
        /// <exception cref="Exception returned from FileStream">
        /// If the file could not be opened after 10 tries, then this
        /// exception is thrown.
        /// </exception>
        FileStream WaitForFile(string fullPath, bool lockFileForWrite)
        {
            FileStream fs = null;
            int numTries = 0;
            while (true)
            {
                ++numTries;
                try
                {
                    if (lockFileForWrite == true)
                        // open this file for both read and write and lock it.
                        fs = new FileStream(fullPath, FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
                    else
                        // open this file for read only.
                        fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

                    fs.ReadByte();

                    fs.Seek(0, SeekOrigin.Begin);

                    // If we got this far the file is ready
                    break;
                }
                catch (Exception ex)
                {
                    if (fs != null)
                    {
                        fs.Close();
                        fs = null;
                    }
                    if (numTries > 10)
                    {
                        // throw an exception
                        throw ex;
                    }

                    // Wait for the lock to be released
                    System.Threading.Thread.Sleep(500);
                }
            }

            return fs;
        }

        /// <summary>
        /// Tries to load the database file.
        /// </summary>
        /// <param name="licenseFile">The location of the license file.</param>
        /// <param name="signatureValid">True if the signature is valid.</param>
        /// <param name="configuration">The configuration.</param>
        /// <returns>True if successful.</returns>
        private void LoadXMLDatabaseFileAndVerifySignature(
            string filePath,
            out Database database)
        {
            bool signatureValid = false;
            database = new Database();

            // Verify that an XML document path is provided.
            if (Task.Run<Exists.ExistsResult>(async () => await Exists.FileExistsAsync(filePath, 10000)).Result.Exists == false)
                throw new Exception("The file " + filePath + " does not exist");

            // get the public/private key
            using (RSA1024Util rsa1024Util = new RSA1024Util(PublicPrivateKey))
            {
                RSACryptoServiceProvider csp = rsa1024Util.RSA;

                // Load the signed XML license file.
                XmlDocument xmldoc = new XmlDocument();
                xmldoc.Load(filePath);

                // Create the signed XML object.
                SignedXml sxml = new SignedXml(xmldoc);

                try
                {
                    // Get the XML Signature node and load it into the signed XML object.
                    XmlNode dsig = xmldoc.GetElementsByTagName("Signature",
                        SignedXml.XmlDsigNamespaceUrl)[0];
                    sxml.LoadXml((XmlElement)dsig);
                    // Verify the signature.
                    signatureValid = sxml.CheckSignature(csp);
                }
                catch (Exception ex)
                {
                    throw new Exception("Signature not found. Error: " + ex.Message);
                }
            }

            if (signatureValid == false)
                throw new Exception("The signature of this file " + filePath + " is not valid");

            try
            {
                // load the serializer
                XmlSerializer serializer = GetSerializerForQVDatabase();

                object test = null;
                using (FileStream input = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    test = serializer.Deserialize(input) as Database;
                    if (test != null)
                    {
                        database = test as Database;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Could not load " + filePath + " Error: " + ex.Message);
            }
        }

        bool SaveDatabaseFileWithSignature(
            string filePath,
            Database database)
        {
            // load the configuration
            XmlDocument xmldoc;
            using (MemoryStream memoryStream = new MemoryStream())
            {
                // load the serializer
                XmlSerializer serializer = GetSerializerForQVDatabase();
                serializer.Serialize(memoryStream, database);
                memoryStream.Seek(0, SeekOrigin.Begin);

                XmlSerializer xmlSerializerDoc = new XmlSerializer(typeof(XmlDocument));
                xmldoc = xmlSerializerDoc.Deserialize(memoryStream) as XmlDocument;
            }


            // Get the key pair.
            using (RSA1024Util rsa1024Util = new RSA1024Util(PublicPrivateKey))
            {
                RSACryptoServiceProvider csp = rsa1024Util.RSA;

                // Creating the XML signing object.
                SignedXml sxml = new SignedXml(xmldoc);
                sxml.SigningKey = csp;

                // Set the canonicalization method for the document.
                sxml.SignedInfo.CanonicalizationMethod =
                    SignedXml.XmlDsigCanonicalizationUrl; // No comments.

                // Create an empty reference (not enveloped) for the XPath
                // transformation.
                Reference r = new Reference("");

                // Create the XPath transform and add it to the reference list.
                r.AddTransform(new XmlDsigEnvelopedSignatureTransform(false));

                // Add the reference to the SignedXml object.
                sxml.AddReference(r);

                // Compute the signature.
                sxml.ComputeSignature();

                // Get the signature XML and add it to the document element.
                XmlElement sig = sxml.GetXml();
                xmldoc.DocumentElement.AppendChild(sig);

                // Write-out formatted signed XML to console (allow for redirection).
                XmlTextWriter writer = new XmlTextWriter(filePath, null);
                writer.Formatting = Formatting.Indented;

                try
                {

                    xmldoc.WriteTo(writer);
                }
                finally
                {
                    writer.Flush();
                    writer.Close();
                }
            }
            return true;
        }

        /// <summary>
        /// This class is used to save all of the obsolete parameters that need to be removed from the Camera.
        /// </summary>
        class TempCameraObsoleteFields
        {
            public string NVRIPAddress;
            public Guid NVRGUID;
            public Guid NVRGUIDSec;
            public string NVRStreamURL;
            public string NVRStreamProfile;
            public QVDatabase.Camera.NVRStreamTypeEnum NVRStreamType;
            public int NVRWidth;
            public int NVRHeight;
            public double NVRDaysRecordingConfigured;
        }

        QVDatabase.Database _qVDatabase = new QVDatabase.Database();
        object _qVDatabaseLock = new object();
        string _fileNameUnsigned = string.Empty;
        string _fileNameSigned = string.Empty;
        string _folderUserSetting = string.Empty;
        bool _automaticLoadDatabaseChanges = false;
        FileWatcherHandler _fileWatcherHandlerSigned = new FileWatcherHandler();
        FileWatcherHandler _fileWatcherHandlerUnsigned = new FileWatcherHandler();
        FileWatcherHandler _fileWatcherHandlerUserSetting = new FileWatcherHandler();

        /// <summary>
        /// _fileStream stays activated when it is locked
        /// </summary>
        FileStream _fileStreamUnsigned = null;

        /// <summary>
        /// This is a list used to temporarily store the obsolete Camera fields.
        /// </summary>
        private Dictionary<Camera, TempCameraObsoleteFields> _tempCameraObsoleteFieldsDictionary = new Dictionary<Camera, TempCameraObsoleteFields>();

        string _backupFilename = "";

        bool _usingBackupDatabase = false;
        bool _databaseLoadedOk = false;
        string _exceptionErrorMessage = "";
    }
}
