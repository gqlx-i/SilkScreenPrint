using HarfBuzzSharp;
using IModule.FDLPT.Common;
using IModule.FDLPT.Log;
using Master.Core;
using Master.ProtocolHub;
using Master.ProtocolHub.Profinet.Omron;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Timers;
using System.Windows;
using Timer = System.Timers.Timer;

namespace IModule.FDLPT.PLC
{
    public class CIP : HslPLCBase<OmronCipNet>
    {
        //组件通讯ConsoleApp
        private Process _consoleProcess;

        public CIP()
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
                    //Task.Delay(1000).Wait();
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
                    string currentPath = AppDomain.CurrentDomain.BaseDirectory;
                    _consoleProcess.StartInfo.FileName = Path.Combine(currentPath, @"..\..\..\", @"PlcBridge\bin\Debug\PlcBridge.exe");
                    _consoleProcess.StartInfo.UseShellExecute = false;
                    _consoleProcess.StartInfo.CreateNoWindow = false;
                    //_consoleProcess.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

                    // 启动新进程
                    _consoleProcess.Start();
                    LogManager.GetInstance().LogInfo($"启动进程 '{processName}'。");
                }
                else
                {
                    LogManager.GetInstance().LogInfo($"进程 '{processName}' 已存在，不再启动。");
                }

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

        /// <summary>
        /// 心跳检测线程
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public async void TestConnect()
        {
            try
            {
                using var client = new TcpClient("127.0.0.1", 9000);
                using var stream = client.GetStream();

                string command = "test";
                byte[] send = Encoding.UTF8.GetBytes(command);
                await stream.WriteAsync(send);

                byte[] buffer = new byte[1024];
                int len = await stream.ReadAsync(buffer, 0, buffer.Length);
                string result = Encoding.UTF8.GetString(buffer, 0, len);
                if (result.StartsWith("ERR"))
                {
                    throw new Exception(result);
                }
                if (result != command)
                {
                    throw new Exception("测试连接异常");
                }
                Debug.WriteLine(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"测试连接异常\n{ex.Message}");
            }
        }

        public async Task<OperateResult<Hashtable>> ReadMultiAsync(string[] labels)
        {
            OperateResult<Hashtable> op = new OperateResult<Hashtable>();
            op.IsSuccess = true;
            try
            {
                var address = labels.ToJsonString();
                string command = $"readMulti {address}";

                using var client = new TcpClient("127.0.0.1", 9000);
                using var stream = client.GetStream();

                byte[] send = Encoding.UTF8.GetBytes(command);
                await stream.WriteAsync(send);

                byte[] buffer = new byte[4096];
                int len = await stream.ReadAsync(buffer, 0, buffer.Length);
                string result = Encoding.UTF8.GetString(buffer, 0, len);
                if (result.StartsWith("ERR"))
                {
                    op.SetFailure(result);
                    return op;
                }
                op.Content = result.FromJSON<Hashtable>();
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure($"读取标签失败\n{ex.Message}");
                return op;
            }
        }

        public Task<OperateResult<T>> ReadCustomDataAsync<T>() where T : class, ICustomData, new() => PLC.ReadAsync<T>();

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
                if (result.StartsWith("ERR"))
                {
                    op.SetFailure(result);
                    return op;
                }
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
                op.SetFailure($"写入标签{address}失败{ex.Message}");
                return op;
            }
        }

        /// <summary>
        /// 退出组件
        /// </summary>
        private async void Exit()
        {
            try
            {
                string command = "exit";

                using var client = new TcpClient("127.0.0.1", 9000);
                using var stream = client.GetStream();

                byte[] send = Encoding.UTF8.GetBytes(command);
                await stream.WriteAsync(send);
            }
            catch (Exception ex)
            {

            }
        }
    }
}
