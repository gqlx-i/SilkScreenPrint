using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using Master.ProtocolHub;
using Master.ProtocolHub.Core;
using Master.ProtocolHub.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace IModule.FDLPT.PLC
{
    public class CorrectionParam : IDataTransfer
    {
        public short LayoutCamExposureTimeDelay { get; set; }
        public short MarkCamExposureTimeDelay { get; set; }
        public short MarkCamLightOpenDelay {  get; set; }

        public ushort ReadCount { get; set; } = 1;

        public void ParseSource(byte[] bytes)
        {
            if (bytes == null)
            {
                return;
            }
            ByteReader reader = new ByteReader(bytes);
            LayoutCamExposureTimeDelay = reader.Read<short>();
            MarkCamExposureTimeDelay = reader.Read<short>();
            MarkCamLightOpenDelay = reader.Read<short>();
        }

        public byte[] ToSource()
        {
            ByteWriter writer = new ByteWriter(6);
            writer.Write(LayoutCamExposureTimeDelay);
            writer.Write(MarkCamExposureTimeDelay);
            writer.Write(MarkCamLightOpenDelay);
            return writer.GetBytes();
        }
    }

    public class AxisParam : IDataTransfer
    {
        public float Speed { get; set; }
        public float Position { get; set; }
        public float Compensation { get; set; }

        public ushort ReadCount => 1;

        public void ParseSource(byte[] Content)
        {
            ByteReader reader = new ByteReader(Content);
            Speed = reader.Read<float>();
            Position = reader.Read<float>();
            Compensation = reader.Read<float>();
        }

        public byte[] ToSource()
        {
            ByteWriter writer = new ByteWriter(12);  
            writer.Write(Speed);
            writer.Write(Position);
            writer.Write(Compensation);
            return writer.GetBytes();
        }
    }

    public class PositionStatus : IDataTransfer
    {
        [Display(GroupName = "升降轴", Description = "待机位置")]
        public bool IsVAxisReadyPos { get; set; }
        [Display(GroupName = "升降轴", Description = "印刷准备位置")]
        public bool IsVAxisPrintReadyPos { get; set; }
        [Display(GroupName = "升降轴", Description = "印刷位置")]
        public bool IsVAxisPrintPos { get; set; }
        [Display(GroupName = "升降轴", Description = "丝网标定位置")]
        public bool IsVAxisSilkCalibPos { get; set; }
        [Display(GroupName = "升降轴", Description = "测高位置")]
        public bool IsVAxisMeansureHeightPos { get; set; }
        [Display(GroupName = "平移轴", Description = "待机位置")]
        public bool IsHAxisReadyPos { get; set; }
        [Display(GroupName = "平移轴", Description = "印刷起始位置")]
        public bool IsHAxisStartPos { get; set; }
        [Display(GroupName = "平移轴", Description = "印刷终止位置")]
        public bool IsHAxisEndPos { get; set; }
        [Display(GroupName = "平移轴", Description = "更换刮刀墨刀")]
        public bool IsHAxisReplaceScraperInkPos { get; set; }
        [Display(GroupName = "平移轴", Description = "更换丝网位置")]
        public bool IsHAxisReplaceSilkPos { get; set; }
        [Display(GroupName = "刮刀轴", Description = "待机位置")]
        public bool IsScraperAxisReadyPos { get; set; }
        [Display(GroupName = "刮刀轴", Description = "印刷准备位置")]
        public bool IsScraperAxisPrintReadyPos { get; set; }
        [Display(GroupName = "刮刀轴", Description = "印刷位置")]
        public bool IsScraperAxisPrintPos { get; set; }
        [Display(GroupName = "刮刀轴", Description = "更换刮刀位置")]
        public bool IsScraperAxisReplacePos { get; set; }
        [Display(GroupName = "墨刀轴", Description = "待机位置")]
        public bool IsInkAxisReadyPos { get; set; }
        [Display(GroupName = "墨刀轴", Description = "回墨准备位置")]
        public bool IsInkAxisReturnReadyPos { get; set; }
        [Display(GroupName = "墨刀轴", Description = "回墨位置")]
        public bool IsInkAxisReturnPos { get; set; }
        [Display(GroupName = "墨刀轴", Description = "更换墨刀位置")]
        public bool IsInkAxisReplacePos { get; set; }
        //public bool IsXAxisLocatePos { get; set; }
        //public bool IsXAxisReadyPos { get; set; }
        //public bool IsYAxisLocatePos { get; set; }
        //public bool IsYAxisReadyPos { get; set; }
        //public bool IsTAxisLocatePos { get; set; }
        //public bool IsTAxisReadyPos { get; set; }

        public ushort ReadCount { get; set; } = 1;

        public void ParseSource(byte[] bytes)
        {
            if (bytes == null)
            {
                return;
            }
            ByteReader reader = new ByteReader(bytes);
            IsVAxisReadyPos = reader.Read<bool>(0);
            IsVAxisPrintReadyPos = reader.Read<bool>(1);
            IsVAxisPrintPos = reader.Read<bool>(2);
            IsVAxisSilkCalibPos = reader.Read<bool>(3);
            IsVAxisMeansureHeightPos = reader.Read<bool>(4);
            IsHAxisReadyPos = reader.Read<bool>(0, 2);
            IsHAxisStartPos = reader.Read<bool>(1);
            IsHAxisEndPos = reader.Read<bool>(2);
            IsHAxisReplaceScraperInkPos = reader.Read<bool>(3);
            IsHAxisReplaceSilkPos = reader.Read<bool>(4);
            IsScraperAxisReadyPos = reader.Read<bool>(0, 2);
            IsScraperAxisPrintReadyPos = reader.Read<bool>(1);
            IsScraperAxisPrintPos = reader.Read<bool>(2);
            IsScraperAxisReplacePos = reader.Read<bool>(3);
            IsInkAxisReadyPos = reader.Read<bool>(0, 2);
            IsInkAxisReturnReadyPos = reader.Read<bool>(1);
            IsInkAxisReturnPos = reader.Read<bool>(2);
            IsInkAxisReplacePos = reader.Read<bool>(3);
        }

        public byte[] ToSource()
        {
            throw new NotImplementedException();
        }
    }

    public partial class IOItem : ObservableObject, IDataTransfer
    {
        [ObservableProperty]
        private string _name;
        [ObservableProperty]
        private List<LabelData<bool>> _input;
        [ObservableProperty]
        private List<LabelData<bool>> _output;

        public ushort ReadCount => 1;

        public void ParseSource(byte[] Content)
        {
            ByteReader reader = new ByteReader(Content);
            int i;
            for (i = 0; i < Input.Count; i++)
            {
                Input[i].Data = reader.Read<bool>(i % 8);
            }
            var Offset = (i % 16) < 8 ? 2 : 1;
            for (i = 0; i < Output.Count; i++)
            {
                if (i == 0)
                {
                    Output[i].Data = reader.Read<bool>(i % 8, Offset);
                }
                else
                {
                    Output[i].Data = reader.Read<bool>(i % 8);
                }
            }
        }

        public byte[] ToSource()
        {
            throw new NotImplementedException();
        }
    }

    public class IOStatus : ObservableObject
    {
        private List<IOItem> _ioItems;
        public List<IOItem> IOItems
        {
            get => _ioItems;
            set => SetProperty(ref _ioItems, value);
        }
    }

    public partial class TurntableStatus : ObservableObject, IDataTransfer
    {
        /// <summary>
        /// ct时间
        /// </summary>
        [ObservableProperty]
        private float _cTTime;
        /// <summary>
        /// 初定位时间
        /// </summary>
        [ObservableProperty]
        private float _startAlignTime;
        /// <summary>
        /// 终定位时间
        /// </summary>
        [ObservableProperty]
        private float _endAlignTime;
        /// <summary>
        /// 初定位完成
        /// </summary>
        [ObservableProperty]
        private bool _isStartAlignFinish;
        /// <summary>
        /// 终定位完成
        /// </summary>
        [ObservableProperty]
        private bool _isEndAlignFinish;
        /// <summary>
        /// 状态旋转中
        /// </summary>
        [ObservableProperty]
        private bool _isTurntableRunning;

        public ushort ReadCount => 1;

        public void ParseSource(byte[] Content)
        {
            ByteReader reader = new ByteReader(Content);
            CTTime = reader.Read<float>();
            StartAlignTime = reader.Read<float>();
            EndAlignTime = reader.Read<float>();
            IsStartAlignFinish = reader.Read<bool>(0);
            IsEndAlignFinish = reader.Read<bool>(1);
            IsTurntableRunning = reader.Read<bool>(2);
        }

        public byte[] ToSource()
        {
            throw new NotImplementedException();
        }
    }
}
