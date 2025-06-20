using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using Master.Core;
using Master.Core.Module;
using Microsoft.Extensions.Logging;
using Opc.Ua.Client;
using Org.BouncyCastle.Asn1.X509.Qualified;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class PVDataParamEditViewModel : ObservableRecipient, IViewModelParam<ParamBase>
    {
        public bool IsConfirmed { get; set; }
        public ParamBase Result { get; set; }
        public object Expanded { get; set; }

        private int _cameraId;

        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();

        /// <summary>
        /// 是否全部相机
        /// </summary>
        [ObservableProperty]
        private bool _isAllCamera;
        /// <summary>
        /// 是否视觉参数
        /// </summary>
        [ObservableProperty]
        private bool _isVision;
        /// <summary>
        /// 是否新建
        /// </summary>
        [ObservableProperty]
        private bool _isCreate;
        /// <summary>
        /// 参数对象
        /// </summary>
        [ObservableProperty]
        private ParamBase _param;
        /// <summary>
        /// 错误信息
        /// </summary>
        [ObservableProperty]
        string errorMsg = string.Empty;

        public PVDataParamEditViewModel(ProductParam param, bool isCreate = true)
        {
            _isVision = false;
            _isCreate = isCreate;
            _param = new ParamBase();
            _param = param;
        }
        public PVDataParamEditViewModel(VisionParam param, bool isCreate = true)
        {
            _isVision = true;
            _isCreate = isCreate;
            _param = new ParamBase();
            _param = param;
        }

        [RelayCommand]
        public void LoadValue()
        {
            Microsoft.Win32.OpenFileDialog od = new Microsoft.Win32.OpenFileDialog();
            od.Multiselect = false;
            ErrorMsg = "";
            try
            {
                switch (Param.ParamType)
                {
                    case EDataType.HRegion:

                        od.Filter = "区域文件(新) |*.hobj";
                        if (od.ShowDialog() == true)
                        {
                            var temp = new HRegion();
                            temp.ReadRegion(od.FileName);
                            var byte_temp = (byte[])temp.SerializeRegion();

                            Param.ParamValue = byte_temp;
                            temp.Dispose();
                        }

                        break;

                    case EDataType.HImage:

                        // 标签|*.jpg; *.png; *.gif
                        od.Filter = "图像文件| *.hobj;*.ima;*.tif;*.tiff;*.gif;*.bmp;*.jpg;*.jpeg;*.jp2;*.jxr;*.png;*.pcx;*.ras;*.xwd;*.pbm;*.pnm;*.pgm;*.ppm";
                        if (od.ShowDialog() == true)
                        {
                            var temp = new HImage();
                            temp.ReadImage(od.FileName);
                            var byte_temp = (byte[])temp.SerializeImage();

                            Param.ParamValue = byte_temp;
                            temp.Dispose();
                        }

                        break;

                    case EDataType.HXLD:

                        od.Filter = "轮廓文件|*.hobj";
                        if (od.ShowDialog() == true)
                        {
                            var temp = new HObject();
                            temp.ReadObject(od.FileName);
                            if (!temp.GetObjClass().S.StartsWith("xld"))
                            {
                                //判断是否是轮廓文件
                                ErrorMsg = $"不是轮廓文件:{temp.GetObjClass().S}";
                            }
                            else
                            {
                                var byte_temp = (byte[])temp.SerializeObject();

                                Param.ParamValue = byte_temp;
                            }
                            temp.Dispose();
                        }
                        break;

                    case EDataType.HShapeModel:

                        od.Filter = "模板匹配文件 |*.shm";
                        if (od.ShowDialog() == true)
                        {
                            var temp = new HShapeModel();
                            temp.ReadShapeModel(od.FileName);
                            var byte_temp = (byte[])temp.SerializeShapeModel();

                            Param.ParamValue = byte_temp;
                            temp.Dispose();
                        }
                        break;

                    case EDataType.HCamPar:

                        od.Filter = "Camera Parameter(.cal,*.dat)|*.cal;*.dat|所有文件(*)|*.*";
                        if (od.ShowDialog() == true)
                        {
                            var temp = new HCamPar();
                            temp.ReadCamPar(od.FileName);

                            var byte_temp = (byte[])temp.SerializeCamPar();

                            Param.ParamValue = byte_temp;
                        }
                        break;

                    case EDataType.HTuple:

                        od.Filter = "Haclon Tuple(.tup,*.dat)|*.tup;*.dat|所有文件(*)|*.*";
                        if (od.ShowDialog() == true)
                        {
                            var temp = new HTuple();

                            temp = HTuple.ReadTuple(od.FileName);

                            var byte_temp = (byte[])temp.SerializeTuple();

                            Param.ParamValue = byte_temp;
                            temp.Dispose();
                        }

                        break;

                    case EDataType.HDlModel:

                        od.Filter = "Camera Parameter(.hdl,*.onnx)|*.hdl;*.onnx|所有文件(*)|*.*";
                        if (od.ShowDialog() == true)
                        {
                            var temp = new HDlModel();
                            temp.ReadDlModel(od.FileName);

                            var byte_temp = (byte[])temp.SerializeDlModel();

                            Param.ParamValue = byte_temp;
                        }
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                IPlatformService.Default.ShowAlertMessage($"导入文件异常:{ex.Message}", AlertMessageType.Error);
                LogManager.GetInstance().Log(ELogType.Error, "导入文件异常\n{0}", ex);
            }
        }
        [RelayCommand]
        public void ClearValue()
        {
            Param.ParamValue = null;
        }
        [RelayCommand]
        public void Cancel()
        {
            IsConfirmed = false;
            HelperWindowModel.GetInstance().CloseDialog();
        }
        [RelayCommand]
        public async Task Save()
        {
            var result = ValidatetionHelper.IsValid(Param);
            if (!result.IsVaild)
            {
                //验证不通过
                ErrorMsg = result.ErrorMembers[0].ToString();
                return;
            }
            //追判基础数值类型,必须要填写数值
            if (Param.ParamType < EDataType.HRegion && Param.ParamValue == null)
            {
                //验证不通过
                ErrorMsg = "【参数值】:必须填写";
                return;
            }
            //判断数值是否可以转换
            if (Param.ParamType == EDataType.Int && !int.TryParse(Encoding.Unicode.GetString(Param.ParamValue!), out _))
            {
                ErrorMsg = "参数值必须为Int类型";
                return;
            }
            else if (Param.ParamType == EDataType.Long && !long.TryParse(Encoding.Unicode.GetString(Param.ParamValue!), out _))
            {
                ErrorMsg = "参数值必须为Long类型";
                return;
            }
            else if (Param.ParamType == EDataType.Double && !double.TryParse(Encoding.Unicode.GetString(Param.ParamValue!), out _))
            {
                ErrorMsg = "参数值必须为Double类型";
                return;
            }
            else if (Param.ParamType == EDataType.Float && !float.TryParse(Encoding.Unicode.GetString(Param.ParamValue!), out _))
            {
                ErrorMsg = "参数值必须为Float类型";
                return;
            }
            else if (Param.ParamType == EDataType.DoubleArry && Encoding.Unicode.GetString(Param.ParamValue!).FromJSON<double[]>() == null)
            {
                ErrorMsg = "参数值不能转化为Double数组";
                return;
            }
            if (IsVision)
            {
                if (IsAllCamera)
                {
                    //勾选全部相机
                    if (await SqlSugarHelper.DB.Queryable<VisionParam>().AnyAsync(it => it.ProductID == Param.ProductID && it.ParamName == Param.ParamName))
                    {
                        ErrorMsg = "参数名称已存在";
                        return;
                    }
                    //保存数据
                    var items = new List<VisionParam>();
                    foreach(var cam in _service.CameraParamList)
                    {
                        var item = new VisionParam()
                        {
                            CameraID = cam.ParamID,
                            UpdateTime = DateTime.Now,
                            ParamDesc = Param.ParamDesc,
                            ParamName = Param.ParamName,
                            ParamType = Param.ParamType,
                            ParamValue = Param.ParamValue,
                            ProductID = Param.ProductID,
                            EditValue1 = Param.EditValue1,
                            EditValue2 = Param.EditValue2,
                            IsSystem = Param.IsSystem,
                        };
                        items.Add(item);
                    };
                    Expanded = await SqlSugarHelper.DB.Insertable(items).ExecuteReturnPkListAsync<int>();

                    Param.ParamID = ((List<int>)Expanded)[((VisionParam)Param).CameraID];
                }
                else
                {
                    VisionParam visionParam = (VisionParam)Param;

                    //新建参数
                    if (IsCreate)
                    {
                        if (await SqlSugarHelper.DB.Queryable<VisionParam>().AnyAsync(it => it.ProductID == Param.ProductID && it.ParamName == Param.ParamName && it.CameraID == visionParam.CameraID))
                        {
                            ErrorMsg = "参数名称已存在";
                            return;
                        }
                        //保存数据
                        Param.ParamID = await SqlSugarHelper.DB.Insertable<VisionParam>(visionParam).ExecuteReturnIdentityAsync();
                    }
                    //修改参数
                    else
                    {
                        await SqlSugarHelper.DB.Updateable<VisionParam>(visionParam).ExecuteCommandAsync();//新版才支持
                    }
                }
            }
            else
            {
                //新建参数
                if (IsCreate)
                {
                    if (await SqlSugarHelper.DB.Queryable<ProductParam>().AnyAsync(it => it.ProductID == Param.ProductID && it.ParamName == Param.ParamName))
                    {
                        ErrorMsg = "参数名称已存在";
                        return;
                    }
                    //保存数据
                    Param.ParamID = await SqlSugarHelper.DB.Insertable<ProductParam>(Param).ExecuteReturnIdentityAsync();
                }
                //修改参数
                else
                {
                    await SqlSugarHelper.DB.Updateable<ProductParam>(Param).ExecuteCommandAsync();//新版才支持
                }
            }
            IsConfirmed = true;
            Result = new ParamBase()
            {
                ProductID = Param.ProductID,
                ParamName = Param.ParamName,
                ParamType = Param.ParamType,
                ParamValue = Param.ParamValue,
                ParamDesc = Param.ParamDesc,
                EditValue1 = Param.EditValue1,
                EditValue2 = Param.EditValue2,
                ParamID = Param.ParamID
            };
            HelperWindowModel.GetInstance().CloseDialog();
        }
    }
}
