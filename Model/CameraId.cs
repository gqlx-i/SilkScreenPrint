using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    /// <summary>
    /// 相机枚举
    /// </summary>
    public enum CameraId
    {
        [Description("Mark1")]
        Camera1 = 1,
        [Description("Mark2")]
        Camera3 = 3,
        [Description("Bottom")]
        Camera4 = 4,
        [Description("Check")]
        Camera5 = 5,
        [Description("Mark3")]
        Camera7 = 7,
        [Description("Mark4")]
        Camera9 = 9
    }
}
