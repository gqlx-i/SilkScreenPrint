using IModule.FDLPT.Common;
using IModule.FDLPT.PLC;
using Master.Core;
using Master.Core.Module;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    public class PlcTag
    {
        public string? Group { get; set; }
        public string? TagPrefix { get; set; } = "ns=4;s=|var|Inovance-PLC.Application."; // 标签初始前缀
        public string Tag { get; set; }        // 标签名称
        public PlcDataType DataType { get; set; }    // 数据类型
        public int BitLength { get; set; }     // 字节长度
        public ushort ElemenCount { get; set; }    // 数组长度
        public int Offset { get; set; }       // 数组索引
        public string Description { get; set; } // 描述

        public List<PlcTag> Members = new List<PlcTag>(); // 结构体成员

        public string TT => TagPrefix + Tag;

        public OperateResult Set()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            return op;
        }
        public OperateResult<object> Get()
        {
            OPC plc = ((OPC)IPlatformService.Default.GetSingleton<IPLC>());
            OperateResult<object> op = new OperateResult<object>();
            op.IsSuccess = true;
            //try
            //{
            //    if (ElemenCount > 1)
            //    {
            //        op = plc.ReadArray<object>(TT);
            //    }
            //    else
            //    {
            //        op = plc.Read<object>(TT);
            //    }
            //    return op;
            //}
            //catch (Exception ex)
            //{
            //    o
            //}
            return op;
        }
    }
    /// <summary>
    /// PLC支持的数据类型
    /// </summary>
    public enum PlcDataType
    {
        Bool = 0,
        Byte = 3,
        Short = 6,
        Int = 9,
        Uint = 10,
        Float = 12,
        Double = 15,
        Long = 18,
        String = 21,
        Struct = 24,
    }
}
