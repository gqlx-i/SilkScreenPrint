using IModule.FDLPT.Common;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    public class ParamBase: ObservableObjectWithLog
    {
        /// <summary>
        /// 产品ID
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ProductID")]
        public int ProductID { get; set; }

        /// <summary>
        /// 参数ID
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ParamID", IsPrimaryKey = true, IsIdentity = true)]
        public int ParamID { get; set; }

        /// <summary>
        /// 参数名称
        /// 默认值:
        ///</summary>
        [Display(Name = "参数名称")]
        [Required(ErrorMessage = "【{0}】:必须填写")]
        [SugarColumn(ColumnName = "ParamName")]
        public string ParamName { get; set; } = string.Empty;

        /// <summary>
        /// 参数类型
        /// 默认值: <see cref="VisionDatatypeEnum.String"/>
        ///</summary>
        [Display(Name = "参数类型")]
        [Required(ErrorMessage = "【{0}】:必须填写")]
        [SugarColumn(ColumnName = "ParamType")]
        public EDataType ParamType
        {
            get
            {
                return paramtype;
            }
            set
            {
                SetProperty(ref paramtype, value);
            }
        }

        private EDataType paramtype = 0;

        /// <summary>
        /// 参数值<br/>
        ///blob  或者 binary对应
        ///实体用 byte[]， 一般存储二进制文件 ，数据库有blob用blob 如果没有用 binary
        ///</summary>
        [SugarColumn(ColumnName = "ParamValue")]
        public byte[]? ParamValue
        {
            get { return paramvalue; }
            set { SetProperty(ref paramvalue, value); }//HasValue= value is null ? "<null>" : $"{{byte[{value.Length}]}}";
        }

        private byte[]? paramvalue;

        /// <summary>
        /// 参数描述
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ParamDesc")]
        public string ParamDesc
        {
            get { return paramdesc; }
            set { SetProperty(ref paramdesc, value); }
        }

        private string paramdesc = string.Empty;

        /// <summary>
        /// 参数值<br/>
        ///blob  或者 binary对应
        ///实体用 byte[]， 一般存储二进制文件 ，数据库有blob用blob 如果没有用 binary
        ///</summary>
        //[Display(Name = "编辑值")]
        //[Required(ErrorMessage = "【{0}】:必须填写")]
        [SugarColumn(ColumnName = "EditValue1")]
        public byte[]? EditValue1
        {
            get { return editvalue1; }
            set { SetProperty(ref editvalue1, value); }//HasValue= value is null ? "<null>" : $"{{byte[{value.Length}]}}";
        }

        private byte[]? editvalue1;

        /// <summary>
        /// 参数值<br/>
        ///blob  或者 binary对应
        ///实体用 byte[]， 一般存储二进制文件 ，数据库有blob用blob 如果没有用 binary
        ///</summary>
        //[Display(Name = "编辑值")]
        //[Required(ErrorMessage = "【{0}】:必须填写")]
        [SugarColumn(ColumnName = "EditValue2")]
        public byte[]? EditValue2
        {
            get { return editvalue2; }
            set { SetProperty(ref editvalue2, value); }//HasValue= value is null ? "<null>" : $"{{byte[{value.Length}]}}";
        }

        private byte[]? editvalue2;



        /// <summary>
        /// 是否是系统内置参<br/>
        /// <see langword="true"/> 是系统内置参数,代表在供应商权限(<see cref="Role.Supplier"/>)时才可删除<br/>
        /// <see langword="false"/> 非系统内置参数,代表非供应商权限(<see cref="Role.Supplier"/>)以下可删除<br/>
        ///</summary>
        [SugarColumn(ColumnName = "IsSystem")]
        public bool IsSystem { get; set; } = false;

        /// <summary>
        /// 参数更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; } = DateTime.Now;
    }
}
