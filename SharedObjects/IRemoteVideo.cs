using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SharedObjects
{
    public interface IRemoteVideo
    {
        bool StartRemoteVideo(string whoFrom, Guid cameraGUID);
    }
}
