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
using System.Diagnostics;
using System.IO;
using System.Windows;
using Path = System.IO.Path;

namespace IModule.FDLPT.ViewModel
{
    public partial class MachineTestViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private int _times;
        [ObservableProperty]
        private int _interval;

        [ObservableProperty]
        private int _selectedIndex;

        [ObservableProperty]
        private bool _isNeedTurn;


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
        public async Task StartAsync()
        {
            _cts = new CancellationTokenSource();

            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "精度验证", IsNeedTurn ? "动态" : "静态");
            await Run(path, Times, Interval, IsNeedTurn);
            MessageBox.Show("验证完成");
        }

        public Task Run(string path, int times, int interval, bool isTurn)
        {
            return Task.Run(async () =>
            {
                string locateLabel = "转台.".Build("转台状态.", "终定位完成");
                var turnPos = _motion.GetCurrentPositionAsync((int)EAxisName.Turntable);
                var currentPos = await turnPos;
                if (!currentPos.IsSuccess)
                {
                    MessageBox.Show("获取当前位置失败");
                    return;
                }
                double ori = currentPos.Content;
                double pos = ori;

                int i = 0;
                List<CameraId> camId = [.. CommonInfo.MarkCamIdGroup];
                List<ICamera<HImage>> cams = [];
                List<double> pars = [];
                Dictionary<CameraId, List<HPointRC>> result = [];
                foreach (var id in camId)
                {
                    result[id] = new List<HPointRC>();
                    foreach (var par in _service.CameraParamList)
                    {
                        if (id.ToString() == par.Name)
                        {
                            pars.Add(par.ExposureList[(int)EExposureType.Detect]);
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
                        Parallel.For(0, camId.Count, (k) =>
                        //for (int k = 0; k < camId.Count; k++)
                        {
                            try
                            {
                                Debug.WriteLine(camId + "拍照");
                                var op = cams[k].GetOneFrameWithExposure((float)pars[k]);
                                var mark_op = _vision.GetProductMark(op.Content1, _homeVM.HWindows[camId[k]], new HTuple("multi_circle", camId[k].ToString().ToLower()));
                                if (mark_op.IsSuccess)
                                {
                                    result[camId[k]].Add(mark_op.Content[0]);
                                    Debug.WriteLine(camId + "拍照完成");
                                }
                                else
                                {
                                    op.Content1.WriteImage("bmp", 0, Path.Combine(path, DateTime.Now.ToString("yyyyMMddHHmmss")));
                                    throw new Exception("未识别到Mark");
                                }
                                op.Content1.Dispose();
                                op.Content1 = null;
                            }
                            catch (Exception ex)
                            {
                                LogManager.GetInstance().LogError(ex.Message);
                            }
                        //}
                        });
                        await Task.Delay(interval);
                        Debug.WriteLine("等待" + interval.ToString());

                        if (isTurn)
                        {
                            Debug.WriteLine("开始旋转");
                            await ((MotionController)_motion).RotateTableAsync();

                            Stopwatch sw = new Stopwatch();
                            sw.Start();
                            while (sw.ElapsedMilliseconds < 2000 && !_cts.Token.IsCancellationRequested)
                            {
                                //可用
                                var locate = _plc.ReadAsync<bool>(locateLabel);
                                var newPos = _motion.GetCurrentPositionAsync((int)EAxisName.Turntable);
                                await Task.WhenAll(locate, newPos);
                                await Task.Delay(10);
                                if (Math.Abs((pos + 90) % 360 - newPos.Result.Content) < 0.0001 && locate.Result.Content)
                                {
                                    Debug.WriteLine($"重定位完成:{locate.Result.Content}, 上次角度{pos}, 当前角度{newPos.Result.Content}");
                                    pos = newPos.Result.Content;
                                    sw.Stop();
                                    break;
                                }
                                //待测试
                                //var newPos = await _motion.GetCurrentPositionAsync((int)EAxisName.Turntable);
                                //await Task.Delay(10);
                                //if (Math.Abs((pos + 90) % 360 - newPos.Content) < 0.0001 && CommonData.TurntableStatus.IsEndAlignFinish)
                                //{
                                //    Debug.WriteLine($"重定位完成:{CommonData.TurntableStatus.IsEndAlignFinish}, 上次角度{pos}, 当前角度{newPos.Content}");
                                //    pos = newPos.Content;
                                //    sw.Stop();
                                //    break;
                                //}
                            }
                            await Task.Delay(10);
                            if (sw.IsRunning)
                            {
                                sw.Stop();
                                MessageBox.Show("超时");
                                break;
                            }
                        }
                        await Task.Delay(100);
                        i++;
                    }
                    catch (OperationCanceledException)
                    {
                        MessageBox.Show("流程取消");
                        break;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                        break;
                    }
                }

                foreach (var item in result)
                {
                    string directoryPath = Path.Combine(path, item.Key.ToString());
                    Directory.CreateDirectory(directoryPath);
                    string filePath = Path.Combine(directoryPath, "Result.csv");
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

        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }
    }
}
