using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using IModule.FDLPT.Vision;
using MasterServices.Mapping;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using IModule.FDLPT.Common;
using System.Windows;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.IO;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using System.Diagnostics;
using static MasterConnect.Profinet.Knx.KnxCode;
using System.Xml.Linq;
using System.Windows.Interop;
using IModule.FDLPT.DBModel;
using Microsoft.Extensions.Logging;
using MvCamCtrl.NET.CameraParams;
using IModule.FDLPT.Model;

namespace IModule.FDLPT.ViewModel
{
    public partial class CameraParameterViewModel : ObservableRecipient
    {
        [ObservableProperty]
        int selectedExposureIndex = 0;

        [ObservableProperty]
        bool canSelectCamera = true;

        /// <summary>
        /// 选中相机的序号
        /// </summary>
        [ObservableProperty]
        int selectedCameraParmID = 0;

        [ObservableProperty]
        List<ValueBox<double>> exposureValueList = new();
        [ObservableProperty]
        List<CameraParam> cameraParmList = SqlSugarHelper.DB.Queryable<CameraParam>().OrderBy(it => it.ParamID).ToList();

        [ObservableProperty]
        bool? isShowCorssLine = false;

        HWindow hWindow;

        /// <summary>
        /// 是否是视频模式
        /// </summary>
        public bool IsVideMode
        {
            get
            {
                return isVideMode;
            }
            set
            {
                if (isVideMode != value)
                {
                    if (value)
                    {
                        GlobalService.Cameras[SelectedCameraParmID].SetContinueMode();
                        if (SetVideoMode())
                        {
                            SetProperty(ref isVideMode, value);
                            CanSelectCamera = !value;
                        }
                    }
                    else
                    {

                        GlobalService.Cameras[SelectedCameraParmID].SetTriggerMode();
                        GlobalService.Cameras[SelectedCameraParmID].SetTriggerSource("Software");

                        GlobalService.Cameras[SelectedCameraParmID].SetExposureTime(GlobalService.CameraParamList[SelectedCameraParmID].ExposureDefault);
                        SetProperty(ref isVideMode, value);
                        CanSelectCamera = !value;

                    }

                    AcquisitionImageCommand?.NotifyCanExecuteChanged();
                    SaveImageCommand?.NotifyCanExecuteChanged();
                }
            }
        }

        private bool isVideMode = false;

        /// <summary>
        /// 十字线
        /// </summary>
        HRegion crossLine = new HRegion();


        /// <summary>
        /// 构造
        /// </summary>
        public CameraParameterViewModel()
        {
            StrongReferenceMessenger.Default.Register<LoginInfo>(this, LoginInfoChanged);
            ExposureValueList = GlobalService.CameraParamList[SelectedCameraParmID].ExposureList.Select(i => new ValueBox<double>(i)).ToList();
        }

        partial void OnIsShowCorssLineChanged(bool? value)
        {
            if (value is true)
            {

                DisplayCrossLine = crossLine;
            }
            else
            {
                DisplayCrossLine = null;
            }
        }

        partial void OnSelectedCameraParmIDChanged(int value)

        {
            if (value < 0)
            {
                return;
            }
            if (ExposureValueList.Count < GlobalService.CameraParamList[value].ExposureList.Count)
            {
                ExposureValueList = GlobalService.CameraParamList[value].ExposureList.Select(i => new ValueBox<double>(i)).ToList();
            }
            if (ExposureValueList.Count == GlobalService.CameraParamList[value].ExposureList.Count)
            {
                for (int i = 0; i < ExposureValueList.Count; i++)
                {
                    ExposureValueList[i].Value = GlobalService.CameraParamList[value].ExposureList[i];
                }
            }
            hWindow?.DetachBackgroundFromWindow();

        }



        /// <summary>
        /// 十字辅助线
        /// </summary>
        [ObservableProperty]
        HRegion? displayCrossLine = null;

        bool Caexcute => SaveCameraParmCaexcute && !IsVideMode;

        bool SaveCameraParmCaexcute => MasterStatus.CurrentLoginInfo.Role >= Role.Engineer;

        [RelayCommand(CanExecute = nameof(SaveCameraParmCaexcute))]
        async Task SaveCameraParm()
        {

            if (GlobalService.MainTaskRunStatus == RunStatus.Run)
            {
                MasterStatus.ShowToastMessage("请先暂停软件");
                return;
            }

            GlobalService.CameraParamList[SelectedCameraParmID].ExposureDefault = CameraParmList[SelectedCameraParmID].ExposureDefault;
            GlobalService.CameraParamList[SelectedCameraParmID].AcquisitionFrameRate = CameraParmList[SelectedCameraParmID].AcquisitionFrameRate;
            GlobalService.CameraParamList[SelectedCameraParmID].AnalogGain = CameraParmList[SelectedCameraParmID].AnalogGain;
            GlobalService.CameraParamList[SelectedCameraParmID].ReverseX = CameraParmList[SelectedCameraParmID].ReverseX;
            GlobalService.CameraParamList[SelectedCameraParmID].ReverseY = CameraParmList[SelectedCameraParmID].ReverseY;
            GlobalService.CameraParamList[SelectedCameraParmID].TriggerDelay = CameraParmList[SelectedCameraParmID].TriggerDelay;
            GlobalService.CameraParamList[SelectedCameraParmID].Height = CameraParmList[SelectedCameraParmID].Height;
            GlobalService.CameraParamList[SelectedCameraParmID].LineRate = CameraParmList[SelectedCameraParmID].LineRate;
            GlobalService.CameraParamList[SelectedCameraParmID].ExposureList = ExposureValueList.Select(i => i.Value).ToList();
            GlobalService.CameraParamList[SelectedCameraParmID].PreDivider = CameraParmList[SelectedCameraParmID].PreDivider;
            GlobalService.CameraParamList[SelectedCameraParmID].Multiplier = CameraParmList[SelectedCameraParmID].Multiplier;
            GlobalService.CameraParamList[SelectedCameraParmID].PostDivider = CameraParmList[SelectedCameraParmID].PostDivider;

            //更新数据
            await SqlSugarHelper.DB.Storageable(GlobalService.CameraParamList[SelectedCameraParmID]).ExecuteCommandAsync();//新版才支持
                                                                                                                                  //将参数设置到相机中
            if (GlobalService.Cameras?[SelectedCameraParmID].IsConnected == true)
            {
                var currentCameraParam = GlobalService.CameraParamList[SelectedCameraParmID];
                var cam = GlobalService.Cameras?[SelectedCameraParmID];
                cam = cam!.SetCameraParm(currentCameraParam);
                cam.SetGain(currentCameraParam.AnalogGain);
                cam.SetAcquisitionFrameRate(currentCameraParam.AcquisitionFrameRate);
                cam.SetExposureTime(currentCameraParam.ExposureDefault);
                cam.SetReverseX(currentCameraParam.ReverseX);
                cam.SetReverseY(currentCameraParam.ReverseY);
            }
            MasterStatus.ShowToastMessage("参数设置成功！");
        }

        [RelayCommand(CanExecute = nameof(Caexcute))]
        void AcquisitionImage(int selctedExposureIndex)
        {
            if (selctedExposureIndex >= 0 && selctedExposureIndex < ExposureValueList.Count + 1)
            {
                var exposureCurrent = -1d;
                var op1 = GlobalService.Cameras![SelectedCameraParmID].GetExposure();
                if (op1.IsSuccess)
                {
                    exposureCurrent = op1.Content;
                }
                //默认曝光值
                var exposure = GlobalService.CameraParamList[SelectedCameraParmID].ExposureDefault;


                if (selctedExposureIndex > 0)
                {
                    exposure = GlobalService.CameraParamList[SelectedCameraParmID].ExposureList[selctedExposureIndex - 1];

                }
                var res = GlobalService.Cameras![SelectedCameraParmID].ReadSoftTriggerHImageWithExposureTime(exposure);
                if (res.IsSuccess)
                {
                    hWindow?.DetachBackgroundFromWindow();
                    hWindow?.AttachBackgroundToWindow(res.Content);
                    res.Content?.Dispose();
                    //DisplayImage = res.Content1;
                }
                else
                {
                    MasterStatus.ShowToastMessage($"{GlobalService.CameraParamList[SelectedCameraParmID].Name}采集图像失败:{res.Message}");
                    MasterUtils.Log.StandardizedLog.Logger.LogError($"{GlobalService.CameraParamList[SelectedCameraParmID].Name}采集图像失败:{res.Message}");
                }
                if (exposureCurrent > -1)
                {
                    GlobalService.Cameras![SelectedCameraParmID].SetExposureTime(exposureCurrent);//复原曝光值
                }

            }


        }

        [RelayCommand(CanExecute = nameof(Caexcute))]
        async Task SaveImage()
        {
            HImage img;
            try
            {
                img = hWindow.GetWindowBackgroundImage();
            }
            catch
            {

                MasterStatus.ShowToastMessage("请先采集图像！");
                return;
            }




            try
            {

                Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
                dlg.Title = "加载本地图像文件";
                dlg.DefaultExt = ".png"; // Default file extension
                dlg.RestoreDirectory = true;
                // Process open file dialog box results
                if (dlg.ShowDialog() == true)
                {
                    if (img is not null && img.IsInitialized())
                    {
                        await HalconHelper.SaveImageAsync(img, dlg.FileName);
                        MasterStatus.ShowToastMessage("图像保存成功！");
                    }
                    else
                    {
                        MasterStatus.ShowToastMessage("图像保存失败,请重新采集！");
                    }
                }
            }
            catch (Exception ee)
            {
                MasterStatus.ShowToastMessage($"Error: {ee}");
            }
        }


        [RelayCommand]
        void ReLoadCameraParam()
        {
            for (int i = 0; i < CameraParmList.Count; i++)
            {
                CameraParmList[i].ExposureDefault = GlobalService.CameraParamList[i].ExposureDefault;
                CameraParmList[i].AcquisitionFrameRate = GlobalService.CameraParamList[i].AcquisitionFrameRate;
                CameraParmList[i].AnalogGain = GlobalService.CameraParamList[i].AnalogGain;
                CameraParmList[i].ReverseX = GlobalService.CameraParamList[i].ReverseX;
                CameraParmList[i].ReverseY = GlobalService.CameraParamList[i].ReverseY;
                CameraParmList[i].TriggerDelay = GlobalService.CameraParamList[i].TriggerDelay;
                CameraParmList[i].ExposureList = GlobalService.CameraParamList[i].ExposureList;
            }
            for (int i = 0; i < ExposureValueList.Count; i++)
            {
                ExposureValueList[i].Value = CameraParmList[SelectedCameraParmID].ExposureList[i];
            }


        }

        private void LoginInfoChanged(object recipient, LoginInfo message)
        {
            SaveImageCommand?.NotifyCanExecuteChanged();
            AcquisitionImageCommand?.NotifyCanExecuteChanged();
            //ModifyCameraParmCommand?.NotifyCanExecuteChanged();
            SaveCameraParmCommand?.NotifyCanExecuteChanged();
        }
        /// <summary>
        /// 设置视频模式
        /// </summary>
        /// <returns></returns>
        private bool SetVideoMode()
        {
            //因为视频模式的本质也是循环调用ReadHImage（）方法，ReadHImage（）方法内部使用的是软触发模式,所以此处应该要打开触发模式,并设置为软触发源

            // var res2 = GlobalService.CameraList![SelectedCameraParmID].SetTriggerSource(MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_SOFTWARE);
            //if (res2.IsSuccess)
            //{
            //开始采集图像
            Task.Run(() =>
            {
                while (true)
                {
                    if (!isVideMode)
                    {
                        break;
                    }

                    //默认曝光值
                    var exposure = GlobalService.CameraParamList[SelectedCameraParmID].ExposureDefault;
                    if (SelectedExposureIndex > 0)
                    {
                        exposure = GlobalService.CameraParamList[SelectedCameraParmID].ExposureList[SelectedExposureIndex - 1];
                    }
                    var res = GlobalService.Cameras![SelectedCameraParmID].ReadHImageWithExposureTime(exposure);
                    if (res.IsSuccess)
                    {
                        //hWindow.GetPart(out HTuple row1, out HTuple column1, out HTuple row2, out HTuple column2);
                        hWindow.DetachBackgroundFromWindow();
                        hWindow.AttachBackgroundToWindow(res.Content);
                        res.Content.Dispose();
                        //hWindow.DispImage(res.Content1);
                        //hWindow.SetPart(row1,  column1,  row2, column2);
                        // hWindow.SetPartStyle
                        Task.Delay(100).Wait();

                    }
                    else
                    {
                        Task.Delay(100).Wait();
                        MasterUtils.Log.StandardizedLog.Logger.LogError($"{GlobalService.CameraParamList[SelectedCameraParmID].Name}采集图像失败:{res.Message}");
                    }

                }
            });
            return true;
            //}
            //else
            //{
            //    MasterStatus.ShowToastMessage($"{GlobalService.CameraParamList[SelectedCameraParmID].Name}:{res2.Message}");
            //    MasterUtils.Log.StandardizedLog.Logger.LogError($"{GlobalService.CameraParamList[SelectedCameraParmID].Name}:{res2.Message}");
            //    return false;
            //}

        }

        /// <summary>
        /// 设置触发模式(关闭视频模式)
        /// </summary>
        /// <returns></returns>
        private bool SetTriggerMode()
        {
            var res2 = GlobalService.Cameras![SelectedCameraParmID].SetTriggerSource("");
            if (res2.IsSuccess)
            {
                return true;
            }
            else
            {
                MasterStatus.ShowToastMessage($"{GlobalService.CameraParamList[SelectedCameraParmID].Name}:{res2.Message}");
                MasterUtils.Log.StandardizedLog.Logger.LogError($"{GlobalService.CameraParamList[SelectedCameraParmID].Name}:{res2.Message}");
                return false;
            }
        }



        [RelayCommand]
        private void HInitWindow(HSmartWindowControlWPF e)
        {

            hWindow = e.HalconWindow;
            HImage initImage = new HImage();
            initImage.GenImageConst("byte", (int)GlobalService.CameraParamList[SelectedCameraParmID].Width, (int)GlobalService.CameraParamList[SelectedCameraParmID].Height);
            //该算子可以使图像默认居中显示
            e.HalconWindow.SetPart(0, 0, (int)GlobalService.CameraParamList[SelectedCameraParmID].Width - 1, (int)GlobalService.CameraParamList[SelectedCameraParmID].Height - 1);
            e.HalconWindow.DetachBackgroundFromWindow();
            e.HalconWindow.AttachBackgroundToWindow(initImage);
            initImage?.Dispose();

            int width = (int)GlobalService.CameraParamList[SelectedCameraParmID].Width;
            int height = (int)GlobalService.CameraParamList[SelectedCameraParmID].Height;

            HRegion hRegion = new HRegion();//竖向线条
            hRegion.GenRegionLine(0, width / 2, height, width / 2);
            HRegion hRegion2 = new HRegion();//横向线条
            hRegion2.GenRegionLine(height / 2, 0, height / 2, width);
            crossLine = hRegion.ConcatObj(hRegion2);

        }
    }
}
