using IModule.FDLPT.Common;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using IModule.FDLPT.Vision;
using Master.Core;
using Master.Core.Camera;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.ViewModel.Ribbon
{
    public partial class RibbonViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private bool _isDebug = false;
        [ObservableProperty]
        private bool _isVedioMode = false;

        [ObservableProperty]
        private bool _isCanRun = false;
        [ObservableProperty]
        private bool _isCanPause = true;
        [ObservableProperty]
        private bool _isCanStop = true;

        private MotionController _motion;
        private ProcessController _process;
        private IPLCOperation _plc;
        private GlobalService _service;

        public RibbonViewModel(IMotionController motion, ProcessController process, IPLCOperation plc, GlobalService service)
        {
            _motion = motion as MotionController;
            _process = process;
            _plc = plc;
            _service = service;
            _service.MachineStatusChengd += MachineStatusChengd;
        }

        private void MachineStatusChengd(object? sender, RunStatus e)
        {
            if (e == RunStatus.Run)
            {
                IsCanRun = false;
                IsCanStop = true;
                IsCanPause = true;
            }
            else if (e == RunStatus.Stop)
            {
                IsCanRun = true;
                IsCanStop = false;
                IsCanPause = false;
            }
            else
            {
                IsCanRun = true;
                IsCanStop = true;
                IsCanPause = false;
            }
            //SwitchDebugCommand?.NotifyCanExecuteChanged();
            //ReloadCommand?.NotifyCanExecuteChanged();
            //ProcessTestCommand?.NotifyCanExecuteChanged();
            //ViewTestCommand?.NotifyCanExecuteChanged();
            //TakeImageTestCommand?.NotifyCanExecuteChanged();
            //MarkCamVedioModeCommand?.NotifyCanExecuteChanged();
            //TestCommand?.NotifyCanExecuteChanged();
        }

        [RelayCommand]
        public void Start()
        {
            _process.Start();
        }
        [RelayCommand]
        public void Pause()
        {
            _process.Pause();
        }
        [RelayCommand]
        public void Stop()
        {
            _process.Stop();
        }

        [RelayCommand]
        public void OpenBaseDirectory()
        {
            // 方法1：使用 ProcessStartInfo 设置参数
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = AppDomain.CurrentDomain.BaseDirectory,
                UseShellExecute = true
            };
            Process.Start(startInfo);
        }

        [RelayCommand]
        public void SwitchDebug()
        {
            IsDebug = !IsDebug;
            HDevEngineHelpers.SetDebugMode(IsDebug);
        }

        [RelayCommand]
        public void Reload()
        {
            try
            {
                HDevEngineHelpers.ReloadHalconProceduresAndPrograms(typeof(HalconSourceCode));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        [RelayCommand]
        public async Task ProcessTestAsync()
        {
            //流程测试
            ProcessDataHelper processData = new ProcessDataHelper(5, "A");

            processData.TriggerTable = (await((MotionController)_motion).GetTableIdByWorkPosAsync(WorkPos.Pos1)).Content;
            {
                foreach (var id in CommonInfo.TopCamIdGroup)
                {
                    try
                    {
                        var cam = _service.Cameras.FirstOrDefault(i => i.Name == id.ToString())
                               ?? throw new InvalidOperationException($"未找到相机 {id.ToString()}");
                        //cam.SetTriggerSourceCorrect(Master.Core.Camera.TriggerSource.Software);
                        var camParam = _service.CameraParamList.FirstOrDefault(o => o.Name == cam.Name)
                            ?? throw new InvalidOperationException($"未找到相机参数 {cam.Name}");

                        var exposure = camParam.ExposureList[(int)EExposureType.TeachingCalib];
                        var op = cam.GetOneFrameWithExposure((float)exposure);
                        if (op.IsSuccess)
                        {
                            if (id == CameraId.Check)
                            {
                                processData.TaskDic[id] = _process.LayoutCameraTask(op.Content1, camParam.HWindowHanddle, processData);
                            }
                            else
                            {
                                processData.TaskDic[id] = _process.MarkCameraTask(op.Content1, camParam.HWindowHanddle, id);
                            }
                        }
                        //cam.SetTriggerSourceCorrect(Master.Core.Camera.TriggerSource.Line1);
                    }
                    catch (Exception ex)
                    {
                        LogManager.GetInstance().LogError("相机曝光设置失败");
                    }
                }

                try
                {
                    await Task.WhenAll(processData.TaskDic.Values);

                    await _process.CalculateOffset(processData);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        [RelayCommand]
        public void ViewTest()
        {
            HelperWindowModel.GetInstance().Show<CalibCheckView>();
        } 

        [RelayCommand]
        public void TakeImageTest()
        {
            string path = Path.Combine("D:/标定测试", DateTime.Now.ToString("HH_mm_ss_ffff"));
            List<ICamera<HImage>> cams = new List<ICamera<HImage>>();
            List<float> exposures = new List<float>();
            foreach (var id in CommonInfo.MarkCamIdGroup)
            {
                cams.Add(_service.Cameras.FirstOrDefault(o => o.Name == id.ToString()));
                exposures.Add((float)_service.CameraParamList.FirstOrDefault(o => o.Name == id.ToString()).ExposureList[(int)EExposureType.BorderCalib]);
            }
            Parallel.For(0, cams.Count, (i) =>
            {
                var op = cams[i].GetOneFrameWithExposure(exposures[i]);
                HalconHelper.SaveImageAsync(op.Content1, Path.Combine(path, cams[i].Name));
            });
        }

        [RelayCommand]
        public void MarkCamVedioMode()
        {
            IsVedioMode = !IsVedioMode;
            if (!IsVedioMode)
            {
                return;
            }
            List<ICamera<HImage>> cams = new List<ICamera<HImage>>();
            List<float> exposures = new List<float>();
            List<HWindow> windows = new List<HWindow>();
            foreach (var id in CommonInfo.MarkCamIdGroup)
            {
                cams.Add(_service.Cameras.FirstOrDefault(o => o.Name == id.ToString()));
                exposures.Add((float)_service.CameraParamList.FirstOrDefault(o => o.Name == id.ToString()).ExposureList[(int)EExposureType.TeachingCalib]);
                windows.Add(_service.CameraParamList.FirstOrDefault(o => o.Name == id.ToString()).HWindowHanddle);
            }
            Task.Run(async () =>
            {
                while (IsVedioMode)
                {
                    Parallel.For(0, cams.Count, (i) =>
                    {
                        windows[i].SetWindowParam("flush", "false");
                        windows[i].ClearWindow();
                        var op = cams[i].GetOneFrameWithExposure(exposures[i]);
                        if (op.IsSuccess)
                        {
                            windows[i].DispImage(op.Content1);
                            op.Content1.Dispose();
                        }
                        windows[i].SetWindowParam("flush", "true");
                        windows[i].FlushBuffer();
                    });
                    await Task.Delay(100);
                }
            });
        }

        [RelayCommand]
        public void Test()
        {

        }
    }
}
