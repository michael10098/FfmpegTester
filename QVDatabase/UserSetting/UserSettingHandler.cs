using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Xml.Serialization;
using System.Threading;

namespace QVDatabase.UserSetting
{
    public class UserSettingHandler
    {
        public UserSettingHandler()
        {
        }

        /// <summary>
        /// Get the UserSetting.
        /// </summary>
        public UserSetting UserSetting
        {
            get { return _userSetting; }
        }

        public void ClearUserSetting()
        {
            _userSetting = new UserSetting();
            _userGuid = Guid.Empty;
            _pathToUserSetting = string.Empty;
        }

        /// <summary>
        /// If the _userGuid is empty, then we have not loaded the user settings.
        /// </summary>
        /// <returns>Return true if _userGuid is not an empty guid.</returns>
        public bool IsUserSettingLoaded()
        {
            return _userGuid != Guid.Empty;
        }

        public void SetupUserSettingHandler(
            string userName,
            Guid userGuid,
            string pathToDatabase)
        {
            // create a new user setting
            ClearUserSetting();
            // record this users Guid
            _userGuid = userGuid;
            // set the name
            _userSetting.UserName = userName;
            // set the Guid
            _userSetting.UserGuid = userGuid;

            // set the UserSetting path
            SetPathToUserSetting(pathToDatabase);
        }

        /// <summary>
        /// Saves only the setting that apply to the VMS.  Later on there will be provisions
        /// to save for the Fusion system.
        /// </summary>
        /// <returns></returns>
        public void SaveUserSettingFileVMSOnly()
        {
            if (IsUserSettingLoaded() == false)
                throw new Exception("Before saving, a UserSetting file must be loaded.");
            XmlSerializer serializer = GetSerializerForUserSetting();
            string filename = Path.Combine(_pathToUserSetting, "user_" + _userGuid.ToString() + ".xml");
            object test = null;
            UserSetting newUserSetting;
            // open the fileStream with the write lock turned on
            using (FileStream fileStream = WaitForFile(filename, true))
            {
                if (fileStream != null)
                    test = serializer.Deserialize(fileStream) as UserSetting;
                if (test != null)
                {
                    newUserSetting = test as UserSetting;
                }
                // Transfer the VMS sections of the file.
                // For now it is all of the file.
                newUserSetting = _userSetting;
                // rewind the file to the beginning
                fileStream.SetLength(0);
                // serialize all the data
                serializer.Serialize(fileStream, newUserSetting);
            }
        }

        /// <summary>
        /// This function loads the UserSetting.
        /// Because it can wait for some time for the file to be unlocked, it is a Task.
        /// </summary>
        /// <param name="lockFileForWrite">
        /// If this is true, then the file is locked from writing until 
        /// it is closed by CloseFileStream or by a call to SaveUserSettingFile.</param>
        public void LoadUserSettingFile()
        {
            object test = null;
            string filename = Path.Combine(_pathToUserSetting, "user_" + _userGuid.ToString() + ".xml");

            XmlSerializer serializer = GetSerializerForUserSetting();

            // make sure the file exists
            if (File.Exists(filename) == false)
            {
                // create the file
                FileStream fs = File.Create(filename);
                // serialize the starting file
                serializer.Serialize(fs, _userSetting);
                fs.Close();
            }

            using (FileStream fileStream = WaitForFile(filename, false))
            {
                if (fileStream != null)
                    test = serializer.Deserialize(fileStream) as UserSetting;
                if (test != null)
                {
                    _userSetting = test as UserSetting;
                }
            }
        }

        /// <summary>
        /// This function is used for serializing the UserSetting.
        /// It provides a serializer that knows about all of the subclassed items.
        /// </summary>
        /// <returns></returns>
        private XmlSerializer GetSerializerForUserSetting()
        {
            // make up a list of all the classes that are subclassed.
            // This way the serializer knows how to serialize the subclasses
            List<Type> subClasses = new List<Type>();

            // return the serializer
            XmlSerializer serializer = new XmlSerializer(typeof(UserSetting), subClasses.ToArray());

            serializer.UnknownElement += new XmlElementEventHandler(serializer_UnknownElement);

            return serializer;
        }

        private void serializer_UnknownElement(object sender, XmlElementEventArgs e)
        {
            // This can be used to handle any of the obsolete fields.
        }

        /// <summary>
        /// Blocks until the file is not locked any more.
        /// </summary>
        /// <param name="filename"></param>
        /// <returns>
        /// Returns the open FileStream.  This FileStream must be
        /// disposed after it is used.
        /// </returns>
        /// <exception cref="Exception returned from FileStream">
        /// If the file could not be opened after 10 tries, then this
        /// exception is thrown.
        /// </exception>
        private FileStream WaitForFile(string filename, bool lockFileForWrite)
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
                        fs = new FileStream(filename, FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
                    else
                        // open this file for read only.
                        fs = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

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
                        throw new Exception("Could not get a lock on filename; " + filename + ", Error: " + ex.Message);
                    }

                    // Wait for the lock to be released
                    Thread.Sleep(500);
                }
            }

            return fs;
        }

        /// <summary>
        /// Sets up a path the UserSetting folder.
        /// </summary>
        /// <param name="path"></param>
        private void SetPathToUserSetting(string path)
        {
            if (Directory.Exists(path))
            {
                // get the path to UserSetting
                string pathToUserSetting = Path.Combine(path, "UserSetting");
                if (Directory.Exists(pathToUserSetting) == false)
                    // create a UserSetting path
                    Directory.CreateDirectory(pathToUserSetting);
                // set the path to use
                _pathToUserSetting = pathToUserSetting;
            }
            else
                throw new Exception("The path " + path + " does not exist.");
        }

        private UserSetting _userSetting = new UserSetting();
        private Guid _userGuid = Guid.Empty;
        private string _pathToUserSetting = string.Empty;
    }
}
