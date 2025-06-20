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
        public Dictionary<string, List<PlcTag>> PLCHashTable { get; set; }
        public Dictionary<string, List<string>> BitDescriptionHashTable { get; set; }
        public OperateResult ConnectServer();
        public OperateResult ConnectClose();
        public OperateResult<T> Read<T>(string address);
        public Task<OperateResult<T>> ReadAsync<T>(string address);
        public OperateResult<T[]> ReadArray<T>(string address, ushort length);
        public Task<OperateResult<T[]>> ReadArrayAsync<T>(string address, ushort length);
        public OperateResult Write<T>(string address, T value);
        public Task<OperateResult> WriteAsync<T>(string address, T value);
        public OperateResult WriteArray<T>(string address, T[] value);
        public Task<OperateResult> WriteArrayAsync<T>(string address, T[] value);
        public List<PlcTag> GetTagInfoByGroup(string group);
        public PlcTag GetTagInfoByTag(string tag);
    }
}
