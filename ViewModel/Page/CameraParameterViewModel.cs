using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.Vision;
using Master.Core;
using Master.Core.Camera;
using Master.Core.Module;
using Microsoft.Extensions.Logging;
using System.DirectoryServices.ActiveDirectory;
using System.IO;

namespace IModule.FDLPT.ViewModel.Page
{
    public partial class CameraParameterViewModel : ObservableRecipient
    {
        [ObservableProperty]
        int selectedExposureIndex = 0;

        [ObservableProperty]
        bool canSelectCamera = true;
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();

        /// <summary>
        /// 选中相机的序号
        /// </summary>
        [ObservableProperty]
        int selectedCameraParmID = 0;

        [ObservableProperty]
        List<ValueBox<double>> exposureValueList = new();
        [ObservableProperty]
        List<CameraParam> cameraParamList = SqlSugarHelper.DB.Queryable<CameraParam>().OrderBy(it => it.ParamID).ToList();

        [ObservableProperty]
        bool? isShowCorssLine = false;

        HWindow _hWindow;
        bool _isfirst = true;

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
                        if (SetVideoMode())
                        {
                            SetProperty(ref isVideMode, value);
                            CanSelectCamera = !value;
                        }
                    }
                    else
                    {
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
            IPlatformService.Default.OnLogionChanged -= OnLogionChanged;
            IPlatformService.Default.OnLogionChanged += OnLogionChanged;
            ExposureValueList = _service.CameraParamList[SelectedCameraParmID].ExposureList.Select(i => new ValueBox<double>(i)).ToList();
            IPlatformService.Default.ModuleActionsRegister(2, OnModuleSwitched, null, null);
        }
        public async void OnModuleSwitched(bool isSwitch)
        {
            if (!isSwitch)
            {
                IsVideMode = false;
            }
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
            if (ExposureValueList.Count < _service.CameraParamList[value].ExposureList.Count)
            {
                ExposureValueList = _service.CameraParamList[value].ExposureList.Select(i => new ValueBox<double>(i)).ToList();
            }
            if (ExposureValueList.Count == _service.CameraParamList[value].ExposureList.Count)
            {
                for (int i = 0; i < ExposureValueList.Count; i++)
                {
                    ExposureValueList[i].Value = _service.CameraParamList[value].ExposureList[i];
                }
            }
            _hWindow?.DetachBackgroundFromWindow();

        }



        /// <summary>
        /// 十字辅助线
        /// </summary>
        [ObservableProperty]
        HRegion? displayCrossLine = null;

        bool Caexcute => SaveCameraParmCaexcute;// && !IsVideMode;

        bool SaveCameraParmCaexcute => IPlatformService.Default.CurrentLoginInfo.Role >= Role.Engineer || CommonInfo.Demo;

        [RelayCommand(CanExecute = nameof(SaveCameraParmCaexcute))]
        async Task SaveCameraParm()
        {

            if (_service.MainTaskRunStatus == RunStatus.Run)
            {
                IPlatformService.Default.ShowToastMessage("请先暂停软件");
                return;
            }

            _service.CameraParamList[SelectedCameraParmID].ExposureDefault = CameraParamList[SelectedCameraParmID].ExposureDefault;
            _service.CameraParamList[SelectedCameraParmID].AcquisitionFrameRate = CameraParamList[SelectedCameraParmID].AcquisitionFrameRate;
            _service.CameraParamList[SelectedCameraParmID].AnalogGain = CameraParamList[SelectedCameraParmID].AnalogGain;
            _service.CameraParamList[SelectedCameraParmID].ReverseX = CameraParamList[SelectedCameraParmID].ReverseX;
            _service.CameraParamList[SelectedCameraParmID].ReverseY = CameraParamList[SelectedCameraParmID].ReverseY;
            _service.CameraParamList[SelectedCameraParmID].RotateAngle = CameraParamList[SelectedCameraParmID].RotateAngle;
            _service.CameraParamList[SelectedCameraParmID].TriggerDelay = CameraParamList[SelectedCameraParmID].TriggerDelay;
            _service.CameraParamList[SelectedCameraParmID].Height = CameraParamList[SelectedCameraParmID].Height;
            _service.CameraParamList[SelectedCameraParmID].LineRate = CameraParamList[SelectedCameraParmID].LineRate;
            _service.CameraParamList[SelectedCameraParmID].ExposureList = ExposureValueList.Select(i => i.Value).ToList();
            _service.CameraParamList[SelectedCameraParmID].PreDivider = CameraParamList[SelectedCameraParmID].PreDivider;
            _service.CameraParamList[SelectedCameraParmID].Multiplier = CameraParamList[SelectedCameraParmID].Multiplier;
            _service.CameraParamList[SelectedCameraParmID].PostDivider = CameraParamList[SelectedCameraParmID].PostDivider;

            //更新数据
            await SqlSugarHelper.DB.Storageable(_service.CameraParamList[SelectedCameraParmID]).ExecuteCommandAsync();//新版才支持
            //将参数设置到相机中
            if (_service.Cameras?[SelectedCameraParmID].IsConnected == true)
            {
                var currentCameraParam = _service.CameraParamList[SelectedCameraParmID];
                var cam = _service.Cameras?[SelectedCameraParmID];
                //cam = cam!.SetCameraParm(currentCameraParam);
                cam.SetParameter("Gain", currentCameraParam.AnalogGain);
                cam.SetExposure((float)currentCameraParam.ExposureDefault);
                cam.SetParameter("ReverseX", currentCameraParam.ReverseX);
                cam.SetParameter("ReverseY", currentCameraParam.ReverseY);
            }
            IPlatformService.Default.ShowToastMessage("参数设置成功！");
        }

        [RelayCommand(CanExecute = nameof(Caexcute))]
        void AcquisitionImage(int selctedExposureIndex)
        {
            if (selctedExposureIndex >= 0 && selctedExposureIndex < ExposureValueList.Count + 1)
            {
                var exposureCurrent = -1f;
                var op1 = _service.Cameras![SelectedCameraParmID].GetParameter<float>("ExposureTime");
                if (op1.IsSuccess)
                {
                    exposureCurrent = op1.Content;
                }
                //默认曝光值
                var exposure = _service.CameraParamList[SelectedCameraParmID].ExposureDefault;


                if (selctedExposureIndex > 0)
                {
                    exposure = _service.CameraParamList[SelectedCameraParmID].ExposureList[selctedExposureIndex - 1];

                }
                var res = _service.Cameras![SelectedCameraParmID].GetOneFrameWithExposure((float)exposure);
                if (res.IsSuccess)
                {
                    ShowImage(res.Content1);
                    //DisplayImage = res.Content1;
                }
                else
                {
                    IPlatformService.Default.ShowToastMessage($"{_service.CameraParamList[SelectedCameraParmID].Name}采集图像失败:{res.Message}");
                    LogManager.GetInstance().Log(ELogType.Error, $"{_service.CameraParamList[SelectedCameraParmID].Name}采集图像失败:{res.Message}");
                }
                if (exposureCurrent > -1)
                {
                    _service.Cameras![SelectedCameraParmID].SetExposure(exposureCurrent);//复原曝光值
                }
            }


        }

        [RelayCommand(CanExecute = nameof(Caexcute))]
        async Task SaveImage()
        {
            HImage img;
            try
            {
                if (!Directory.Exists(_service.SystemConfig.ImagePath))
                {
                    Directory.CreateDirectory(_service.SystemConfig.ImagePath);
                }
                img = _hWindow.GetWindowBackgroundImage();
                img.WriteImage("bmp", 0, _service.SystemConfig.ImagePath.Build("/", cameraParamList[SelectedCameraParmID].Name, "_", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff")));
                IPlatformService.Default.ShowAlertMessage("图像保存成功", AlertMessageType.Success);
            }
            catch
            {

                IPlatformService.Default.ShowToastMessage("请先采集图像！");
                return;
            }




            //try
            //{

            //    Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
            //    dlg.Title = "加载本地图像文件";
            //    dlg.DefaultExt = ".png"; // Default file extension
            //    dlg.RestoreDirectory = true;
            //    // Process open file dialog box results
            //    if (dlg.ShowDialog() == true)
            //    {
            //        if (img is not null && img.IsInitialized())
            //        {
            //            await HalconHelper.SaveImageAsync(img, dlg.FileName);
            //            IPlatformService.Default.ShowToastMessage("图像保存成功！");
            //        }
            //        else
            //        {
            //            IPlatformService.Default.ShowToastMessage("图像保存失败,请重新采集！");
            //        }
            //    }
            //}
            //catch (Exception ee)
            //{
            //    IPlatformService.Default.ShowToastMessage($"Error: {ee}");
            //}
        }


        [RelayCommand]
        void ReLoadCameraParam()
        {
            for (int i = 0; i < CameraParamList.Count; i++)
            {
                CameraParamList[i].ExposureDefault = _service.CameraParamList[i].ExposureDefault;
                CameraParamList[i].AcquisitionFrameRate = _service.CameraParamList[i].AcquisitionFrameRate;
                CameraParamList[i].AnalogGain = _service.CameraParamList[i].AnalogGain;
                CameraParamList[i].ReverseX = _service.CameraParamList[i].ReverseX;
                CameraParamList[i].ReverseY = _service.CameraParamList[i].ReverseY;
                CameraParamList[i].RotateAngle = _service.CameraParamList[i].RotateAngle;
                CameraParamList[i].TriggerDelay = _service.CameraParamList[i].TriggerDelay;
                CameraParamList[i].ExposureList = _service.CameraParamList[i].ExposureList;
            }
            for (int i = 0; i < ExposureValueList.Count; i++)
            {
                ExposureValueList[i].Value = CameraParamList[SelectedCameraParmID].ExposureList[i];
            }


        }

        private void OnLogionChanged(IUserInfo message)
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

            // var res2 = _service.CameraList![SelectedCameraParmID].SetTriggerSource(MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_SOFTWARE);
            //if (res2.IsSuccess)
            //{
            //开始采集图像
            Task.Run(() =>
            {
                var exposureCurrent = -1f;
                var op1 = _service.Cameras![SelectedCameraParmID].GetParameter<float>("ExposureTime");
                if (op1.IsSuccess)
                {
                    exposureCurrent = op1.Content;
                }
                while (true)
                {
                    if (!isVideMode)
                    {
                        break;
                    }

                    //默认曝光值
                    var exposure = _service.CameraParamList[SelectedCameraParmID].ExposureDefault;
                    if (SelectedExposureIndex > 0)
                    {
                        exposure = _service.CameraParamList[SelectedCameraParmID].ExposureList[SelectedExposureIndex - 1];
                    }
                    var res = _service.Cameras![SelectedCameraParmID].GetOneFrameWithExposure((float)exposure);
                    if (res.IsSuccess)
                    {
                        //hWindow.GetPart(out HTuple row1, out HTuple column1, out HTuple row2, out HTuple column2);
                        ShowImage(res.Content1);
                        //hWindow.DispImage(res.Content1);
                        //hWindow.SetPart(row1,  column1,  row2, column2);
                        // hWindow.SetPartStyle
                        Task.Delay(100).Wait();

                    }
                    else
                    {
                        Task.Delay(100).Wait();
                        LogManager.GetInstance().Log(ELogType.Error, $"{_service.CameraParamList[SelectedCameraParmID].Name}采集图像失败:{res.Message}");
                    }

                }
                if (exposureCurrent > -1)
                {
                    _service.Cameras![SelectedCameraParmID].SetExposure(exposureCurrent);//复原曝光值
                }
            });
            return true;
            //}
            //else
            //{
            //    IPlatformService.Default.ShowToastMessage($"{_service.CameraParamList[SelectedCameraParmID].Name}:{res2.Message}");
            //    MasterUtils.Log.StandardizedLog.Logger.LogError($"{_service.CameraParamList[SelectedCameraParmID].Name}:{res2.Message}");
            //    return false;
            //}

        }

        public void ShowImage(HImage image)
        {
            _hWindow?.DetachBackgroundFromWindow();
            _hWindow?.AttachBackgroundToWindow(image);
            if (_isfirst)
            {
                _hWindow?.SetPart(0, 0, -2, -2);
                _isfirst = false;
            }
            image.Dispose();
        }

        [RelayCommand]
        private void HInitWindow(HSmartWindowControlWPF e)
        {

            _hWindow = e.HalconWindow;
            HImage initImage = new HImage();
            initImage.GenImageConst("byte", (int)_service.CameraParamList[SelectedCameraParmID].Width, (int)_service.CameraParamList[SelectedCameraParmID].Height);
            //该算子可以使图像默认居中显示
            e.HalconWindow.SetPart(0, 0, (int)_service.CameraParamList[SelectedCameraParmID].Width - 1, (int)_service.CameraParamList[SelectedCameraParmID].Height - 1);
            e.HalconWindow.DetachBackgroundFromWindow();
            e.HalconWindow.AttachBackgroundToWindow(initImage);
            initImage?.Dispose();

            int width = (int)_service.CameraParamList[SelectedCameraParmID].Width;
            int height = (int)_service.CameraParamList[SelectedCameraParmID].Height;

            HRegion hRegion = new HRegion();//竖向线条
            hRegion.GenRegionLine(0, width / 2, height, width / 2);
            HRegion hRegion2 = new HRegion();//横向线条
            hRegion2.GenRegionLine(height / 2, 0, height / 2, width);
            crossLine = hRegion.ConcatObj(hRegion2);

        }
    }
}
