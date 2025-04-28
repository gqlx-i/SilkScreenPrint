using IModule.FDLPT.Common;
using IModule.FDLPT.Log;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Instrument
{
    public class Altimeter : MachineBase
    {
        private static readonly Lazy<Altimeter> _instance = new Lazy<Altimeter>(() => new Altimeter());
        public static Altimeter GetInstance() => _instance.Value;
        public override string MachineName { get; set; }
        public override string SerialPort { get; set; }
        public override int BaudRate { get; set; }
        public override int DataBits { get; set; }
        public override Parity Parity { get; set; }
        public override StopBits StopBits { get; set; }
        public override string TestCommand { get; set; } = "SR,01,519,CRLF";

        private byte[] readBytes;
        public EventHandler<double> ValueChaned;


        public Altimeter()
        {
            var config = IPlatformService.Default.GetSingleton<GlobalService>().SystemConfig;
            SerialPort = $"COM{config.CWMSerialPort}";
            BaudRate = (int)config.CWMBaudRate;
            DataBits = (int)config.CWMDataBits;
            Parity = config.CWMParity;
            StopBits = config.CWMStopBits;
            Timer = new System.Timers.Timer(100);
            Timer.Elapsed += StartGrabData;
            readBytes = Encoding.ASCII.GetBytes(TestCommand);
        }

        public void StartGrabData(object? sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                sp.ReadExisting();
                sp.Write(readBytes, 0, TestCommand.Length);
                string text = sp.ReadTo("\r").TrimEnd('\r');
                if (text.Contains("ER"))
                {
                    ValueChaned?.Invoke(this, 999.999);
                    return;
                }
                string[] array4 = text.Split(',');
                if (array4.Length == 4)
                {
                    double result = 0.0;
                    if (double.TryParse(array4[3], out result))
                    {
                        ValueChaned?.Invoke(this, result);
                    }
                    else
                    {
                        ValueChaned?.Invoke(this, -888.888);
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError($"测高仪数据读取异常: {ex.Message}");
            }
        }
    }
}
