using IModule.FDLPT.Common;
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
    [SugarTable(TableName = nameof(BeltParameter))]
    public partial class BeltParameter : ObservableObjectWithLog
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        private double _cv1AOutProductDistance;
        /// <summary>
        /// CV1A侧出片距离
        /// </summary>
        [Display(Name = "CV1A侧出片距离")]
        public double CV1AOutProductDistance
        {
            get => _cv1AOutProductDistance;
            set => SetProperty(ref _cv1AOutProductDistance, value);
        }
        private double _cv1AEndPosition;
        /// <summary>
        /// CV1A侧停片位置
        /// </summary>
        [Display(Name = "CV1A侧停片位置")]
        public double CV1AEndPosition
        {
            get => _cv1AEndPosition;
            set => SetProperty(ref _cv1AEndPosition, value);
        }

        private double _cv1BOutProductDistance;
        /// <summary>
        /// CV1B侧出片距离
        /// </summary>
        [Display(Name = "CV1B侧出片距离")]
        public double CV1BOutProductDistance
        {
            get => _cv1BOutProductDistance;
            set => SetProperty(ref _cv1BOutProductDistance, value);
        }
        private double _cv1BEndPosition;
        /// <summary>
        /// CV1B侧停片位置
        /// </summary>
        [Display(Name = "CV1B侧停片位置")]
        public double CV1BEndPosition
        {
            get => _cv1BEndPosition;
            set => SetProperty(ref _cv1BEndPosition, value);
        }

        private double _cv2AOutProductDistance;
        /// <summary>
        /// CV2A侧出片距离
        /// </summary>
        [Display(Name = "CV2A侧出片距离")]
        public double CV2AOutProductDistance
        {
            get => _cv2AOutProductDistance;
            set => SetProperty(ref _cv2AOutProductDistance, value);
        }
        private double _cv2AEndPosition;
        /// <summary>
        /// CV2A侧停片位置
        /// </summary>
        [Display(Name = "CV2A侧停片位置")]
        public double CV2AEndPosition
        {
            get => _cv2AEndPosition;
            set => SetProperty(ref _cv2AEndPosition, value);
        }

        private double _cv2BOutProductDistance;
        /// <summary>
        /// CV2B侧出片距离
        /// </summary>
        [Display(Name = "CV2B侧出片距离")]
        public double CV2BOutProductDistance
        {
            get => _cv2BOutProductDistance;
            set => SetProperty(ref _cv2BOutProductDistance, value);
        }
        private double _cv2BEndPosition;
        /// <summary>
        /// CV2B侧停片位置
        /// </summary>
        [Display(Name = "CV2B侧停片位置")]
        public double CV2BEndPosition
        {
            get => _cv2BEndPosition;
            set => SetProperty(ref _cv2BEndPosition, value);
        }
        private double _cv3AOutProductDistance;
        /// <summary>
        /// CV3A侧出片距离
        /// </summary>
        [Display(Name = "CV3A侧出片距离")]
        public double CV3AOutProductDistance
        {
            get => _cv3AOutProductDistance;
            set => SetProperty(ref _cv3AOutProductDistance, value);
        }
        private double _cv3AEndPosition;
        /// <summary>
        /// CV3A侧停片位置
        /// </summary>
        [Display(Name = "CV3A侧停片位置")]
        public double CV3AEndPosition
        {
            get => _cv3AEndPosition;
            set => SetProperty(ref _cv3AEndPosition, value);
        }

        private double _cv3BOutProductDistance;
        /// <summary>
        /// CV3B侧出片距离
        /// </summary>
        [Display(Name = "CV3B侧出片距离")]
        public double CV3BOutProductDistance
        {
            get => _cv3BOutProductDistance;
            set => SetProperty(ref _cv3BOutProductDistance, value);
        }
        private double _cv3BEndPosition;
        /// <summary>
        /// CV3B侧停片位置
        /// </summary>
        [Display(Name = "CV3B侧停片位置")]
        public double CV3BEndPosition
        {
            get => _cv3BEndPosition;
            set => SetProperty(ref _cv3BEndPosition, value);
        }

        private double _cv4AOutProductDistance;
        /// <summary>
        /// CV4A侧出片距离
        /// </summary>
        [Display(Name = "CV4A侧出片距离")]
        public double CV4AOutProductDistance
        {
            get => _cv4AOutProductDistance;
            set => SetProperty(ref _cv4AOutProductDistance, value);
        }
        private double _cv4AEndPosition;
        /// <summary>
        /// CV4A侧停片位置
        /// </summary>
        [Display(Name = "CV4A侧停片位置")]
        public double CV4AEndPosition
        {
            get => _cv4AEndPosition;
            set => SetProperty(ref _cv4AEndPosition, value);
        }

        private double _cv4BOutProductDistance;
        /// <summary>
        /// CV4B侧出片距离
        /// </summary>
        [Display(Name = "CV4B侧出片距离")]
        public double CV4BOutProductDistance
        {
            get => _cv4BOutProductDistance;
            set => SetProperty(ref _cv4BOutProductDistance, value);
        }
        private double _cv4BEndPosition;
        /// <summary>
        /// CV4B侧停片位置
        /// </summary>
        [Display(Name = "CV4B侧停片位置")]
        public double CV4BEndPosition
        {
            get => _cv4BEndPosition;
            set => SetProperty(ref _cv4BEndPosition, value);
        }
        private double _cvTransSpeed;
        /// <summary>
        /// 皮带传送速度
        /// </summary>
        [Display (Name = "皮带传送速度")]
        public double CVTransSpeed
        {
            get => _cvTransSpeed;
            set => SetProperty(ref _cvTransSpeed, value);
        }
        private double _cvStopSpeed;
        /// <summary>
        /// 皮带停片速度
        /// </summary>
        [Display(Name = "皮带停片速度")]
        public double CVStopSpeed
        {
            get => _cvStopSpeed;
            set => SetProperty(ref _cvStopSpeed, value);
        }
        private double _cvTransAcceleration;
        /// <summary>
        /// 皮带传送加速度
        /// </summary>
        [Display(Name = "皮带传送加速度")]
        public double CVTransAcceleration
        {
            get => _cvTransAcceleration;
            set => SetProperty(ref _cvTransAcceleration, value);
        }
        private double _cvTransDeceleration;
        /// <summary>
        /// 皮带传送减速度
        /// </summary>
        [Display(Name = "皮带传送减速度")]
        public double CVTransDeceleration
        {
            get => _cvTransDeceleration;
            set => SetProperty(ref _cvTransDeceleration, value);
        }
    }
}
