using IModule.FDLPT.Animaton;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class ProductEditViewModel : ObservableRecipient, IViewModelParam<int>
    {
        public bool IsConfirmed { get; set; }
        public int Result { get; set; }
        public object Expanded { get; set; }

        /// <summary>
        /// 产品对象
        /// </summary>
        public ProductPrimaryParam Product { get; set; } = new ProductPrimaryParam();

        //public DbModels.Product? ProductCopy { get; set; } = null;

        /// <summary>
        /// 产品列表第一个参数为产品ID，第二个参数为产品名称
        /// </summary>
        public List<Tuple<int, string>> Products { get; set; } = new();


        /// <summary>
        /// 错误信息
        /// </summary>
        [ObservableProperty]
        string errorMsg = string.Empty;

        [ObservableProperty]
        private int selectIndex = 0;




        public ProductEditViewModel()
        {
        }

        public ProductEditViewModel(List<Tuple<int, string>> products)
        {
            if (products is { Count: > 0 })
            {
                Products = products;

            }

        }

        [RelayCommand]
        public void Cancel()
        {
            IsConfirmed = false;
            HelperWindowModel.GetInstance().CloseDialog();
        }

        [RelayCommand]
        async Task Save(int? productid)
        {
            ErrorMsg = string.Empty;
            //验证产品名是否合法
            if (string.IsNullOrEmpty(Product.Name.Trim()))
            {
                ErrorMsg = "【产品名称】：必填项";
                return;
            }
            //判断产品是否已经存在
            if (SqlSugarHelper.DB.Queryable<ProductPrimaryParam>().Any(it => it.Name == Product.Name.Trim()))
            {
                ErrorMsg = "产品名称已存在";
                return;
            }

            if (SelectIndex == 0)
            {
                //从现有产品复制模式

                if (productid == null)
                {
                    ErrorMsg = "请先选择被复制产品";
                    return;
                }
                Product.UpDateTime = DateTime.Now;
                await Task.Delay(3000);
                int temp_productid = await Common.SqlSugarHelper.DB.Insertable(this.Product).ExecuteReturnIdentityAsync();
                Product.Id = temp_productid;
                await Common.SqlSugarHelper.DB.Ado.ExecuteCommandAsync(
                      $"INSERT INTO {nameof(ProductParam)} (ProductID, ParamName, ParamType, ParamValue, EditValue1, EditValue2, ParamDesc, IsSystem, UpdateTime) SELECT {temp_productid} AS ProductID,  ParamName, ParamType, ParamValue, EditValue1, EditValue2, ParamDesc, IsSystem,CURRENT_TIMESTAMP as UpdateTime FROM {nameof(ProductParam)} WHERE ProductID={productid};"
                     + $"INSERT INTO {nameof(VisionParam)}  (ProductID, CameraID, ParamName, ParamType, ParamValue, EditValue1, EditValue2, ParamDesc, IsSystem, UpdateTime) SELECT {temp_productid} AS ProductID, CameraID, ParamName, ParamType, ParamValue, EditValue1, EditValue2, ParamDesc, IsSystem, CURRENT_TIMESTAMP as UpdateTime FROM {nameof(VisionParam)} WHERE ProductID ={productid}");

            }
            else
            {
                //新建模式
                //判断产品是否合法
                var result = ValidatetionHelper.IsValid(Product);
                if (!result.IsVaild)
                {
                    //验证不通过
                    ErrorMsg = result.ErrorMembers[0].ToString();
                    return;
                }

                //var tenmp_productid= Common.SqlSugarHelper.HistoricalData.Insertable<Product>(this.Product).ExecuteReturnIdentity();
                Product.Id = await SqlSugarHelper.DB.Insertable<ProductPrimaryParam>(Product).ExecuteReturnIdentityAsync();
            }

            Result = Product.Id;
            IsConfirmed = true;
            HelperWindowModel.GetInstance().CloseDialog();
        }
    }
}
