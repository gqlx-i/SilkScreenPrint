using Microsoft.IdentityModel.Abstractions;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    [SugarTable(TableName = nameof(LogInfo))]
    public class LogInfo : ObservableObject
    {
        private int _id;
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, DefaultValue = "0")]
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }
        private ELogType _type;
        /// <summary>
        /// 日志类型
        /// </summary>
        public ELogType Type
        {
            get => _type;
            set => SetProperty(ref _type, value);
        }
        private string _info;
        /// <summary>
        /// 日志信息
        /// </summary>
        public string Info
        {
            get => _info;
            set => SetProperty(ref _info, value);
        }
        private DateTime _createTime;
        /// <summary>
        /// 日志记录时间
        /// </summary>
        public DateTime CreateTime
        {
            get => _createTime;
            set => SetProperty(ref _createTime, value);
        }
    }
    public enum ELogType
    {
        Info,
        Debug,
        Operation,
        Process,
        Error,
        All
    }
}
