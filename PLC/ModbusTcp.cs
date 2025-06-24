using Master.Core;
using Master.ProtocolHub.Core;
using Master.ProtocolHub.ModBus;
using System.Reactive.Linq;

namespace IModule.FDLPT.PLC
{
    /// <summary>
    /// Modbus_TCP PLC通信实现类
    /// </summary>
    public class ModbusTcp : HslPLCBase<ModbusTcpNet>
    {
        /// <summary>
        /// 心跳检测订阅对象
        /// </summary>
        private IDisposable? HeartbeatSubscribe;

        /// <summary>
        /// 心跳地址
        /// </summary>
        public string HeartBeat { get; set; } = "101";

        /// <summary>
        /// 初始化ModbusTcp实例
        /// </summary>
        public ModbusTcp(bool isNeedParse = true) : base(isNeedParse)
        {
            PLCName = "视觉通讯";
            // 配置Modbus通信参数
            PLC.IpAddress = "127.0.0.1";//RemoteIPAddr.Value;
            PLC.Port = 502;//Port.Value;
            PLC.Station = 1;
            PLC.AddressStartWithZero = true;
            PLC.IsCheckMessageId = true;
            PLC.IsStringReverse = false;
            PLC.DataFormat = DataFormat.CDAB;
        }

        /// <summary>
        /// 连接到Modbus TCP服务器
        /// </summary>
        /// <returns>连接结果</returns>
        public override OperateResult ConnectServer()
        {
            OperateResult op = PLC.ConnectServer();
            if (op.IsSuccess)
            {
                IsConnected = true;
                OnConnectStatusChanged(MachineConnectStatus.Connecting);
            }
            else
            {
                IsConnected = false;
                OnConnectStatusChanged( MachineConnectStatus.Disconnect);
            }

            if (HeartBeat != "")
            {
                HeartbeatSubscribe = Observable.Interval(TimeSpan.FromSeconds(3)).Do(_ => CheckConnectionHealth()).Subscribe();
            }

            return op;
        }

        /// <summary>
        /// 执行心跳检测，验证连接状态
        /// </summary>
        public void CheckConnectionHealth()
        {
            var op = PLC.Write(HeartBeat, (short)DateTime.Now.Second);
            if (op.IsSuccess)
            {
                //判断当前PLC状态
                if (IsConnected == false)
                {
                    IsConnected = true;
                    OnConnectStatusChanged(MachineConnectStatus.Connecting);
                }
            }
            else
            {
                //判断当前PLC状态
                if (IsConnected == true)
                {
                    IsConnected = false;
                    OnConnectStatusChanged(MachineConnectStatus.Disconnect);
                }
            }
        }

        /// <summary>
        /// 关闭连接
        /// </summary>
        /// <returns></returns>
        public override OperateResult ConnectClose()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                HeartbeatSubscribe?.Dispose();
                op = PLC.ConnectClose();

            }
            catch (Exception err)
            {
                op.IsSuccess = false;
                op.Message = err.Message;
            }

            return op;
        }
    }
}