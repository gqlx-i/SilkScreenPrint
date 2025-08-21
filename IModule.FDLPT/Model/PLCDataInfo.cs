using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    public class PLCDataInfo
    {
        public PLCDataInfo(string byteAddr, ushort bitAddr, ushort length, string description)
        {
            ByteAddr = byteAddr;
            BitAddr = bitAddr;
            Length = length;
            Description = description;
        }

        public string ByteAddr { get; set; }
        public ushort BitAddr { get; set; }
        public ushort Length { get; set; } = 1;
        public string Description { get; set; }
    }
}
