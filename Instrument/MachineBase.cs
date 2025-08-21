using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using Master.Core;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Documents;
using Timer = System.Timers.Timer;

namespace IModule.FDLPT.Instrument
{
    public abstract class MachineBase
    {
        // 使用Lazy<T>进行延迟初始化
        private static readonly Lazy<CoolWaterMachine> coolWaterMachine =
            new Lazy<CoolWaterMachine>(() => new CoolWaterMachine());

        private static readonly Lazy<Altimeter> altimeter =
            new Lazy<Altimeter>(() => new Altimeter());

        public SerialPort sp = new SerialPort();
        public abstract string MachineName { get; set; }
        public abstract string SerialPort { get; set; }
        public abstract int BaudRate { get; set; }
        public abstract int DataBits { get; set; }
        public abstract Parity Parity { get; set; }
        public abstract StopBits StopBits { get; set; }
        public abstract string TestCommand { get; set; }
        private bool _isConnected;
        public bool IsConnected
        {
            get => _isConnected;
            private set
            {
                if (_isConnected != value)
                {
                    _isConnected = value;
                    IPlatformService.Default.SetMachineStatus(MachineName, value ? Master.Core.MachineConnectStatus.Connecting : Master.Core.MachineConnectStatus.Disconnect);
                }
            }
        }
        public Timer Timer { get; set; }

        public virtual void Open()
        {
            try
            {
                // 尝试打开串口
                if (!sp.IsOpen)
                {
                    // 配置串口参数
                    sp.PortName = SerialPort;
                    sp.BaudRate = BaudRate;
                    sp.DataBits = DataBits;
                    sp.StopBits = StopBits;
                    sp.Parity = Parity;
                    sp.Open();
                    sp.ReadExisting();
                    // 发送测试命令
                    sp.Write(Encoding.ASCII.GetBytes(TestCommand), 0, TestCommand.Length);
                   //string text = sp.ReadTo("\r").TrimEnd('\r');

                    // 等待响应
                    Thread.Sleep(100);

                    if (sp.BytesToRead > 0)
                    {
                        byte[] response = new byte[sp.BytesToRead];
                        var length = sp.Read(response, 0, response.Length);

                        if (length != 0)
                        {
                            IsConnected = true;
                            LogManager.GetInstance().LogInfo("{0}连接成功", MachineName);
                            Timer.Start();
                        }
                        else
                        {
                            IsConnected = false;
                            LogManager.GetInstance().LogInfo("{0}连接失败", MachineName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // 处理异常
                IsConnected = false;
                LogManager.GetInstance().Log(ELogType.Error, $"串口{SerialPort}连接异常: {ex.Message}");
            }
            //finally
            //{
            //    // 关闭串口
            //    if (sp.IsOpen)
            //    {
            //        sp.Close();
            //    }
            //}
        }
        public virtual bool Close()
        {
            if (sp.IsOpen)
            {
                if (Timer != null)
                {
                    Timer.Stop();
                }
                try
                {
                    sp.Close();
                }
                catch (Exception ex)
                {
                    LogManager.GetInstance().LogError("Error closing " + sp.PortName + ": " + ex.Message);
                    return false;
                }
                LogManager.GetInstance().LogInfo(sp.PortName + " closed successfully");
                return true;
            }
            LogManager.GetInstance().LogInfo(sp.PortName + " is not open");
            return false;
        }

        public static T GetMachine<T>() where T : MachineBase
        {
            if (typeof(T) == typeof(CoolWaterMachine))
            {
                return (T)(MachineBase)(coolWaterMachine.Value);
            }
            else if(typeof(T) == typeof(Altimeter))
            {
                return (T)(MachineBase)(altimeter.Value);
            }
            return default;
        }
    }
}
