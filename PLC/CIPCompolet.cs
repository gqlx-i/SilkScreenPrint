using IModule.FDLPT.Common;
using Master.Core;
using Master.ProtocolHub;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.PLC
{
    public class CIPCompolet : PLCBase
    {
        //组件通讯ConsoleApp
        private Process _consoleProcess;

        public override OperateResult ConnectClose()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            //关闭组件通讯ConsoleApp
            try
            {
                if (_consoleProcess != null && !_consoleProcess.HasExited)
                {
                    Exit();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("关闭 ConsoleApp 失败: " + ex.Message);
            }
            return op;
        }

        public override OperateResult ConnectServer()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            //开启组件通讯ConsoleApp
            try
            {
                _consoleProcess = new Process();
                _consoleProcess.StartInfo.FileName = @"D:\hpc\NewPlate\ConsoleApp1\bin\Debug\ConsoleApp1.exe";
                _consoleProcess.StartInfo.UseShellExecute = false;
                _consoleProcess.StartInfo.CreateNoWindow = false;
                _consoleProcess.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return op;
        }

        public override OperateResult<T> Read<T>(string address)
        {
            
        }

        public override OperateResult<T[]> Read<T>(string address, ushort length)
        {
            throw new NotImplementedException();
        }

        public async override Task<OperateResult<T>> ReadAsync<T>(string address) where T : IDataTransfer
        {
            OperateResult<T> op = new OperateResult<T>();
            op.IsSuccess = true;
            try
            {
                string command = $"read {address}";

                using var client = new TcpClient("127.0.0.1", 9000);
                using var stream = client.GetStream();

                byte[] send = Encoding.UTF8.GetBytes(command);
                await stream.WriteAsync(send, 0, send.Length);

                byte[] buffer = new byte[1024];
                int len = await stream.ReadAsync(buffer, 0, buffer.Length);
                string result = Encoding.UTF8.GetString(buffer, 0, len);
                op.Content = result.FromJSON<T>();
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure($"读取标签{address}失败{ex.Message}");
                return op;
            }
        }

        public async override Task<OperateResult<T[]>> ReadAsync<T>(string address, ushort length)
        {
            OperateResult<T> op = new OperateResult<T>();
            op.IsSuccess = true;
            try
            {
                string command = $"read {address} {length}";

                using var client = new TcpClient("127.0.0.1", 9000);
                using var stream = client.GetStream();

                byte[] send = Encoding.UTF8.GetBytes(command);
                await stream.WriteAsync(send, 0, send.Length);

                byte[] buffer = new byte[1024];
                int len = await stream.ReadAsync(buffer, 0, buffer.Length);
                string result = Encoding.UTF8.GetString(buffer, 0, len);
                op.Content = result.FromJSON<T>();
                return op;
            }
            catch (Exception ex)
            {
                op.SetFailure($"读取标签{address}失败{ex.Message}");
                return op;
            }
        }

        public override OperateResult Write<T>(string address, T value)
        {
            throw new NotImplementedException();
        }

        public override OperateResult Write<T>(string address, T[] value)
        {
            throw new NotImplementedException();
        }

        public override Task<OperateResult> WriteAsync<T>(string address, T value)
        {
            throw new NotImplementedException();
        }

        public override Task<OperateResult> WriteAsync<T>(string address, T[] value)
        {
            throw new NotImplementedException();
        }

        private async void GetDataByTcp(string operation, len)
        {
            string command = $"{operation} 转台.台面参数";

            using var client = new TcpClient("127.0.0.1", 9000);
            using var stream = client.GetStream();

            byte[] send = Encoding.UTF8.GetBytes(command);
            await stream.WriteAsync(send, 0, send.Length);

            byte[] buffer = new byte[1024];
            int len = await stream.ReadAsync(buffer, 0, buffer.Length);
            string result = Encoding.UTF8.GetString(buffer, 0, len);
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
            await stream.WriteAsync(send, 0, send.Length);
        }
    }
}
