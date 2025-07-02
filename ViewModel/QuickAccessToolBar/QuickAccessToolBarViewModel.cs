using HarfBuzzSharp;
using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using Master.Core;
using Master.Core.Module;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using NPOI.XSSF.UserModel;
using System.Threading.Tasks;
using NPOI.SS.Formula.Functions;
using System.Data;
using System.Windows;
using IModule.FDLPT.ViewModel.Page;
using IModule.FDLPT.Vision;
using WindowsFormsApp3;
using IModule.FDLPT.Tool;
using System.Windows.Controls;
using IModule.FDLPT.MotionControl;
using Master.Core.Log;
using IModule.FDLPT.Log;
using LogManager = IModule.FDLPT.Log.LogManager;
using IModule.FDLPT.DBModel;

namespace IModule.FDLPT.ViewModel.QuickAccessToolBar
{
    public partial class QuickAccessToolBarViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private bool _isDebug;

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
                //CameraCalibrationData data = IPlatformService.Default.GetSingleton<GlobalService>().CameraCalibrationData;
                //double[] br = [0, 1, 2, 3];
                //double[] bc = [0, 1, 2, 3];
                //double[] cr = [0.1, 1.1, 2.1, 3.1];
                //double[] cc = [0.1, 1.1, 2.1, 3.1];
                //List<CameraId> ids = new List<CameraId>() { CameraId.Camera1, CameraId.Camera3, CameraId.Camera7, CameraId.Camera9, CameraId.Camera4 };
                //HTupleVector pv = new HTupleVector(1);
                //HTupleVector cv = new HTupleVector(1);
                //int i = 0;
                //foreach (var item in ids)
                //{
                //    var pose = data.CamToTableCalibration[TableId.A].CameraExtrinsicDatas.FirstOrDefault(o => o.CameraId == item).HPose;
                //    pv[i].T = pose; 
                //    var cam = data.IntrinsicDatas[item].HCamParam;
                //    cv[i].T = cam;
                //    i++;
                //}
                //var center = data.CamToRotateCalibration.CenterPoint;
                //var hommat2D = data.CamToTableCalibration[TableId.A].HResult;
                //var res = IPlatformService.Default.GetSingleton<VisionHelper>().CalOffsetAngle(br, bc, cr, cc, cv, pv, center, hommat2D);
                //if (res.IsSuccess == false)
                //{
                //    MessageBox.Show(res.Message);
                //}
                //MessageBox.Show(res.Message);

                //HelperWindowModel.GetInstance().Show<TestView>("12", ECustomWindowSize.L);
                //HelperWindowModel.GetInstance().Show<PLCDataInteractionView>();

                var plc = IPlatformService.Default.GetSingleton<IPLCOperation, CIP>();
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

                var x = await plc.ReadStructAsync<Axis>("Axis[0].状态", new Axis());
                var x1 = await plc.WriteStructAsync<PrintParamSet>("印刷.参数", new PrintParamSet());

                //sw.Restart();
                //Debug.WriteLine(op.IsFailure);
                //Stopwatch sw = new Stopwatch();
                //HImage image = new HImage(@"C:\Users\Lenovo\Desktop\69eaa03f5aca8b02468c40debb43c02.jpg");
                //sw.Start();
                //HOperatorSet.RotateImage(image, out HObject imageRotate, 90, "constant");
                //image = new HImage(imageRotate);
                //sw.Stop();
                //HWindow window = IPlatformService.Default.GetSingleton<HomeViewModel>().HWindows[CameraId.Camera5];
                //window.AttachBackgroundToWindow(image);
                //window.SetPart(0, 0, -2, -2);
                //Debug.WriteLine(sw.ElapsedMilliseconds);
                //HalconSourceCode.get_calib_mark(image, window, out HTuple x, out HTuple y);
            }
            catch (Exception ex)
            {

            }
            //var x = ((EIP)IPlatformService.Default.GetSingleton<IPLCOperation>()).ReadStruct("application__GVL10__STTest");
            //double[] y = ((LabelData<double[]>)x.Content[3]).Data;
            //HelperWindowModel.GetInstance().Show<BenchmarkTeachingView>("ass", ECustomWindowSize.L);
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

            }
        }
    }
}
