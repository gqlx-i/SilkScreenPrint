using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using Master.ProtocolHub;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    [SugarTable(TableName = nameof(TableParameter))]
    public partial class TableParameter : ObservableObject, IDataTransfer
    {
        [SugarColumn(IsPrimaryKey = true)]
        public TableId Id { get; set; }

        [Display(Name = "进片距离")]
        [ObservableProperty]
        private float _inProductDistance;
        [Display(Name = "停片距离")]
        [ObservableProperty]
        private float _stopProductDistance;
        [Display(Name = "进片速度")]
        [ObservableProperty]
        private float _inProductV;
        [Display(Name = "进片加速度")]
        [ObservableProperty]
        private float _inProductAcc;
        [Display(Name = "进片减速度")]
        [ObservableProperty]
        private float _inProductDec;
        [Display(Name = "出片速度")]
        [ObservableProperty]
        private float _outProductV;
        [Display(Name = "出片加速度")]
        [ObservableProperty]
        private float _outProductAcc;
        [Display(Name = "出片减速度")]
        [ObservableProperty]
        private float _outProductDec;
        [Display(Name = "破真空延时")]
        [ObservableProperty]
        private short _closeVacuumDelay;
        [Display(Name = "更换卷纸阈值")]
        [ObservableProperty]
        private float _replacePaperThreshold;
        [Display(Name = "大径")]
        [ObservableProperty]
        private float _lRadius;
        [Display(Name = "小径")]
        [ObservableProperty]
        private float _sRadius;
        [Display(Name = "拍照延时")]
        [ObservableProperty]
        private short _takeImageDelay;
        [Display(Name = "进一段纸距离")]
        [ObservableProperty]
        private float _inExcerptParperDistance;
        
        [Display(Name = "内轴")]
        [ObservableProperty]
        private float _frontAxis;
        [Display(Name = "外轴")]
        [ObservableProperty]
        private float _rearAxis;

        [Display(Name = "左侧真空打开")]
        [ObservableProperty]
        private bool _leftVacuumStatus;
        [Display(Name = "右侧真空打开")]
        [ObservableProperty]
        private bool _rightVacuumStatus;
        [Display(Name = "灯打开")]
        [ObservableProperty]
        private bool _lightStatus;
        [Display(Name = "台盘禁用")]
        [ObservableProperty]
        private bool _tableStatus;
        [Display(Name = "大小气")]
        [ObservableProperty]
        private bool _valveStatus;

        public ushort ReadCount => 1;

        public void ParseSource(byte[] Content)
        {
            if (Content == null)
            {
                return;
            }
            ByteReader reader = new ByteReader(Content);
            InProductDistance = reader.Read<float>();
            StopProductDistance = reader.Read<float>();
            InProductV = reader.Read<float>();
            InProductAcc = reader.Read<float>();
            InProductDec = reader.Read<float>();
            OutProductV = reader.Read<float>();
            OutProductAcc = reader.Read<float>();
            OutProductDec = reader.Read<float>();
            CloseVacuumDelay = reader.Read<short>();
            ReplacePaperThreshold = reader.Read<float>();
            LRadius = reader.Read<float>();
            SRadius = reader.Read<float>();
            TakeImageDelay = reader.Read<short>();
            InExcerptParperDistance = reader.Read<float>();
        }

        public byte[] ToSource()
        {
            ByteWriter writer = new ByteWriter(52);
            writer.Write(InProductDistance);
            writer.Write(StopProductDistance);
            writer.Write(InProductV);
            writer.Write(InProductAcc);
            writer.Write(InProductDec);
            writer.Write(OutProductV);
            writer.Write(OutProductAcc);
            writer.Write(OutProductDec);
            writer.Write(CloseVacuumDelay);
            writer.Write(ReplacePaperThreshold);
            writer.Write(LRadius);
            writer.Write(SRadius);
            writer.Write(TakeImageDelay);
            writer.Write(InExcerptParperDistance);
            return writer.GetBytes();
        }
    }
}
