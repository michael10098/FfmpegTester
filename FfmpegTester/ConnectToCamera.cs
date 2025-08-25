using log4net;
using Microsoft.Extensions.Options;
using QVDatabase;
using QVDatabase.PermissionCalculator;
using SharedObjects;
using System.Net;
using System.Security.Policy;

namespace FfmpegTester
{
    public class ConnectToCamera
    {
        // create a logger
        static ILog _log = LogManager.GetLogger(typeof(ConnectToCamera));

        public static async Task StartAsync(
            string webRootPath,
            GuidAndQuality guidAndQuality)
        {
            try
            {
                QVDatabase.CameraSystem? cameraSystem = null;
                lock (GlobalVariables.QVDatabaseLoad.QVDatabaseLock)
                {
                    if (_connectToCameras.ContainsKey(guidAndQuality) == false)
                        cameraSystem =
                            GlobalVariables.QVDatabaseLoad.QVDatabaseAccess.CameraSystems.FindCameraGUID(guidAndQuality.Guid);
                }
                if (cameraSystem != null)
                {
                    var connectToCamera = new ConnectToCamera(webRootPath, cameraSystem);
                    try
                    {
                        lock (_connectToCameras)
                            _connectToCameras.Add(guidAndQuality, connectToCamera);
                        await connectToCamera.StartAsync(guidAndQuality);
                    }
                    catch (Exception ex)
                    {
                        _log.Error(ex);
                        throw;
                    }
                    finally
                    {
                        // indicate that we are fully stopped
                        connectToCamera._stoppedEvent.Set();
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw;
            }
        }

        public static void Stop(
            GuidAndQuality guidAndQuality)
        {
            ConnectToCamera connectToCamera = null;
            lock (_connectToCameras)
            {
                if (_connectToCameras.ContainsKey(guidAndQuality))
                    connectToCamera = _connectToCameras[guidAndQuality];
            }
            if (connectToCamera != null)
                connectToCamera.Stop();
        }

        public static void StopAll()
        {
            List<ConnectToCamera> connectToCameras;
            lock (_connectToCameras)
            {
                connectToCameras = _connectToCameras.Values.ToList();
            }
            foreach (var item in connectToCameras)
            {
                item.Stop();
            }
        }

        private ConnectToCamera(
            string webRootPath,
            QVDatabase.CameraSystem cameraSystem)
        {
            _webRootPath = webRootPath;
            _cameraSystem = cameraSystem;
        }

        private async Task StartAsync(
            GuidAndQuality guidAndQuality)
        {
            Guid cameraGuid = _cameraSystem.CameraItem.GUID;
            // record the vCodec and aCodec information
            _vCodec = GlobalVariables.Vcodec;
            _aCodec = GlobalVariables.Acodec;
            _useDASH = GlobalVariables.UseDASH;
            try
            {
                // get the path to the outputFile
                string outputFilePath = Path.Combine(_webRootPath, "FfmpegOutput", cameraGuid.ToString() + (guidAndQuality.Quality ? "_Q" : "_M"));
                // remove leftover files
                if (Directory.Exists(outputFilePath))
                    Directory.Delete(outputFilePath, true);
                // make a folder for the output
                Directory.CreateDirectory(outputFilePath);
                await CallffmpegAsync(
                outputFilePath,
                    GetFfmpegArgs(cameraGuid, guidAndQuality.Quality),
                    null,
                    null,
                    _cts.Token);
            }
            catch (OperationCanceledException)
            {
                // do nothing
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw;
            }
            finally
            {
                lock (_connectToCameras)
                {
                    if (_connectToCameras.ContainsKey(guidAndQuality))
                        _connectToCameras.Remove(guidAndQuality);
                }
            }
        }

        private void Stop()
        {
            _cts.Cancel();
            // wait to fully stop
            _stoppedEvent.WaitOne();
        }

        /// <summary>
        /// This function uses ffmpeg to create a file from a bunch of input files.
        /// </summary>
        /// <param name="workingDirectory">This is the directory where all of the files are accessed from.</param>
        /// <param name="inputFiles">The input files to process.</param>
        /// <param name="outputFile">The output file.</param>
        /// <param name="audioOnly">If true then a filter will be used to make this file audio only.</param>
        /// <returns>Return null if sussessful.  Exception if not.</returns>
        static private async Task CallffmpegAsync(
            string workingDirectory,
            string arguments,
            Action<string> output,
            Action<string> error,
            CancellationToken cancellationToken)
        {
            int exitCode = 0;

            // call ffmpeg
            exitCode = await ShellExecute.ShellExecAsync(
                workingDirectory,
                "ffmpeg\\ffmpeg.exe",
                arguments,
                output,
                error,
                true,
                cancellationToken);

            // If we have cancelled this operation, then do not report an error.
            // If we have not cancelled this operation and an error occurred, then we should report it.
            if (exitCode != 0 && cancellationToken.IsCancellationRequested == false)
            {
                _log.Debug("ffmpeg did not work in a call to combine files, ExitCode = " +
                    exitCode);
                throw new Exception("ffmpeg.exe exit code " + exitCode);
            }
        }

        /// <summary>
        /// Looks up the guidAndQuality to find the ConnectToCamera.
        /// If no camera is found, then return null.
        /// </summary>
        /// <param name="guidAndQuality"></param>
        /// <returns></returns>
        public static ConnectToCamera GetConnectToCamera(
            GuidAndQuality guidAndQuality)
        {
            lock (_connectToCameras)
            {
                if (_connectToCameras.ContainsKey(guidAndQuality))
                    return _connectToCameras[guidAndQuality];
                else
                    return null;
            }
        }

        /// <summary>
        /// Returns the arguments that are used to start Ffmpeg.
        /// </summary>
        /// <param name="cameraSystem"></param>
        /// <returns></returns>
        public static string GetFfmpegArgs(
            Guid cameraGuid,
            bool quality)
        {
            QVDatabase.CameraSystem? cameraSystem = null;
            lock (GlobalVariables.QVDatabaseLoad.QVDatabaseLock)
            {
                cameraSystem =
                    GlobalVariables.QVDatabaseLoad.QVDatabaseAccess.CameraSystems.FindCameraGUID(cameraGuid);
            }
            if (cameraSystem != null)
            {
                if (GlobalVariables.UseDASH == false)
                    return
                        "-rtsp_transport tcp -i \"rtsp://" +
                        WebUtility.UrlEncode(cameraSystem.CameraItem.Username) + ":" +
                        WebUtility.UrlEncode(cameraSystem.CameraItem.GetPassword()) + "@" +
                        cameraSystem.CameraItem.IPAddress + "/" +
                        (cameraSystem.CameraItem.VideoChannel > 1 ? (cameraSystem.CameraItem.VideoChannel - 1).ToString() + "/" : "") +
                        (quality ? "Quality" : "Mobile") +
                        "/media.smp\" -c:v " +
                        GlobalVariables.Vcodec +
                        " -c:a " +
                        GlobalVariables.Acodec +
                        " -hls_list_size 300 -hls_flags delete_segments -hls_time 2 output.m3u8";
                else
                    return
                        "-rtsp_transport tcp -i \"rtsp://" +
                        WebUtility.UrlEncode(cameraSystem.CameraItem.Username) + ":" +
                        WebUtility.UrlEncode(cameraSystem.CameraItem.GetPassword()) + "@" +
                        cameraSystem.CameraItem.IPAddress + "/" +
                        (cameraSystem.CameraItem.VideoChannel > 1 ? (cameraSystem.CameraItem.VideoChannel - 1).ToString() + "/" : "") +
                        (quality ? "Quality" : "Mobile") +
                        "/media.smp\" -c:v " +
                        GlobalVariables.Vcodec +
                        " -c:a " +
                        GlobalVariables.Acodec +
                        " -ldash 1 -streaming 1 -use_template 1 -use_timeline 1 -adaptation_sets \"id=0,streams=v id=1,streams=a\" -seg_duration 2 -frag_duration 1 -frag_type duration -utc_timing_url \"https://time.akamai.com/?iso\" -window_size 30 -extra_window_size 30 -remove_at_exit 1 output.mpd";
            }
            else
                return string.Empty;
        }

        public class GuidAndQuality
        {
            public GuidAndQuality(
                Guid guid,
                bool quality)
            {
                Guid = guid;
                Quality = quality;
            }

            public Guid Guid { get; set; }
            public bool Quality { get; set; }

            public override bool Equals(object? obj)
            {
                if (obj != null && obj is GuidAndQuality)
                {
                    GuidAndQuality guidAndQuality = (GuidAndQuality)obj;
                    return guidAndQuality.Guid == this.Guid && guidAndQuality.Quality == this.Quality;
                }
                return base.Equals(obj);
            }

            public override int GetHashCode()
            {
                return Guid.GetHashCode() ^ Quality.GetHashCode();
            }
        }

        public string GetVcodecUsed() { return _vCodec; }

        public string GetAcodecUsed() { return _aCodec; }

        public bool GetUseDASH() { return _useDASH; }

        private string _webRootPath;
        private QVDatabase.CameraSystem _cameraSystem;
        private CancellationTokenSource _cts = new CancellationTokenSource();
        private AutoResetEvent _stoppedEvent = new AutoResetEvent(false);
        private string _vCodec = string.Empty;
        private string _aCodec = string.Empty;
        private bool _useDASH = false;
        /// <summary>
        /// This contains all of the cameras that are streaming.
        /// Because it is used by multiple threads, it must be locked when it is used.
        /// </summary>
        private static Dictionary<GuidAndQuality, ConnectToCamera> _connectToCameras = 
            new Dictionary<GuidAndQuality, ConnectToCamera>();
    }
}
