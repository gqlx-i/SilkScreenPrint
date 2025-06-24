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
    }
}
