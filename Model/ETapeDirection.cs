using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    public enum ETapeDirection
    {
        [Description("左进右出")]
        LeftInRightOut,
        [Description("右进左出")]
        RightInLeftOut
    }
}
