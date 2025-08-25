using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections;

namespace QVDatabase.PermissionCalculator
{
    public class PermissionCalculator
    {
        public PermissionCalculator(Database database)
        {
            // record the top _cameraSystemsPB
            _cameraSystemsPB = new CameraSystemsPB(database.CameraSystems);
        }

        public void CalculateUserPermissions(Database databaseQV, User userQV)
        {
            string userName = userQV.UserName;
            string groupName = "";

            // find the group that this user belongs to
            Group groupQV = databaseQV.Groups.GroupList.Find(x => x.GUID == userQV.GroupGUIDReference);
            if (groupQV != null)
                groupName = groupQV.Name;

            // pass this along
            _cameraSystemsPB.CalculateUserPermissions(userName, groupName);
        }

        public List<CameraSystemPB> GetCamerasWithLiveView()
        {
            return _cameraSystemsPB.GetCamerasWithLiveView();
        }

        public List<CameraSystemPB> GetCamerasWithRecordedView()
        {
            return _cameraSystemsPB.GetCamerasWithRecordedView();
        }

        public List<CameraSystemPB> GetCamerasWithLiveOrRecordedView()
        {
            return _cameraSystemsPB.GetCamerasWithLiveOrRecordedView();
        }

        public List<CameraSystemPB> GetCamerasWithPermissionString(string permissionString)
        {
            return _cameraSystemsPB.GetCamerasWithPermissionString(permissionString);
        }

        static public BitArray ToBitArray(long value)
        {
            int[] set = new int[2];
            set[0] = (int)(value & 0xffffffff);
            set[1] = (int)(value >> 32);
            BitArray bitArray = new BitArray(set);
            return bitArray;
        }

        CameraSystemsPB _cameraSystemsPB;
    }
}
