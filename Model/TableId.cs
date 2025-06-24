using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    /// <summary>
    /// 台面枚举
    /// </summary>
    public enum TableId
    {
        [Description("1")]
        A,
        [Description("2")]
        B,
        [Description("3")]
        C,
        [Description("4")]
        D,
    }

    /// <summary>
    /// 台面位置枚举
    /// </summary>
    public enum WorkPos
    {
        Pos1,
        Pos2,
        Pos3,
        Pos4,
    }
}
