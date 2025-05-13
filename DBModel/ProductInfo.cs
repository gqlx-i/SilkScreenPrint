using IModule.FDLPT.Common;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    [SugarTable(TableName = nameof(ProductInfo))]
    public partial class ProductInfo : ObservableObject
    {
        public string Id { get; set; }                 // 产品ID
        public bool IsMarkOK { get; set; }         // Mark点检测是否OK
        public bool IsProductOK { get; set; }         // 产品检测是否OK（有无裂片）
        public HPointXY Offset { get; set; }          // 偏移量
        public bool IsPrinted { get; set; }        // 是否已印刷
        public DateTime InspectTime { get; set; }      // 检测时间
        public DateTime PrintTime { get; set; }    // 印刷时间

        // 实现深拷贝
        public object Clone()
        {
            return new ProductInfo
            {
                Id = this.Id,
                IsMarkOK = this.IsMarkOK,
                IsProductOK = this.IsProductOK,
                Offset = new HPointXY()
                {
                    X = this.Offset.X,
                    Y = this.Offset.Y,
                    R = this.Offset.R,
                },
                IsPrinted = this.IsPrinted,
                InspectTime = this.InspectTime,
                PrintTime = this.PrintTime
            };
        }
    }
}
