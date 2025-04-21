using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using IModule.FDLPT.Animaton;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.View;
using IModule.FDLPT.Vision;
using Master.Core;
using Master.Core.Extensions;
using Master.Core.Module;
using Microsoft.Extensions.Logging;
using SqlSugar;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Media3D;

namespace IModule.FDLPT.ViewModel.Page
{
    public partial class RecipesViewModel : ObservableRecipient
    {
        /// <summary>
        /// 产品列表
        /// </summary>
        public List<ProductPrimaryParam> Products { get; set; } = SqlSugarHelper.DB.Queryable<ProductPrimaryParam>()
                       .Includes(i => i.VisionParams.OrderBy(y => y.ParamID).ToList())
                       .Includes(i => i.ProductParams.OrderBy(y => y.ParamID).ToList())
                       .OrderBy(i => i.Id).ToList();
        /// <summary>
        /// 当前产品名称
        /// </summary>
        [ObservableProperty]
        string? currentProductName = GlobalService.CurrentProduct?.Name;

        /// <summary>
        /// 当前选中的相机ID
        /// </summary>
        [ObservableProperty]
        int selectedCameraID;

        [AllowNull]
        [ObservableProperty]
        ICollectionView productsCollectionView;
        [ObservableProperty]
        string productsFilterText = string.Empty;
        [AllowNull]
        [ObservableProperty]
        ICollectionView selectedVisionDataParmCollectionView;
        [ObservableProperty]
        string visionFilterText = string.Empty;
        [AllowNull]
        [ObservableProperty]
        ICollectionView selectedProductDataParmCollectionView;
        [ObservableProperty]
        string productDataParmFilterText = string.Empty;
        /// <summary>
        /// 保存当前选中产品时视觉参数列表
        /// </summary>
        List<VisionParam> VisionDataParmItems = new();
        /// <summary>
        /// 保存当前选中产品时产品参数列表
        /// </summary>
        List<ProductParam> ProductDataParmItems = new();

        partial void OnProductDataParmFilterTextChanged(string value)
        {
            SelectedProductDataParmCollectionView?.Refresh();
        }
        partial void OnVisionFilterTextChanged(string value)
        {
            SelectedVisionDataParmCollectionView?.Refresh();
        }
        partial void OnSelectedCameraIDChanged(int value)
        {
            SelectedVisionDataParmCollectionView?.Refresh();
        }



        private bool ProductsFilter(object item)
        {
            if (item is ProductPrimaryParam vis)
            {
                return string.IsNullOrEmpty(ProductsFilterText) || vis.Name.Contains(ProductsFilterText);
            }
            return false;
        }
        private bool ProductDataParmFilter(object item)
        {
            if (item is ProductParam vis)
            {
                return string.IsNullOrEmpty(ProductDataParmFilterText) || vis.ParamName.Contains(ProductDataParmFilterText);
            }
            return false;
        }

        private bool VisionDataParmFilter(object item)
        {
            if (item is VisionParam vis)
            {
                return vis.CameraID == SelectedCameraID && (string.IsNullOrEmpty(VisionFilterText) || vis.ParamName.Contains(VisionFilterText));
            }
            return false;
        }

        public RecipesViewModel()
        {
            IPlatformService.Default.OnLogionChanged -= LoginInfoChanged;
            IPlatformService.Default.OnLogionChanged += LoginInfoChanged;
            if (!WeakReferenceMessenger.Default.IsRegistered<List<Tuple<int, byte[]>>, string>(this, "$SetCamParamValue"))
            {
                WeakReferenceMessenger.Default.Register<List<Tuple<int, byte[]>>, string>(this, "$SetCamParamValue", SetCamParamValueValue);

            }
            ProductsCollectionView = CollectionViewSource.GetDefaultView(Products);
            ProductsCollectionView.Filter = ProductsFilter;
            SelectedVisionDataParmCollectionView = CollectionViewSource.GetDefaultView(VisionDataParmItems);
            SelectedVisionDataParmCollectionView.Filter = VisionDataParmFilter;
            SelectedProductDataParmCollectionView = CollectionViewSource.GetDefaultView(ProductDataParmItems);
            SelectedProductDataParmCollectionView.Filter = ProductDataParmFilter;

            SelectedCameraID = GlobalService.CameraParamList[0].ParamID;
        }

        /// <summary>
        /// 用户登录变化时触发该方法
        /// </summary>
        private void LoginInfoChanged(IUserInfo userInfo)
        {
            FlagCurrentProductCommand?.NotifyCanExecuteChanged();

            AddProductCommand?.NotifyCanExecuteChanged();
            DeleteProductCommand?.NotifyCanExecuteChanged();

            AddProductDataParamCommand?.NotifyCanExecuteChanged();
            ModifyProductDataParmCommand?.NotifyCanExecuteChanged();
            DeleteProductDataParmCommand?.NotifyCanExecuteChanged();

            AddVisionDataParmCommand?.NotifyCanExecuteChanged();
            ModifyVisionDataParmCommand?.NotifyCanExecuteChanged();
            DeleteVisionDataParmCommand?.NotifyCanExecuteChanged();
        }
        private void SetCamParamValueValue(object recipient, List<Tuple<int, byte[]>> message)
        {
            if (Products.Count > 0)
            {
                var productindex = Products.ToList().FindIndex(i => i.Id == GlobalService.SystemConfig.ProductId);
                if (productindex >= 0)
                {
                    if (message.Count > 0)
                    {
                        message.ForEach(i =>
                        {

                            var index = Products[productindex].VisionParams.FindIndex(j => j.CameraID == i.Item1 && j.ParamName == "CamParam" && j.ParamType == EDataType.HCamPar);
                            if (index >= 0)
                            {
                                Products[productindex].VisionParams[index].ParamValue = i.Item2;
                            }


                        });
                        IPlatformService.Default.ShowToastMessage("设置相机内参成功！");
                    }

                }
                else
                {
                    IPlatformService.Default.ShowAlertMessage("设置相机内参失败：当前产品不存在！", AlertMessageType.Error);
                }
            }

        }
        private bool CanExecutebyRole => IPlatformService.Default.CurrentLoginInfo.Role >= Role.Engineer;

        #region 操作产品参数方法
        /// <summary>
        /// 新增产品数据命令
        /// </summary>
        /// <param name="productid"></param>
        /// <returns></returns>
        [RelayCommand(CanExecute = nameof(CanExecutebyRole))]
        async Task AddProductDataParam(int? productid)
        {
            if (productid != null)
            {
                var res = await HelperWindowModel.GetInstance().ShowDialog<PVDataParamEditView, ParamBase>("新建产品参数", ECustomWindowSize.S, new PVDataParamEditViewModel(new ProductParam() { ProductID = (int)productid }));
                if (res.IsConfirmed == true)
                {
                    int productDataParmid = res.Result.ParamID;
                    var item = await SqlSugarHelper.DB.Queryable<ProductParam>()
                    .Where(i => i.ProductID == productid && i.ParamID == productDataParmid)
                    .SingleAsync();
                    if (item != null)
                    {
                        Products.Find(x => x.Id == productid)?.ProductParams.Add(item);
                        ProductDataParmItems.Add(item);
                        SelectedProductDataParmCollectionView?.Refresh();
                        //因每次添加产品数据参数后,直接重启程序不需要更新当前产品数据

                        IPlatformService.Default.ShowAlertMessage("重启后生效", AlertMessageType.Success);
                        //if (productid == GlobalService.SystemConfig.ProductId)
                        //{

                        //    this.Messenger.Send(new Model.VisionDataParmSendMessenger(new List<int>() { ((VisionDataParmEditVM)f.DataContext).CurrentModel.ParamID }, ActionType.Append), "$VisionDataParm");
                        //}
                    }
                    else
                    {
                        LogManager.GetInstance().Log(ELogType.Error, $"添加产品数据参数失败,产品ID:{productid},产品参数ID:{productDataParmid}");
                    }




                }
            }
            else
            {
                IPlatformService.Default.ShowAlertMessage("请先选中产品", AlertMessageType.Warn);
            }
        }

        /// <summary>
        /// 修改产品参数命名
        /// </summary>
        /// <param name="o"></param>
        [RelayCommand(CanExecute = nameof(CanExecutebyRole))]
        async Task ModifyProductDataParm(ProductParam o)
        {
            if (GlobalService.MainTaskRunStatus == RunStatus.Run)
            {
                IPlatformService.Default.ShowToastMessage($"请先暂停程序");
                return;
            }
            //if (selectedCameraParm!.Id == GlobalService.CurrentProductConfig!.Id && GlobalService.MainTaskRunStatus == RunStatus.Run)
            //{
            //    IPlatformService.Default.ShowToastMessage($"当前产品正在使用中...{Environment.NewLine}请先暂停,再修改参数");
            //    return;
            //}
            if (o != null)
            {
                if (o.ParamType < EDataType.HRegion)
                {
                    //基础数据类型
                    var res = await HelperWindowModel.GetInstance().ShowDialog<PVDataParamEditView, ParamBase>("修改产品参数", ECustomWindowSize.S, new PVDataParamEditViewModel(o, false));
                    if (res.IsConfirmed == true)
                    {
                        var item = GlobalService.CurrentProduct!.ProductParams.Find(i => i.ParamID == o.ParamID);
                        if (item != null)
                        {
                            item.ParamValue = res.Result.ParamValue;
                            item.ParamDesc = res.Result.ParamDesc;
                        }

                        o.ParamValue = res.Result.ParamValue;
                        o.ParamDesc = res.Result.ParamDesc;

                        //修改GlobalService.CurrentHProduct中的值

                        if (GlobalService.CurrentHProduct.HProductDataParm.ControlParameters.ContainsKey(o.ParamName))
                        {
                            GlobalService.CurrentHProduct.HProductDataParm.ControlParameters[o.ParamName] = HalconHelper.TransHtuple(o.ParamName, res.Result.ParamValue, o.ParamType);
                        }
                        else
                        {
                            GlobalService.CurrentHProduct.HProductDataParm.ControlParameters.TryAdd(o.ParamName, HalconHelper.TransHtuple(o.ParamName, res.Result.ParamValue, o.ParamType));
                        }

                        this.Messenger.Send(o.ParamName, "$ModifyParm");
                    }
                }
                else
                {

                    if (o.ParamType == EDataType.HRegion)
                    {

                        HImage? image = null;
                        if (o.EditValue2 != null)
                        {
                            image = HalconHelper.TransHImage(o.ParamName, o.EditValue2!)!;
                        }
                        List<ROIData> roiDatas = new List<ROIData>();
                        if (o.EditValue1 != null)
                        {
                            roiDatas = Encoding.UTF8.GetString(o.EditValue1).FromJSON<List<ROIData>>();//将Josn数据转化成对应实体对象
                        }
                        int selectCameraid = GlobalService.CameraParamList.Count > 0 ? 0 : -1;
                        //using View.ROIView f = new(image, roiDatas, selectCameraid, false);

                        var res = await HelperWindowModel.GetInstance().ShowDialog<ROIView, ParamBase>("ROI编辑(产品参数)", ECustomWindowSize.S, new ROIViewModel(image, roiDatas, selectCameraid, false));
                        if (res.IsConfirmed)
                        {
                            o.ParamValue = res.Result.ParamValue;
                            o.EditValue1 = res.Result.EditValue1;
                            o.EditValue2 = res.Result.EditValue2;
                            o.UpdateTime = DateTime.Now;
                            image?.Dispose();

                            SqlSugarHelper.DB.Storageable(o).ExecuteCommand();//新版才支持
                                                                              //通知将修改后的数据赋值到视觉处理模块中
                            if (o!.ProductID == GlobalService.CurrentProduct!.Id)
                            {
                                var index = GlobalService.CurrentProduct.ProductParams.FindIndex(i => i.ParamID == o.ParamID);
                                if (index > -1)
                                {
                                    GlobalService.CurrentProduct.ProductParams[index].ParamValue = o.ParamValue;

                                    GlobalService.CurrentHProduct.HProductDataParm.IconicParameters[o.ParamName] = HalconHelper.TransHRegion(o.ParamName, o.ParamValue)!;
                                }
                            }
                            this.Messenger.Send(o.ParamName, "$ModifyParm");
                        }

                    }
                    else if (o.ParamType == EDataType.HShapeModel)
                    {
                        //View.MatchingView f = new(new HImage(DisplayImage), o);
                        //if (f.ShowDialog() == true)
                        //{
                        //    if (f.drawid != null)
                        //    {
                        //        //通知主页模块,将修改后的数据赋值到视觉处理模块中
                        //        if (selectedCameraParm!.Id == GlobalService.CurrentProductConfig!.Id)
                        //        {
                        //            this.Messenger.Send(new Tuple<int, int>(o.CameraID, o.ParamID), "$VisionDataParm");
                        //        }
                        //    }
                        //}
                    }
                }
            }
            else
            {
                IPlatformService.Default.ShowAlertMessage("请先选中产品参数", AlertMessageType.Warn);
            }
        }

        /// <summary>
        /// 删除产品数据命令
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        [RelayCommand(CanExecute = nameof(CanExecutebyRole))]
        async Task DeleteProductDataParm(IList? p)
        {
            if (p != null)
            {
                if (GlobalService.MainTaskRunStatus == RunStatus.Run)
                {
                    IPlatformService.Default.ShowToastMessage($"请先暂停程序");
                    return;
                }
                var o = p.Cast<ProductParam>().ToList();
                if (o is { Count: > 0 })
                {
                    if (o[0].ProductID == GlobalService.CurrentProduct!.Id)
                    {
                        if (GlobalService.MainTaskRunStatus == RunStatus.Run)
                        {
                            IPlatformService.Default.ShowToastMessage($"当前产品正在使用中...{Environment.NewLine}请先暂停程序");
                            return;
                        }
                        if (HandyControl.Controls.MessageBox.Show($"删除正在使用的产品参数会导致程序异常,崩溃{Environment.NewLine}确定继续操作吗？", "警告", MessageBoxButton.OKCancel, MessageBoxImage.Warning) == MessageBoxResult.Cancel)
                        {
                            return;
                        }
                    }
                    if (HandyControl.Controls.MessageBox.Show($"是否删除以下产品参数名：{Environment.NewLine}{string.Join(Environment.NewLine, o.Select(i => i.ParamName))}", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        if (await SqlSugarHelper.DB.Deleteable<ProductParam>().In(o.Select(i => i.ParamID)).ExecuteCommandAsync() > 0)
                        {

                            if (ProductDataParmItems != null)
                            {
                                o.ForEach(i =>
                                {
                                    ProductDataParmItems.Remove(i);
                                    Products.Find(x => x.Id == i.ProductID)?.ProductParams.Remove(i);
                                });
                                SelectedProductDataParmCollectionView.Refresh();//刷新界面

                            }

                            //如果选中的产品等于当前正在生产的产品,则需要将当前正在生产的产品的参数一并删除
                            if (o[0].ProductID == GlobalService.CurrentProduct.Id)
                            {
                                o.ForEach(i =>
                                {
                                    GlobalService.CurrentProduct.ProductParams.Remove(i);
                                    if (GlobalService.CurrentHProduct.HProductDataParm.ControlParameters.ContainsKey(i.ParamName))
                                    {
                                        GlobalService.CurrentHProduct.HProductDataParm.ControlParameters.Remove(i.ParamName);
                                    }
                                    else if (GlobalService.CurrentHProduct.HProductDataParm.IconicParameters.ContainsKey(i.ParamName))
                                    {
                                        GlobalService.CurrentHProduct.HProductDataParm.IconicParameters.Remove(i.ParamName);
                                    }

                                });
                            }
                        }
                    }
                }
                else
                {
                    IPlatformService.Default.ShowAlertMessage("请先选中产品参数", AlertMessageType.Warn);
                }
            }
            else
            {
                IPlatformService.Default.ShowAlertMessage("请先选中产品参数", AlertMessageType.Warn);
            }
        }
        #endregion


        #region 操作视觉参数方法
        /// <summary>
        /// 新增视觉数据命令
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanExecutebyRole))]
        async Task AddVisionDataParm(int? productid)
        {
            if (SelectedCameraID < 1)
            {
                IPlatformService.Default.ShowAlertMessage("请先选中相机", AlertMessageType.Warn);
                return;
            }
            if (productid != null)
            {
                var res = await HelperWindowModel.GetInstance().ShowDialog<PVDataParamEditView, ParamBase>("新建视觉参数", ECustomWindowSize.S, new PVDataParamEditViewModel(new VisionParam() { ProductID = (int)productid, CameraID = SelectedCameraID }));
                if (res.IsConfirmed == true)
                {
                    List<int> visionDataParmid = new List<int> { res.Result.ParamID };
                    bool isAllCamera = res.Expanded != null;
                    if (isAllCamera)
                    {
                        visionDataParmid = (List<int>)res.Expanded!;
                    }
                    var item = await SqlSugarHelper.DB.Queryable<VisionParam>()
                        .Where(it => visionDataParmid.Contains(it.ParamID)).ToListAsync();
                    //.Where(i => i.ParamID == visionDataParmid)

                    if (item is { Count: > 0 })
                    {

                        VisionDataParmItems.AddRange(item);
                        Products.Find(x => x.Id == productid)?.VisionParams.AddRange(item);
                        SelectedVisionDataParmCollectionView?.Refresh();
                        //因每次添加产品数据参数后,直接重启程序不需要更新当前产品数据

                        IPlatformService.Default.ShowAlertMessage("重启后生效", AlertMessageType.Success);
                        //if (productid == GlobalService.SystemConfig.ProductId)
                        //{

                        //    this.Messenger.Send(new Model.VisionDataParmSendMessenger(new List<int>() { ((VisionDataParmEditVM)f.DataContext).CurrentModel.ParamID }, ActionType.Append), "$VisionDataParm");
                        //}
                    }
                    else
                    {
                        LogManager.GetInstance().Log(ELogType.Error, $"添加视觉参数失败,产品ID:{productid},视觉参数ID:{visionDataParmid}");
                    }


                }
            }
            else
            {
                IPlatformService.Default.ShowAlertMessage("请先选中产品", AlertMessageType.Warn);
            }

        }
        /// <summary>
        /// 修改视觉数据命令
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanExecutebyRole))]
        async Task ModifyVisionDataParm(VisionParam o)
        {
            //if (selectedCameraParm!.Id == GlobalService.CurrentProductConfig!.Id && GlobalService.MainTaskRunStatus == RunStatus.Run)
            //{
            //    IPlatformService.Default.ShowToastMessage($"当前产品正在使用中...{Environment.NewLine}请先暂停,再修改参数");
            //    return;
            //}
            if (GlobalService.MainTaskRunStatus == RunStatus.Run)
            {
                IPlatformService.Default.ShowAlertMessage("请先暂停程序", AlertMessageType.Warn);
                return;
            }
            if (o != null)
            {
                if (o.ParamType < EDataType.HRegion)
                {
                    //基础数据类型
                    var res = await HelperWindowModel.GetInstance().ShowDialog<PVDataParamEditView, ParamBase>("修改视觉参数", ECustomWindowSize.S, new PVDataParamEditViewModel(o, false));
                    if (res.IsConfirmed == true)
                    {
                        //修改GlobalService.CurrentProduct
                        var item = GlobalService.CurrentProduct!.VisionParams.Find(i => i.ParamID == o.ParamID);
                        if (item != null)
                        {
                            item.ParamValue = res.Result.ParamValue;
                            item.ParamDesc = res.Result.ParamDesc;
                        }

                        //更新界面上的值
                        o.ParamValue = res.Result.ParamValue;
                        o.ParamDesc = res.Result.ParamDesc;
                        //修改GlobalService.CurrentHProduct中的值
                        if (GlobalService.CurrentHProduct.HCamerasDataParm.Count > o.CameraID)
                        {
                            if (GlobalService.CurrentHProduct.HCamerasDataParm[o.CameraID].ControlParameters.ContainsKey(o.ParamName))
                            {
                                GlobalService.CurrentHProduct.HCamerasDataParm[o.CameraID].ControlParameters[o.ParamName] = HalconHelper.TransHtuple(o.ParamName, res.Result.ParamValue, o.ParamType);
                            }
                            else
                            {
                                GlobalService.CurrentHProduct.HCamerasDataParm[o.CameraID].ControlParameters.TryAdd(o.ParamName, HalconHelper.TransHtuple(o.ParamName, res.Result.ParamValue, o.ParamType));
                            }


                        }


                        this.Messenger.Send(o.ParamName, "$ModifyParm");
                    }
                }
                else
                {

                    if (o.ParamType == EDataType.HRegion)
                    {


                        HImage? image = null;
                        if (o.EditValue2 != null)
                        {
                            image = HalconHelper.TransHImage(o.ParamName, o.EditValue2!)!;
                        }
                        List<ROIData> roiDatas = new List<ROIData>();
                        if (o.EditValue1 != null)
                        {
                            roiDatas = Encoding.UTF8.GetString(o.EditValue1).FromJSON<List<ROIData>>();//将Josn数据转化成对应实体对象
                        }

                        var res = await HelperWindowModel.GetInstance().ShowDialog<ROIView, ParamBase>("ROI编辑(视觉参数)", ECustomWindowSize.M, new ROIViewModel(image, roiDatas, o.CameraID, false));
                        if (res.IsConfirmed)
                        {
                            o.ParamValue = res.Result.ParamValue;
                            o.EditValue1 = res.Result.EditValue1;
                            o.EditValue2 = res.Result.EditValue2;
                            o.UpdateTime = DateTime.Now;
                            image?.Dispose();


                            SqlSugarHelper.DB.Storageable(o).ExecuteCommand();//新版才支持
                                                                              //通知将修改后的数据赋值到视觉处理模块中

                            if (o!.ProductID == GlobalService.CurrentProduct!.Id)
                            {
                                var index = GlobalService.CurrentProduct.VisionParams.FindIndex(i => i.CameraID == o.CameraID && i.ParamName == o.ParamName);
                                if (index > -1)
                                {
                                    GlobalService.CurrentProduct.VisionParams[index].ParamValue = o.ParamValue;

                                    GlobalService.CurrentHProduct.HCamerasDataParm[o.CameraID].IconicParameters[o.ParamName] = HalconHelper.TransHRegion(o.ParamName, o.ParamValue)!;

                                }


                            }
                            this.Messenger.Send(o.ParamName, "$ModifyParm");
                        }





                    }
                    else if (o.ParamType == EDataType.HShapeModel)
                    {
                        IPlatformService.Default.ShowToastMessage("该功能暂未开放使用");
                        //View.MatchingView f = new(new HImage(DisplayImage), o);
                        //if (f.ShowDialog() == true)
                        //{
                        //    if (f.drawid != null)
                        //    {
                        //        //通知主页模块,将修改后的数据赋值到视觉处理模块中
                        //        if (selectedCameraParm!.Id == GlobalService.CurrentProductConfig!.Id)
                        //        {
                        //            this.Messenger.Send(new Tuple<int, int>(o.CameraID, o.ParamID), "$VisionDataParm");
                        //        }
                        //    }
                        //}
                    }

                }


            }
            else
            {
                IPlatformService.Default.ShowAlertMessage("请先选中视觉参数", AlertMessageType.Warn);
            }

        }



        [RelayCommand(CanExecute = nameof(CanExecutebyRole))]
        async Task DeleteVisionDataParm(IList? p)
        {
            if (p != null)
            {

                if (GlobalService.MainTaskRunStatus == RunStatus.Run)
                {
                    IPlatformService.Default.ShowAlertMessage("请先暂停程序", AlertMessageType.Warn);
                    return;
                }
                var o = p.Cast<VisionParam>().ToList();
                if (o is { Count: > 0 })
                {

                    if (o[0].ProductID == GlobalService.CurrentProduct!.Id)
                    {
                        if (GlobalService.MainTaskRunStatus == RunStatus.Run)
                        {
                            IPlatformService.Default.ShowToastMessage($"当前产品正在使用中...{Environment.NewLine}请先暂停程序");
                            return;
                        }
                        if (HandyControl.Controls.MessageBox.Show($"删除正在使用的产品参数会导致程序异常,崩溃{Environment.NewLine}确定继续操作吗？", "警告", MessageBoxButton.OKCancel, MessageBoxImage.Warning) == MessageBoxResult.Cancel)
                        {
                            return;
                        }

                    }
                    if (HandyControl.Controls.MessageBox.Show($"是否删除以下产品参数名：{Environment.NewLine}{string.Join(Environment.NewLine, o.Select(i => i.ParamName))}", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        if (await SqlSugarHelper.DB.Deleteable<VisionParam>().In(o.Select(i => i.ParamID)).ExecuteCommandAsync() > 0)
                        {

                            if (VisionDataParmItems != null)
                            {
                                o.ForEach(i =>
                                {
                                    VisionDataParmItems.Remove(i);
                                    Products.Find(x => x.Id == i.ProductID)?.VisionParams.Remove(i);
                                });
                                SelectedVisionDataParmCollectionView.Refresh();//刷新界面

                            }

                            //如果选中的产品等于当前正在生产的产品,则需要将当前正在生产的产品的参数一并删除
                            if (o[0].ProductID == GlobalService.CurrentProduct.Id)
                            {
                                o.ForEach(i =>
                                {
                                    GlobalService.CurrentProduct.VisionParams.Remove(i);
                                    if (GlobalService.CurrentHProduct.HCamerasDataParm[i.CameraID].ControlParameters.ContainsKey(i.ParamName))
                                    {
                                        GlobalService.CurrentHProduct.HCamerasDataParm[i.CameraID].ControlParameters.Remove(i.ParamName);
                                    }
                                    else if (GlobalService.CurrentHProduct.HCamerasDataParm[i.CameraID].IconicParameters.ContainsKey(i.ParamName))
                                    {
                                        GlobalService.CurrentHProduct.HCamerasDataParm[i.CameraID].IconicParameters.Remove(i.ParamName);
                                    }

                                });
                            }
                        }
                    }
                }
                else
                {
                    IPlatformService.Default.ShowAlertMessage("请先选中视觉参数", AlertMessageType.Warn);
                }
            }
            else
            {
                IPlatformService.Default.ShowAlertMessage("请先选中视觉参数", AlertMessageType.Warn);
            }







        }
        #endregion

        #region 操作产品方法
        /// <summary>
        /// 产品选中变化时触发该方法
        /// </summary>
        /// <param name="item"></param>
        [RelayCommand]
        void ProductsSelectedItemsChanged(ProductPrimaryParam item)
        {
            ProductDataParmItems.Clear();
            VisionDataParmItems.Clear();

            if (item?.ProductParams is { Count: > 0 })
            {
                ProductDataParmItems.AddRange(item.ProductParams);
            }
            if (item?.VisionParams is { Count: > 0 })
            {
                VisionDataParmItems.AddRange(item.VisionParams);
            }

            SelectedProductDataParmCollectionView?.Refresh();
            SelectedVisionDataParmCollectionView?.Refresh();
        }
        /// <summary>
        /// 新增产品数据命令
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanExecutebyRole))]
        async void AddProduct()
        {
            var res = await HelperWindowModel.GetInstance().ShowDialog<ProductEditView, int>("新建配方", ECustomWindowSize.S, new ProductEditViewModel(Products.Select(i => new Tuple<int, string>(i.Id, i.Name)).ToList()));
            if (res.IsConfirmed)
            {
                int id = res.Result;
                var newProduct = SqlSugarHelper.DB.Queryable<ProductPrimaryParam>()
                       .Includes(i => i.VisionParams.OrderBy(y => y.ParamID).ToList())
                       .Includes(i => i.ProductParams.OrderBy(y => y.ParamID).ToList())
                           .Where(i => i.Id == id).Single();
                Products.Add(newProduct);
                ProductsCollectionView?.Refresh();


            }

        }
        /// <summary>
        /// 删除配置命令
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanExecutebyRole))]
        public void DeleteProduct(ProductPrimaryParam? p)
        {
            if (p != null)
            {
                if (GlobalService.MainTaskRunStatus == RunStatus.Run)
                {
                    IPlatformService.Default.ShowAlertMessage("请先暂停程序", AlertMessageType.Warn);
                    return;
                }
                if (GlobalService.CurrentProduct?.Id == p.Id)
                {
                    IPlatformService.Default.ShowToastMessage("无法删除当前使用中的产品");
                    return;
                }
                if (HandyControl.Controls.MessageBox.Show($"是否删除以下产品：{Environment.NewLine}{p.Name}", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    //删除产品及其关联的基础数据类型参数,相机参数,视觉参数
                    if (Common.SqlSugarHelper.DB.DeleteNav<ProductPrimaryParam>(x => x.Id == p.Id).Include(x => x.ProductParams).Include(y => y.VisionParams).ExecuteCommand())
                    {
                        Products.Remove(p);
                        ProductsCollectionView?.Refresh();
                    }
                }
            }
            else
            {
                IPlatformService.Default.ShowAlertMessage("请先选中产品", AlertMessageType.Warn);
            }


        }


        /// < summary >
        /// 设置当前产品方法
        /// </ summary >
        /// < returns ></ returns >
        [RelayCommand(CanExecute = nameof(CanExecutebyRole))]
        async Task FlagCurrentProduct(object obj)
        {
            if (GlobalService.MainTaskRunStatus == RunStatus.Run)
            {
                IPlatformService.Default.ShowAlertMessage("请先暂停程序", AlertMessageType.Warn);
                return;
            }

            if (obj is int index)
            {
                int id = Products[index].Id;

                if (id != GlobalService.SystemConfig.ProductId)
                {
                    await SqlSugarHelper.DB.Updateable<SystemConfig>()
                    .SetColumns(it => it.ProductId == id)//将数据库中的Id更新为选择的Id
                    .Where(it => it.Id == GlobalService.SystemConfig.Id)
                    .ExecuteCommandAsync();

                    GlobalService.SystemConfig.ProductId = id;//先不赋值新的ID，用重启程序的方式来生效
                    CurrentProductName = Products.Find(i => i.Id == id)?.Name;
                    IPlatformService.Default.ShowAlertMessage("当前产品设置成功,重启后生效", AlertMessageType.Success);
                }
                else
                {
                    IPlatformService.Default.ShowAlertMessage("当前产品未改变,无需额外操作", AlertMessageType.Success);
                }
            }
        }
        #endregion
    }
}

