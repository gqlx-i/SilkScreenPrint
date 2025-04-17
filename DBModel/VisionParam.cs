using IModule.FDLPT.Model;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    [SugarTable(TableName = nameof(VisionParam))]
    public class VisionParam: ParamBase
    {
        /// <summary>
        /// 相机ID
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "CameraID")]
        public int CameraID { get; set; }
    }
}
