using IModule.FDLPT.DBModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    public class ModifyAxisPosition
    {
        public AxisPosition AxisPosition { get; set; }
        public EModifyAxisPosition Mode { get; set; }
    }
    public enum EModifyAxisPosition
    {
        Replace,
        New
    }
}
