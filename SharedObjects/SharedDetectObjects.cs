using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SharedObjects
{
    public class SharedApplianceObjects
    {
        public interface IMessageReceiver
        {
            object ReceiveMessage(
                object message,
                SettingTypes.QuickViewMachine machine);
            void ConnectedClients(
                SettingTypes.QuickViewMachine[] machines);
            void CameraOnlineStatus(
                SettingTypes.CameraOnlineStatus[] cameraOnlineStatus);
            void ApplianceConfigurationChanged(
                ApplianceConfiguration configuration);
        }

        public interface IServer
        {
            ICommunicationsRoom EnterToCommunicationsRoom(
                IMessageReceiver iMessageReceiver,
                SettingTypes.QuickViewMachine machine);
            bool LeaveFromCommunicationsRoom();
        }

        public interface ICommunicationsRoom
        {
            void SendMessage(object message);
            object SendMessageToAppliance(object message);
        }

        [Serializable]
        public class ApplianceConfiguration
        {
            public override string ToString()
            {
                return
                    "CompanyInfo = " + CompanyInfo + "\n" +
                    "Description = " + Description + "\n" +
                    "ProcessorID = " + ProcessorID + "\n" +
                    "QuickViewClientMaxCount = " + QuickViewClientMaxCount + "\n" +
                    "QuickViewClientCount = " + QuickViewClientCount + "\n";
            }

            /// <summary>
            /// Returns true if the max number of Quick View clients have been exceeded
            /// </summary>
            /// <returns></returns>
            public bool QuickViewClientCountExceeded()
            {
                return QuickViewClientCount > QuickViewClientMaxCount;
            }

            public string CompanyInfo = "Leverage Information Systems";
            public string Description = "";
            public string ProcessorID = "";
            public int QuickViewClientMaxCount = 0;
            public int QuickViewClientCount = 0;
            // This is the token that contains the license for QuickView and ClassicView
            public byte[] LicenseTokenOriginal;
            public byte[] LicenseTokenSigned;
        }
    }
}
