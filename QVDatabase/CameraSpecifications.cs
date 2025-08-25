using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QVDatabase
{
    /// <summary>
    /// This is used to keep track of the camera specifications for different camera models
    /// </summary>
    [Serializable]
    public class CameraSpecifications
    {
        public CameraSpecifications()
        {
        }

        public CameraSpecifications(
            List<CameraSpecification> cameraSpecificationList)
        {
            CameraSpecificationList = cameraSpecificationList;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="database"></param>
        public CameraSpecifications(CameraSpecifications cameraSpecifications)
        {
            CameraSpecificationList = cameraSpecifications.CameraSpecificationList.ConvertAll<CameraSpecification>(x => new CameraSpecification(x));
        }

        /// <summary>
        /// The manufacture of the camera.
        /// </summary>
        public List<CameraSpecification> CameraSpecificationList { get; set; } = new List<CameraSpecification>();
    }
}
