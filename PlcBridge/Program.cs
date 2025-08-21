using Newtonsoft.Json;
using OMRON.Compolet.CIPCompolet64;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace PlcBridge
{
    public class Program
    {
        static readonly TcpListener listener = new TcpListener(IPAddress.Any, 9000);
        static ManualResetEvent manual = new ManualResetEvent(false);
        public static NXCompolet nxCompolet1;
        static bool _running = true;
        static void Main(string[] args)
        {
            AppDomain.CurrentDomain.ProcessExit += (s, e) =>
            {
                //Console.WriteLine("Console 正在退出，开始清理...");
                // 例如：关闭 PLC 通讯、保存日志
                _running = false;
                listener.Stop();
                nxCompolet1?.Dispose();
                //Console.WriteLine("TCP 服务已停止");

                manual.Set();
            };

            nxCompolet1 = new NXCompolet(new Container());
            nxCompolet1.ConnectionType = ConnectionType.UCMM;
            nxCompolet1.PeerAddress = "192.168.250.1";
            nxCompolet1.LocalPort = 2;
            nxCompolet1.Active = true;
            StartCommunicate();
            manual.WaitOne();
        }

        public static void StartCommunicate()
        {
            listener.Start();
            //Console.WriteLine("TCP 服务启动，监听端口 9000");

            Task.Factory.StartNew(async () =>
            {
                while (_running)
                {
                    try
                    {
                        if (listener.Pending())
                        {
                            TcpClient client = listener.AcceptTcpClient();
                            ThreadPool.QueueUserWorkItem(HandleClient, client);
                        }
                        else
                        {
                            await Task.Delay(200); // 防止 CPU 占用过高
                        }
                    }
                    catch (SocketException ex) when (!_running)
                    {
                        //Console.WriteLine("TCP 已关闭");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Accept 错误: " + ex.Message);
                    }
                }
            }, TaskCreationOptions.LongRunning);
        }
        private static void HandleClient(object obj)
        {
            using (TcpClient client = obj as TcpClient) {
                using (NetworkStream stream = client.GetStream())
                {
                    byte[] buffer = new byte[1024];
                    int readBytes = stream.Read(buffer, 0, buffer.Length);
                    string command = Encoding.UTF8.GetString(buffer, 0, readBytes).Trim();
                    //Console.WriteLine("收到命令: " + command);

                    string response = ExecuteCommand(command);
                    byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                    stream.Write(responseBytes, 0, responseBytes.Length);
                }
            }
        }

        private static string ExecuteCommand(string cmd)
        {
            try
            {
                var parts = cmd.Split(' ');
                if (parts[0].ToLower() == "test")
                {
                    return parts[0];
                }
                else if (parts.Length == 2 && parts[0].ToLower() == "read")
                {
                    var value = nxCompolet1.ReadVariable(parts[1]);
                    return value.ToJsonString();
                }
                else if (parts.Length == 2 && parts[0].ToLower() == "readmulti")
                {
                    var value = nxCompolet1.ReadVariableMultiple(parts[1].FromJson<string[]>());
                    return value.ToJsonString();
                }
                else if (parts.Length == 3 && parts[0].ToLower() == "write")
                {
                    nxCompolet1.WriteVariable(parts[1], parts[2].FromJson<byte[]>());
                    return "OK";
                }
                else if (parts[0].ToLower() == "exit")
                {
                    Environment.Exit(0);
                    return "";
                }
                else
                {
                    return "ERR: 不支持的命令格式";
                }
            }
            catch (Exception ex)
            {
                return "ERR: " + ex.Message;
            }
        }
    }

    public static class Extensions
    {
        /// <summary>
        /// 转换成json字符串
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static string ToJsonString(this object source) => JsonConvert.SerializeObject(source, new JsonSerializerSettings()
        {
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        });

        /// <summary>
        /// 把Json文本转为实体
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input"></param>
        /// <returns></returns>
        public static T FromJson<T>(this string input)
        {
            try
            {
                return JsonConvert.DeserializeObject<T>(input);
            }
            catch
            {
                return default;
            }
        }
    }
}
