using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    public enum EAxisName
    {
        [Description("升降轴")]
        PrintV = 1,
        [Description("平移轴")]
        PrintH,
        [Description("刮刀轴")]
        Scraper,
        [Description("墨刀轴")]
        Ink,
        [Description("丝网X轴")]
        PrintX,
        [Description("丝网Y轴")]
        PrintY,
        [Description("丝网T轴")]
        PrintT,
        [Description("夹片1")]
        Picker1,
        [Description("夹片2")]
        Picker2,
        [Description("皮带1")]
        CV1,
        [Description("皮带2")]
        CV2,
        [Description("A工位卷纸轴")]
        AReel,
        [Description("B工位卷纸轴")]
        BReel,
        [Description("C工位卷纸轴")]
        CReel,
        [Description("D工位卷纸轴")]
        DReel,
        [Description("转台")]
        Turntable
    }
}
