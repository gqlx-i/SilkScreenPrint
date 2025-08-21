using HandyControl.Tools.Extension;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using Master.Core.Module;
using SqlSugar;
using SqlSugar.Extensions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace IModule.FDLPT.ViewModel
{
    public partial class PrintParameterViewModel : ObservableRecipient, ILoad
    {
        [ObservableProperty]
        private PrintParamSet _printParamSet;
        [ObservableProperty]
        private float _scraperCylinderCompression;

        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        private IPLCOperation _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();

        public PrintParameterViewModel()
        {
            PrintParamSet = _service.PrintParamSet;
        }

        #region Command Binding
        /// <summary>
        /// 补偿对象改变
        /// </summary>
        /// <param name="param">值:(0-4) 4为印刷头</param>
        [RelayCommand]
        public void OffsetObjSelectChanged(object param)
        {
            if (param is int mode)
            {
                PrintParamSet.SelectedPrintOffset = PrintParamSet.PrintOffsetList.FirstOrDefault(o => o.Mode == mode)!;
            }
        }
        /// <summary>
        /// 单次印刷
        /// </summary>
        [RelayCommand]
        public async Task PrintOnce()
        {
            (await _plc.WriteAsync<bool>(PLCLabel.Print_Issue_SinglePrint, true)).Check("单次印刷");
        }
        /// <summary>
        /// 单次刮
        /// </summary>
        [RelayCommand]
        public async Task ScrapingOnce()
        {
            (await _plc.WriteAsync<bool>(PLCLabel.Print_Issue_SingleSqueegee, true)).Check("单次刮");
        }
        /// <summary>
        /// 墨力提升
        /// </summary>
        [RelayCommand]
        public async Task CompressionCurve()
        {
            Window window = new Window();
            CompressionCurveView view = new CompressionCurveView();
            window.Content = view;
            window.Closing += Window_Closing;
            window.Show();
        }

        private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            if (sender is Window window)
            {
                ((CompressionCurveViewModel)(((UserControl)(window.Content)).DataContext)).Exit();
            }
        }

        /// <summary>
        /// 单次回墨
        /// </summary>
        [RelayCommand]
        public async Task InkReturnOnce()
        {
            (await _plc.WriteAsync<bool>(PLCLabel.Print_Issue_SingleInkReturn, true)).Check("单次回墨");
        }
        /// <summary>
        /// 从PLC中读取参数
        /// </summary>
        [RelayCommand]
        public async Task ReadParamFromPLC()
        {
            try
            {
                (await ((CIP)_plc).ReadStructAsync<PrintParamSet>(PLCLabel.Print_Param_Struct, PrintParamSet)).Check("印刷参数读取");
                //压缩量
                var op = await _plc.ReadAsync<float>(PLCLabel.Print_Status_SqueegeeCompression);
                ScraperCylinderCompression = op.Content;
                //偏移

                //保存参数
                SqlSugarHelper.DB.Storageable<PrintParamSet>(PrintParamSet).ExecuteCommand();
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError("印刷参数读取失败\n" + ex.Message);
            }
        }
        /// <summary>
        /// 写入参数到PLC
        /// </summary>
        [RelayCommand]
        public async Task WriteParamToPLC()
        {
            //压缩量(只读)
            //偏移

            SqlSugarHelper.DB.UpdateNav<PrintParamSet>(PrintParamSet, new UpdateNavRootOptions() { IsInsertRoot = true }).Include<Offset>(o=>o.PrintOffsetList).ExecuteCommand();

            //写入到PLC
            (await ((CIP)_plc).WriteStructAsync<PrintParamSet>(PLCLabel.Print_Param_Struct, PrintParamSet)).Check("印刷参数写入");
        }
        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }

        public async void PreLoad()
        {
            await ReadParamFromPLC();
        }


        #endregion
    }
}
