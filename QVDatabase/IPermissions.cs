using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    public interface IPermissions
    {
        List<CameraOrSitePermission> Permissions
        {
            get;
            set;
        }
    }
}
