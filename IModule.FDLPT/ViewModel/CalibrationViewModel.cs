using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using Master.Core.Camera;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace IModule.FDLPT.ViewModel
{
    /// <summary>
    /// 标定基类，提供基础的运动控制、图像处理和标定算法接口
    /// </summary>
    public partial class CalibrationViewModel : ObservableRecipient
    {
        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }
    }
}
