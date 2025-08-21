using IModule.FDLPT.Common;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    public partial class MoveParameter : ObservableObject
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        private float _ctTime;
        /// <summary>
        /// 转台转动限制
        /// </summary>
        public float CTTime
        {
            get => _ctTime;
            set => SetProperty(ref _ctTime, value);
        }
        private float _turntableActionTime;
        /// <summary>
        /// 转台转动时间
        /// </summary>
        public float TurntableActionTime
        {
            get => _turntableActionTime;
            set => SetProperty(ref _turntableActionTime, value);
        }
        private double _inkReturnSpeedTopLimited;
        /// <summary>
        /// 回墨速度上限
        /// </summary>
        public double InkReturnSpeedTopLimited
        {
            get => _inkReturnSpeedTopLimited;
            set => SetProperty(ref _inkReturnSpeedTopLimited, value);
        }
        private double _printSpeedTopLimited;
        /// <summary>
        /// 印刷速度上限
        /// </summary>
        public double PrintSpeedTopLimited
        {
            get => _printSpeedTopLimited;
            set => SetProperty(ref _printSpeedTopLimited, value);
        }
        private double _printStartPositionTopLimited;
        /// <summary>
        /// 印刷起始位置上限
        /// </summary>
        public double PrintStartPositionTopLimited
        {
            get => _printStartPositionTopLimited;
            set => SetProperty(ref _printStartPositionTopLimited, value);
        }
        private double _printEndPositionTopLimited;
        /// <summary>
        /// 印刷结束位置上限
        /// </summary>
        public double PrintEndPositionTopLimited
        {
            get => _printEndPositionTopLimited;
            set => SetProperty(ref _printEndPositionTopLimited, value);
        }
        private double _printOffsetXBottomLimited;
        /// <summary>
        /// 印刷X偏移下限
        /// </summary>
        public double PrintOffsetXBottomLimited
        {
            get => _printOffsetXBottomLimited;
            set => SetProperty(ref _printOffsetXBottomLimited, value);
        }
        private double _printOffsetXTopLimited;
        /// <summary>
        /// 印刷X偏移上限
        /// </summary>
        public double PrintOffsetXTopLimited
        {
            get => _printOffsetXTopLimited;
            set => SetProperty(ref _printOffsetXTopLimited, value);
        }
        private double _printOffsetYBottomLimited;
        /// <summary>
        /// 印刷Y偏移下限
        /// </summary>
        public double PrintOffsetYBottomLimited
        {
            get => _printOffsetYBottomLimited;
            set => SetProperty(ref _printOffsetYBottomLimited, value);
        }
        private double _printOffsetYTopLimited;
        /// <summary>
        /// 印刷Y偏移上限
        /// </summary>
        public double PrintOffsetYTopLimited
        {
            get => _printOffsetYTopLimited;
            set => SetProperty(ref _printOffsetYTopLimited, value);
        }
        private double _printOffsetTBottomLimited;
        /// <summary>
        /// 印刷T偏移下限
        /// </summary>
        public double PrintOffsetTBottomLimited
        {
            get => _printOffsetTBottomLimited;
            set => SetProperty(ref _printOffsetTBottomLimited, value);
        }
        private double _printOffsetTTopLimited;
        /// <summary>
        /// 印刷T偏移上限
        /// </summary>
        public double PrintOffsetTTopLimited
        {
            get => _printOffsetTTopLimited;
            set => SetProperty(ref _printOffsetTTopLimited, value);
        }
        private short _layoutCamExposureTimeDelay;
        /// <summary>
        /// 轮廓相机曝光时间延迟
        /// </summary>
        public short LayoutCamExposureTimeDelay
        {
            get => _layoutCamExposureTimeDelay;
            set => SetProperty(ref _layoutCamExposureTimeDelay, value);
        }
        private short _markCamExposureTimeDelay;
        /// <summary>
        /// Mark相机曝光时间延迟
        /// </summary>
        public short MarkCamExposureTimeDelay
        {
            get => _markCamExposureTimeDelay;
            set => SetProperty(ref _markCamExposureTimeDelay, value);
        }
        private short _markCamLightOpenDelay;
        /// <summary>
        /// Mark相机光源打开延时
        /// </summary>
        public short MarkCamLightOpenDelay
        {
            get => _markCamLightOpenDelay;
            set => SetProperty(ref _markCamLightOpenDelay, value);
        }
    }
}
