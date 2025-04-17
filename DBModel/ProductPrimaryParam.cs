using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    [SugarTable(TableName = nameof(ProductPrimaryParam))]
    public class ProductPrimaryParam: ObservableObject
    {
        [SugarColumn(IsIdentity = true, IsPrimaryKey = true)]
        public int Id { get; set; }

        private string _name;
        [Display(Name = "产品名称")]
        [Required(ErrorMessage = "【{0}】:必须填写")]
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        private string _description;
        /// <summary>
        /// 产品描述
        ///</summary>
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        private List<ProductParam> _productParams;
        [Navigate(NavigateType.OneToMany, nameof(ProductParam.ProductID))]
        /// <summary>
        /// 产品参数列表
        /// </summary>
        public List<ProductParam> ProductParams
        {
            get => _productParams;   
            set => SetProperty(ref _productParams, value);
        }

        private List<VisionParam> _visionParams;
        /// <summary>
        /// 视觉参数列表
        /// </summary>
        [Navigate(NavigateType.OneToMany, nameof(VisionParam.ProductID))]
        public List<VisionParam> VisionParams
        {
            get => _visionParams;
            set => SetProperty(ref _visionParams, value);
        }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpDateTime { get; set; } = DateTime.Now;

        public HProductPrimaryParam ToHProductPrimaryParam() => new HProductPrimaryParam(this);
    }
}
