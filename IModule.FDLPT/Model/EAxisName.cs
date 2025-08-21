using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    /// <summary>
    /// 修改描述时应同步修改表格中的Axis与AxisParam
    /// </summary>
    public enum EAxisName
    {
        [Description("左升降轴")]
        LeftPrintV = 1,
        [Description("右升降轴")]
        RightPrintV,
        [Description("转台轴")]
        Turntable,
        [Description("平移轴")]
        PrintH,
        [Description("刮刀轴")]
        Scraper,
        [Description("墨刀轴")]
        Ink,
        [Description("X轴")]
        PrintX,
        [Description("Y轴")]
        PrintY,
        [Description("T轴")]
        PrintT,
        [Description("CV3夹片")]
        CV3Picker,
        [Description("台面1内轴")]
        TableInner1,
        [Description("台面1外轴")]
        TableOuter1,
        [Description("台面2内轴")]
        TableInner2,
        [Description("台面2外轴")]
        TableOuter2,
        [Description("台面3内轴")]
        TableInner3,
        [Description("台面3外轴")]
        TableOuter3,
        [Description("台面4内轴")]
        TableInner4,
        [Description("台面4外轴")]
        TableOuter4,
        [Description("CV1A")]
        CV1_A,
        [Description("CV1B")]
        CV1_B,
        [Description("CV2A")]
        CV2_A,
        [Description("CV2B")]
        CV2_B,
        [Description("CV3A")]
        CV3_A,
        [Description("CV3B")]
        CV3_B,
        [Description("CV4A")]
        CV4_A,
        [Description("CV4B")]
        CV4_B,
        [Description("CV5A")]
        CV5_A,
        [Description("CV5B")]
        CV5_B,
    }
}
