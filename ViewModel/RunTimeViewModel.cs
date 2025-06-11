using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Timer = System.Timers.Timer;

namespace IModule.FDLPT.ViewModel
{
    public partial class RunTimeViewModel : ObservableRecipient, IHandle
    {
        [ObservableProperty]
        private List<LabelDataBase> _runTimeList;

        private OPC _plc;
        Timer _timer;

        public RunTimeViewModel()
        {
            _plc = IPlatformService.Default.GetSingleton<OPC>();
            _timer = new Timer();
            _timer.Elapsed += _timer_Elapsed;
            _timer.Interval = 1000 * 1;
            RunTimeList = new List<LabelDataBase>();
            RunTimeList.Add(new LabelData<double>() { Label = "CTTime", Description = "CT时间" });
            RunTimeList.Add(new LabelData<double>() { Label = "TurntableInProductTime", Description = "转台进片时间" });
            RunTimeList.Add(new LabelData<double>() { Label = "TurntableOutProductTime", Description = "转台出片时间" });
            RunTimeList.Add(new LabelData<double>() { Label = "TurntableActionTime", Description = "转台转动时间" });
            RunTimeList.Add(new LabelData<double>() { Label = "CameraReverseTime", Description = "相机反转时间" });
            RunTimeList.Add(new LabelData<double>() { Label = "PrintTime", Description = "印刷时间" });
            RunTimeList.Add(new LabelData<double>() { Label = "ReciveImageTime", Description = "接收图像时间" });
            RunTimeList.Add(new LabelData<double>() { Label = "ImageHandleTime", Description = "图像计算总时间" });
            RunTimeList.Add(new LabelData<double>() { Label = "NgCheckTime", Description = "裂片检测时间" });
            RunTimeList.Add(new LabelData<double>() { Label = "ProduceLocationTime", Description = "硅片对准时间" });
        }

        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }

        public void Load()
        {
            _timer.Start();
        }

        private void _timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            //刷新参数
            try
            {
                var tag = _plc.GetTagInfoByGroup("Display").FirstOrDefault();
                float[] datas = ((OPC)_plc).ReadArray<float>(tag.TT).GetValue();
                if (datas == null)
                {
                    return;
                }
                ((LabelData<double>)RunTimeList[0]).Data = datas[19]; // CT时间
                ((LabelData<double>)RunTimeList[1]).Data = datas[25]; // 转台进片时间
                ((LabelData<double>)RunTimeList[2]).Data = datas[26]; // 转台出片时间
                ((LabelData<double>)RunTimeList[3]).Data = datas[27]; // 转台转动时间
                ((LabelData<double>)RunTimeList[4]).Data = 0;         // 相机反转时间
                ((LabelData<double>)RunTimeList[5]).Data = datas[23]; // 印刷时间
                ((LabelData<double>)RunTimeList[6]).Data = 0;         // 接收图像时间
                ((LabelData<double>)RunTimeList[7]).Data = 0;         // 图像计算总时间
                ((LabelData<double>)RunTimeList[8]).Data = 0;         // 裂片检测时间
                ((LabelData<double>)RunTimeList[9]).Data = 0;         // 硅片对准时间
            }
            catch (Exception ex)
            {
                IPlatformService.Default.ShowToastMessage(ex.Message);
            }
        }

        public void Unload()
        {
            _timer.Stop();
        }
    }
}
