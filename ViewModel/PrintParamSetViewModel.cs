using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.PLC;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class PrintParamSetViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private PrintParamSet _printParamSet; 
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        private IPLC _plc = IPlatformService.Default.GetSingleton<IPLC>();
        public PrintParamSetViewModel()
        {
            PrintParamSet = _service.PrintParamSet;
        }

        /// <summary>
        /// 保存参数
        /// </summary>
        [RelayCommand]
        public void SaveParam()
        {
            //保存到数据库
            SqlSugarHelper.DB.Updateable<PrintParamSet>(PrintParamSet).ExecuteCommand();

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
            ((OPC)_plc).WriteArray<float>(tag.TT, datas).Check("印刷参数");
        }

        /// <summary>
        /// 退出
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }
    }
}
