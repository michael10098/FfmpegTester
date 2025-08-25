using System.Xml;

namespace FfmpegTester
{
    public class AppDataValues
    {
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

            try
            {
                // check to see if a program data path is specified
                String programDataPath = SharedObjects.SharedFunctions.GetLeverageQuickViewProgramDataPath();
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
                Console.WriteLine("Error trying to get app values", ex);
            }

            return valueArray;
        }
    }
}
