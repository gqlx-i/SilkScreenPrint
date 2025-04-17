using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using MasterConnect;
using MvCamCtrl.NET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IModule.FDLPT.Camera
{
    /// <summary>
    /// 相机接口
    /// </summary>
    public interface ICamera : IDisposable
    {
        /// <summary>
        /// 相机参数
        /// </summary>
        CameraParam CameraParam { get; }

        /// <summary>
        /// 相机是否连接
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// 相机是否正在采集
        /// </summary>
        bool IsGrabbing { get; }

        /// <summary>
        /// 相机状态改变事件
        /// </summary>
        event Action<string, MachineConnectStatus> CameraStatusChanged;

        /// <summary>
        /// 打开相机
        /// </summary>
        OperateResult Open();

        /// <summary>
        /// 关闭相机
        /// </summary>
        void Close();

        /// <summary>
        /// 枚举所有相机列表
        /// </summary>
        /// <returns></returns>
        OperateResult<List<CCameraInfo>> SearchDevices();

        /// <summary>
        /// 设置CCameraInfo相机信息类型
        /// </summary>
        /// <param name="camera">CCameraInfo</param>
        /// <returns></returns>
        ICamera AddCCameraInfo(CCameraInfo camera);

        /// <summary>
        /// 设置相参数
        /// </summary>
        /// <param name="cameraparm">相机参数</param>
        /// <returns></returns>
        ICamera SetCameraParm(CameraParam cameraparm);

        /// <summary>
        /// 开始采集
        /// </summary>
        OperateResult StartGrabbing();

        /// <summary>
        /// 停止采集
        /// </summary>
        OperateResult StopGrabbing();

        /// <summary>
        /// 采集一帧图像
        /// </summary>
        OperateResult<HImage, int> CaptureImage(CancellationToken token = default);

        /// <summary>
        /// 使用指定曝光值采集图像
        /// </summary>
        OperateResult<HImage, int> CaptureImageWithExposure(float exposure, CancellationToken token = default);

        /// <summary>
        /// 设置曝光时间
        /// </summary>
        OperateResult SetExposure(float exposure);

        /// <summary>
        /// 获取当前曝光值
        /// </summary>
        OperateResult<float> GetExposure();

        /// <summary>
        /// 设置增益
        /// </summary>
        OperateResult SetGain(float gain);

        /// <summary>
        /// 获取当前增益值
        /// </summary>
        OperateResult<float> GetGain();

        /// <summary>
        /// 设置帧率
        /// </summary>
        OperateResult SetFrameRate(float frameRate);

        /// <summary>
        /// 获取帧率
        /// </summary>
        OperateResult<float> GetFrameRate();

        /// <summary>
        /// 设置触发模式
        /// </summary>
        OperateResult SetTriggerMode(bool enable);

        /// <summary>
        /// 设置ROI
        /// </summary>
        OperateResult SetROI(uint offsetX, uint offsetY, uint width, uint height);

        /// <summary>
        /// 设置图像水平翻转
        /// </summary>
        OperateResult SetReverseX(bool enable);

        /// <summary>
        /// 设置图像垂直翻转
        /// </summary>
        OperateResult SetReverseY(bool enable);
    }
}
