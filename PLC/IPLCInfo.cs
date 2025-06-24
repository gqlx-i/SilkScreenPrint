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
        /// 设备状态改变后触发事件
        /// </summary>
        public event Action<string, MachineConnectStatus>? ConnectStatusChanged;

        public Dictionary<string, List<PlcTag>> PLCHashTable { get; set; }
        public Dictionary<string, List<string>> BitDescriptionHashTable { get; set; }
        public List<PlcTag> GetTagInfoByGroup(string group);
        public PlcTag GetTagInfoByTag(string tag);
    }
}
