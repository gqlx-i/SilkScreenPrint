using IModule.FDLPT.Common;
using IModule.FDLPT.Interface;
using IModule.FDLPT.Log;
using Master.Core;
using Master.Core.Extensions;
using Master.ProtocolHub;
using Master.ProtocolHub.Core;
using Master.ProtocolHub.Profinet.Omron;
using Newtonsoft.Json;
using NPOI.POIFS.Crypt;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Asn1.X509.Qualified;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using WpfApp2;

namespace IModule.FDLPT.PLC
{
    public class CIP : HslPLCBase<OmronCipNet>
    {
        //组件通讯ConsoleApp
        private Process _consoleProcess;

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
                if (_consoleProcess != null && !_consoleProcess.HasExited)
                {
                    Exit();
                }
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

                string processName = "PlcBridge";
                var existing = Process.GetProcessesByName(processName);

                if (existing.Length == 0)
                {
                    _consoleProcess = new Process();
                    _consoleProcess.StartInfo.FileName = @"D:\NewPlate\ConsoleApp1\bin\Debug\PlcBridge.exe";
                    _consoleProcess.StartInfo.UseShellExecute = false;
                    _consoleProcess.StartInfo.CreateNoWindow = false;
                    //_consoleProcess.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

                    // 启动新进程
                    _consoleProcess.Start();
                    LogManager.GetInstance().LogInfo($"启动进程 '{processName}'。");
                }
                LogManager.GetInstance().LogInfo($"进程 '{processName}' 已存在，不再启动。");
                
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

        public async Task<OperateResult<T>> ReadStructAsync<T>(string address) where T : IDataTransfer, new()
        {
            OperateResult<T> op = new OperateResult<T>();
            op.IsSuccess = true;
            try
            {
                string command = $"read {address}";

                using var client = new TcpClient("127.0.0.1", 9000);
                using var stream = client.GetStream();

                byte[] send = Encoding.UTF8.GetBytes(command);
                await stream.WriteAsync(send);

                T obj = new T();
                byte[] buffer = new byte[1024];
                int len = await stream.ReadAsync(buffer, 0, buffer.Length);
                string result = Encoding.UTF8.GetString(buffer, 0, len);
                var bytes = result.FromJSON<byte[]>();
                obj.ParseSource(bytes);
                op.Content = obj;
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure($"读取标签{address}失败\n{ex.Message}");
                return op;
            }
        }
        public async Task<OperateResult> ReadStructAsync<T>(string address, T obj) where T : IDataTransfer, new()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                string command = $"read {address}";

                using var client = new TcpClient("127.0.0.1", 9000);
                using var stream = client.GetStream();

                byte[] send = Encoding.UTF8.GetBytes(command);
                await stream.WriteAsync(send);

                byte[] buffer = new byte[1024];
                int len = await stream.ReadAsync(buffer, 0, buffer.Length);
                string result = Encoding.UTF8.GetString(buffer, 0, len);
                if (result.StartsWith("ERR"))
                {
                    op.SetFailure(result);
                    return op;
                }
                var bytes = result.FromJSON<byte[]>();
                obj.ParseSource(bytes);
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure($"读取标签{address}失败\n{ex.Message}");
                return op;
            }
        }

        public async Task<OperateResult<T>> WriteStructAsync<T>(string address, T obj) where T : IDataTransfer, new()
        {
            OperateResult<T> op = new OperateResult<T>();
            op.IsSuccess = true;
            try
            {

                using var client = new TcpClient("127.0.0.1", 9000);
                using var stream = client.GetStream();

                byte[] bytes = obj.ToSource();
                var datas = bytes.ToJsonString();
                string command = $"write {address} {datas}";
                byte[] send = Encoding.UTF8.GetBytes(command);
                await stream.WriteAsync(send);

                byte[] buffer = new byte[1024];
                int len = await stream.ReadAsync(buffer, 0, buffer.Length);
                string result = Encoding.UTF8.GetString(buffer, 0, len);
                if (result.StartsWith("ERR"))
                {
                    op.SetFailure(result);
                    return op;
                }
                op.IsSuccess = result == "OK";
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure($"读取标签{address}失败{ex.Message}");
                return op;
            }
        }

        /// <summary>
        /// 退出组件
        /// </summary>
        private async void Exit()
        {
            string command = "exit";

            using var client = new TcpClient("127.0.0.1", 9000);
            using var stream = client.GetStream();

            byte[] send = Encoding.UTF8.GetBytes(command);
            await stream.WriteAsync(send);
        }
    }
}
