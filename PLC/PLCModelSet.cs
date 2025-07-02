using IModule.FDLPT.Common;
using Master.ProtocolHub;
using Master.ProtocolHub.Core;
using Master.ProtocolHub.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.PLC
{
    public class PLCModelSet : IDataTransfer
    {
        public float InnerAxisRadius { get; set; }
        public float OuterAxisRadius { get; set; }
        public bool IsPintPos {  get; set; }
        public bool IsOutSheetPos {  get; set; }
        public bool IsReadyPos {  get; set; }
        public bool IsInSheetPos {  get; set; }

        public ushort ReadCount { get; set; } = 1;

        public void ParseSource(byte[] bytes)
        {
            if (bytes == null)
            {
                return;
            }
            Debug.WriteLine(bytes.ToJsonString());
            ByteReader reader = new ByteReader(bytes);
            InnerAxisRadius = reader.Read<float>();
            OuterAxisRadius = reader.Read<float>();
            IsPintPos = reader.Read<bool>(0);
            IsOutSheetPos = reader.Read<bool>(1);
            IsReadyPos = reader.Read<bool>(2);
            IsInSheetPos = reader.Read<bool>(3);
        }

        public byte[] ToSource()
        {
            return null;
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
            Debug.WriteLine(bytes.ToJsonString());
            ByteReader reader = new ByteReader(bytes);
            IsVAxisReadyPos = reader.Read<bool>(0);
            IsVAxisPrintReadyPos = reader.Read<bool>(1);
            IsVAxisPrintPos = reader.Read<bool>(2);
            IsVAxisSilkCalibPos = reader.Read<bool>(3);
            IsVAxisMeansureHeightPos = reader.Read<bool>(4);
            IsHAxisReadyPos = reader.Read<bool>(5);
            IsHAxisStartPos = reader.Read<bool>(6);
            IsHAxisEndPos = reader.Read<bool>(7);
            IsHAxisReplaceScraperInkPos = reader.Read<bool>(0);
            IsHAxisReplaceSilkPos = reader.Read<bool>(1);
            IsScraperAxisReadyPos = reader.Read<bool>(2);
            IsScraperAxisPrintReadyPos = reader.Read<bool>(3);
            IsScraperAxisPrintPos = reader.Read<bool>(4);
            IsScraperAxisReplacePos = reader.Read<bool>(5);
            IsInkAxisReadyPos = reader.Read<bool>(6);
            IsInkAxisReturnReadyPos = reader.Read<bool>(7);
            IsInkAxisReturnPos = reader.Read<bool>(0);
            IsInkAxisReplacePos = reader.Read<bool>(1);
        }

        public byte[] ToSource()
        {
            throw new NotImplementedException();
        }
    }
}
