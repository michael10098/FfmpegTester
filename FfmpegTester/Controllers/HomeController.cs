using FfmpegTester.Models;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Permissions;
using System.Xml.Linq;
using OpenHardwareMonitor.Hardware;
using OpenHardwareMonitor.Hardware.Aquacomputer;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Security.Principal;

namespace FfmpegTester.Controllers
{
    public class HomeController : Controller
    {
        protected readonly IWebHostEnvironment _webHostEnvironment;

        public HomeController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Mobile()
        {
            return View(GetCameraDescriptors(false));
        }

        public IActionResult Quality()
        {
            return View(GetCameraDescriptors(true));
        }

        private List<CameraDescriptor> GetCameraDescriptors(bool quality)
        {
            List<QVDatabase.CameraSystem> cameraSystemList;
            lock (GlobalVariables.QVDatabaseLoad.QVDatabaseLock)
                cameraSystemList = GlobalVariables.QVDatabaseLoad.QVDatabaseAccess.CameraSystems.GetAllCameraSystemList().ToList();
            List<QVDatabase.Camera> samsungCameras =
                cameraSystemList
                .Where(
                    x =>
                        x.CameraItem.CameraType == QVDatabase.Camera.CameraTypeEnum.CAMERA_TYPE_SAMSUNG ||
                        x.CameraItem.CameraType == QVDatabase.Camera.CameraTypeEnum.CAMERA_TYPE_SAMSUNG_SUNAPI)
                .Select(x => x.CameraItem).ToList();
            int index = 0;
            List<CameraDescriptor> cameraDescriptors = new List<CameraDescriptor>();
            foreach (QVDatabase.Camera camera in samsungCameras)
            {
                ConnectToCamera connectToCamera = ConnectToCamera.GetConnectToCamera(new ConnectToCamera.GuidAndQuality(camera.GUID, quality));
                CameraDescriptor cameraDescriptor = new CameraDescriptor()
                {
                    ID = index++,
                    GuidString = camera.GUID.ToString(),
                    Quality = quality,
                    Name = camera.Name,
                    Started = connectToCamera != null,
                    FfmpegArguments = ConnectToCamera.GetFfmpegArgs(camera.GUID, quality),
                    VCodec = (connectToCamera != null) ? connectToCamera.GetVcodecUsed() : string.Empty,
                    ACodec = (connectToCamera != null) ? connectToCamera.GetAcodecUsed() : string.Empty,
                    UseDASH = (connectToCamera != null) ? connectToCamera.GetUseDASH() : false
                };
                cameraDescriptors.Add(cameraDescriptor);
            }
            return cameraDescriptors;
        }

        [HttpGet]
        public IActionResult StartCamera(
            string? cameraGuidString,
            bool quality)
        {
            if (cameraGuidString != null)
            {
                _ = ConnectToCamera.StartAsync(
                    _webHostEnvironment.WebRootPath,
                    new ConnectToCamera.GuidAndQuality(new Guid(cameraGuidString), quality));
            }
            return View();
        }

        [HttpGet]
        public IActionResult StopCamera(
            string? cameraGuidString,
            bool quality)
        {
            if (cameraGuidString != null)
            {
                ConnectToCamera.Stop(
                    new ConnectToCamera.GuidAndQuality(new Guid(cameraGuidString), quality));
            }
            return View();
        }

        public IActionResult Player(PlayerModel playerModel)
        {
            return View(playerModel);
        }
        
        public IActionResult PlayDash(PlayerModel playerModel)
        {
            return View(playerModel);
        }

        public IActionResult Codec()
        {
            CodecModel codecModel = new CodecModel();
            codecModel.PreviousUrl = HttpContext.Request.Headers["Referer"];

            codecModel.VcodecItemSelected = GlobalVariables.Vcodec;
            codecModel.AcodecItemSelected = GlobalVariables.Acodec;
            codecModel.DASHChecked = GlobalVariables.UseDASH;

            SetupDropDownsForCodecModel(codecModel);

            return View(codecModel);
        }

        [HttpPost]
        public IActionResult Codec(CodecModel codecModel)
        {
            if (ModelState.IsValid &&
                codecModel.VcodecItemSelected != null &&
                codecModel.AcodecItemSelected != null &&
                codecModel.PreviousUrl != null &&
                codecModel.DASHChecked != null)
            {
                if (codecModel.DASHChecked == true &&
                    codecModel.AcodecItemSelected != "aac")
                {
                    ModelState.AddModelError("AcodecItemSelected", "If using DASH, the ACodec must be set to AAC");
                    SetupDropDownsForCodecModel(codecModel);
                    return View(codecModel);
                }

                GlobalVariables.Vcodec = codecModel.VcodecItemSelected;
                GlobalVariables.Acodec = codecModel.AcodecItemSelected;
                GlobalVariables.UseDASH = codecModel.DASHChecked;

                return Redirect(codecModel.PreviousUrl);
            }

            return View();
        }

        /// <summary>
        /// Sets up the Vcodec and Acodec parameters in teh CodecModel
        /// </summary>
        /// <param name="codecModel"></param>
        private void SetupDropDownsForCodecModel(CodecModel codecModel)
        {
            List<string> vcodecItemStrings = new List<string> { "copy", "mpeg1video" };
            codecModel.VcodecItems = new SelectList(vcodecItemStrings, codecModel.VcodecItemSelected);
            List<string> acodecItemStrings = new List<string> { "copy", "aac" };
            codecModel.AcodecItems = new SelectList(acodecItemStrings, codecModel.AcodecItemSelected);
        }

        public class UpdateVisitor : IVisitor
        {
            public void VisitComputer(IComputer computer)
            {
                computer.Traverse(this);
            }
            public void VisitHardware(IHardware hardware)
            {
                hardware.Update();
                foreach (IHardware subHardware in hardware.SubHardware) subHardware.Accept(this);
            }
            public void VisitSensor(ISensor sensor) { }
            public void VisitParameter(IParameter parameter) { }
        }

        public async Task<IActionResult> CPU()
        {
            List<HardwareInfoModel> hardwareInfoModels = new List<HardwareInfoModel>();
            await Task.Run(() =>
            {
                Computer computer = new Computer
                {
                    MainboardEnabled = true,
                    CPUEnabled = true,
                    RAMEnabled = true,
                    GPUEnabled = true,
                    FanControllerEnabled = true,
                    HDDEnabled = true,
                    NICEnabled = true
                };

                computer.Open();
                computer.Accept(new UpdateVisitor());

                foreach (IHardware hardware in computer.Hardware)
                {
                    // Hardware
                    HardwareInfoModel hardwareInfoModel = new HardwareInfoModel();
                    hardwareInfoModel.Hardware = hardware.Name;
                    hardwareInfoModels.Add(new HardwareInfoModel(hardwareInfoModel));
                    foreach (IHardware subhardware in hardware.SubHardware)
                    {
                        // Subhardware
                        hardwareInfoModel.Subhardware = subhardware.Name;
                        hardwareInfoModels.Add(hardwareInfoModel);
                        foreach (ISensor sensor in subhardware.Sensors)
                        {
                            // Sensor - value
                            hardwareInfoModel.Name = sensor.Name;
                            hardwareInfoModel.Type = sensor.SensorType.ToString();
                            hardwareInfoModel.Value = sensor.Value.HasValue ? sensor.Value.Value.ToString("f1") : string.Empty;
                            hardwareInfoModels.Add(new HardwareInfoModel(hardwareInfoModel));
                        }
                    }
                    foreach (ISensor sensor in hardware.Sensors)
                    {
                        // Sensor - value
                        hardwareInfoModel.Subhardware = string.Empty;
                        hardwareInfoModel.Name = sensor.Name;
                        hardwareInfoModel.Type = sensor.SensorType.ToString();
                        hardwareInfoModel.Value = sensor.Value.HasValue ? sensor.Value.Value.ToString("f1") : string.Empty;
                        hardwareInfoModels.Add(new HardwareInfoModel(hardwareInfoModel));
                    }
                }

                computer.Close();
            });
            return View(hardwareInfoModels);
        }
    }
}
