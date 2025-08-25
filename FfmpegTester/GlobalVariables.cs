namespace FfmpegTester
{
    public class GlobalVariables
    {
        public static QVDatabaseLoad QVDatabaseLoad = new QVDatabaseLoad();
        /// <summary>
        /// This is the name of the video encoder that ffmpeg will use.
        /// </summary>
        public static string Vcodec = "copy";
        /// <summary>
        /// This is the name of the audio encoder that ffmpeg will use.
        /// </summary>
        public static string Acodec = "copy";
        /// <summary>
        /// If this is true, then we will use DASH
        /// </summary>
        public static bool UseDASH = false;
    }
}
