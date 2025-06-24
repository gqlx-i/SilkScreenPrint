using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using Master.Core;
using Master.Core.Module;
using Master.ProtocolHub.Core.Device;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp2;

namespace IModule.FDLPT.PLC
{
    /// <summary>
    /// PLC基类，提供PLC通信的基本功能和接口实现
    /// </summary>
    public abstract class PLCBase : IPLCOperation, IPLCInfo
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
        public Dictionary<string, List<PlcTag>> PLCHashTable { get; set; }
        public Dictionary<string, List<string>> BitDescriptionHashTable { get; set; }

        public PLCBase(bool isNeedParse = true)
        {
            if (isNeedParse)
            {
                PLCHashTable = new Dictionary<string, List<PlcTag>>();
                BitDescriptionHashTable = new Dictionary<string, List<string>>();
                //解析PLC文件
                ParsePLCFile();
                //解析位描述文件
                ParseDescriptionFile();
            }
        }

        /// <summary>
        /// 连接到PLC服务器
        /// </summary>
        /// <returns>操作结果，包含成功标志和错误信息</returns>
        public abstract OperateResult ConnectServer();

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
        public abstract OperateResult<T> Read<T>(string address);

        /// <summary>
        /// 异步读取指定地址的数据
        /// </summary>
        /// <typeparam name="T">要读取的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <returns>包含读取结果的泛型操作结果的异步任务</returns>
        public abstract Task<OperateResult<T>> ReadAsync<T>(string address);

        /// <summary>
        /// 读取指定地址的数据
        /// </summary>
        /// <typeparam name="T">要读取的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="length">长度</param>
        /// <returns>包含读取结果的泛型操作结果</returns>
        public abstract OperateResult<T[]> ReadArray<T>(string address, ushort length);

        /// <summary>
        /// 异步读取指定地址的数据
        /// </summary>
        /// <typeparam name="T">要读取的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="length">长度</param>
        /// <returns>包含读取结果的泛型操作结果的异步任务</returns>
        public abstract Task<OperateResult<T[]>> ReadArrayAsync<T>(string address, ushort length);

        /// <summary>
        /// 写入数据到指定地址
        /// </summary>
        /// <typeparam name="T">要写入的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="value">要写入的值</param>
        /// <returns>操作结果</returns>
        public abstract OperateResult Write<T>(string address, T value);

        /// <summary>
        /// 异步写入数据到指定地址
        /// </summary>
        /// <typeparam name="T">要写入的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="value">要写入的值</param>
        /// <returns>操作结果的异步任务</returns>
        public abstract Task<OperateResult> WriteAsync<T>(string address, T value);

        /// <summary>
        /// 写入数据到指定地址
        /// </summary>
        /// <typeparam name="T">要写入的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="value">要写入的值集合</param>
        /// <returns>操作结果</returns>
        public abstract OperateResult WriteArray<T>(string address, T[] value);

        /// <summary>
        /// 异步写入数据到指定地址
        /// </summary>
        /// <typeparam name="T">要写入的数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="value">要写入的值集合</param>
        /// <returns>操作结果的异步任务</returns>
        public abstract Task<OperateResult> WriteArrayAsync<T>(string address, T[] value);

        public void ParseDescriptionFile()
        {
            string[] allLines = File.ReadAllLines(CommonInfo.PLCDescriptionFile, Encoding.GetEncoding("GB2312"));
            if (!File.Exists(CommonInfo.PLCDescriptionFile))
            {
                return;
            }
            //1为标签数据起始行
            int lineIndex = 0;
            string lastname = "";
            List<string> desc = null;
            while (lineIndex < allLines.Length - 1)
            {
                lineIndex++;
                string[] strs = allLines[lineIndex].Split(',');
                if (strs[1] == "")
                {
                    continue;
                }
                if (strs[0] != "" && strs[0] != lastname)
                {
                    desc = new List<string>();
                    lastname = strs[0];
                    BitDescriptionHashTable.Add(lastname, desc);
                }
                desc.Add(strs[1]);
            }
        }

        /// <summary>
        /// 解析PLC标签文件
        /// </summary>
        public void ParsePLCFile()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            if (!File.Exists(CommonInfo.PLCFile))
            {
                return;
            }

            string[] allLines = File.ReadAllLines(CommonInfo.PLCFile, Encoding.GetEncoding("GB2312"));
            //1为标签数据起始行
            int lineIndex = 1;
            while (lineIndex < allLines.Length)
            {
                PlcTag tag = ParseTag(allLines, ref lineIndex);
                if (tag != null)
                {
                    var res = PLCHashTable.TryGetValue(tag.Group, out var value);
                    if (res)
                    {
                        value.Add(tag);
                    }
                    else
                    {
                        PLCHashTable.Add(tag.Group, new List<PlcTag>() { tag });
                    }
                }
            }
        }

        private PlcTag ParseTag(string[] lines, ref int lineIndex, PlcTag? parent = null)
        {
            if (lineIndex >= lines.Length)
                return null;

            string line = lines[lineIndex];
            string[] parts = line.Split(',');

            // 跳过空行或无效行
            if (parts.Length < 5 || string.IsNullOrWhiteSpace(parts[1]))
            {
                lineIndex++;
                return null;
            }

            // 检查是否是结构体成员
            if (parent?.DataType == PlcDataType.Struct && !parts[1].StartsWith('.'))
            {
                return null;
            }

            // 检查是否是数组成员
            if (parent?.ElemenCount > 1 && !parts[1].StartsWith('['))
            {
                return null;
            }

            // 解析标签基本信息
            if (!TryParseTagInfo(parts, out PlcTag tag, parent))
            {
                lineIndex++;
                return null;
            }

            lineIndex++;

            // 处理结构体或数组
            if (tag.DataType == PlcDataType.Struct || tag.ElemenCount > 1)
            {
                ParseMembers(lines, ref lineIndex, tag);
            }

            return tag;
        }

        private bool TryParseTagInfo(string[] parts, out PlcTag tag, PlcTag? parent)
        {
            tag = new PlcTag();

            if (parent != null && parent.ElemenCount > 1)
            {
                tag.DataType = parent.DataType;
                tag.BitLength = parent.BitLength;
                tag.ElemenCount = 1;
            }
            else
            {
                if (!int.TryParse(parts[2], out int typeInt) ||
                !ushort.TryParse(parts[3], out ushort elemCount))
                {
                    return false;
                }
                tag.DataType = (PlcDataType)typeInt;
                tag.ElemenCount = elemCount;
                //tag.ByteLength = int.TryParse(parts[3], out int length) ? length : -1;
                
            }
            tag.Group = parts[0] ?? parent?.Group;
            if (parent != null)
            {
                tag.TagPrefix = parent.TT;
            }
            tag.Tag = parts[1];
            //tag.Offset = int.TryParse(parts[5], out int offset) ? offset : -1;
            tag.Description = parts[4];
            tag.Members = new List<PlcTag>();
            
            return true;
        }

        private void ParseMembers(string[] lines, ref int lineIndex, PlcTag parent)
        {
            while (lineIndex < lines.Length)
            {
                PlcTag member = ParseTag(lines, ref lineIndex, parent);
                if (member == null)
                {
                    while (parent != null && parent.Members.Count < parent.ElemenCount)
                    {
                        string[] strs = new string[] { parent.Group, $"[{parent.Members.Count}]", ((int)(parent.DataType)).ToString(), "1", "备用" };
                        if (TryParseTagInfo(strs, out PlcTag tag, parent))
                        {
                            parent.Members.Add(tag);
                        };
                    }
                    break;
                }
                parent.Members.Add(member);
            }
        }

        /// <summary>
        /// 通过关键字获取集合内所有相关标签
        /// </summary>
        /// <param name="group">分组名</param>
        /// <returns></returns>
        public List<PlcTag> GetTagInfoByGroup(string group)
        {
            PLCHashTable.TryGetValue(group, out var tags);   
            return tags ?? new List<PlcTag>();
        }

        /// <summary>
        /// 通过标签获取标签信息
        /// </summary>
        /// <param name="tag">标签名</param>
        /// <returns></returns>
        public PlcTag GetTagInfoByTag(string tag)
        {
            //return PLCHashTable[tag];
            return null;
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
