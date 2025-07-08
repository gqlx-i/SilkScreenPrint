using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.ProtocolHub;
using Master.ProtocolHub.Core;
using OpenTK.Graphics.OpenGL;
using Org.BouncyCastle.Asn1.X509.Qualified;
using Org.BouncyCastle.Utilities;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    [SugarTable(TableName = nameof(PrintParamSet))]
    public partial class PrintParamSet : ObservableObjectWithLog, IDataTransfer
    {
        [SugarColumn(IsPrimaryKey = true)]
        /// <summary>
        /// 印刷头标识
        /// </summary>
        public TableSide Side { get; set; }

        private short _printPressure;
        /// <summary>
        /// 印刷压力
        /// </summary>
        [Display(Name = "印刷压力")]
        public short PrintPressure
        {
            get => _printPressure;
            set => SetProperty(ref _printPressure, value);
        }

        private float _printHeightOffset;
        /// <summary>
        /// 印刷高度偏移
        /// </summary>
        [Display(Name = "印刷高度偏移")]
        public float PrintHeightOffset
        {
            get => _printHeightOffset;
            set => SetProperty(ref _printHeightOffset, value);
        }

        private float _silkPrintHeight_A;
        /// <summary>
        /// 丝网印刷高度A
        /// </summary>
        [Display(Name = "丝网印刷高度A")]
        public float SilkPrintHeight_A
        {
            get => _silkPrintHeight_A;
            set => SetProperty(ref _silkPrintHeight_A, value);
        }
        private float _silkPrintHeight_B;
        /// <summary>
        /// 丝网印刷高度B
        /// </summary>
        [Display(Name = "丝网印刷高度B")]
        public float SilkPrintHeight_B
        {
            get => _silkPrintHeight_B;
            set => SetProperty(ref _silkPrintHeight_B, value);
        }
        private float _silkPrintHeight_C;
        /// <summary>
        /// 丝网印刷高度C
        /// </summary>
        [Display(Name = "丝网印刷高度C")]
        public float SilkPrintHeight_C
        {
            get => _silkPrintHeight_C;
            set => SetProperty(ref _silkPrintHeight_C, value);
        }
        private float _silkPrintHeight_D;
        /// <summary>
        /// 丝网印刷高度D
        /// </summary>
        [Display(Name = "丝网印刷高度D")]
        public float SilkPrintHeight_D
        {
            get => _silkPrintHeight_D;
            set => SetProperty(ref _silkPrintHeight_D, value);
        }
        private float _silkCalibHeight;
        /// <summary>
        /// 丝网标定高度
        /// </summary>
        [Display(Name = "丝网标定高度")]
        public float SilkCalibHeight
        {
            get => _silkCalibHeight;
            set => SetProperty(ref _silkCalibHeight, value);
        }
        private float _silkReadyHeight;
        /// <summary>
        /// 丝网待机高度
        /// </summary>
        [Display(Name = "丝网待机高度")]
        public float SilkReadyHeight
        {
            get => _silkReadyHeight;
            set => SetProperty(ref _silkReadyHeight, value);
        }

        private float _silkHeightDetectPos;
        /// <summary>
        /// 丝网测高高度
        /// </summary>
        [Display(Name = "丝网测高高度")]
        public float SilkHeightDetectPos
        {
            get => _silkHeightDetectPos;
            set => SetProperty(ref _silkHeightDetectPos, value);
        }
        private float _tableZeroHeight;
        /// <summary>
        /// 台面零点高度
        /// </summary>
        [Display(Name = "台面零点高度")]
        public float TableZeroHeight
        {
            get => _tableZeroHeight;
            set => SetProperty(ref _tableZeroHeight, value);
        }
        private float _printLiftHeight;
        /// <summary>
        /// 印刷升降高度
        /// </summary>
        [Display(Name = "印刷升降高度")]
        public float PrintLiftHeight
        {
            get => _printLiftHeight;
            set => SetProperty(ref _printLiftHeight, value);
        }
        private float _meansureHeightOffset;
        /// <summary>
        /// 测高补偿
        /// </summary>
        [Display(Name = "测高补偿")]
        public float MeansureHeightOffset
        {
            get => _meansureHeightOffset;
            set => SetProperty(ref _meansureHeightOffset, value);
        }

        private float _printSpeed;
        /// <summary>
        /// 印刷速度
        /// </summary>
        [Display(Name = "印刷速度")]
        public float PrintSpeed
        {
            get => _printSpeed;
            set => SetProperty (ref _printSpeed, value);
        }
        private short _scraperPrintDelay;
        /// <summary>
        /// 刮刀印刷延迟
        /// </summary>
        [Display(Name = "印刷延时")]
        public short ScraperPrintDelay
        {
            get => _scraperPrintDelay;
            set => SetProperty(ref _scraperPrintDelay, value);
        }
        private float _startPrintPos;
        /// <summary>
        /// 印刷起始位置
        /// </summary>
        [Display(Name = "印刷起始位置")]
        public float StartPrintPos
        {
            get => _startPrintPos;
            set => SetProperty(ref _startPrintPos, value);
        }

        private float _endPrintPos;
        /// <summary>
        /// 印刷结束位置
        /// </summary>
        [Display(Name = "印刷终止位置")]
        public float EndPrintPos
        {
            get => _endPrintPos;
            set => SetProperty(ref _endPrintPos, value);
        }
        private float _inkReturnSpeed;
        /// <summary>
        /// 回墨速度
        /// </summary>
        [Display(Name = "回墨速度")]
        public float InkReturnSpeed
        {
            get => _inkReturnSpeed;
            set => SetProperty(ref _inkReturnSpeed, value);
        }
        private short _inkBladeReturnDelay;
        /// <summary>
        /// 墨刀回墨延迟
        /// </summary>
        [Display(Name = "回墨延时")]
        public short InkBladeReturnDelay
        {
            get => _inkBladeReturnDelay;
            set => SetProperty(ref _inkBladeReturnDelay, value);
        }
        private float _replaceInkBladeScraperPos;
        /// <summary>
        /// 更换刮刀墨刀位置
        /// </summary>
        [Display(Name = "更换刮刀墨刀位置")]
        public float ReplaceInkBladeScraperPos
        {
            get => _replaceInkBladeScraperPos;
            set => SetProperty(ref _replaceInkBladeScraperPos, value);
        }
        private float _preDownDistance;
        /// <summary>
        /// 提前下刀距离
        /// </summary>
        [Display(Name = "提前下刀距离")]
        public float PreDownDistance
        {
            get => _preDownDistance;
            set => SetProperty(ref _preDownDistance, value);
        }
        private float _preUpDistance;
        /// <summary>
        /// 提前收刀距离
        /// </summary>
        [Display(Name = "提前收刀距离")]
        public float PreUpDistance
        {
            get => _preUpDistance;
            set => SetProperty(ref _preUpDistance, value);
        }
        private float _printAcc;
        /// <summary>
        /// 印刷加速度
        /// </summary>
        [Display(Name = "印刷加速度")]
        public float PrintAcc
        {
            get => _printAcc;
            set => SetProperty(ref _printAcc, value);
        }
        private float _printDec;
        /// <summary>
        /// 印刷减速度
        /// </summary>
        [Display(Name = "印刷减速度")]
        public float PrintDec
        {
            get => _printDec;
            set => SetProperty(ref _printDec, value);
        }
        private float _inkReturnAcc;
        /// <summary>
        /// 回墨加速度
        /// </summary>
        [Display(Name = "回墨加速度")]
        public float InkReturnAcc
        {
            get => _inkReturnAcc;
            set => SetProperty(ref _inkReturnAcc, value);
        }
        private float _inkReturnDec;
        /// <summary>
        /// 回墨减速度
        /// </summary>
        [Display(Name = "回墨减速度")]
        public float InkReturnDec
        {
            get => _inkReturnDec;
            set => SetProperty(ref _inkReturnDec, value);
        }
        
        private float _scraperTopHeight;
        /// <summary>
        /// 刮刀高度（在上面的时候） 单位：mm
        /// </summary>
        [Display(Name = "刮刀高度（在上面的时候）")]
        public float ScraperTopHeight
        {
            get => _scraperTopHeight;
            set => SetProperty(ref _scraperTopHeight, value);
        }

        private float _scraperBottomHeight;
        /// <summary>
        /// 刮刀高度（在下面的时候） 单位：mm
        /// </summary>
        [Display(Name = "刮刀高度（在下面的时候）")]
        public float ScraperBottomHeight
        {
            get => _scraperBottomHeight;
            set => SetProperty(ref _scraperBottomHeight, value);
        }

        private float _scraperHeightOffset;
        /// <summary>
        /// 刮刀高度偏移
        /// </summary>
        [Display(Name = "刮刀高度偏移")]
        public float ScraperHeightOffset
        {
            get => _scraperHeightOffset;
            set => SetProperty(ref _scraperHeightOffset, value);
        }

        private float _replaceScraperPos;
        /// <summary>
        /// 更换刮刀位置
        /// </summary>
        [Display(Name = "更换刮刀位置")]
        public float ReplaceScraperPos
        {
            get => _replaceScraperPos;
            set => SetProperty(ref _replaceScraperPos, value);
        }

        private float _scraperSpeed;
        /// <summary>
        /// 刮刀速度
        /// </summary>
        [Display(Name = "刮刀速度")]
        public float ScraperSpeed
        {
            get => _scraperSpeed;
            set => SetProperty(ref _scraperSpeed, value);
        }
        private float _scraperAcc;
        /// <summary>
        /// 刮刀加速度
        /// </summary>
        [Display(Name = "刮刀加速度")]
        public float ScraperAcc
        {
            get => _scraperAcc;
            set => SetProperty(ref _scraperAcc, value);
        }
        private float _scraperDec;
        /// <summary>
        /// 刮刀减速度
        /// </summary>
        [Display(Name = "刮刀减速度")]
        public float ScraperDec
        {
            get => _scraperDec;
            set => SetProperty(ref _scraperDec, value);
        }

        private float _inkBladeTopHeight;
        /// <summary>
        /// 墨刀高度（在上面的时候） 单位：mm
        /// </summary>
        [Display(Name = "墨刀高度（在上面的时候）")]
        public float InkBladeTopHeight
        {
            get => _inkBladeTopHeight;
            set => SetProperty(ref _inkBladeTopHeight, value);
        }

        private float _inkBladeBottomHeight;
        /// <summary>
        /// 墨刀高度（在下面的时候） 单位：mm
        /// </summary>
        [Display(Name = "墨刀高度（在下面的时候）")]
        public float InkBladeBottomHeight
        {
            get => _inkBladeBottomHeight;
            set => SetProperty(ref _inkBladeBottomHeight, value);
        }

        private float _inkBladeHeightOffset;
        /// <summary>
        /// 墨刀高度偏移
        /// </summary>
        [Display(Name = "墨刀高度偏移")]
        public float InkBladeHeightOffset
        {
            get => _inkBladeHeightOffset;
            set => SetProperty(ref _inkBladeHeightOffset, value);
        }
        private float _replaceInkBladePos;
        /// <summary>
        /// 更换墨刀位置
        /// </summary>
        [Display(Name = "更换墨刀位置")]
        public float ReplaceInkBladePos
        {
            get => _replaceInkBladePos;
            set => SetProperty(ref _replaceInkBladePos, value);
        }
        private float _inkBladeSpeed;
        /// <summary>
        /// 墨刀速度
        /// </summary>
        [Display(Name = "墨刀速度")]
        public float InkBladeSpeed
        {
            get => _inkBladeSpeed;
            set => SetProperty(ref _inkBladeSpeed, value);
        }
        private float _inkBladeAcc;
        /// <summary>
        /// 墨刀加速度
        /// </summary>
        [Display(Name = "墨刀加速度")]
        public float InkBladeAcc
        {
            get => _inkBladeAcc;
            set => SetProperty(ref _inkBladeAcc, value);
        }
        private float _inkBladeDec;
        /// <summary>
        /// 墨刀减速度
        /// </summary>
        [Display(Name = "墨刀减速度")]
        public float InkBladeDec
        {
            get => _inkBladeDec;
            set => SetProperty(ref _inkBladeDec, value);
        }


        public ushort ReadCount => 1;

        public void ParseSource(byte[] Content)
        {
            if (Content == null)
            {
                return;
            }
            ByteReader reader = new ByteReader(Content);
            //涉及字节偏移，应与PLC中接口体对应，不要轻易改动顺序
            PrintPressure = reader.Read<short>();
            PrintHeightOffset = reader.Read<float>();
            SilkPrintHeight_A = reader.Read<float>();
            SilkPrintHeight_B = reader.Read<float>();
            SilkPrintHeight_C = reader.Read<float>();
            SilkPrintHeight_D = reader.Read<float>();
            SilkCalibHeight = reader.Read<float>();
            SilkReadyHeight = reader.Read<float>();
            SilkHeightDetectPos = reader.Read<float>();
            TableZeroHeight = reader.Read<float>();
            PrintLiftHeight = reader.Read<float>();
            MeansureHeightOffset = reader.Read<float>();
            PrintSpeed = reader.Read<float>();
            ScraperPrintDelay = reader.Read<short>();
            StartPrintPos = reader.Read<float>();
            EndPrintPos = reader.Read<float>();
            InkReturnSpeed = reader.Read<float>();
            InkBladeReturnDelay = reader.Read<short>();
            ReplaceInkBladeScraperPos = reader.Read<float>();
            PreDownDistance = reader.Read<float>();
            PreUpDistance = reader.Read<float>();
            PrintAcc = reader.Read<float>();
            PrintDec = reader.Read<float>();
            InkReturnAcc = reader.Read<float>();
            InkReturnDec = reader.Read<float>();
            ScraperTopHeight = reader.Read<float>();
            ScraperBottomHeight = reader.Read<float>();
            ScraperHeightOffset = reader.Read<float>();
            ReplaceScraperPos = reader.Read<float>();
            ScraperSpeed = reader.Read<float>();
            ScraperAcc = reader.Read<float>();
            ScraperDec = reader.Read<float>();
            InkBladeTopHeight = reader.Read<float>();
            InkBladeBottomHeight = reader.Read<float>();
            InkBladeHeightOffset = reader.Read<float>();
            ReplaceInkBladePos = reader.Read<float>();
            InkBladeSpeed = reader.Read<float>();
            InkBladeAcc = reader.Read<float>();
            InkBladeDec = reader.Read<float>();
        }

        public byte[] ToSource()
        {
            ByteWriter writer = new ByteWriter(150);
            writer.Write(PrintPressure);
            writer.Write(PrintHeightOffset);
            writer.Write(SilkPrintHeight_A);
            writer.Write(SilkPrintHeight_B);
            writer.Write(SilkPrintHeight_C);
            writer.Write(SilkPrintHeight_D);
            writer.Write(SilkCalibHeight);
            writer.Write(SilkReadyHeight);
            writer.Write(SilkHeightDetectPos);
            writer.Write(TableZeroHeight);
            writer.Write(PrintLiftHeight);
            writer.Write(MeansureHeightOffset);
            writer.Write(PrintSpeed);
            writer.Write(ScraperPrintDelay);
            writer.Write(StartPrintPos);
            writer.Write(EndPrintPos);
            writer.Write(InkReturnSpeed);
            writer.Write(InkBladeReturnDelay);
            writer.Write(ReplaceInkBladeScraperPos);
            writer.Write(PreDownDistance);
            writer.Write(PreUpDistance);
            writer.Write(PrintAcc);
            writer.Write(PrintDec);
            writer.Write(InkReturnAcc);
            writer.Write(InkReturnDec);
            writer.Write(ScraperTopHeight);
            writer.Write(ScraperBottomHeight);
            writer.Write(ScraperHeightOffset);
            writer.Write(ReplaceScraperPos);
            writer.Write(ScraperSpeed);
            writer.Write(ScraperAcc);
            writer.Write(ScraperDec);
            writer.Write(InkBladeTopHeight);
            writer.Write(InkBladeBottomHeight);
            writer.Write(InkBladeHeightOffset);
            writer.Write(ReplaceInkBladePos);
            writer.Write(InkBladeSpeed);
            writer.Write(InkBladeAcc);
            writer.Write(InkBladeDec);
            return writer.GetBytes();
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
