using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IModule.FDLPT.Model;
using Master.Core;

namespace IModule.FDLPT.PLC
{
    public interface IPLCOperation
    {
        /// <summary>
        /// 设备状态改变后触发事件
        /// </summary>
        public event Action<string, MachineConnectStatus>? ConnectStatusChanged;
        public OperateResult ConnectServer();
        public OperateResult ConnectClose();
        public OperateResult<T> Read<T>(string address);
        public Task<OperateResult<T>> ReadAsync<T>(string address);
        public OperateResult<T[]> Read<T>(string address, ushort length);
        public Task<OperateResult<T[]>> ReadAsync<T>(string address, ushort length);
        public OperateResult Write<T>(string address, T value);
        public Task<OperateResult> WriteAsync<T>(string address, T value);
        public OperateResult Write<T>(string address, T[] value);
        public Task<OperateResult> WriteAsync<T>(string address, T[] value);
    }
}
