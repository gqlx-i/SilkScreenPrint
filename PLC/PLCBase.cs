using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using Master.Core;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.PLC
{
    /// <summary>
    /// PLC基类，提供PLC通信的基本功能和接口实现
    /// </summary>
    public abstract class PLCBase : IPLC
    {
        /// <summary>
        /// 设备名
        /// </summary>
        public string PLCName { get; set; } = "PLC";
        /// <summary>
        /// PLC的IP地址
        /// </summary>
        public Lazy<string> RemoteIPAddr { get; set; } = new Lazy<string>(() =>
        {
            return IPlatformService.Default.GetSingleton<GlobalService>().SystemConfig.RemoteIP;
        });

        /// <summary>
        /// PLC的通信端口
        /// </summary>
        public Lazy<int> Port { get; set; } = new Lazy<int>(() =>
        {
            return (int)IPlatformService.Default.GetSingleton<GlobalService>().SystemConfig.Port;
        }); 

        public bool IsConnected { get; set; } = false;

        public CancellationTokenSource CancellationTokenSource { get; set; }
        /// <summary>
        /// 设备状态改变后触发事件
        /// </summary>
        public event Action<string, MachineConnectStatus>? ConnectStatusChanged;

        /// <summary>
        /// PLC数据点位信息字典，键为标签名，值为数据点位信息
        /// </summary>
        public Dictionary<string, PLCDataInfo> PLCHashTable { get; set; }

        public PLCBase()
        {
            PLCHashTable = new Dictionary<string, PLCDataInfo>();
            //解析PLC文件
            ParsePLCFile();
        }

        /// <summary>
        /// 连接到PLC服务器
        /// </summary>
        /// <returns>操作结果，包含成功标志和错误信息</returns>
        public abstract Task<OperateResult> ConnectServer();

        /// <summary>
        /// 关闭PLC连接
        /// </summary>
        /// <returns>操作结果，包含成功标志和错误信息</returns>
        public abstract OperateResult ConnectClose();

        /// <summary>
        /// 读取指定地址的数据
        /// </summary>
        /// <typeparam name="T">要读取的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <returns>包含读取结果的泛型操作结果</returns>
        public abstract OperateResult<T> Read<T>(string address, int priority = 1);

        /// <summary>
        /// 异步读取指定地址的数据
        /// </summary>
        /// <typeparam name="T">要读取的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <returns>包含读取结果的泛型操作结果的异步任务</returns>
        public abstract Task<OperateResult<T>> ReadAsync<T>(string address, int priority = 1);

        /// <summary>
        /// 写入数据到指定地址
        /// </summary>
        /// <typeparam name="T">要写入的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="value">要写入的值</param>
        /// <returns>操作结果</returns>
        public abstract OperateResult Write<T>(string address, T value, int priority = 1);

        /// <summary>
        /// 异步写入数据到指定地址
        /// </summary>
        /// <typeparam name="T">要写入的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="value">要写入的值</param>
        /// <returns>操作结果的异步任务</returns>
        public abstract Task<OperateResult> WriteAsync<T>(string address, T value, int priority = 1);

        /// <summary>
        /// 解析PLC文件
        /// </summary>
        public void ParsePLCFile()
        {
            // 注册编码提供程序，否则读取中文会乱码
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            if (!Path.Exists(CommonInfo.PLCFile))
            {
                return;
            }

            FileStream fileStream = new FileStream(CommonInfo.PLCFile, FileMode.Open, FileAccess.Read);
            StreamReader streamReader = new StreamReader(fileStream, Encoding.GetEncoding("GB2312"));
            string text;
            while ((text = streamReader.ReadLine()) != null)
            {
                string[] array = text.Split(new char[]
                {
                    ','
                });
                if (array[0].Length > 0)
                {
                    PLCDataInfo plcdataInfo = new PLCDataInfo(array[1], ushort.Parse(array[2]), ushort.Parse(array[3]), array[4]);
                    PLCHashTable.Add(array[0], plcdataInfo);
                    if (array[0].Contains("ERROR_PLC"))
                    {
                        //AlarmManager.AlarmLabels.Add(array[0]);
                    }
                }
            }
            streamReader.Close();
            fileStream.Close();
        }

        /// <summary>
        /// 通过关键字获取集合内所有相关标签
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public List<string> GetPLCLabelByKey(string key)
        {
            return PLCHashTable.Keys.Where(o => o.Contains(key)).ToList();
        }

        /// <summary>
        /// 触发设备连接状态改变事件
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        public void OnConnectStatusChanged(MachineConnectStatus status)
        {
            ConnectStatusChanged?.Invoke(PLCName, status);
        }
    }
}
