using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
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
using System.Windows;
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
        public async void PreLoad()
        {
            await ReadParamFromPLC();
            _timer.Start();
        }

        public async Task ReadParamFromPLC()
        {
            try
            {
                var objTask = ((CIP)_plc).ReadStructAsync<CorrectionParam>(PLCLabel.Correction_Param_Struct);
                var ctTimeLimitTask = _plc.ReadAsync<float>(PLCLabel.Turntable_Param_CTLimitTime);
                var turnTimeTask = _plc.ReadAsync<float>(PLCLabel.Turntable_Param_MotionTime);

                await Task.WhenAll(objTask, ctTimeLimitTask, turnTimeTask);

                objTask.Result.Check("运动参数读取");
                ctTimeLimitTask.Result.Check("转动限制读取");
                turnTimeTask.Result.Check("转动时间读取");
                MoveParameter.CTTime = ctTimeLimitTask.Result.Content;
                MoveParameter.TurntableActionTime = turnTimeTask.Result.Content;
                MoveParameter.LayoutCamExposureTimeDelay = objTask.Result.Content.LayoutCamExposureTimeDelay;
                MoveParameter.MarkCamExposureTimeDelay = objTask.Result.Content.MarkCamExposureTimeDelay;
                MoveParameter.MarkCamLightOpenDelay = objTask.Result.Content.MarkCamLightOpenDelay;

                await SqlSugarHelper.DB.Storageable<MoveParameter>(MoveParameter).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public MoveParameterViewModel()
        {
            _timer = new Timer();
            _timer.Interval = CommonInfo.RefreshInterval;
            _timer.Elapsed += _timer_Elapsed;

            MoveParameter = SqlSugarHelper.DB.Queryable<MoveParameter>().Single() ?? new MoveParameter();

            //点位运动初始化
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
                //读取轴点位结构体
                var op = await ((CIP)_plc).ReadStructAsync<PositionStatus>(PLCLabel.Position_Status_Struct);
                if (!op.IsSuccess)
                {
                    return;
                }
                //Debug.WriteLine(sw.ElapsedMilliseconds);
                //sw.Restart();

                //解析并刷新界面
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
                LogManager.GetInstance().LogError($"读取轴点位失败\n{ex.Message}");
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
        public async Task SaveParam()
        {
            //保存到本地
            SqlSugarHelper.DB.Storageable<MoveParameter>(MoveParameter).ExecuteCommand();

            //改变流程中偏移量check上下限
            ProcessDataHelper.OffsetBottomLimit.X = MoveParameter.PrintOffsetXBottomLimited;
            ProcessDataHelper.OffsetBottomLimit.Y = MoveParameter.PrintOffsetYBottomLimited;
            ProcessDataHelper.OffsetBottomLimit.R = MoveParameter.PrintOffsetTBottomLimited;
            ProcessDataHelper.OffsetTopLimit.X = MoveParameter.PrintOffsetXTopLimited;
            ProcessDataHelper.OffsetTopLimit.Y = MoveParameter.PrintOffsetYTopLimited;
            ProcessDataHelper.OffsetTopLimit.R = MoveParameter.PrintOffsetTTopLimited;

            CorrectionParam obj = new CorrectionParam()
            {
                MarkCamExposureTimeDelay = MoveParameter.MarkCamExposureTimeDelay,
                MarkCamLightOpenDelay = MoveParameter.MarkCamLightOpenDelay,
                LayoutCamExposureTimeDelay = MoveParameter.LayoutCamExposureTimeDelay
            };
            var objTask = ((CIP)_plc).WriteStructAsync<CorrectionParam>(PLCLabel.Correction_Param_Struct, obj);
            var ctTimeLimitTask = _plc.WriteAsync<float>(PLCLabel.Turntable_Param_CTLimitTime, MoveParameter.CTTime);
            var turnTimeTask = _plc.WriteAsync<float>(PLCLabel.Turntable_Param_MotionTime, MoveParameter.TurntableActionTime);

            await Task.WhenAll(objTask, ctTimeLimitTask, turnTimeTask);
            objTask.Result.Check("运动参数写入");
            ctTimeLimitTask.Result.Check("转动限制写入");
            turnTimeTask.Result.Check("转动时间写入");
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
