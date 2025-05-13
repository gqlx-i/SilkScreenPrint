using IModule.FDLPT.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class RunTimeViewModel : ObservableRecipient, IHandle
    {
        [ObservableProperty]
        private List<LabelDataBase> _runTimeList;

        public RunTimeViewModel()
        {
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
            //throw new NotImplementedException();
        }

        public void Unload()
        {
            //throw new NotImplementedException();
        }
    }
}
