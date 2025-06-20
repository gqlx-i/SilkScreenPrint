using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.ViewModel
{
    public partial class PrintParameterViewModel : ObservableRecipient, ILoad
    {
        [ObservableProperty]
        private PrintParamSet _printParamSet;
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        private OPC _plc = IPlatformService.Default.GetSingleton<OPC>();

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
        public void PrintOnce()
        {
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[8].TT, true).Check("单次印刷");
        }
        /// <summary>
        /// 单次刮
        /// </summary>
        [RelayCommand]
        public void ScrapingOnce()
        {
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[9].TT, true).Check("单次刮");
        }
        /// <summary>
        /// 墨力提升
        /// </summary>
        [RelayCommand]
        public void ImproveInkPower()
        {
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[10].TT, true).Check("墨力提升");
        }
        /// <summary>
        /// 单次回墨
        /// </summary>
        [RelayCommand]
        public void InkReturnOnce()
        {
            var tag = _plc.GetTagInfoByGroup("Operation").FirstOrDefault();
            _plc.Write<bool>(tag.Members[11].TT, true).Check("单次回墨");
        }
        /// <summary>
        /// 从PLC中读取参数
        /// </summary>
        [RelayCommand]
        public void ReadParamFromPLC()
        {
            var tag = _plc.GetTagInfoByGroup("Print").FirstOrDefault();
            var datas = ((OPC)_plc).ReadArray<float>(tag.TT).GetValue();
            if (datas != null)
            {
                PrintParamSet.PrintPressure = datas[0];
                PrintParamSet.PrintSpeed = datas[1];
                PrintParamSet.ScraperTopHeight = datas[2];
                PrintParamSet.ScraperBottomHeight = datas[3];
                PrintParamSet.ScraperHeightOffset = datas[4];
                PrintParamSet.ScraperPrintDelay = datas[5];
                PrintParamSet.StartPrintPos = datas[6];
                PrintParamSet.EndPrintPos = datas[7];
                PrintParamSet.InkReturnSpeed = datas[8];
                PrintParamSet.InkBladeTopHeight = datas[9];
                PrintParamSet.InkBladeBottomHeight = datas[10];
                PrintParamSet.InkBladeHeightOffset = datas[11];
                PrintParamSet.InkBladeReturnDelay = datas[12];
                PrintParamSet.PrintHeightOffset = datas[13];
                PrintParamSet.SilkPrintHeight_A = datas[14];
                PrintParamSet.SilkPrintHeight_B = datas[15];
                PrintParamSet.SilkPrintHeight_C = datas[16];
                PrintParamSet.SilkPrintHeight_D = datas[17];
                PrintParamSet.SilkImageDetectionHeight = datas[18];
                PrintParamSet.SilkReadyHeight = datas[19];
                PrintParamSet.SilkHeightDetectPos = datas[20];
                PrintParamSet.ReplaceScraperPos = datas[21];
                PrintParamSet.ReplaceInkBladePos = datas[22];
                PrintParamSet.TableZeroHeight = datas[23];
                PrintParamSet.PrintLiftHeight = datas[24];
                //0-3:A-B  4:印刷头
                PrintParamSet.PrintOffsetList[0].X = datas[25];
                PrintParamSet.PrintOffsetList[0].Y = datas[26];
                PrintParamSet.PrintOffsetList[0].T = datas[27];
                PrintParamSet.PrintOffsetList[1].X = datas[28];
                PrintParamSet.PrintOffsetList[1].Y = datas[29];
                PrintParamSet.PrintOffsetList[1].T = datas[30];
                PrintParamSet.PrintOffsetList[2].X = datas[31];
                PrintParamSet.PrintOffsetList[2].Y = datas[32];
                PrintParamSet.PrintOffsetList[2].T = datas[33];
                PrintParamSet.PrintOffsetList[3].X = datas[34];
                PrintParamSet.PrintOffsetList[3].Y = datas[35];
                PrintParamSet.PrintOffsetList[3].T = datas[36];
                PrintParamSet.PrintOffsetList[4].X = datas[37];
                PrintParamSet.PrintOffsetList[4].Y = datas[38];
                PrintParamSet.PrintOffsetList[4].T = datas[39];
                PrintParamSet.ScraperCylinderCompression = datas[40];
                PrintParamSet.ReplaceInkBladeScraperPos = datas[41];
            }
        }
        /// <summary>
        /// 写入参数到PLC
        /// </summary>
        [RelayCommand]
        public void WriteParamToPLC()
        {
            //保存参数
            SqlSugarHelper.DB.Storageable<PrintParamSet>(PrintParamSet).ExecuteCommand();

            //写入到PLC
            var tag = _plc.GetTagInfoByGroup("Print").FirstOrDefault();
            float[] datas = new float[tag.ElemenCount];
            datas[0] = (float)PrintParamSet.PrintPressure;
            datas[1] = (float)PrintParamSet.PrintSpeed;
            datas[2] = (float)PrintParamSet.ScraperTopHeight;
            datas[3] = (float)PrintParamSet.ScraperBottomHeight;
            datas[4] = (float)PrintParamSet.ScraperHeightOffset;
            datas[5] = (float)PrintParamSet.ScraperPrintDelay;
            datas[6] = (float)PrintParamSet.StartPrintPos;
            datas[7] = (float)PrintParamSet.EndPrintPos;
            datas[8] = (float)PrintParamSet.InkReturnSpeed;
            datas[9] = (float)PrintParamSet.InkBladeTopHeight;
            datas[10] = (float)PrintParamSet.InkBladeBottomHeight;
            datas[11] = (float)PrintParamSet.InkBladeHeightOffset;
            datas[12] = (float)PrintParamSet.InkBladeReturnDelay;
            datas[13] = (float)PrintParamSet.PrintHeightOffset;
            datas[14] = (float)PrintParamSet.SilkPrintHeight_A;
            datas[15] = (float)PrintParamSet.SilkPrintHeight_B;
            datas[16] = (float)PrintParamSet.SilkPrintHeight_C;
            datas[17] = (float)PrintParamSet.SilkPrintHeight_D;
            datas[18] = (float)PrintParamSet.SilkImageDetectionHeight;
            datas[19] = (float)PrintParamSet.SilkReadyHeight;
            datas[20] = (float)PrintParamSet.SilkHeightDetectPos;
            datas[21] = (float)PrintParamSet.ReplaceScraperPos;
            datas[22] = (float)PrintParamSet.ReplaceInkBladePos;
            datas[23] = (float)PrintParamSet.TableZeroHeight;
            datas[24] = (float)PrintParamSet.PrintLiftHeight;
            datas[25] = (float)PrintParamSet.PrintOffsetList[0].X;
            datas[26] = (float)PrintParamSet.PrintOffsetList[0].Y;
            datas[27] = (float)PrintParamSet.PrintOffsetList[0].T;
            datas[28] = (float)PrintParamSet.PrintOffsetList[1].X;
            datas[29] = (float)PrintParamSet.PrintOffsetList[1].Y;
            datas[30] = (float)PrintParamSet.PrintOffsetList[1].T;
            datas[31] = (float)PrintParamSet.PrintOffsetList[2].X;
            datas[32] = (float)PrintParamSet.PrintOffsetList[2].Y;
            datas[33] = (float)PrintParamSet.PrintOffsetList[2].T;
            datas[34] = (float)PrintParamSet.PrintOffsetList[3].X;
            datas[35] = (float)PrintParamSet.PrintOffsetList[3].Y;
            datas[36] = (float)PrintParamSet.PrintOffsetList[3].T;
            datas[37] = (float)PrintParamSet.PrintOffsetList[4].X;
            datas[38] = (float)PrintParamSet.PrintOffsetList[4].Y;
            datas[39] = (float)PrintParamSet.PrintOffsetList[4].T;
            datas[40] = (float)PrintParamSet.ScraperCylinderCompression;
            datas[41] = (float)PrintParamSet.ReplaceInkBladeScraperPos;
            ((OPC)_plc).WriteArray<float>(tag.TT, datas).Check("印刷参数");
        }
        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }

        public void PreLoad()
        {
            ReadParamFromPLC();
        }


        #endregion
    }
}
