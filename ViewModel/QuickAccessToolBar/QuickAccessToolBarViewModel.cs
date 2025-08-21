using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.MotionControl;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using IModule.FDLPT.ViewModel.Page;
using Master.Core;
using Master.Core.Extensions;
using Master.Core.Module;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Timers;
using Timer = System.Timers.Timer;

namespace IModule.FDLPT.ViewModel.QuickAccessToolBar
{
    public partial class QuickAccessToolBarViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private float _xValue;
        [ObservableProperty]
        private float _yValue;
        [ObservableProperty]
        private float _tValue;

        private Timer _timer;
        private IMotionController _motion;
        public QuickAccessToolBarViewModel()
        {
            _motion = IPlatformService.Default.GetSingleton<IMotionController>();
            _timer = new Timer();
            _timer.Interval = CommonInfo.RefreshInterval * 5;
            _timer.Elapsed += _timer_Elapsed;
            _timer.Start();
        }

        private async void _timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                List<Task<OperateResult<float>>> tasks = [];
                tasks.Add(_motion.GetCurrentPositionAsync((int)EAxisName.PrintX));
                tasks.Add(_motion.GetCurrentPositionAsync((int)EAxisName.PrintY));
                tasks.Add(_motion.GetCurrentPositionAsync((int)EAxisName.PrintT));

                await Task.WhenAll(tasks);

                XValue = tasks[0].Result.Content;
                YValue = tasks[1].Result.Content;
                TValue = tasks[2].Result.Content;
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError("获取轴当前位置失败");
            }
        }

        [RelayCommand]
        public void OpenLogWindow()
        {
            HelperWindowModel.GetInstance().Show<LogView>();
        }

        [RelayCommand]
        public void OpenAlarmWindow()
        {
            HelperWindowModel.GetInstance().Show<AlarmView>();
        }

        [RelayCommand]
        private async void Test()
        {
            try
            {
                HTuple x = new HTuple();
                HTuple y = new HTuple();
                //示教测试
                var service = IPlatformService.Default.GetSingleton<GlobalService>();
                
                var cameraToAxisPose = service.CameraCalibrationData.CameraToAxisPose;
                HOperatorSet.PoseToHomMat3d(cameraToAxisPose, out var cameraHaxis);
                HOperatorSet.HomMat3dInvert(cameraHaxis, out var axisHcamera);

                foreach (var item in Enum.GetValues<TableId>())
                {
                    //var marks = service.CameraCalibrationData.TableBenchmarkTeachingData[item].BenchmarkTeachingDatas.Select(o => o.MultiCornerBorderMark).ToList();
                    var cameraToCalibPose = service.CameraCalibrationData.CamToTableCalibration[item].CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == CameraId.Bottom).HPose;

                    HOperatorSet.PoseToHomMat3d(cameraToCalibPose, out var cameraHcalib);
                    var wxB = service.CameraCalibrationData.TableBenchmarkTeachingData[item].BenchmarkTeachingDatas.Select(o => ((double)o.MultiCornerBorderMark.X) / 1000).ToArray();
                    var wyB = service.CameraCalibrationData.TableBenchmarkTeachingData[item].BenchmarkTeachingDatas.Select(o => (double)o.MultiCornerBorderMark.Y / 1000).ToArray();
                    HOperatorSet.AffineTransPoint3d(cameraHcalib, wxB, wyB, new HTuple(0.0, 0, 0, 0), out var qx, out var qy, out var qz);
                    HOperatorSet.AffineTransPoint3d(axisHcamera, qx, qy, qz, out var qx1, out var qy1, out var qz1);
                    var concat = qx1.TupleConcat(qy1, qz1)*1000;
                    ;
                    //HOperatorSet.AffineTransPoint2d(service.CameraCalibrationData.CamToTableCalibration[item].HResult, marks.Select(o => (double)o.X).ToArray(), marks.Select(o => (double)o.Y).ToArray(), out var qx, out var qy);
                    //x.Append(qx);
                    //y.Append(qy);

                    //HOperatorSet.HomMat2dInvert(service.CameraCalibrationData.CamToTableCalibration[item].HResult, out var homMat2DInvert);
                    //HOperatorSet.AffineTransPoint2d(homMat2DInvert, qx, qy, out var qxB, out var qyB);
                    //var wxB = service.CameraCalibrationData.TableBenchmarkTeachingData[item].BenchmarkTeachingDatas.Select(o => (double)o.MultiCornerBorderMark.X).ToArray();
                    //var wyB = service.CameraCalibrationData.TableBenchmarkTeachingData[item].BenchmarkTeachingDatas.Select(o => (double)o.MultiCornerBorderMark.Y).ToArray();
                    //var diffx = new HTuple(wxB) - qxB;
                    //var diffy = new HTuple(wyB) - qyB;
                }

                

                //曝光测试
                //foreach (var id in CommonInfo.TopCamIdGroup)
                //{
                //    try
                //    {
                //        var cam = _service.Cameras.FirstOrDefault(i => i.Name == id.ToString())
                //               ?? throw new InvalidOperationException($"未找到相机 {id.ToString()}");
                //        var camParam = _service.CameraParamList.FirstOrDefault(o => o.Name == cam.Name)
                //            ?? throw new InvalidOperationException($"未找到相机参数 {cam.Name}");

                //        var exposure = camParam.ExposureList[(int)EExposureType.Detect];
                //        //cam.SetExposure(((float)exposure));
                //        await Task.Delay(300);
                //        Debug.WriteLine(cam.GetParameter<float>("ExposureTime").Content);
                //    }
                //    catch (Exception ex)
                //    {
                //        LogManager.GetInstance().LogError("相机曝光设置失败");
                //    }
                //}

                //var plc = IPlatformService.Default.GetSingleton<IPLCOperation, CIP>();
                //var motion = IPlatformService.Default.GetSingleton<IMotionController, MotionController>();
                //var op = await motion.GetTableIdByWorkPosAsync(WorkPos.Pos1);
                //Debug.WriteLine(op.IsSuccess + "\t" + op.Content.ToString());
                //var win = IPlatformService.Default.GetSingleton<HomeViewModel>().HWindows[CameraId.Camera5];
                //var image = win.DumpWindowImage();
                //var cam = IPlatformService.Default.GetSingleton<GlobalService>().Cameras.FirstOrDefault(o => o.Name == CameraId.Camera5.GetDescription());
                ////var image = new HImage("D:\\程序\\MasterPublish\\Debug\\net8.0-windows7.0\\Calibration\\BaseTeachImageSource\\D\\Check\\2025_07_16_19_03_10.bmp");
                //var p = IPlatformService.Default.GetSingleton<ProcessController>().ProcessImageAsync(image, win, CameraId.Camera5);

                //var param = IPlatformService.Default.GetSingleton<GlobalService>().CameraCalibrationData.CamToTableCalibration[TableId.D].CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == CameraId.Camera4).CalibrationPoints;

                //param.se
                //foreach (var item in param)
                //{
                //    item.PointXY = CommonInfo.WorldPoint[CameraId.Camera4].
                //}
                //外参保存
                //var x = IPlatformService.Default.GetSingleton<GlobalService>().CameraCalibrationData.CamToTableCalibration[TableId.D].CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == CameraId.Bottom).HPose;
                //HOperatorSet.WritePose(x, "D:\\hpc\\SilkScreenPrint\\text.pos");

                //结构体读取测试
                //test obj = new test()
                //{
                //    InDis = [1, 2, 3, 4],
                //    StopDis = [5, 6, 7, 8],
                //    InV = 9f,
                //    InAcc = 10f,
                //    InDec = 11f,
                //    OutV = 12f,
                //    OutAcc = 13f,
                //    OutDec = 14f,
                //    Break = [15, 16, 17, 18],
                //    Threshold = [19, 20, 21, 22],
                //    BD = 23,
                //    SD = 24,
                //    Photo = [25, 26, 27, 28],
                //    APaper = 29f
                //};

                //Stopwatch sw = Stopwatch.StartNew();
                //var op = await plc.ReadStructAsync<test>("转台.台面参数");
                //Debug.WriteLine(sw.ElapsedMilliseconds);
                //sw.Restart();
                //var op1 = await plc.ReadAsync<float>("转台.台面参数.进片减速度");
                //Debug.WriteLine(sw.ElapsedMilliseconds);
                //sw.Restart();
                //var op2 = await plc.WriteAsync<float>("转台.台面参数.进片减速度", 123);
                //Debug.WriteLine(sw.ElapsedMilliseconds);
                //sw.Restart();
                //var op3 = await plc.WriteStructAsync<test>("转台.台面参数", obj);
                //Debug.WriteLine(sw.ElapsedMilliseconds);

                //动画测试
                //for (int i = 0; i < 20; i++)
                //{
                //    plc.Write(PLCLabel.GetTableLabel("进片位置", (TableId)(i % 4)), true);
                //    plc.Write(PLCLabel.GetTableLabel("进片位置", (TableId)((i + 1) % 4)), false);
                //    plc.Write(PLCLabel.GetTableLabel("进片位置", (TableId)((i + 2) % 4)), false);
                //    plc.Write(PLCLabel.GetTableLabel("进片位置", (TableId)((i + 3) % 4)), false);
                //    await Task.Delay(1000);
                //}

                //界面显示测试
                //HelperWindowModel.GetInstance().Show<CalibCheckView>();

                //报警读取测试
                //Stopwatch sw = Stopwatch.StartNew();
                //var a1 = await plc.ReadAsync<bool>("出片.报警.xBit", 64);
                //sw.Stop();
                //Debug.Write(sw.ElapsedMilliseconds + "\t" + a1.Content + "\n");
                //sw.Restart();
                //var a2 = await plc.ReadAsync<long>("出片.报警.lwWORD");
                //sw.Stop();
                //Debug.Write(sw.ElapsedMilliseconds + "\t" + a2.Content + "\n");

                //图像旋转测试
                //sw.Restart();
                //Debug.WriteLine(op.IsFailure);
                //Stopwatch sw = new Stopwatch();
                //HImage image = new HImage(@"C:\Users\Lenovo\Desktop\69eaa03f5aca8b02468c40debb43c02.jpg");
                //sw.Start();
                //HOperatorSet.RotateImage(image, out HObject imageRotate, 90, "constant");
                //image = new HImage(imageRotate);
                //sw.Stop();
                //HWindow window = IPlatformService.Default.GetSingleton<HomeViewModel>().HWindows[CameraId.Check];
                //window.AttachBackgroundToWindow(image);
                //window.SetPart(0, 0, -2, -2);
                //Debug.WriteLine(sw.ElapsedMilliseconds);
                //HalconSourceCode.get_calib_mark(image, window, out HTuple x, out HTuple y);
            }
            catch (Exception ex)
            {

            }
        }
    }
}
