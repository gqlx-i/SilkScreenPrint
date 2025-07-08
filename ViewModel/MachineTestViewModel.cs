using IModule.FDLPT.Common;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.PLC;
using IModule.FDLPT.ViewModel.Page;
using IModule.FDLPT.Vision;
using Master.Core.Camera;
using Master.Core.Extensions;
using Master.Core.Module;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace IModule.FDLPT.ViewModel
{
    public partial class MachineTestViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private int _staticTimes;
        [ObservableProperty]
        private int _staticInterval;

        [ObservableProperty]
        private int _dynamicTimes;
        [ObservableProperty]
        private int _dynamicInterval;

        [ObservableProperty]
        private int _selectedIndex1;
        [ObservableProperty]
        private int _selectedIndex2;


        private CancellationTokenSource _cts;
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        private VisionHelper _vision = IPlatformService.Default.GetSingleton<VisionHelper>();
        private HomeViewModel _homeVM = IPlatformService.Default.GetSingleton<HomeViewModel>();
        private IPLCOperation _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
        private IMotionController _motion = IPlatformService.Default.GetSingleton<IMotionController>();

        public MachineTestViewModel()
        {
            _cts = new CancellationTokenSource();
        }

        [RelayCommand]
        public void Start()
        {
            _cts = new CancellationTokenSource();

            //静态
            if (_selectedIndex2 == 0)
            {
                Run("D:/精度验证/静态", StaticTimes, StaticInterval , false);
            }
            //动态
            else
            {
                Run("D:/精度验证/动态", DynamicTimes, DynamicInterval, true);
            }
        }

        public void Run(string path, int times, int interval, bool isTurn)
        {
            Task.Run(async () =>
            {
                string locateLabel = "转台.".Build("转台状态.", "终定位完成");
                var turnPos = _motion.GetCurrentPositionAsync((int)EAxisName.Turntable);
                var currentPos = await turnPos;
                if (!currentPos.IsSuccess)
                {
                    MessageBox.Show("获取当前位置失败");
                }
                double ori = currentPos.Content;
                double pos = ori;

                int i = 0;
                List<CameraId> camId = [CameraId.Camera1, CameraId.Camera3, CameraId.Camera7, CameraId.Camera9];
                List<ICamera<HImage>> cams = new List<ICamera<HImage>>();
                List<double> pars = new List<double>();
                Dictionary<CameraId, List<HPointRC>> result = new();
                foreach (var id in camId)
                {
                    result[id] = new List<HPointRC>();
                    foreach (var par in _service.CameraParamList)
                    {
                        if (id.GetDescription() == par.Name)
                        {
                            pars.Add(par.ExposureDefault);
                        }
                    }
                    foreach (var cam in _service.Cameras)
                    {
                        if ((int)cam.Tag == (int)id)
                        {
                            cams.Add(cam);
                        }
                    }
                }
                while (i < times)
                {
                    try
                    {
                        _cts.Token.ThrowIfCancellationRequested();
                        Parallel.For(0, camId.Count, (i) =>
                        {
                            try
                            {
                                var op = cams[i].GetOneFrameWithExposure((float)pars[i]);
                                var mark_op = _vision.GetProductMark(op.Content1, _homeVM.HWindows[camId[i]]);
                                if (mark_op.IsSuccess)
                                {
                                    result[camId[i]].Add(mark_op.Content);
                                }
                                else
                                {
                                    op.Content1.WriteImage("bmp", 0, Path.Combine(path, DateTime.Now.ToString("yyyyMMddHHmmss")));
                                }
                                op.Content1.Dispose();
                                op.Content1 = null;
                            }
                            catch (Exception ex)
                            {
                                LogManager.GetInstance().LogError(ex.Message);
                            }
                        });
                        if (isTurn)
                        {
                            var turn_op = ((MotionController)_motion).RotateTableAsync();

                            Stopwatch sw = new Stopwatch();
                            sw.Start();
                            while (sw.ElapsedMilliseconds < 2000 && !_cts.Token.IsCancellationRequested)
                            {
                                var locate = _plc.ReadAsync<bool>(locateLabel);
                                var newPos = _motion.GetCurrentPositionAsync((int)EAxisName.Turntable);
                                await Task.WhenAll(locate, newPos);
                                if (Math.Abs((pos + 90) % 360 - newPos.Result.Content) < 0.0001 && locate.Result.Content)
                                {
                                    pos = newPos.Result.Content;
                                    sw.Stop();
                                    break;
                                }
                                await Task.Delay(10);
                            }
                            await Task.Delay(10);
                            if (sw.IsRunning)
                            {
                                sw.Stop();
                                MessageBox.Show("超时");
                                break;
                            }
                        }

                        await Task.Delay(interval);
                        i++;
                    }
                    catch (OperationCanceledException)
                    {
                        Debug.WriteLine("流程取消");
                        break;
                    }
                }

                foreach (var item in result)
                {
                    string directoryPath = Path.Combine(path, item.Key.GetDescription());
                    string filePath = Path.Combine(directoryPath, "Result.csv");
                    Directory.CreateDirectory(directoryPath);
                    using (StreamWriter writer = new StreamWriter(filePath))
                    {
                        foreach (var line in item.Value)
                        {
                            // 使用逗号分隔各项数据
                            if (isTurn)
                            {
                                writer.WriteLine($"{line.Row},{line.Column}, {ori}");
                                ori = (ori + 90) % 360;
                            }
                            else
                            {
                                writer.WriteLine($"{line.Row},{line.Column}");
                            }
                        }
                    }
                }
            });
        }

        [RelayCommand]
        public void Stop()
        {
            _cts.Cancel();
        }
    }
}
