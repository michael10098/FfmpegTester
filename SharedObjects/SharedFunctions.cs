using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using Microsoft.Win32;
using System.Windows.Forms;
using System.IO;
using System.Net;
using System.Reflection;
using System.ComponentModel;
using System.Threading;

using System.Management;
using System.Security.AccessControl;
using System.Runtime.InteropServices;
using log4net;

namespace SharedObjects
{
    static public class SharedFunctions
    {
        static ILog _log = LogManager.GetLogger(typeof(SharedFunctions));

        /// <summary>
        /// Sets an array of indexes to values.  The indexArray has an array of indexes in the App Data file.
        /// The value Array has an array of values that are stored with their corresponding indexes into the App Data File.
        /// A locking mechanism is used so that this function can be called from multiple processes.
        /// </summary>
        /// <param name="section">
        /// The section of the xml file that we want to place these settings.
        /// If this is null, then there is no section and the settings will be placed in the root section.
        /// </param>
        /// <param name="indexArray">An array of index names.  The size of this array must be exactly the same size as the value array.</param>
        /// <param name="valueArray">An array of values.  The size of this array must be exactly the same size as the index array.</param>
        static public void SetAppDataValues(
            string section,
            string[] indexArray,
            string[] valueArray)
        {
            // get an EventWaitHandle
            GetEventWaitHandle(ref _ewhLeverageQuickViewAppData, "Global\\LeverageQuickViewAppDataLock2");

            if (_ewhLeverageQuickViewAppData != null)
            {
                // wait until the handle is realeased
                _ewhLeverageQuickViewAppData.WaitOne();

                try
                {
                    // check to see if a program data path is specified
                    String programDataPath = GetLeverageQuickViewProgramDataPath();
                    String applicationDataFile = programDataPath + "LeverageQuickViewAppData.xml";
                    XmlDocument doc = new XmlDocument();
                    // see if this file exists
                    if (File.Exists(applicationDataFile))
                    {
                        // Since many processes can access this file (like QVApplianceService and LeverageQuickView) at the same time,
                        // we will set the read to share read and write.
                        using (FileStream sr = new FileStream(applicationDataFile, FileMode.Open, FileAccess.Read, FileShare.None))
                            doc.Load(sr);
                        XmlNode xmlRoot = doc.SelectSingleNode("Root");
                        if (xmlRoot != null)
                        {
                            // the section we are inserting values into is the root
                            XmlNode xmlSection = xmlRoot;
                            // see if we want this placed in a section
                            if (section != null)
                            {
                                xmlSection = xmlRoot.SelectSingleNode(section);
                                if (xmlSection == null)
                                {
                                    xmlSection = doc.CreateNode(XmlNodeType.Element, section, "");
                                    xmlRoot.InsertAfter(xmlSection, xmlRoot.LastChild);
                                }
                            }

                            for (int i = 0; i < indexArray.Count(); i++)
                            {
                                string index = indexArray[i];
                                string value = valueArray[i];

                                XmlNode xmlIndex = xmlSection.SelectSingleNode(index);
                                if (xmlIndex != null)
                                    xmlIndex.InnerText = value;
                                else
                                {
                                    xmlIndex = doc.CreateNode(XmlNodeType.Element, index, "");
                                    xmlSection.AppendChild(xmlIndex);
                                    xmlIndex.InnerText = value;
                                }
                            }
                        }
                    }
                    else
                    {
                        // create an xml document
                        XmlDeclaration decl = doc.CreateXmlDeclaration("1.0", "utf-8", "");
                        doc.InsertBefore(decl, doc.DocumentElement);
                        XmlNode xmlRoot = doc.CreateNode(XmlNodeType.Element, "Root", "");
                        doc.AppendChild(xmlRoot);

                        // the section we are inserting values into is the root
                        XmlNode xmlSection = xmlRoot;
                        // see if we want this placed in a section
                        if (section != null)
                        {
                            xmlSection = xmlRoot.SelectSingleNode(section);
                            if (xmlSection == null)
                            {
                                xmlSection = doc.CreateNode(XmlNodeType.Element, section, "");
                                xmlRoot.InsertAfter(xmlSection, xmlRoot.LastChild);
                            }
                        }

                        for (int i = 0; i < indexArray.Count(); i++)
                        {
                            string index = indexArray[i];
                            string value = valueArray[i];

                            XmlNode xmlIndex = doc.CreateNode(XmlNodeType.Element, index, "");
                            xmlSection.AppendChild(xmlIndex);
                            xmlIndex.InnerText = value;
                        }
                    }

                    // Since many processes can access this file (like QVApplianceService and LeverageQuickView) at the same time,
                    // we will set the write to share read and write.
                    using (FileStream sw = new FileStream(applicationDataFile, FileMode.Create, FileAccess.Write, FileShare.None))
                        doc.Save(sw);
                }
                catch (Exception ex)
                {
                    _log.Error("Error in SetAppDataValues", ex);
                }
                finally
                {
                    // release the handle so other processes can use this
                    _ewhLeverageQuickViewAppData.Set();
                }
            }
        }

        /// <summary>
        /// Returns an array of values from the App Data file.
        /// </summary>
        /// <param name="section">
        /// The section of the xml file that we want to get these settings from.
        /// If this is null, then there is no section and the settings will be retrieved from the root section.
        /// </param>
        /// <param name="index">An array of index names.  The size of this array must be exactly the same size as the value array.</param>
        /// <returns>An array of values.  This array is always the same size as the indexArray.</returns>
        static public string[] GetAppDataValues(
            string section,
            string[] indexArray)
        {
            // create a value array to be returned
            string[] valueArray = new string[indexArray.Count()];
            for (int i = 0; i < indexArray.Count(); i++)
                valueArray[i] = "";

            // get an EventWaitHandle
            GetEventWaitHandle(ref _ewhLeverageQuickViewAppData, "Global\\LeverageQuickViewAppDataLock2");

            if (_ewhLeverageQuickViewAppData != null)
            {
                // wait until the handle is realeased
                _ewhLeverageQuickViewAppData.WaitOne();

                try
                {
                    // check to see if a program data path is specified
                    String programDataPath = GetLeverageQuickViewProgramDataPath();
                    String applicationDataFile = programDataPath + "LeverageQuickViewAppData.xml";
                    // see if the file exists
                    if (File.Exists(applicationDataFile))
                    {
                        XmlDocument doc = new XmlDocument();
                        // Since many processes can access this file (like QVApplianceService and LeverageQuickView) at the same time,
                        // we will set the read to share read and write.
                        using (FileStream sr = new FileStream(applicationDataFile, FileMode.Open, FileAccess.Read, FileShare.None))
                            doc.Load(sr);
                        XmlNode xmlRoot = doc.SelectSingleNode("Root");
                        if (xmlRoot != null)
                        {
                            // the section we are retrieving values from is the root
                            XmlNode xmlSection = xmlRoot;
                            // see if we want to retrieve from a section
                            if (section != null)
                                xmlSection = xmlRoot.SelectSingleNode(section);

                            if (xmlSection != null)
                            {
                                for (int i = 0; i < indexArray.Count(); i++)
                                {
                                    string index = indexArray[i];

                                    XmlNode xmlIndex = xmlSection.SelectSingleNode(index);
                                    if (xmlIndex != null)
                                        valueArray[i] = xmlIndex.InnerText;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _log.Error("Error trying to get app values", ex);
                }
                finally
                {
                    // release the handle so other processes can use this
                    _ewhLeverageQuickViewAppData.Set();
                }
            }

            return valueArray;
        }

        static private Guid _machineGUID = new Guid();

        /// <summary>
        /// Save the MachineGUID to file.  This should only be called when no MachineGUID exists or we are updating where
        /// The MachineGUID exists.
        /// </summary>
        static private void SetMachineGUID()
        {
            // check to see if a program data path is specified
            String programDataPath = GetLeverageQuickViewProgramDataPath();
            String applicationGuidFile = programDataPath + "LeverageQuickViewAppGuid.xml";
            XmlDocument doc = new XmlDocument();
            // see if this file exists
            if (File.Exists(applicationGuidFile))
            {
                // Since many processes can access this file (like QVApplianceService and LeverageQuickView) at the same time,
                // we will set the read to share read and write.
                using (FileStream sr = new FileStream(applicationGuidFile, FileMode.Open, FileAccess.Read, FileShare.None))
                    doc.Load(sr);
                XmlNode xmlRoot = doc.SelectSingleNode("Root");
                if (xmlRoot != null)
                {
                    XmlNode xmlMachineGUID = xmlRoot.SelectSingleNode("MachineGUID");
                    if (xmlMachineGUID != null)
                        xmlMachineGUID.InnerText = _machineGUID.ToString();
                }
            }
            else
            {
                // create an xml document
                XmlDeclaration decl = doc.CreateXmlDeclaration("1.0", "utf-8", "");
                doc.InsertBefore(decl, doc.DocumentElement);
                XmlNode xmlRoot = doc.CreateNode(XmlNodeType.Element, "Root", "");
                doc.AppendChild(xmlRoot);

                XmlNode xmlMachineGUID = doc.CreateNode(XmlNodeType.Element, "MachineGUID", "");
                xmlRoot.AppendChild(xmlMachineGUID);
                xmlMachineGUID.InnerText = _machineGUID.ToString();
            }
            // Since many processes can access this file (like QVApplianceService and LeverageQuickView) at the same time,
            // we will set the write to share read and write.
            using (FileStream sw = new FileStream(applicationGuidFile, FileMode.Create, FileAccess.Write, FileShare.None))
                doc.Save(sw);
        }

        /// <summary>
        /// Returns a path to the machine GUID.
        /// </summary>
        /// <returns></returns>
        static public Guid GetMachineGUID()
        {
            // the machineGUID should never change for the life of the system.
            // So if it is already read from the LeverageQuickViewAppData.xml file
            // then just return its value stored in the static memory _machineGUID.
            if (_machineGUID != Guid.Empty)
                return _machineGUID;

            // get an EventWaitHandle
            GetEventWaitHandle(ref _ewhLeverageQuickViewAppGuid, "Global\\LeverageQuickViewAppGuidLock2");

            if (_ewhLeverageQuickViewAppGuid != null)
            {
                // wait until the handle is realeased
                _ewhLeverageQuickViewAppGuid.WaitOne();

                try
                {
                    // check to see if the machine guid was found using the new method
                    if (GetMachineGUID_NewMethod() == Guid.Empty)
                    {
                        // check to see if we can find the machine guid using the old method
                        if (GetMachineGUID_OldMethod() == Guid.Empty)
                        {
                            // the machine guid was not found using the old method so create a new file that contains a machine Guid
                            // create a new machine guid and save it
                            _machineGUID = Guid.NewGuid();
                        }

                        SetMachineGUID();
                    }
                }
                catch (Exception ex)
                {
                    _log.Error("Error trying to get the machine Guid", ex);
                }
                finally
                {
                    // release the handle so other processes can use this
                    _ewhLeverageQuickViewAppGuid.Set();
                }
            }

            return _machineGUID;
        }

        /// <summary>
        /// Gets an EventWaitHandle.
        /// </summary>
        /// <param name="ewhName">The EventWaitHandle.  Must be closed or disposed after usage.  If null, then this did not work.</param>
        /// <returns></returns>
        static private void GetEventWaitHandle(ref EventWaitHandle ewh, string ewhName)
        {
            lock (_getEventWaitHandleLock)
            {
                if (ewh == null)
                {
                    bool doesNotExist = false;
                    bool unauthorized = false;

                    // The value of this variable is set by the event
                    // constructor. It is true if the named system event was
                    // created, and false if the named event already existed.
                    //
                    bool wasCreated;

                    // Attempt to open the named event.
                    try
                    {
                        // Open the event with (EventWaitHandleRights.Synchronize
                        // | EventWaitHandleRights.Modify), to wait on and 
                        // signal the named event.
                        //
                        ewh = EventWaitHandle.OpenExisting(ewhName);
                    }
                    catch (WaitHandleCannotBeOpenedException)
                    {
                        doesNotExist = true;
                    }
                    catch (UnauthorizedAccessException ex)
                    {
                        unauthorized = true;
                    }

                    // There are three cases: (1) The event does not exist.
                    // (2) The event exists, but the current user doesn't 
                    // have access. (3) The event exists and the user has
                    // access.
                    //
                    if (doesNotExist)
                    {
                        // The event does not exist, so create it.

                        // Create an access control list (ACL) that denies the
                        // current user the right to wait on or signal the 
                        // event, but allows the right to read and change
                        // security information for the event.
                        //
                        string user = "Everyone";
                        EventWaitHandleSecurity ewhSec =
                            new EventWaitHandleSecurity();

                        EventWaitHandleAccessRule rule =
                            new EventWaitHandleAccessRule(user,
                                EventWaitHandleRights.Synchronize |
                                EventWaitHandleRights.Modify,
                                AccessControlType.Deny);
                        ewhSec.AddAccessRule(rule);

                        rule = new EventWaitHandleAccessRule(user,
                            EventWaitHandleRights.ReadPermissions |
                            EventWaitHandleRights.ChangePermissions,
                            AccessControlType.Allow);
                        ewhSec.AddAccessRule(rule);

                        // Create an EventWaitHandle object that represents
                        // the system event named by the constant 'ewhName', 
                        // initially signaled, with automatic reset, and with
                        // the specified security access. The Boolean value that 
                        // indicates creation of the underlying system object
                        // is placed in wasCreated.
                        //
                        ewh = new EventWaitHandle(true,
                            EventResetMode.AutoReset,
                            ewhName,
                            out wasCreated,
                            ewhSec);

                        // was the event created
                        if (wasCreated == false)
                        {
                            ewh = null;
                            _log.Error("Unable to create the event named " + ewhName);
                            return;
                        }
                    }
                    else if (unauthorized)
                    {
                        // Open the event to read and change the access control
                        // security. The access control security defined above
                        // allows the current user to do this.
                        //
                        try
                        {
                            ewh = EventWaitHandle.OpenExisting(ewhName,
                                EventWaitHandleRights.ReadPermissions |
                                EventWaitHandleRights.ChangePermissions);

                            // Get the current ACL. This requires 
                            // EventWaitHandleRights.ReadPermissions.
                            EventWaitHandleSecurity ewhSec = ewh.GetAccessControl();

                            string user = "Everyone";

                            // First, the rule that denied the current user 
                            // the right to enter and release the event must
                            // be removed.
                            EventWaitHandleAccessRule rule =
                                new EventWaitHandleAccessRule(user,
                                    EventWaitHandleRights.Synchronize |
                                    EventWaitHandleRights.Modify,
                                    AccessControlType.Deny);
                            ewhSec.RemoveAccessRule(rule);

                            // Now grant the user the correct rights.
                            // 
                            rule = new EventWaitHandleAccessRule(user,
                                EventWaitHandleRights.Synchronize |
                                EventWaitHandleRights.Modify,
                                AccessControlType.Allow);
                            ewhSec.AddAccessRule(rule);

                            // Update the ACL. This requires
                            // EventWaitHandleRights.ChangePermissions.
                            ewh.SetAccessControl(ewhSec);

                            // Open the event with (EventWaitHandleRights.Synchronize 
                            // | EventWaitHandleRights.Modify), the rights required
                            // to wait on and signal the event.
                            //
                            ewh = EventWaitHandle.OpenExisting(ewhName);
                        }
                        catch (UnauthorizedAccessException ex)
                        {
                            ewh = null;
                            _log.Error("Unable to access the event handle named " + ewhName, ex);
                            return;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Uses the new method of getting the machine Guid
        /// </summary>
        /// <returns></returns>
        static private Guid GetMachineGUID_NewMethod()
        {
            // check to see if a program data path is specified
            String programDataPath = GetLeverageQuickViewProgramDataPath();
            String applicationGuidFile = programDataPath + "LeverageQuickViewAppGuid.xml";
            // see if the file exists
            if (File.Exists(applicationGuidFile))
            {
                XmlDocument doc = new XmlDocument();
                // Since many processes can access this file (like QVApplianceService and LeverageQuickView) at the same time,
                // we will set the read to share read and write.
                using (FileStream sr = new FileStream(applicationGuidFile, FileMode.Open, FileAccess.Read, FileShare.None))
                    doc.Load(sr);
                XmlNode xmlRoot = doc.SelectSingleNode("Root");
                if (xmlRoot != null)
                {
                    XmlNode xmlMachineGUID = xmlRoot.SelectSingleNode("MachineGUID");
                    if (xmlMachineGUID != null)
                    {
                        // get the machineGUID and store it in a static variable.
                        Guid.TryParse(xmlMachineGUID.InnerText, out _machineGUID);
                    }
                }
            }
            return _machineGUID;
        }

        /// <summary>
        /// Uses the old method of getting the machine Guid
        /// </summary>
        /// <returns></returns>
        static private Guid GetMachineGUID_OldMethod()
        {
            // check to see if a program data path is specified
            String programDataPath = GetLeverageQuickViewProgramDataPath();
            String applicationDataFile = programDataPath + "LeverageQuickViewAppData.xml";
            // see if the file exists
            if (File.Exists(applicationDataFile))
            {
                XmlDocument doc = new XmlDocument();
                // Since many processes can access this file (like QVApplianceService and LeverageQuickView) at the same time,
                // we will set the read to share read and write.
                using (FileStream sr = new FileStream(applicationDataFile, FileMode.Open, FileAccess.Read, FileShare.None))
                    doc.Load(sr);
                XmlNode xmlRoot = doc.SelectSingleNode("Root");
                if (xmlRoot != null)
                {
                    XmlNode xmlMachineGUID = xmlRoot.SelectSingleNode("MachineGUID");
                    if (xmlMachineGUID != null)
                    {
                        // get the machineGUID and store it in a static variable.
                        Guid.TryParse(xmlMachineGUID.InnerText, out _machineGUID);
                    }
                }
            }
            return _machineGUID;
        }

        /// <summary>
        /// Gets a directory that is common among all users and checks
        /// to make sure that path exists.  If the path does not exist, then
        /// it is created.  The path is returned.
        /// </summary>
        /// <returns></returns>
        static public String GetProgramDataPath()
        {
            String path =
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" +
                Application.CompanyName + "\\" +
                Application.ProductName + "\\";
            if (Directory.Exists(path) == false)
            {
                Directory.CreateDirectory(path);
            }
            return path;
        }

        /// <summary>
        /// Gets a directory that belongs to LeverageQuickView.  This is used for
        /// the storage of the database location.  If the path does not exist, then
        /// it is created.  The path is returned.
        /// </summary>
        /// <returns></returns>
        static public String GetLeverageQuickViewProgramDataPath()
        {
            String path =
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + 
                "\\LeverageIS\\LeverageQuickView\\";
            if (Directory.Exists(path) == false)
            {
                Directory.CreateDirectory(path);
            }
            return path;
        }

        /// <summary>
        /// Gets a directory that belongs to LeverageQuickViewService.  This is used for
        /// the storage of the database location.  If the path does not exist, then
        /// it is created.  The path is returned.
        /// </summary>
        /// <returns></returns>
        static public String GetLeverageQuickViewServiceProgramDataPath()
        {
            String path =
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" +
                Application.CompanyName + "\\LeverageQuickViewService\\";
            if (Directory.Exists(path) == false)
            {
                Directory.CreateDirectory(path);
            }
            return path;
        }

        /// <summary>
        /// Gets a directory that belongs to WindowsNVRSvc.  This is used for
        /// the storage of the database location.  If the path does not exist, then
        /// it is created.  The path is returned.
        /// </summary>
        /// <returns></returns>
        static public String GetWindowsNVRProgramDataPath()
        {
            String path =
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" +
                Application.CompanyName + "\\WindowsNVRSvc\\";
            if (Directory.Exists(path) == false)
            {
                Directory.CreateDirectory(path);
            }
            return path;
        }

        /// <summary>
        /// Get all of the files in a path recursivly.
        /// </summary>
        /// <param name="path">The path to the top folder.</param>
        /// <returns>An array of all of the files found.</returns>
        static public string[] GetAllFiles(string path)
        {
            List<string> fileList = new List<string>();
            Stack<string> fileStack = new Stack<string>();

            fileStack.Push(path);
            do
            {
                string currentPath = fileStack.Pop();

                string[] files = Directory.EnumerateFiles(currentPath).ToArray();
                foreach (string file in files)
                    fileList.Add(GetRelativePath(file, path));
                string[] directories = Directory.EnumerateDirectories(currentPath).ToArray();
                foreach (string directory in directories)
                    fileStack.Push(directory);

            } while (fileStack.Count != 0);
            fileList.Reverse();
            return fileList.ToArray();
        }

        /// <summary>
        /// Get all of the directories in a path recursivly.
        /// </summary>
        /// <param name="path">The path to the top folder.</param>
        /// <returns>An array of all of the files found.</returns>
        static public string[] GetAllDirectories(string path)
        {
            List<string> directoryList = new List<string>();
            Stack<string> fileStack = new Stack<string>();

            fileStack.Push(path);
            do
            {
                string currentPath = fileStack.Pop();

                string[] directories = Directory.EnumerateDirectories(currentPath).ToArray();
                foreach (string directory in directories)
                {
                    string relativePath = GetRelativePath(directory, path);
                    directoryList.Add(relativePath);
                    fileStack.Push(directory);
                }

            } while (fileStack.Count != 0);
            directoryList.Reverse();
            return directoryList.ToArray();
        }

        /// <summary>
        /// Gets a relative path to a folder.
        /// </summary>
        /// <param name="filespec">The directory that points to the relative path.</param>
        /// <param name="folder">The relative path that should be used.</param>
        /// <returns>The relative path.</returns>
        static public string GetRelativePath(string filespec, string folder)
        {
            Uri pathUri = new Uri(filespec);
            // Folders must end in a slash
            if (!folder.EndsWith(Path.DirectorySeparatorChar.ToString()))
            {
                folder += Path.DirectorySeparatorChar;
            }
            Uri folderUri = new Uri(folder);
            return Uri.UnescapeDataString(folderUri.MakeRelativeUri(pathUri).ToString().Replace('/', Path.DirectorySeparatorChar));
        }

        /// <summary>
        /// This method accepts two files to
        /// compare.
        /// </summary>
        /// <param name="fileInfo1">The first file to compare.</param>
        /// <param name="fileInfo2">The second file To compare.</param>
        /// <param name="filesAreEqual">Is true if the files are equal and have the same data.</param>
        /// <param name="exceptionErrorMessage">Contains the exception error if this function returns false.</param>
        /// <returns>True if the comparison went ok with no errors.</returns>
        public static bool FileCompare(
            FileInfo fileInfo1,
            FileInfo fileInfo2,
            out bool filesAreEqual,
            out string exceptionErrorMessage)
        {
            filesAreEqual = false;
            exceptionErrorMessage = string.Empty;
            try
            {
                // both files must exist
                bool fileInfo1Exists = File.Exists(fileInfo1.FullName);
                bool fileInfo2Exists = File.Exists(fileInfo2.FullName);
                if (fileInfo1Exists == false)
                    exceptionErrorMessage += "The file " + fileInfo1.FullName + " does not exist.  ";
                if (fileInfo2Exists == false)
                    exceptionErrorMessage += "The file " + fileInfo2.FullName + " does not exist.  ";
                if (fileInfo1Exists == false || fileInfo2Exists == false)
                    return false;

                if (fileInfo1.Length != fileInfo2.Length)
                    // the filesAreEqual is false.  Return that the compare was ok, but the lengths are not equal.
                    return true;
                else
                {
                    using (FileStream file1 = fileInfo1.OpenRead())
                    {
                        using (FileStream file2 = fileInfo2.OpenRead())
                        {
                            if (StreamsContentsAreEqual(file1, file2))
                            {
                                // return that the compare was ok, but the files are equal
                                filesAreEqual = true;
                                return true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // the filesAreEqual is false.  Return that the compare had an error.
                exceptionErrorMessage = ex.Message;
                return false;
            }

            // the filesAreEqual is false.  Return that the compare was ok, but the files are not equal.
            return true;
        }

        private static bool StreamsContentsAreEqual(Stream stream1, Stream stream2)
        {
            const int bufferSize = 1024 * sizeof(Int64);
            byte[] buffer1 = new byte[bufferSize];
            byte[] buffer2 = new byte[bufferSize];

            while (true)
            {
                int count1 = stream1.Read(buffer1, 0, bufferSize);
                int count2 = stream2.Read(buffer2, 0, bufferSize);

                if (count1 != count2)
                {
                    return false;
                }

                if (count1 == 0)
                {
                    return true;
                }

                int iterations = (int)Math.Ceiling((double)count1 / sizeof(Int64));
                for (int i = 0; i < iterations; i++)
                {
                    if (BitConverter.ToInt64(buffer1, i * sizeof(Int64)) != BitConverter.ToInt64(buffer2, i * sizeof(Int64)))
                    {
                        return false;
                    }
                }
            }
        }

        /// <summary>
        /// Opens a file, records an event and closes the file.
        /// Uses shared Read Write.  This should keep this function
        /// Thread Safe.
        /// </summary>
        /// <param name="filename">The filename to open.</param>
        /// <param name="eventToRecord">The event to record.</param>
        static public void RecordEvent(string filename, string eventToRecord)
        {
            FileStream fs = new FileStream(
                filename,
                FileMode.Append,
                FileAccess.Write,
                FileShare.ReadWrite);
            StreamWriter sr = new StreamWriter(fs);
            sr.WriteLine(DateTime.Now.ToString("s") + ":" + eventToRecord);
            sr.Close();
            fs.Close();
        }

        /// <summary>
        /// Parses an IPV4 address to make sure it is in the correct format.
        /// </summary>
        /// <param name="iPAddress">The IPV4 address to check.</param>
        /// <returns>True if this is a valid IPV4 address</returns>
        static public bool VerifyIPV4Address(string iPAddress)
        {
            // check the camera IP address
            // split the string where the '.' are
            String[] test = iPAddress.Split('.');
            // see if we have exactally 4 numbers
            if (test.Length == 4)
            {
                uint nodeNumber;

                // check each node
                foreach (String node in test)
                {
                    // see if the node is not a valid number
                    if (uint.TryParse(node, out nodeNumber) == false)
                        // mark that this node is bad
                        return false;
                    else
                    {
                        // see if there is no zero in front of the number
                        if (node != nodeNumber.ToString())
                            return false;
                        // see if the node number is not between 0 and 255
                        if (nodeNumber >= 256)
                            return false;
                    }
                }
                return true;
            }
            else
                return false;
        }

        /// <summary>
        /// Takes a 4 byte IPAddress and VideoChannel and make a Guid out of it.
        /// If this function cannot parse the IPAddress correctly, then a 0 guid is sent.
        /// </summary>
        /// <param name="ipAddressString"></param>
        /// <returns></returns>
        static public Guid MakeGuidOutOfIPAddress(string ipAddressString, int videoChannel)
        {
            Guid guid = new Guid();

            IPAddress ipAddress;
            if (IPAddress.TryParse(ipAddressString, out ipAddress))
            {
                byte[] bytes = new byte[16];
                Array.Clear(bytes, 0, 11);
                Array.Copy(ipAddress.GetAddressBytes(), 0, bytes, 11, 4);
                bytes[15] = (byte)videoChannel;
                guid = new Guid(bytes);
            }
            return guid;
        }

        /// <summary>
        /// Gets the IP address of this computer.
        /// </summary>
        /// <returns>The IP address.</returns>
        static public string GetLocalIPAddress()
        {
            IPHostEntry host;
            string localIP = "?";
            host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    localIP = ip.ToString();
                }
            }
            return localIP;
        }

        /// <summary>
        /// A problem was found with the web access to Axis cameras.  The camera would respond with a non-standard CRLF in
        /// its web responses.  By calling this function, it will tell the application to ignore non-standard CRLFs and not 
        /// throw an exception.
        /// </summary>
        /// <returns>True if the useUnsafeHeaderParsing was set.</returns>
        static public bool SetAllowUnsafeHeaderParsing20()
        {
            //Get the assembly that contains the internal class
            Assembly aNetAssembly = Assembly.GetAssembly(typeof(System.Net.Configuration.SettingsSection));
            if (aNetAssembly != null)
            {
                //Use the assembly in order to get the internal type for the internal class
                Type aSettingsType = aNetAssembly.GetType("System.Net.Configuration.SettingsSectionInternal");
                if (aSettingsType != null)
                {
                    //Use the internal static property to get an instance of the internal settings class.
                    //If the static instance isn't created allready the property will create it for us.
                    object anInstance = aSettingsType.InvokeMember("Section",
                      BindingFlags.Static | BindingFlags.GetProperty | BindingFlags.NonPublic, null, null, new object[] { });

                    if (anInstance != null)
                    {
                        //Locate the private bool field that tells the framework is unsafe header parsing should be allowed or not
                        FieldInfo aUseUnsafeHeaderParsing = aSettingsType.GetField("useUnsafeHeaderParsing", BindingFlags.NonPublic | BindingFlags.Instance);
                        if (aUseUnsafeHeaderParsing != null)
                        {
                            aUseUnsafeHeaderParsing.SetValue(anInstance, true);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Set the combo box to the enum values.
        /// </summary>
        /// <remarks>
        /// If you use the Description attribute on your enum elements, that will
        /// be used as the human readable ComboBox text.
        /// If you don't, the enum element name will be used.
        /// </remarks>
        /// <example>
        ///         public enum MyEnum
        ///            {
        ///            [Description("The first")]
        ///            the1st = 1,
        ///            [Description("The second one")]
        ///            the2nd = 8000,
        ///            [Description("Another one!")]
        ///            final = -1,
        ///            }
        ///         ...
        ///         SetEnumValues(myComboBox, typeof(MyEnum));
        /// </example>
        /// <exception cref="ArgumentException">
        /// Thrown if the Type supplied is not an Enum
        /// </exception>
        /// <param name="cb">ComboBox to set</param>
        /// <param name="t">Type of enum to set values from</param>
        public static void SetEnumValues(ComboBox cb, Type t)
        {
            if (!t.IsEnum)
            {
                throw new ArgumentException("Only Enum types can be set");
            }
            List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>();
            foreach (int i in Enum.GetValues(t))
            {
                string name = Enum.GetName(t, i);
                string desc = name;
                FieldInfo fi = t.GetField(name);
                // Get description for enum element
                DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (attributes.Length > 0)
                {
                    string s = attributes[0].Description;
                    if (!string.IsNullOrEmpty(s))
                    {
                        desc = s;
                    }
                }
                list.Add(new KeyValuePair<string, int>(desc, i));
            }
            // NOTE: It is very important that DisplayMember and ValueMember are set before DataSource.
            //       If you do, this works fine, and the SelectedValue of the ComboBox will be an int
            //       version of the Enum.
            //       If you don't, it will be a KeyValuePair.
            cb.DisplayMember = "Key";
            cb.ValueMember = "Value";
            cb.DataSource = list;
        }

        /// <summary>
        /// Set the data grid view combo box to the enum values.
        /// </summary>
        /// <remarks>
        /// If you use the Description attribute on your enum elements, that will
        /// be used as the human readable ComboBox text.
        /// If you don't, the enum element name will be used.
        /// </remarks>
        /// <example>
        ///         public enum MyEnum
        ///            {
        ///            [Description("The first")]
        ///            the1st = 1,
        ///            [Description("The second one")]
        ///            the2nd = 8000,
        ///            [Description("Another one!")]
        ///            final = -1,
        ///            }
        ///         ...
        ///         SetEnumValues(myComboBox, typeof(MyEnum));
        /// </example>
        /// <exception cref="ArgumentException">
        /// Thrown if the Type supplied is not an Enum
        /// </exception>
        /// <param name="cb">ComboBox to set</param>
        /// <param name="t">Type of enum to set values from</param>
        public static void SetEnumValues(DataGridViewComboBoxCell cb, Type t)
        {
            if (!t.IsEnum)
            {
                throw new ArgumentException("Only Enum types can be set");
            }
            List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>();
            foreach (int i in Enum.GetValues(t))
            {
                string name = Enum.GetName(t, i);
                string desc = name;
                FieldInfo fi = t.GetField(name);
                // Get description for enum element
                DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (attributes.Length > 0)
                {
                    string s = attributes[0].Description;
                    if (!string.IsNullOrEmpty(s))
                    {
                        desc = s;
                    }
                }
                list.Add(new KeyValuePair<string, int>(desc, i));
            }
            // NOTE: It is very important that DisplayMember and ValueMember are set before DataSource.
            //       If you do, this works fine, and the SelectedValue of the ComboBox will be an int
            //       version of the Enum.
            //       If you don't, it will be a KeyValuePair.
            cb.DisplayMember = "Key";
            cb.ValueMember = "Value";
            cb.DataSource = list;
        }

        /// <summary>
        /// Gets the description form an enum
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetDescriptionFromEnum(this Enum value)
        {
            FieldInfo field = value.GetType().GetField(value.ToString());

            DescriptionAttribute attribute
                    = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute))
                        as DescriptionAttribute;

            return attribute == null ? value.ToString() : attribute.Description;
        }

        /// <summary>
        /// Validates text to make sure we have a valid latitude and longitude
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static bool ValidateLatLng(String text)
        {
            String[] splitText;
            double result;

            try
            {
                splitText = text.Split(',');
                if (splitText.Length != 2)
                    return false;
                if (double.TryParse(splitText[0], out result) == false)
                    return false;
                if (double.TryParse(splitText[1], out result) == false)
                    return false;
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// This function is used to truncate a time to a specified range.
        /// Examples:
        /// dateTime = dateTime.Truncate(TimeSpan.FromMilliseconds(1)); // Truncate to whole ms
        /// dateTime = dateTime.Truncate(TimeSpan.FromSeconds(1)); // Truncate to whole second
        /// dateTime = dateTime.Truncate(TimeSpan.FromMinutes(1)); // Truncate to whole minute
        /// </summary>
        /// <param name="dateTime"></param>
        /// <param name="timeSpan"></param>
        /// <returns></returns>
        public static DateTime Truncate(this DateTime dateTime, TimeSpan timeSpan)
        {
            if (timeSpan == TimeSpan.Zero) return dateTime; // Or could throw an ArgumentException
            return dateTime.AddTicks(-(dateTime.Ticks % timeSpan.Ticks));
        }

        /// <summary>
        /// This function will fetch the version of a given software 
        /// </summary>
        /// <param name="softWareName">The name of the software to get a version from</param>
        /// <param name="strVersion">The version number is the VersionResponse is VersionOk.</param>
        /// <returns>An VersionResponse that indicates the result of getting the version.</returns>
        public static VersionResponse GetInstalledSoftwateVersion(string softWareName, out string strVersion)
        {
            strVersion = string.Empty;
            try
            {
                var version = (object)null;
                //Query the system registery for the verion of the given software                
                var searcher = new ManagementObjectSearcher(
                  "SELECT * FROM Win32_Product where Name LIKE " +
                  "'%" + softWareName + "%'");
                foreach (ManagementObject obj in searcher.Get())
                {
                    version = obj["Version"];
                }
                if (version != null)
                {
                    strVersion = (String)version;
                }
                // if given product is not found in list of installed products in control panel
                else
                {
                    strVersion = "Given Product is not found the list of Installed Programs";
                    return VersionResponse.ProductNotFound;
                }
            }
            // Exception Handling
            catch (Exception e)
            {
                strVersion = "An Error occured while fetching Version" +
                  " (" + e.Message + ")";
                return VersionResponse.Error;
            }
            return VersionResponse.VersionOk;
        }

        /// <summary>
        /// Copies the sourceDir to the destinationDir.
        /// </summary>
        /// <param name="sourceDir">The source directory.</param>
        /// <param name="destinationDir">The destination directory.</param>
        /// <param name="recursive">If true, then recurse the directories.</param>
        public static void CopyDirectory(string sourceDir, string destinationDir, bool recursive)
        {
            // Get information about the source directory
            var dir = new DirectoryInfo(sourceDir);

            // Check if the source directory exists
            if (!dir.Exists)
                throw new DirectoryNotFoundException($"Source directory not found: {dir.FullName}");

            // Cache directories before we start copying
            DirectoryInfo[] dirs = dir.GetDirectories();

            // Create the destination directory
            Directory.CreateDirectory(destinationDir);

            // Get the files in the source directory and copy to the destination directory
            foreach (FileInfo file in dir.GetFiles())
            {
                string targetFilePath = Path.Combine(destinationDir, file.Name);
                file.CopyTo(targetFilePath);
            }

            // If recursive and copying subdirectories, recursively call this method
            if (recursive)
            {
                foreach (DirectoryInfo subDir in dirs)
                {
                    string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
                    CopyDirectory(subDir.FullName, newDestinationDir, true);
                }
            }
        }

        [DllImport("user32.dll")]
        private static extern int ShowWindow(IntPtr hWnd, uint Msg);

        private const uint SW_RESTORE = 0x09;

        /// <summary>
        /// This restores a minimized form to its previous state (Normal or Full Screen).
        /// </summary>
        /// <param name="form">The form to restore.</param>
        public static void RestoreWindow(this Form form)
        {
            // see if the form is minimized
            if (form.WindowState == FormWindowState.Minimized)
                // restore the form to its normal or full screen state
                ShowWindow(form.Handle, SW_RESTORE);
        }

        public enum VersionResponse
        {
            VersionOk,
            ProductNotFound,
            Error
        }

        /// <summary>
        /// This class was created to allow an item in the listbox to call its underlying
        /// ToString() function.
        /// </summary>
        public class ChangableListBox : ListBox
        {
            /// <summary>
            /// Refresh the selected item in the listbox.
            /// </summary>
            public void RefreshSelectedItem()
            {
                int index = SelectedIndex;
                // make sure something is selected in this list box
                if (index != -1)
                    // force the item to refresh
                    RefreshItem(index);
            }
        }

        /// <summary>
        /// Comparer for comparing two keys, handling equality as beeing greater
        /// Use this Comparer e.g. with SortedLists or SortedDictionaries, that don't allow duplicate keys
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        public class DuplicateKeyComparer<TKey>
                        :
                     IComparer<TKey> where TKey : IComparable
        {
            #region IComparer<TKey> Members

            public int Compare(TKey x, TKey y)
            {
                int result = x.CompareTo(y);

                if (result == 0)
                    return 1;   // Handle equality as beeing greater
                else
                    return result;
            }

            #endregion
        }

        static EventWaitHandle _ewhLeverageQuickViewAppData = null;
        static EventWaitHandle _ewhLeverageQuickViewAppGuid = null;
        static object _getEventWaitHandleLock = new object();
    }
}
