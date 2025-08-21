using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    public enum EPrintType
    {
        [Description("先印刷后回墨")]
        PrintBeforeInk,
        [Description("先回墨后印刷")]
        InkBeforePrint,
    }
}
