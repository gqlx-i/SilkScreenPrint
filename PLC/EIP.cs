using Master.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.PLC
{
    public class EIP : PLCBase
    {
        public override OperateResult ConnectClose()
        {
            throw new NotImplementedException();
        }

        public override Task<OperateResult> ConnectServer()
        {
            throw new NotImplementedException();
        }

        public override OperateResult<T> Read<T>(string address)
        {
            throw new NotImplementedException();
        }

        public override Task<OperateResult<T>> ReadAsync<T>(string address)
        {
            throw new NotImplementedException();
        }

        public override OperateResult Write<T>(string address, T value)
        {
            throw new NotImplementedException();
        }

        public override Task<OperateResult> WriteAsync<T>(string address, T value)
        {
            throw new NotImplementedException();
        }
    }
}
