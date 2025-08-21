using Microsoft.VisualBasic;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    [SugarTable(TableName = nameof(AlarmInfo))]
    public class AlarmInfo : ObservableObject
    {
        private int _id;
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, DefaultValue = "0")]
        public int Id
        {
            get => _id; 
            set => SetProperty(ref _id, value);
        }
        private uint _errorCode;
        /// <summary>
        /// 错误码
        /// </summary>
        [SugarColumn(ColumnName = nameof(ErrorCode))]
        public uint ErrorCode
        {
            get => _errorCode;
            set => SetProperty(ref _errorCode, value);
        }
        private string _info;
        /// <summary>
        /// 报警信息
        /// </summary>
        public string Info
        {
            get => _info;
            set => SetProperty(ref _info, value);
        }
        private DateTime _startTime;
        /// <summary>
        /// 报警发生时间
        /// </summary>
        public DateTime StartTime
        {
            get => _startTime;
            set => SetProperty(ref _startTime, value);
        }
        private DateTime _endTime;
        /// <summary>
        /// 报警处理时间
        /// </summary>
        public DateTime EndTime
        {
            get => _endTime;
            set => SetProperty(ref _endTime, value);
        }
    }
}
