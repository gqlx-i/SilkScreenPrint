using IModule.FDLPT.Common;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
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
        private HomeViewModel _homeVM = IPlatformService.Default.GetSingleton<HomeViewModel>();.

        public MachineTestViewModel()
        {
            _cts = new CancellationTokenSource();
        }

        [RelayCommand]
        public void Start()
        {
            //静态
            if (_selectedIndex2 == 0)
            {
                Task.Run(async () =>
                {
                    string path = "D:/精度验证";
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
                    while (i < StaticTimes)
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
                                        op.Content1.WriteImage("bmp", 0, Path.Combine("D:/精度验证", DateTime.Now.ToString("yyyyMMddHHmmss")));
                                    }
                                    op.Content1.Dispose();
                                    op.Content1 = null;
                                }
                                catch (Exception ex)
                                {
                                    LogManager.GetInstance().LogError(ex.Message);
                                }
                            });
                            await Task.Delay(StaticInterval);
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
                                writer.WriteLine($"{line.Row},{line.Column}");
                            }
                        }
                    }
                });
            }
            //动态
            else
            {

            }
        }

        [RelayCommand]
        public void Stop()
        {
            _cts.Cancel();
            _cts = new CancellationTokenSource();
        }
    }
}
