using IModule.FDLPT.Common;
using Master.ProtocolHub;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    [SugarTable(TableName = nameof(InSheetBeltParameter))]
    public partial class InSheetBeltParameter : ObservableObjectWithLog, IDataTransfer
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        private float _cvTransSpeed;
        /// <summary>
        /// CV传送速度
        /// </summary>
        [Display(Name = "CV传送速度")]
        public float CVTransSpeed
        {
            get => _cvTransSpeed;
            set => SetProperty(ref _cvTransSpeed, value);
        }
        private float _cvTransAcceleration;
        /// <summary>
        /// CV传送加速度
        /// </summary>
        [Display(Name = "CV传送加速度")]
        public float CVTransAcceleration
        {
            get => _cvTransAcceleration;
            set => SetProperty(ref _cvTransAcceleration, value);
        }
        private float _cvTransDeceleration;
        /// <summary>
        /// CV传送减速度
        /// </summary>
        [Display(Name = "CV传送减速度")]
        public float CVTransDeceleration
        {
            get => _cvTransDeceleration;
            set => SetProperty(ref _cvTransDeceleration, value);
        }
        private List<List<float>> _inSheetDistance;
        /// <summary>
        /// CV进片距离
        /// </summary>
        [Display(Name = "CV进片距离")]
        [SugarColumn(IsJson = true)]
        public List<List<float>> InSheetDistance
        {
            get => _inSheetDistance;
            set => SetProperty(ref _inSheetDistance, value);
        }
        private List<List<float>> _stopSheetDistance;
        /// <summary>
        /// CV停片距离
        /// </summary>
        [Display(Name = "CV停片距离")]
        [SugarColumn(IsJson = true)]
        public List<List<float>> StopSheetDistance
        {
            get => _stopSheetDistance;
            set => SetProperty(ref _stopSheetDistance, value);
        }

        private float _cv3ReleasedPosition;
        /// <summary>
        /// CV3松开位置
        /// </summary>
        [Display(Name = "CV3松开位置")]
        public float CV3ReleasedPosition
        {
            get => _cv3ReleasedPosition;
            set => SetProperty(ref _cv3ReleasedPosition, value);
        }
        private float _cv3ClampingPosition;
        /// <summary>
        /// CV3夹紧位置
        /// </summary>
        [Display(Name = "CV3夹紧位置")]
        public float CV3ClampingPosition
        {
            get => _cv3ClampingPosition;
            set => SetProperty(ref _cv3ClampingPosition, value);
        }
        [SugarColumn(IsIgnore = true)]
        public ushort ReadCount => 1;

        public void ParseSource(byte[] Content)
        {
            if (Content == null)
            {
                return;
            }
            ByteReader reader = new ByteReader(Content);
            CVTransSpeed = reader.Read<float>();
            CVTransAcceleration = reader.Read<float>();
            CVTransDeceleration = reader.Read<float>();
            for (int i = 0; i < InSheetDistance.Count; i++)
            {
                for (int j = 0; j < InSheetDistance[i].Count; j++)
                {
                    InSheetDistance[i][j] = reader.Read<float>();
                }
            }
            for (int i = 0; i < StopSheetDistance.Count; i++)
            {
                for (int j = 0; j < StopSheetDistance[i].Count; j++)
                {
                    StopSheetDistance[i][j] = reader.Read<float>();
                }
            }
            CV3ClampingPosition = reader.Read<float>();
            CV3ReleasedPosition = reader.Read<float>();
        }

        public byte[] ToSource()
        {
            ByteWriter writer = new ByteWriter(84);
            writer.Write(CVTransSpeed);
            writer.Write(CVTransAcceleration);
            writer.Write(CVTransDeceleration);
            for (int i = 0; i < InSheetDistance.Count; i++)
            {
                for (int j = 0; j < InSheetDistance[i].Count; j++)
                {
                    writer.Write(InSheetDistance[i][j]);
                }
            }
            for (int i = 0; i < StopSheetDistance.Count; i++)
            {
                for (int j = 0; j < StopSheetDistance[i].Count; j++)
                {
                    writer.Write(StopSheetDistance[i][j]);
                }
            }
            writer.Write(CV3ClampingPosition);
            writer.Write(CV3ReleasedPosition);
            return writer.GetBytes();
        }
    }
}
