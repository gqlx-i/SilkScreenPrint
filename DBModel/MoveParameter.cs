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
    public partial class MoveParameter : ObservableObjectWithLog
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        private double _inProductDistance;
        /// <summary>
        /// 进片距离
        /// </summary>
        [Display (Name = "进片距离")]
        public double InProductDistance
        {
            get => _inProductDistance;
            set => SetProperty(ref _inProductDistance, value);
        }
        private double _inProductSpeed;

        /// <summary>
        /// 进片速度
        /// </summary>
        [Display(Name = "进片速度")]
        public double InProductSpeed
        {
            get => _inProductSpeed;
            set => SetProperty(ref _inProductSpeed, value);
        }
        private double _furnaceDistance;
        /// <summary>
        /// 接炉距离
        /// </summary>
        [Display(Name = "接炉距离")]
        public double FurnaceDistance
        {
            get => _furnaceDistance;
            set => SetProperty(ref _furnaceDistance, value);
        }
        private double _furnaceSpeed;
        /// <summary>
        /// 接炉速度
        /// </summary>
        [Display(Name = "接炉速度")]
        public double FurnaceSpeed
        {
            get => _furnaceSpeed;
            set => SetProperty(ref _furnaceSpeed, value);
        }

        private double _turntableActionTime;
        /// <summary>
        /// 转台转动时间
        /// </summary>
        [Display(Name = "转台转动时间")]
        public double TurntableActionTime
        {
            get => _turntableActionTime;
            set => SetProperty(ref _turntableActionTime, value);
        }
        private double _inkReturnSpeedTopLimited;
        /// <summary>
        /// 回墨速度上限
        /// </summary>
        [Display(Name = "回墨速度上限")]
        public double InkReturnSpeedTopLimited
        {
            get => _inkReturnSpeedTopLimited;
            set => SetProperty(ref _inkReturnSpeedTopLimited, value);
        }
        private double _printSpeedTopLimited;
        /// <summary>
        /// 印刷速度上限
        /// </summary>
        [Display(Name = "印刷速度上限")]
        public double PrintSpeedTopLimited
        {
            get => _printSpeedTopLimited;
            set => SetProperty(ref _printSpeedTopLimited, value);
        }
        private double _printStartPositionTopLimited;
        /// <summary>
        /// 印刷起始位置上限
        /// </summary>
        [Display(Name = "印刷起始位置上限")]
        public double PrintStartPositionTopLimited
        {
            get => _printStartPositionTopLimited;
            set => SetProperty(ref _printStartPositionTopLimited, value);
        }
        private double _printEndPositionTopLimited;
        /// <summary>
        /// 印刷结束位置上限
        /// </summary>
        [Display(Name = "印刷结束位置上限")]
        public double PrintEndPositionTopLimited
        {
            get => _printEndPositionTopLimited;
            set => SetProperty(ref _printEndPositionTopLimited, value);
        }
        private bool _isScraperInkBladePreAction;
        /// <summary>
        /// 刮墨刀预动作
        /// </summary>
        [Display(Name = "刮墨刀预动作")]
        public bool IsScraperInkBladePreAction
        {
            get => _isScraperInkBladePreAction;
            set => SetProperty(ref _isScraperInkBladePreAction, value);
        }
        private double _scraperInkBladeDownPosition;
        /// <summary>
        /// 刮墨刀下刀位置
        /// </summary>
        [Display(Name = "下刀位置")]
        public double ScraperInkBladeDownPosition
        {
            get => _scraperInkBladeDownPosition;
            set => SetProperty(ref _scraperInkBladeDownPosition, value);
        }

        private double _scraperInkBladeUpPosition;
        /// <summary>
        /// 刮墨刀起刀位置
        /// </summary>
        [Display(Name = "起刀位置")]
        public double ScraperInkBladeUpPosition
        {
            get => _scraperInkBladeUpPosition;
            set => SetProperty(ref _scraperInkBladeUpPosition, value);
        }
        private double _scraperForwardACC;
        /// <summary>
        /// 刮刀前进加速度
        /// </summary>
        [Display(Name = "刮刀前进加速度")]
        public double ScraperForwardACC
        {
            get => _scraperForwardACC;
            set => SetProperty(ref _scraperForwardACC, value);
        }

        private double _scraperForwardDEC;
        /// <summary>
        /// 刮刀前进减速度
        /// </summary>
        [Display(Name = "刮刀前进减速度")]
        public double ScraperForwardDEC
        {
            get => _scraperForwardDEC;
            set => SetProperty(ref _scraperForwardDEC, value);
        }
        private double _scraperBackACC;
        /// <summary>
        /// 刮刀返回加速度
        /// </summary>
        [Display(Name = "刮刀返回加速度")]
        public double ScraperBackACC
        {
            get => _scraperBackACC;
            set => SetProperty(ref _scraperBackACC, value);
        }
        private double _scraperBackDEC;
        /// <summary>
        /// 刮刀返回减速度
        /// </summary>
        [Display(Name = "刮刀返回减速度")]
        public double ScraperBackDEC
        {
            get => _scraperBackDEC;
            set => SetProperty(ref _scraperBackDEC, value);
        }
        private double _inkBladeForwardACC;
        /// <summary>
        /// 墨刀前进加速度
        /// </summary>
        [Display(Name = "墨刀前进加速度")]
        public double InkBladeForwardACC
        {
            get => _inkBladeForwardACC;
            set => SetProperty(ref _inkBladeForwardACC, value);
        }
        private double _inkBladeForwardDEC;
        /// <summary>
        /// 墨刀前进减速度
        /// </summary>
        [Display(Name = "墨刀前进减速度")]
        public double InkBladeForwardDEC
        {
            get => _inkBladeForwardDEC;
            set => SetProperty(ref _inkBladeForwardDEC, value);
        }
        private double _inkBladeBackACC;
        /// <summary>
        /// 墨刀返回加速度
        /// </summary>
        [Display(Name = "墨刀返回加速度")]
        public double InkBladeBackACC
        {
            get => _inkBladeBackACC;
            set => SetProperty(ref _inkBladeBackACC, value);
        }
        private double _inkBladeBackDEC;
        /// <summary>
        /// 墨刀返回减速度
        /// </summary>
        [Display(Name = "墨刀返回减速度")]
        public double InkBladeBackDEC
        {
            get => _inkBladeBackDEC;
            set => SetProperty(ref _inkBladeBackDEC, value);
        }
        private double _printHForwardACC;
        /// <summary>
        /// 平移轴前进加速度
        /// </summary>
        [Display(Name = "平移轴前进加速度")]
        public double PrintHForwardACC
        {
            get => _printHForwardACC;
            set => SetProperty(ref _printHForwardACC, value);
        }
        private double _printHForwardDEC;
        /// <summary>
        /// 平移轴前进减速度
        /// </summary>
        [Display(Name = "平移轴前进减速度")]
        public double PrintHForwardDEC
        {
            get => _printHForwardDEC;
            set => SetProperty(ref _printHForwardDEC, value);
        }

        private double _printHBackACC;
        /// <summary>
        /// 平移轴返回加速度
        /// </summary>
        [Display(Name = "平移轴返回加速度")]
        public double PrintHBackACC
        {
            get => _printHBackACC;
            set => SetProperty(ref _printHBackACC, value);
        }
        private double _printHBackDEC;
        /// <summary>
        /// 平移轴返回减速度
        /// </summary>
        [Display(Name = "平移轴返回减速度")]
        public double PrintHBackDEC
        {
            get => _printHBackDEC;
            set => SetProperty(ref _printHBackDEC, value);
        }
        private double _printOffsetXBottomLimited;
        /// <summary>
        /// 印刷X偏移下限
        /// </summary>
        [Display(Name = "印刷X偏移下限")]
        public double PrintOffsetXBottomLimited
        {
            get => _printOffsetXBottomLimited;
            set => SetProperty(ref _printOffsetXBottomLimited, value);
        }
        private double _printOffsetXTopLimited;
        /// <summary>
        /// 印刷X偏移上限
        /// </summary>
        [Display(Name = "印刷X偏移上限")]
        public double PrintOffsetXTopLimited
        {
            get => _printOffsetXTopLimited;
            set => SetProperty(ref _printOffsetXTopLimited, value);
        }
        private double _printOffsetYBottomLimited;
        /// <summary>
        /// 印刷Y偏移下限
        /// </summary>
        [Display(Name = "印刷Y偏移下限")]
        public double PrintOffsetYBottomLimited
        {
            get => _printOffsetYBottomLimited;
            set => SetProperty(ref _printOffsetYBottomLimited, value);
        }
        private double _printOffsetYTopLimited;
        /// <summary>
        /// 印刷Y偏移上限
        /// </summary>
        [Display(Name = "印刷Y偏移上限")]
        public double PrintOffsetYTopLimited
        {
            get => _printOffsetYTopLimited;
            set => SetProperty(ref _printOffsetYTopLimited, value);
        }
        private double _printOffsetTBottomLimited;
        /// <summary>
        /// 印刷T偏移下限
        /// </summary>
        [Display(Name = "印刷T偏移下限")]
        public double PrintOffsetTBottomLimited
        {
            get => _printOffsetTBottomLimited;
            set => SetProperty(ref _printOffsetTBottomLimited, value);
        }
        private double _printOffsetTTopLimited;
        /// <summary>
        /// 印刷T偏移上限
        /// </summary>
        [Display(Name = "印刷T偏移上限")]
        public double PrintOffsetTTopLimited
        {
            get => _printOffsetTTopLimited;
            set => SetProperty(ref _printOffsetTTopLimited, value);
        }
        private bool _isDifferentExposureTimeDelay;
        /// <summary>
        /// 分开曝光启用
        /// </summary>
        [Display(Name = "分开曝光启用")]
        public bool IsDifferentExposureTimeDelay
        {
            get => _isDifferentExposureTimeDelay;
            set => SetProperty(ref _isDifferentExposureTimeDelay, value);
        }
        private double _layoutCamExposureTimeDelay;
        /// <summary>
        /// 轮廓相机曝光时间延迟
        /// </summary>
        [Display(Name = "轮廓相机曝光时间延时")]
        public double LayoutCamExposureTimeDelay
        {
            get => _layoutCamExposureTimeDelay;
            set => SetProperty(ref _layoutCamExposureTimeDelay, value);
        }
        private double _topLightOpenDelay;
        /// <summary>
        /// 上光源打开延迟
        /// </summary>
        [Display(Name = "上光源打开延时")]
        public double TopLightOpenDelay
        {
            get => _topLightOpenDelay;
            set => SetProperty(ref _topLightOpenDelay, value);
        }
        private double _markCamExposureTimeDelay;
        /// <summary>
        /// Mark相机曝光时间延迟
        /// </summary>
        [Display(Name = "Mark相机曝光时间延时")]
        public double MarkCamExposureTimeDelay
        {
            get => _markCamExposureTimeDelay;
            set => SetProperty(ref _markCamExposureTimeDelay, value);
        }
        private bool _isWarnPrintNum;
        /// <summary>
        /// 是否提醒印刷数量
        /// </summary>
        [Display(Name = "印刷数量提醒")]
        public bool IsWarnPrintNum
        {
            get => _isWarnPrintNum;
            set => SetProperty(ref _isWarnPrintNum, value);
        }
        private double _warnPrintNum;
        /// <summary>
        /// 印刷数量提醒阈值
        /// </summary>
        [Display(Name = "提醒阈值(产能)")]
        public double WarnPrintNum
        {
            get => _warnPrintNum;
            set => SetProperty(ref _warnPrintNum, value);
        }
        private bool _isMachineSelfMaintenance;
        /// <summary>
        /// 印刷机自维护
        /// </summary>
        [Display(Name = "印刷机自维护")]
        public bool IsMachineSelfMaintenance
        {
            get => _isMachineSelfMaintenance;
            set => SetProperty(ref _isMachineSelfMaintenance, value);
        }
        private double _machineSelfMaintenancePrintNum;
        /// <summary>
        /// 提醒阈值(产量)
        /// </summary>
        [Display(Name = "提醒阈值(产量)")]
        public double MachineSelfMaintenancePrintNum
        {
            get => _machineSelfMaintenancePrintNum;
            set => SetProperty(ref _machineSelfMaintenancePrintNum, value);
        }
        private double _picker1PickProductPosition;
        /// <summary>
        /// 夹爪1张开位置
        /// </summary>
        [Display(Name = "夹爪1张开位置")]
        public double Picker1PickProductPosition
        {
            get => _picker1PickProductPosition;
            set => SetProperty(ref _picker1PickProductPosition, value);
        }
        private double _picker1PickProductDistance;
        /// <summary>
        /// 夹爪1夹片距离
        /// </summary>
        [Display(Name = "夹爪1夹片距离")]
        public double Picker1PickProductDistance
        {
            get => _picker1PickProductDistance;
            set => SetProperty(ref _picker1PickProductDistance, value);
        }
        private bool _isShowWaferId;
        /// <summary>
        /// 显示WaferId
        /// </summary>
        [Display(Name = "显示WaferId")]
        public bool IsShowWaferId
        {
            get => _isShowWaferId;
            set => SetProperty(ref _isShowWaferId, value);
        }
        private double _turntableInProductDistance;
        /// <summary>
        /// 转台进片距离
        /// </summary>
        [Display(Name = "转台进片距离")]
        public double TurntableInProductDistance
        {
            get => _turntableInProductDistance;
            set => SetProperty(ref _turntableInProductDistance, value);
        }
        private double _tableInProductSpeed;
        /// <summary>
        /// 台面进片速度
        /// </summary>
        [Display(Name = "台面进片速度")]
        public double TableInProductSpeed
        {
            get => _tableInProductSpeed;
            set => SetProperty(ref _tableInProductSpeed, value);
        }
        private bool _isAutoRollPaper;
        /// <summary>
        /// 自动卷纸
        /// </summary>
        [Display(Name = "自动卷纸")]
        public bool IsAutoRollPaper
        {
            get => _isAutoRollPaper;
            set => SetProperty(ref _isAutoRollPaper, value);
        }
        private double _autoRollPaperDistance;
        /// <summary>
        /// 自动卷纸距离
        /// </summary>
        [Display(Name = "自动卷纸距离")]
        public double AutoRollPaperDistance
        {
            get => _autoRollPaperDistance;
            set => SetProperty(ref _autoRollPaperDistance, value);
        }
        private double _autoRollPaperTimes;
        /// <summary>
        /// 自动卷纸次数
        /// </summary>
        [Display(Name = "自动卷纸次数")]
        public double AutoRollPaperTimes
        {
            get => _autoRollPaperTimes;
            set => SetProperty(ref _autoRollPaperTimes, value);
        }
        private double _autoRollPaperInterval;
        /// <summary>
        /// 自动卷纸间隔
        /// </summary>
        [Display(Name = "自动卷纸间隔")]
        public double AutoRollPaperInterval
        {
            get => _autoRollPaperInterval;
            set => SetProperty(ref _autoRollPaperInterval, value);
        }
    }
}
