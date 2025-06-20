using IModule.FDLPT.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Common
{
    public static class EnumExtensions
    {
        public static List<TableId> TableIdList { get; set; } = [ TableId.A, TableId.B, TableId.C, TableId.D ];
    }
}
