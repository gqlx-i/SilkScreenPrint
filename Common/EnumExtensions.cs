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
        public static List<TableId> TableIdList { get; } = [ TableId.A, TableId.B, TableId.C, TableId.D ];
        public static List<WorkPos> WorkPosList { get; } = [ WorkPos.Pos1, WorkPos.Pos2, WorkPos.Pos3, WorkPos.Pos4 ];
    }
}
