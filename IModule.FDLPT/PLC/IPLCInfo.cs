using IModule.FDLPT.Model;
using Master.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.PLC
{
    public interface IPLCInfo
    {
        /// <summary>
        /// 自定义名称
        /// </summary>
        public string PLCName { get; set; }
        /// <summary>
        /// PLC IP
        /// </summary>
        public Lazy<string> RemoteIPAddr { get; set; }
        /// <summary>
        /// PLC 端口
        /// </summary>
        public Lazy<int> Port { get; set; }

        /// <summary>
        /// 是否连接
        /// </summary>
        public bool IsConnected { get; set; }
    }
}
