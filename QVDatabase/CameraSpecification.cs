using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QVDatabase
{
    /// <summary>
    /// This is used to keep track of the camera specification for different camera models
    /// </summary>
    [Serializable]
    public class CameraSpecification
    {
        public CameraSpecification()
        {
        }

        public CameraSpecification(
            string cameraManufacture,
            string cameraModel,
            bool useCamerasInternalPointAndClick,
            bool isPointAndClickMirrored,
            int imagingSensorResolutionWidth,
            int imagingSensorResolutionHeight,
            double angularFovHorizontalWide,
            double angularFovVerticalWide,
            double angularFovHorizontalTele,
            double angularFovVerticalTele,
            double focalLengthWide,
            double focalLengthTele)
        {
            CameraManufacture = cameraManufacture;
            CameraModel = cameraModel;
            UseCamerasInternalPointAndClick = useCamerasInternalPointAndClick;
            IsPointAndClickMirrored = isPointAndClickMirrored;
            ImagingSensorResolutionWidth = imagingSensorResolutionWidth;
            ImagingSensorResolutionHeight = imagingSensorResolutionHeight;
            AngularFovHorizontalWide = angularFovHorizontalWide;
            AngularFovVerticalWide = angularFovVerticalWide;
            AngularFovHorizontalTele = angularFovHorizontalTele;
            AngularFovVerticalTele = angularFovVerticalTele;
            FocalLengthWide = focalLengthWide;
            FocalLengthTele = focalLengthTele;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="database"></param>
        public CameraSpecification(CameraSpecification cameraSpecificationToCopy)
        {
            CameraManufacture = cameraSpecificationToCopy.CameraManufacture;
            CameraModel = cameraSpecificationToCopy.CameraModel;
            UseCamerasInternalPointAndClick = cameraSpecificationToCopy.UseCamerasInternalPointAndClick;
            IsPointAndClickMirrored = cameraSpecificationToCopy.IsPointAndClickMirrored;
            ImagingSensorResolutionWidth = cameraSpecificationToCopy.ImagingSensorResolutionWidth;
            ImagingSensorResolutionHeight = cameraSpecificationToCopy.ImagingSensorResolutionHeight;
            AngularFovHorizontalWide = cameraSpecificationToCopy.AngularFovHorizontalWide;
            AngularFovVerticalWide = cameraSpecificationToCopy.AngularFovVerticalWide;
            AngularFovHorizontalTele = cameraSpecificationToCopy.AngularFovHorizontalTele;
            AngularFovVerticalTele = cameraSpecificationToCopy.AngularFovVerticalTele;
            FocalLengthWide = cameraSpecificationToCopy.FocalLengthWide;
            FocalLengthTele = cameraSpecificationToCopy.FocalLengthTele;
        }

        /// <summary>
        /// The manufacture of the camera.
        /// </summary>
        public string CameraManufacture { get; set; } = "Samsung";

        /// <summary>
        /// The model of the camera.
        /// </summary>
        public string CameraModel { get; set; } = "XNP-6040H";

        /// <summary>
        /// This is true if we want to use the cameras internal Point and Click.
        /// For example, a Samsung camera will use the areazoom command to do
        /// the Point and Click PTZ.
        /// </summary>
        public bool UseCamerasInternalPointAndClick { get; set; } = false;

        /// <summary>
        /// This is true if the point and click is mirrored.
        /// </summary>
        public bool IsPointAndClickMirrored { get; set; } = false;

        /// <summary>
        /// The resolution width of the cameras image sensor in pixels.
        /// </summary>
        public int ImagingSensorResolutionWidth { get; set; } = 1945;
        
        /// <summary>
        /// The resolution height of the cameras image sensor in pixels.
        /// </summary>
        public int ImagingSensorResolutionHeight { get; set; } = 1097;

        /// <summary>
        /// The horizontal angular filed of view at zoomed out level in degrees.
        /// </summary>
        public double AngularFovHorizontalWide { get; set; } = 80;

        /// <summary>
        /// The vertical angular filed of view at zoomed out level in degrees.
        /// </summary>
        public double AngularFovVerticalWide { get; set; } = 57;

        /// <summary>
        /// The horizontal angular filed of view at zoomed in level in degrees.
        /// </summary>
        public double AngularFovHorizontalTele { get; set; } = 27.9;

        /// <summary>
        /// The vertical angular filed of view at zoomed in level in degrees.
        /// </summary>
        public double AngularFovVerticalTele { get; set; } = 15.7;

        /// <summary>
        /// The focal length at zoomed out level in millimeters.
        /// </summary>
        public double FocalLengthWide { get; set; } = 2.8;

        /// <summary>
        /// The focal length at zoomed in level in millimeters.
        /// </summary>
        public double FocalLengthTele { get; set; } = 12;
    }
}
