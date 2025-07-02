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
        [Description("进片位置")]
        Pos1,
        [Description("印刷位置")]
        Pos2,
        [Description("出片位置")]
        Pos3,
        [Description("待机位置")]
        Pos4,
    }
}
