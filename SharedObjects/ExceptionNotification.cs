using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Mail;
using System.Net;
using System.Windows.Forms;
using System.IO;
using System.Threading;
using System.Security.AccessControl;
using System.Security.Principal;

using System.Threading.Tasks;

namespace SharedObjects
{
    /// <summary>
    /// Controls the notification to the user, to a file, and through email 
    /// that an exception occured
    /// </summary>
    public class ExceptionNotification
    {
        public void Notify(Exception ex, String message, bool showMessageToUser)
        {
            if (ex.InnerException != null)
                Notify(ex.InnerException, message, showMessageToUser);

            // gather up all of the IP Addresses of this machine
            string ipAddressesString = "";
            try
            {
                IPAddress[] ipAddresses = Dns.GetHostAddresses(Dns.GetHostName());
                foreach (IPAddress ipAddress in ipAddresses)
                {
                    if (ipAddressesString == "")
                        ipAddressesString += ipAddress;
                    else
                        ipAddressesString += ", " + ipAddress;
                }
            }
            catch (Exception exIPAddress)
            {
                ipAddressesString += " Exception error getting IP address. Error: " + exIPAddress.Message;
            }

            // create a string that describes the exception
            String str =
  String.Format("{0}\r\n", message) +
  String.Format("Date: {0} UTC\r\n", DateTime.Now.ToUniversalTime()) +
  String.Format("ProductName {0}\r\n", Application.ProductName) +
  String.Format("ComputerName {0}\r\n", SystemInformation.ComputerName) +
  String.Format("IPAddresses {0}\r\n", ipAddressesString) +
  String.Format("UserDomainName {0}\r\n", SystemInformation.UserDomainName) +
  String.Format("UserName {0}\r\n", SystemInformation.UserName) +
  String.Format("ProductVersion: {0}\r\n", Application.ProductVersion) +
  String.Format("Message: {0}\r\n", ex.Message) +
  String.Format("Source: {0}\r\n", ex.Source) +
  String.Format("Has inner exception: {0}\r\n", ex.InnerException != null ? true : false) +
  String.Format("StackTrace: {0}\r\n", ex.StackTrace) +
  String.Format("TargetSite: {0}\r\n\r\n", ex.TargetSite);

            // record the exception to a file
            WriteExceptionToFile(str);

            // send an email about the exception
            SendEmailException("Exception Error", str, showMessageToUser);

            if (showMessageToUser == true)
            {
                // show the user the exception
                MessageBox.Show(
                    str,
                    "Exception Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Write the exception to a file
        /// </summary>
        /// <param name="str">The information about the exception</param>
        private void WriteExceptionToFile(String str)
        {
            // write the exception to a file
            String exceptionsPath = SharedFunctions.GetProgramDataPath() + "Exceptions\\";
            if (Directory.Exists(exceptionsPath) == false)
            {
                DirectoryInfo dir = Directory.CreateDirectory(exceptionsPath);
                // add full access to everyone
                DirectorySecurity sec = dir.GetAccessControl();
                SecurityIdentifier everyone = new SecurityIdentifier(WellKnownSidType.WorldSid, null);
                sec.AddAccessRule(
                    new FileSystemAccessRule(
                        everyone,
                        FileSystemRights.Modify | FileSystemRights.Synchronize,
                        InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
                        PropagationFlags.None,
                        AccessControlType.Allow));
                dir.SetAccessControl(sec);
            }

            using (StreamWriter sw = new StreamWriter(exceptionsPath + "Exceptions.txt", true))
            {
                sw.Write(str);
            }
        }

        /// <summary>
        /// Sends an exception message through email
        /// </summary>
        /// <param name="subject">The subject of the message</param>
        /// <param name="body">The body of the message</param>
        private void SendEmailException(String subject, String body, bool showMessageToUser)
        {
            TaskScheduler syncContextScheduler;
            if (SynchronizationContext.Current != null)
                syncContextScheduler = TaskScheduler.FromCurrentSynchronizationContext();
            else
                // If there is no SyncContext for this thread (e.g. we are in a unit test
                // or console scenario instead of running in an app), then just use the
                // default scheduler because there is no UI thread to sync with.
                syncContextScheduler = TaskScheduler.Current;

            EmailController.SendEmailAsync(
                "mikesoftware.exception@gmail.com",
                 subject,
                 false,
                 body,
                 null,
                 null)
                .ContinueWith((t) =>
                {
                    // was this email sent ok
                    if (t.Result.SentOk == false)
                    {
                        string msg = String.Format("Could not send email notification about this exception.\n{0}", t.Result.ErrorMessage);
                        if (showMessageToUser)
                        {
                            MessageBox.Show(
                                msg,
                                "Email notification problem",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                        else
                            // record the exception to a file
                            WriteExceptionToFile(msg);
                    }
                },
                syncContextScheduler);
        }
    }
}
