using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IModule.FDLPT.Model;
using Master.Core;

namespace IModule.FDLPT.PLC
{
    public interface IPLC
    {
        public string PLCName { get; set; }
        public Lazy<string> RemoteIPAddr { get; set; }
        public Lazy<int> Port { get; set; }
        /// <summary>
        /// 设备状态改变后触发事件
        /// </summary>
        public event Action<string, MachineConnectStatus>? ConnectStatusChanged;
        public Dictionary<string, PlcTag> PLCHashTable { get; set; }
        public Dictionary<string, List<string>> BitDescriptionHashTable { get; set; }
        public Task<OperateResult> ConnectServer();
        public OperateResult ConnectClose();
        public OperateResult<T> Read<T>(string address, int priority = 1);
        public Task<OperateResult<T>> ReadAsync<T>(string address, int priority = 1);
        public OperateResult Write<T>(string address, T value, int priority = 1);
        public Task<OperateResult> WriteAsync<T>(string address, T value, int priority = 1);
        public List<PlcTag> GetTagInfoByGroup(string group);
        public PlcTag GetTagInfoByTag(string tag);
    }
}
