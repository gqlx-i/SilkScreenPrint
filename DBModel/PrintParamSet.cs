using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using OpenTK.Graphics.OpenGL;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    [SugarTable(TableName = nameof(PrintParamSet))]
    public partial class PrintParamSet : ObservableObjectWithLog
    {
        [SugarColumn(IsPrimaryKey = true)]
        /// <summary>
        /// 印刷头标识
        /// </summary>
        public TableSide Side { get; set; }

        private double _printPressure;
        /// <summary>
        /// 印刷压力
        /// </summary>
        [Display(Name = "印刷压力")]
        public double PrintPressure
        {
            get => _printPressure;
            set => SetProperty(ref _printPressure, value);
        }

        private double _printSpeed;
        /// <summary>
        /// 印刷速度
        /// </summary>
        [Display(Name = "印刷速度")]
        public double PrintSpeed
        {
            get => _printSpeed;
            set => SetProperty (ref _printSpeed, value);
        }

        private double _scraperTopHeight;
        /// <summary>
        /// 刮刀高度（在上面的时候） 单位：mm
        /// </summary>
        [Display(Name = "刮刀高度（在上面的时候）")]
        public double ScraperTopHeight
        {
            get => _scraperTopHeight;
            set => SetProperty(ref _scraperTopHeight, value);
        }

        private double _scraperBottomHeight;
        /// <summary>
        /// 刮刀高度（在下面的时候） 单位：mm
        /// </summary>
        [Display(Name = "刮刀高度（在下面的时候）")]
        public double ScraperBottomHeight
        {
            get => _scraperBottomHeight;
            set => SetProperty(ref _scraperBottomHeight, value);
        }

        private double _scraperHeightOffset;
        /// <summary>
        /// 刮刀高度偏移
        /// </summary>
        [Display(Name = "刮刀高度偏移")]
        public double ScraperHeightOffset
        {
            get => _scraperHeightOffset;
            set => SetProperty(ref _scraperHeightOffset, value);
        }

        private double _scraperPrintDelay;
        /// <summary>
        /// 刮刀印刷延迟
        /// </summary>
        [Display(Name = "刮刀印刷延迟")]
        public double ScraperPrintDelay
        {
            get => _scraperPrintDelay;
            set => SetProperty(ref _scraperPrintDelay, value);
        }

        private double _startPrintPos;
        /// <summary>
        /// 印刷起始位置
        /// </summary>
        [Display(Name = "印刷起始位置")]
        public double StartPrintPos
        {
            get => _startPrintPos;
            set => SetProperty(ref _startPrintPos, value);
        }

        private double _endPrintPos;
        /// <summary>
        /// 印刷结束位置
        /// </summary>
        [Display(Name = "印刷结束位置")]
        public double EndPrintPos
        {
            get => _endPrintPos;
            set => SetProperty(ref _endPrintPos, value);
        }

        private double _inkReturnSpeed;
        /// <summary>
        /// 回墨速度
        /// </summary>
        [Display(Name = "回墨速度")]
        public double InkReturnSpeed
        {
            get => _inkReturnSpeed;
            set => SetProperty(ref _inkReturnSpeed, value);
        }

        private double _inkBladeTopHeight;
        /// <summary>
        /// 墨刀高度（在上面的时候） 单位：mm
        /// </summary>
        [Display(Name = "墨刀高度（在上面的时候）")]
        public double InkBladeTopHeight
        {
            get => _inkBladeTopHeight;
            set => SetProperty(ref _inkBladeTopHeight, value);
        }

        private double _inkBladeBottomHeight;
        /// <summary>
        /// 墨刀高度（在下面的时候） 单位：mm
        /// </summary>
        [Display(Name = "墨刀高度（在下面的时候）")]
        public double InkBladeBottomHeight
        {
            get => _inkBladeBottomHeight;
            set => SetProperty(ref _inkBladeBottomHeight, value);
        }

        private double _inkBladeHeightOffset;
        /// <summary>
        /// 墨刀高度偏移
        /// </summary>
        [Display(Name = "墨刀高度偏移")]
        public double InkBladeHeightOffset
        {
            get => _inkBladeHeightOffset;
            set => SetProperty(ref _inkBladeHeightOffset, value);
        }

        private double _inkBladeReturnDelay;
        /// <summary>
        /// 墨刀回墨延迟
        /// </summary>
        [Display(Name = "墨刀回墨延迟")]
        public double InkBladeReturnDelay
        {
            get => _inkBladeReturnDelay;
            set => SetProperty(ref _inkBladeReturnDelay, value);
        }

        private double _printHeightOffset;
        /// <summary>
        /// 印刷高度偏移
        /// </summary>
        [Display(Name = "印刷高度偏移")]
        public double PrintHeightOffset
        {
            get => _printHeightOffset;
            set => SetProperty(ref _printHeightOffset, value);
        }

        private double _silkPrintHeight_A;
        /// <summary>
        /// 丝网印刷高度A
        /// </summary>
        [Display(Name = "丝网印刷高度A")]
        public double SilkPrintHeight_A
        {
            get => _silkPrintHeight_A;
            set => SetProperty(ref _silkPrintHeight_A, value);
        }
        private double _silkPrintHeight_B;
        /// <summary>
        /// 丝网印刷高度B
        /// </summary>
        [Display(Name = "丝网印刷高度B")]
        public double SilkPrintHeight_B
        {
            get => _silkPrintHeight_B;
            set => SetProperty(ref _silkPrintHeight_B, value);
        }
        private double _silkPrintHeight_C;
        /// <summary>
        /// 丝网印刷高度C
        /// </summary>
        [Display(Name = "丝网印刷高度C")]
        public double SilkPrintHeight_C
        {
            get => _silkPrintHeight_C;
            set => SetProperty(ref _silkPrintHeight_C, value);
        }
        private double _silkPrintHeight_D;
        /// <summary>
        /// 丝网印刷高度D
        /// </summary>
        [Display(Name = "丝网印刷高度D")]
        public double SilkPrintHeight_D
        {
            get => _silkPrintHeight_D;
            set => SetProperty(ref _silkPrintHeight_D, value);
        }

        private double _silkImageDetectionHeight;
        /// <summary>
        /// 丝网图像检测高度
        /// </summary>
        [Display(Name = "丝网图像检测高度")]
        public double SilkImageDetectionHeight
        {
            get => _silkImageDetectionHeight;
            set => SetProperty(ref _silkImageDetectionHeight, value);
        }

        private double _silkReadyHeight;
        /// <summary>
        /// 丝网待机高度
        /// </summary>
        [Display(Name = "丝网待机高度")]
        public double SilkReadyHeight
        {
            get => _silkReadyHeight;
            set => SetProperty(ref _silkReadyHeight, value);
        }

        private double _silkHeightDetectPos;
        /// <summary>
        /// 丝网测高高度
        /// </summary>
        [Display(Name = "丝网测高高度")]
        public double SilkHeightDetectPos
        {
            get => _silkHeightDetectPos;
            set => SetProperty(ref _silkHeightDetectPos, value);
        }

        private double _replaceScraperPos;
        /// <summary>
        /// 更换刮刀位置
        /// </summary>
        [Display(Name = "更换刮刀位置")]
        public double ReplaceScraperPos
        {
            get => _replaceScraperPos;
            set => SetProperty(ref _replaceScraperPos, value);
        }

        private double _replaceInkBladePos;
        /// <summary>
        /// 更换墨刀位置
        /// </summary>
        [Display(Name = "更换墨刀位置")]
        public double ReplaceInkBladePos
        {
            get => _replaceInkBladePos;
            set => SetProperty(ref _replaceInkBladePos, value);
        }

        private double _tableZeroHeight;
        /// <summary>
        /// 台面零点高度
        /// </summary>
        [Display(Name = "台面零点高度")]
        public double TableZeroHeight
        {
            get => _tableZeroHeight;
            set => SetProperty(ref _tableZeroHeight, value);
        }

        private double _printLiftHeight;
        /// <summary>
        /// 台面升降高度
        /// </summary>
        [Display(Name = "台面升降高度")]
        public double PrintLiftHeight
        {
            get => _printLiftHeight;
            set => SetProperty(ref _printLiftHeight, value);
        }


        private double _scraperCylinderCompression;
        /// <summary>
        /// 刮刀气缸压缩量
        /// </summary>
        [Display(Name = "刮刀气缸压缩量")]
        public double ScraperCylinderCompression
        {
            get => _scraperCylinderCompression;
            set => SetProperty(ref _scraperCylinderCompression, value);
        }

        private double _replaceInkBladeScraperPos;
        /// <summary>
        /// 平移轴更换刮刀墨刀位置
        /// </summary>
        [Display(Name = "平移轴更换刮刀墨刀位置")]
        public double ReplaceInkBladeScraperPos
        {
            get => _replaceInkBladeScraperPos;
            set => SetProperty(ref _replaceInkBladeScraperPos, value);
        }

        private List<Offset> _printOffsetList;
        /// <summary>
        /// 印刷偏移
        /// </summary>
        [Navigate(NavigateType.OneToMany, nameof(Offset.Side))]
        [Display(Name = "印刷偏移集合")]
        public List<Offset> PrintOffsetList
        {
            get => _printOffsetList;
            set => SetProperty(ref _printOffsetList, value);
        }

        private Offset _selectedPrintOffset;
        /// <summary>
        /// 选中的补偿对象
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        [Display(Name = "选中对象的印刷偏移补偿值")]
        public Offset SelectedPrintOffset
        {
            get => _selectedPrintOffset;
            set => SetProperty(ref _selectedPrintOffset, value);
        }
    }
}
