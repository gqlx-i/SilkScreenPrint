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
        [Description("矫正X轴")]
        PrintX = 1,
        [Description("矫正Y轴")]
        PrintY,
        [Description("矫正T轴")]
        PrintT,
        [Description("印刷刮刀轴")]
        Scraper,
        [Description("印刷墨刀轴")]
        Ink,
        [Description("印刷平移轴")]
        PrintH,
        [Description("印刷升降轴")]
        PrintV,
        [Description("CV1_A")]
        CV1_A,
        [Description("CV1_B")]
        CV1_B,
        [Description("CV2_A")]
        CV2_A,
        [Description("CV2_B")]
        CV2_B,
        [Description("CV3_A")]
        CV3_A,
        [Description("CV3_B")]
        CV3_B,
        [Description("CV4_A")]
        CV4_A,
        [Description("CV4_B")]
        CV4_B,
        [Description("卷纸进片A")]
        AReelIn,
        [Description("卷纸出片A")]
        AReelOut,
        [Description("卷纸进片B")]
        BReelIn,
        [Description("卷纸出片B")]
        BReelOut, 
        [Description("卷纸进片C")]
        CReelIn,
        [Description("卷纸出片C")]
        CReelOut, 
        [Description("卷纸进片D")]
        DReelIn,
        [Description("卷纸出片D")]
        DReelOut,
        [Description("转台")]
        Turntable,
        [Description("归正")]
        Refrom
    }
}
