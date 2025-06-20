using IModule.FDLPT.Common;
using IModule.FDLPT.Log;
using Master.Core;
using Master.ProtocolHub.Profinet.Omron;
using NPOI.POIFS.Crypt;
using Org.BouncyCastle.Asn1.X509.Qualified;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using WpfApp2;
using IModule.FDLPT.Interface;
using Master.ProtocolHub.Core;

namespace IModule.FDLPT.PLC
{
    public class CIP : PLCBase, IHslProfinetRW
    {
        OmronCipNet cipNet;
        PlcTypeRegistry registry;
        public CIP(string ip, int port = 44818)
        {
            cipNet = new OmronCipNet(ip, port)
            {
                Slot = 0,
                ConnectTimeOut = 1000 * 2,
                ReceiveTimeOut = 1000 / 2
            };

            registry.RegisterAllTypes(cipNet);
        }
        public override OperateResult ConnectClose()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                cipNet.ConnectClose();
                return op;
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError(ex.Message);
                op.SetFailure(ex.Message);
                return op;
            }
        }

        public override OperateResult ConnectServer()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                cipNet.ConnectServer();
                return op;
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError(ex.Message);
                op.SetFailure(ex.Message);
                return op;
            }
        }

        public override OperateResult<T> Read<T>(string address) => registry.Read<T>(address);

        public async override Task<OperateResult<T>> ReadAsync<T>(string address) => await registry.ReadAsync<T>(address);
        public override OperateResult<T[]> ReadArray<T>(string address, ushort length) => registry.ReadArray<T>(address, length);

        public async override Task<OperateResult<T[]>> ReadArrayAsync<T>(string address, ushort length) => await registry.ReadArrayAsync<T>(address, length);

        public override OperateResult Write<T>(string address, T value) => registry.Write<T>(address, value);

        public async override Task<OperateResult> WriteAsync<T>(string address, T value) => await registry.WriteAsync<T>(address, value);
        public override OperateResult WriteArray<T>(string address, T[] value) => registry.WriteArray<T>(address, value);
        public async override Task<OperateResult> WriteArrayAsync<T>(string address, T[] value) => await registry.WriteArrayAsync<T>(address, value);
    }
}
