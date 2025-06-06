using IModule.FDLPT.Model;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.DBModel
{
    [SugarTable(TableName = nameof(TableParameter))]
    public partial class TableParameter : ObservableObject
    {
        [SugarColumn(IsPrimaryKey = true)]
        public TableId Id { get; set; }

        [Display(Name = "大径")]
        [ObservableProperty]
        private double _lRadius;
        [Display(Name = "小径")]
        [ObservableProperty]
        private double _sRadius;
        [Display(Name = "进片距离")]
        [ObservableProperty]
        private double _inProductDistance;
        [Display(Name = "进一段纸距离")]
        [ObservableProperty]
        private double _inExcerptParperDistance;
        [Display(Name = "拍照延时")]
        [ObservableProperty]
        private double _takeImageDelay;
        [Display(Name = "破真空延时")]
        [ObservableProperty]
        private double _closeVacuumDelay;
        [Display(Name = "前轴")]
        [ObservableProperty]
        private double _frontAxis;
        [Display(Name = "后轴")]
        [ObservableProperty]
        private double _rearAxis;
        [Display(Name = "更换卷纸阈值")]
        [ObservableProperty]
        private double _replacePaperThreshold;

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
    }
}
