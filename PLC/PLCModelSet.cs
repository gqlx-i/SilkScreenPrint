using IModule.FDLPT.Common;
using Master.ProtocolHub;
using Master.ProtocolHub.Core;
using Master.ProtocolHub.Reflection;
using System;
using System.Collections.Generic;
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
            Debug.WriteLine(bytes.ToJsonString());
            ByteReader reader = new ByteReader(bytes);
            InnerAxisRadius = reader.Read<float>();
            OuterAxisRadius = reader.Read<float>();
            IsPintPos = reader.Read<bool>();
            IsOutSheetPos = reader.Read<bool>();
            IsReadyPos = reader.Read<bool>();
            IsInSheetPos = reader.Read<bool>();
        }

        public byte[] ToSource()
        {
            return null;
        }
    }

    public class PositionHelper : IDataTransfer
    {
        public bool IsVAxisReadyPos { get; set; }
        public bool IsVAxisPrintReadyPos { get; set; }
        public bool IsVAxisPrintPos { get; set; }
        public bool IsVAxisSilkCalibPos { get; set; }
        public bool IsVAxisMeansureHeightPos { get; set; }
        public bool IsHAxisReadyPos { get; set; }
        public bool IsHAxisStartPos { get; set; }
        public bool IsHAxisEndPos { get; set; }
        public bool IsHAxisReplaceScraperInkPos { get; set; }
        public bool IsHAxisReplaceSilkPos { get; set; }
        public bool IsScraperAxisReadyPos { get; set; }
        public bool IsScraperAxisPrintReadyPos { get; set; }
        public bool IsScraperAxisPrintPos { get; set; }
        public bool IsScraperAxisReplacePos { get; set; }
        public bool IsInkAxisReadyPos { get; set; }
        public bool IsInkAxisReturnReadyPos { get; set; }
        public bool IsInkAxisReturnPos { get; set; }
        public bool IsInkAxisReplacePos { get; set; }
        public bool IsXAxisLocatePos { get; set; }
        public bool IsXAxisReadyPos { get; set; }
        public bool IsYAxisLocatePos { get; set; }
        public bool IsYAxisReadyPos { get; set; }
        public bool IsTAxisLocatePos { get; set; }
        public bool IsTAxisReadyPos { get; set; }

        public ushort ReadCount { get; set; } = 1;

        public void ParseSource(byte[] bytes)
        {
            Debug.WriteLine(bytes.ToJsonString());
            ByteReader reader = new ByteReader(bytes);
            IsVAxisReadyPos = reader.Read<bool>();
            IsVAxisPrintReadyPos = reader.Read<bool>();
            IsVAxisPrintPos = reader.Read<bool>();
            IsVAxisSilkCalibPos = reader.Read<bool>();
            IsVAxisMeansureHeightPos = reader.Read<bool>();
            IsHAxisReadyPos = reader.Read<bool>();
            IsHAxisStartPos = reader.Read<bool>();
            IsHAxisEndPos = reader.Read<bool>();
            IsHAxisReplaceScraperInkPos = reader.Read<bool>();
            IsHAxisReplaceSilkPos = reader.Read<bool>();
            IsScraperAxisReadyPos = reader.Read<bool>();
            IsScraperAxisPrintReadyPos = reader.Read<bool>();
            IsScraperAxisPrintPos = reader.Read<bool>();
            IsScraperAxisReplacePos = reader.Read<bool>();
            IsInkAxisReadyPos = reader.Read<bool>();
            IsInkAxisReturnReadyPos = reader.Read<bool>();
            IsInkAxisReturnPos = reader.Read<bool>();
            IsInkAxisReplacePos = reader.Read<bool>();
        }

        public byte[] ToSource()
        {
            throw new NotImplementedException();
        }
    }
}
