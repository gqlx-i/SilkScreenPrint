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
        public string? TagPrefix { get; set; } // 标签前缀
        public string Tag { get; set; }        // 标签名称
        public PlcDataType DataType { get; set; }    // 数据类型
        public int ByteLength { get; set; }     // 字节长度
        public ushort ElemenCount { get; set; }    // 数组长度
        public int Offset { get; set; }       // 数组索引
        public string Description { get; set; } // 描述

        public List<PlcTag> Members = new List<PlcTag>(); // 结构体成员
    }
    /// <summary>
    /// PLC支持的数据类型
    /// </summary>
    public enum PlcDataType
    {
        Bool = 0,
        Short = 1,
        Int = 2,
        Float = 3,
        Double = 4,
        Long = 5,
        String = 6,
        Struct = 7,
        Byte = 8
    }
}
