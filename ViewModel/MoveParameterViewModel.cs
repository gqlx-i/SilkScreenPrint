using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Timer = System.Timers.Timer;

namespace IModule.FDLPT.ViewModel
{
    public partial class MoveParameterViewModel : ObservableRecipient, ILoad
    {
        [ObservableProperty]
        private MoveParameter _moveParameter;
        private IPLCOperation _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();

        [ObservableProperty]
        private List<LabelData<List<LabelData<bool>>>> _axisPositions;
        [ObservableProperty]
        private LabelData<bool> _selectedAxisPosition;
        Timer _timer;
        public void PreLoad()
        {
            try
            {
                _timer.Start();
                var tag = new PlcTag();
                var data = _plc.Read<float>(tag.TT, 10).GetValue();
                if (data != null)
                {
                    MoveParameter.InProductDistance = data[0];
                    MoveParameter.InProductSpeed = data[1];
                    MoveParameter.FurnaceDistance = data[2];
                    MoveParameter.FurnaceSpeed = data[3];
                    MoveParameter.TurntableActionTime = data[4];
                    MoveParameter.InkReturnSpeedTopLimited = data[5];
                    MoveParameter.PrintSpeedTopLimited = data[6];
                    MoveParameter.PrintStartPositionTopLimited = data[7];
                    MoveParameter.PrintEndPositionTopLimited = data[8];
                    MoveParameter.IsScraperInkBladePreAction = data[9] != 0;
                    MoveParameter.ScraperInkBladeDownPosition = data[10];
                    MoveParameter.ScraperInkBladeUpPosition = data[11];
                    MoveParameter.ScraperForwardACC = data[12];
                    MoveParameter.ScraperForwardDEC = data[13];
                    MoveParameter.ScraperBackACC = data[14];
                    MoveParameter.ScraperBackDEC = data[15];
                    MoveParameter.InkBladeForwardACC = data[16];
                    MoveParameter.InkBladeForwardDEC = data[17];
                    MoveParameter.InkBladeBackACC = data[18];
                    MoveParameter.InkBladeBackDEC = data[19];
                    MoveParameter.PrintHForwardACC = data[20];
                    MoveParameter.PrintHForwardDEC = data[21];
                    MoveParameter.PrintHBackACC = data[22];
                    MoveParameter.PrintHBackDEC = data[23];
                    MoveParameter.PrintOffsetXBottomLimited = data[24];
                    MoveParameter.PrintOffsetXTopLimited = data[25];
                    MoveParameter.PrintOffsetYBottomLimited = data[26];
                    MoveParameter.PrintOffsetYTopLimited = data[27];
                    MoveParameter.PrintOffsetTBottomLimited = data[28];
                    MoveParameter.PrintOffsetTTopLimited = data[29];
                    MoveParameter.IsDifferentExposureTimeDelay = data[30] != 0;
                    MoveParameter.LayoutCamExposureTimeDelay = data[31];
                    MoveParameter.TopLightOpenDelay = data[32];
                    MoveParameter.MarkCamExposureTimeDelay = data[33];
                    MoveParameter.IsWarnPrintNum = data[34] != 0;
                    MoveParameter.WarnPrintNum = data[35];
                    MoveParameter.IsMachineSelfMaintenance = data[36] != 0;
                    MoveParameter.MachineSelfMaintenancePrintNum = data[37];
                    //MoveParameter. = data[38];  //多余变量
                    MoveParameter.Picker1PickProductPosition = data[39];
                    MoveParameter.Picker1PickProductDistance = data[40];
                    MoveParameter.IsShowWaferId = data[41] != 0;
                    MoveParameter.TurntableInProductDistance = data[42];
                    MoveParameter.TableInProductSpeed = data[43];
                    MoveParameter.IsAutoRollPaper = data[44] != 0;
                    MoveParameter.AutoRollPaperDistance = data[45];
                    MoveParameter.AutoRollPaperTimes = data[46];
                    MoveParameter.AutoRollPaperInterval = data[47];
                }
            }
            catch (Exception ex)
            {

            }
        }

        public MoveParameterViewModel()
        {
            _timer = new Timer();
            _timer.Interval = CommonInfo.RefreshInterval;
            _timer.Elapsed += _timer_Elapsed;

            MoveParameter = SqlSugarHelper.DB.Queryable<MoveParameter>().Single() ?? new MoveParameter();

            AxisPositions = new List<LabelData<List<LabelData<bool>>>>();
            foreach (var property in typeof(PositionStatus).GetProperties())
            {
                // 获取 DisplayAttribute
                var displayAttr = property.GetCustomAttribute<DisplayAttribute>();
                if (displayAttr != null)
                {
                    string groupName = displayAttr.GroupName;

                    // 查找是否有 AxisPosition 的 Label 与 DisplayName 匹配
                    var positionGroup = AxisPositions.FirstOrDefault(o => o.Label == groupName);
                    if (positionGroup == null)
                    {
                        positionGroup = new LabelData<List<LabelData<bool>>>(groupName, new List<LabelData<bool>>());
                        AxisPositions.Add(positionGroup);
                    }
                    
                    string description = displayAttr.Description;
                    positionGroup.Data.Add(new LabelData<bool>(description, false)
                    {
                        Address = PLCLabel.BuildLabel(PLCLabel.Position_Issue_Struct, ".", groupName, ".", description)
                    });
                }
            }
        }

        private async void _timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                //Stopwatch sw = Stopwatch.StartNew();
                var op = await ((CIP)_plc).ReadStructAsync<PositionStatus>(PLCLabel.Position_Status_Struct);
                if (!op.IsSuccess)
                {
                    return;
                }
                //Debug.WriteLine(sw.ElapsedMilliseconds);
                //sw.Restart();
                int i = 0;
                var status = typeof(PositionStatus).GetProperties()
                            .Where(o=>o.Name != "ReadCount")
                            .Select(o => (bool)o.GetValue(op.Content)).ToArray();
                foreach (var group in AxisPositions)
                {
                    foreach (var pos in group.Data)
                    {
                        pos.Data = status[i++];
                    }
                }
                //Debug.WriteLine("反射：" + sw.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {

            }
        }

        [RelayCommand]
        public void MoveToPosition()
        {
            Debug.WriteLine(SelectedAxisPosition.Label);
        }

        /// <summary>
        /// 保存参数
        /// </summary>
        [RelayCommand]
        public void SaveParam()
        {
            //保存到本地
            SqlSugarHelper.DB.Storageable<MoveParameter>(MoveParameter).ExecuteCommand();

            //写入PLC
            var tag = new PlcTag();
            var datas = new float[tag.ElemenCount];
            datas[0] = (float)MoveParameter.InProductDistance;
            datas[1] = (float)MoveParameter.InProductSpeed;
            datas[2] = (float)MoveParameter.FurnaceDistance;
            datas[3] = (float)MoveParameter.FurnaceSpeed;
            datas[4] = (float)MoveParameter.TurntableActionTime;
            datas[5] = (float)MoveParameter.InkReturnSpeedTopLimited;
            datas[6] = (float)MoveParameter.PrintSpeedTopLimited;
            datas[7] = (float)MoveParameter.PrintStartPositionTopLimited;
            datas[8] = (float)MoveParameter.PrintEndPositionTopLimited;
            datas[9] = MoveParameter.IsScraperInkBladePreAction ? 1 : 0;
            datas[10] = (float)MoveParameter.ScraperInkBladeDownPosition;
            datas[11] = (float)MoveParameter.ScraperInkBladeUpPosition;
            datas[12] = (float)MoveParameter.ScraperForwardACC;
            datas[13] = (float)MoveParameter.ScraperForwardDEC;
            datas[14] = (float)MoveParameter.ScraperBackACC;
            datas[15] = (float)MoveParameter.ScraperBackDEC;
            datas[16] = (float)MoveParameter.InkBladeForwardACC;
            datas[17] = (float)MoveParameter.InkBladeForwardDEC;
            datas[18] = (float)MoveParameter.InkBladeBackACC;
            datas[19] = (float)MoveParameter.InkBladeBackDEC;
            datas[20] = (float)MoveParameter.PrintHForwardACC;
            datas[21] = (float)MoveParameter.PrintHForwardDEC;
            datas[22] = (float)MoveParameter.PrintHBackACC;
            datas[23] = (float)MoveParameter.PrintHBackDEC;
            datas[24] = (float)MoveParameter.PrintOffsetXBottomLimited;
            datas[25] = (float)MoveParameter.PrintOffsetXTopLimited;
            datas[26] = (float)MoveParameter.PrintOffsetYBottomLimited;
            datas[27] = (float)MoveParameter.PrintOffsetYTopLimited;
            datas[28] = (float)MoveParameter.PrintOffsetTBottomLimited;
            datas[29] = (float)MoveParameter.PrintOffsetTTopLimited;
            datas[30] = MoveParameter.IsDifferentExposureTimeDelay ? 1 : 0;
            datas[31] = (float)MoveParameter.LayoutCamExposureTimeDelay;
            datas[32] = (float)MoveParameter.TopLightOpenDelay;
            datas[33] = (float)MoveParameter.MarkCamExposureTimeDelay;
            datas[34] = MoveParameter.IsWarnPrintNum ? 1 : 0;
            datas[35] = (float)MoveParameter.WarnPrintNum;
            datas[36] = MoveParameter.IsMachineSelfMaintenance ? 1 : 0;
            datas[37] = (float)MoveParameter.MachineSelfMaintenancePrintNum;
            //data[38] = (float)MoveParameter.;  //多余变量
            datas[39] = (float)MoveParameter.Picker1PickProductPosition;
            datas[40] = (float)MoveParameter.Picker1PickProductDistance;
            datas[41] = MoveParameter.IsShowWaferId ? 1 : 0;
            datas[42] = (float)MoveParameter.TurntableInProductDistance;
            datas[43] = (float)MoveParameter.TableInProductSpeed;
            datas[44] = MoveParameter.IsAutoRollPaper ? 1 : 0;
            datas[45] = (float)MoveParameter.AutoRollPaperDistance;
            datas[46] = (float)MoveParameter.AutoRollPaperTimes;
            datas[47] = (float)MoveParameter.AutoRollPaperInterval;
            _plc.Write<float>(tag.TT, datas).Check("运动参数");
        }
        /// <summary>
        /// 退出
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            _timer.Stop();
            HelperWindowModel.GetInstance().HideWindow();
        }
    }
}
