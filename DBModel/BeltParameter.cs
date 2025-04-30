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

        private double _cv1OutProductDistance;
        /// <summary>
        /// CV1出片距离
        /// </summary>
        [Display(Name = "CV1出片距离")]
        public double CV1OutProductDistance
        {
            get => _cv1OutProductDistance;
            set => SetProperty(ref _cv1OutProductDistance, value);
        }
        private double _cv1EndPosition;
        /// <summary>
        /// CV1停片位置
        /// </summary>
        [Display(Name = "CV1停片位置")]
        public double CV1EndPosition
        {
            get => _cv1EndPosition;
            set => SetProperty(ref _cv1EndPosition, value);
        }

        private double _cv2InProductDistance;
        /// <summary>
        /// CV2进片距离
        /// </summary>
        [Display(Name = "CV2进片距离")]
        public double CV2InProductDistance
        {
            get => _cv2InProductDistance;
            set => SetProperty(ref _cv2InProductDistance, value);
        }
        private double _cv2OutProductDistance;
        /// <summary>
        /// CV2出片距离
        /// </summary>
        [Display(Name = "CV2出片距离")]
        public double CV2OutProductDistance
        {
            get => _cv2OutProductDistance;
            set => SetProperty(ref _cv2OutProductDistance, value);
        }
        private double _cv2EndPosition;
        /// <summary>
        /// CV2停片位置
        /// </summary>
        [Display(Name = "CV2停片位置")]
        public double CV2EndPosition
        {
            get => _cv2EndPosition;
            set => SetProperty(ref _cv2EndPosition, value);
        }

        private double _cv3InProductDistance;
        /// <summary>
        /// CV3进片距离
        /// </summary>
        [Display(Name = "CV3进片距离")]
        public double CV3InProductDistance
        {
            get => _cv3InProductDistance;
            set => SetProperty(ref _cv3InProductDistance, value);
        }
        private double _cv3OutProductDistance;
        /// <summary>
        /// CV3出片距离
        /// </summary>
        [Display(Name = "CV3出片距离")]
        public double CV3OutProductDistance
        {
            get => _cv3OutProductDistance;
            set => SetProperty(ref _cv3OutProductDistance, value);
        }
        private double _cv3EndPosition;
        /// <summary>
        /// CV3停片位置
        /// </summary>
        [Display(Name = "CV3停片位置")]
        public double CV3EndPosition
        {
            get => _cv3EndPosition;
            set => SetProperty(ref _cv3EndPosition, value);
        }
        private double _cv4InProductDistance;
        /// <summary>
        /// CV4进片距离
        /// </summary>
        [Display(Name = "CV4进片距离")]
        public double CV4InProductDistance
        {
            get => _cv4InProductDistance;
            set => SetProperty(ref _cv4InProductDistance, value);
        }
        private double _cv4OutProductDistance;
        /// <summary>
        /// CV4出片距离
        /// </summary>
        [Display(Name = "CV4出片距离")]
        public double CV4OutProductDistance
        {
            get => _cv4OutProductDistance;
            set => SetProperty(ref _cv4OutProductDistance, value);
        }
        private double _cv4EndPosition;
        /// <summary>
        /// CV4停片位置
        /// </summary>
        [Display(Name = "CV4停片位置")]
        public double CV4EndPosition
        {
            get => _cv4EndPosition;
            set => SetProperty(ref _cv4EndPosition, value);
        }
        private double _cv5InProductDistance;
        /// <summary>
        /// CV5进片距离
        /// </summary>
        [Display(Name = "CV5进片距离")]
        public double CV5InProductDistance
        {
            get => _cv5InProductDistance;
            set => SetProperty(ref _cv5InProductDistance, value);
        }
        private double _cv5OutProductDistance;
        /// <summary>
        /// CV5出片距离
        /// </summary>
        [Display(Name = "CV5出片距离")]
        public double CV5OutProductDistance
        {
            get => _cv5OutProductDistance;
            set => SetProperty(ref _cv5OutProductDistance, value);
        }
        private double _cv5EndPosition;
        /// <summary>
        /// CV5停片位置
        /// </summary>
        [Display(Name = "CV5停片位置")]
        public double CV5EndPosition
        {
            get => _cv5EndPosition;
            set => SetProperty(ref _cv5EndPosition, value);
        }
        private double _cv5WeighingTransDistance;
        /// <summary>
        /// CV5称重传送距离
        /// </summary>
        [Display(Name = "CV5称重传送距离")]
        public double CV5WeighingTransDistance
        {
            get => _cv5WeighingTransDistance;
            set => SetProperty(ref _cv5WeighingTransDistance, value);
        }
        private double _cv6InProductDistance;
        /// <summary>
        /// CV6进片距离
        /// </summary>
        [Display(Name = "CV6进片距离")]
        public double CV6InProductDistance
        {
            get => _cv6InProductDistance;
            set => SetProperty(ref _cv6InProductDistance, value);
        }
        private double _cv6OutProductDistance;
        /// <summary>
        /// CV6出片距离
        /// </summary>
        [Display(Name = "CV6出片距离")]
        public double CV6OutProductDistance
        {
            get => _cv6OutProductDistance;
            set => SetProperty(ref _cv6OutProductDistance, value);
        }
        private double _cv6EndPosition;
        /// <summary>
        /// CV6停片位置
        /// </summary>
        [Display(Name = "CV6停片位置")]
        public double CV6EndPosition
        {
            get => _cv6EndPosition;
            set => SetProperty(ref _cv6EndPosition, value);
        }
        private double _cv6WeighingEndPosition;
        /// <summary>
        /// CV6称重停片位置
        /// </summary>
        [Display(Name = "CV6称重停片位置")]
        public double CV6WeighingEndPosition
        {
            get => _cv6WeighingEndPosition;
            set => SetProperty(ref _cv6WeighingEndPosition, value);
        }
        private double _cv6WeighingTransDistance;
        /// <summary>
        /// CV6称重传送距离
        /// </summary>
        [Display(Name = "CV6称重传送距离")]
        public double CV6WeighingTransDistance
        {
            get => _cv6WeighingTransDistance;
            set => SetProperty(ref _cv6WeighingTransDistance, value);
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
