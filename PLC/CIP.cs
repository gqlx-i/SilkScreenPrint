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
    public class CIP : HslPLCBase<OmronCipNet>
    {
        public CIP(bool isNeedParse = true) : base (isNeedParse)
        {
            PLC.Slot = 0;
            PLC.ConnectTimeOut = 1000 * 2;
            PLC.ReceiveTimeOut = 1000 / 2;
        }

        public override OperateResult ConnectClose()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                PLC.ConnectClose();
                return op;
            }
            catch (Exception ex)
            {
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
                OperateResult ret = PLC.ConnectServer();
                if (ret.IsSuccess)
                {
                    IsConnected = true;
                    OnConnectStatusChanged(MachineConnectStatus.Connecting);
                }
                else
                {
                    IsConnected = false;
                    OnConnectStatusChanged(MachineConnectStatus.Disconnect);
                }
                return ret;
            }
            catch (Exception ex)
            {
                op.SetFailure(ex.Message);
                return op;
            }
        }
    }
}
