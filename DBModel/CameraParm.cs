using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace IModule.FDLPT.DBModel;

/// <summary>
/// 相机参数类
///</summary>
[SugarTable(TableName = nameof(CameraParam))]
public sealed class CameraParam : ObservableObject
{


    private int _paramID;
    /// <summary>
    /// 主键 也是相机序列 
    ///</summary>
    [SugarColumn(ColumnName = "ParamID", IsPrimaryKey = true, IsIdentity = true)]
    public int ParamID
    {
        get => _paramID;
        set => SetProperty(ref _paramID, value);
    }
    private string _name;
    /// <summary>
    /// 相机名称<br/>
    /// </summary>
    [SugarColumn(ColumnName = "Name")]
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    /// <summary>
    /// 增益值<br/>
    /// 默认值: 1.000f
    /// </summary>
    [Display(Name = "增益值")]
    [Required(ErrorMessage = "【{0}】:必须填写")]
    [Range(0.000f, 30.000f, ErrorMessage = "【{0}】:不在{1}-{2}范围内")]
    [SugarColumn(ColumnName = "AnalogGain")]
    public double AnalogGain
    {
        get { return analoggain; }
        set { SetProperty(ref analoggain, value); }
    }

    private double analoggain = 1.000f;

    /// <summary>
    /// 采集帧率<br/>
    /// 默认值: 8.0
    ///</summary>
    [Display(Name = "采集帧率")]
    [Required(ErrorMessage = "【{0}】:必须填写")]
    [Range(1.0f, 24.0f, ErrorMessage = "【{0}】:不在{1}-{2}范围内")]
    [SugarColumn(ColumnName = "AcquisitionFrameRate")]
    public double AcquisitionFrameRate
    {
        get { return acquisitionframerate; }
        set { SetProperty(ref acquisitionframerate, value); }
    }

    private double acquisitionframerate = 8.0f;

    /// <summary>
    /// 触发延时(单位:微秒)<br/>
    /// 默认值: 8.0
    /// </summary>
    [Display(Name = "触发延时")]
    [Required(ErrorMessage = "【{0}】:必须填写")]
    [Range(0.0f, 9.0f, ErrorMessage = "【{0}】:不在{1}-{2}范围内")]
    [SugarColumn(ColumnName = "TriggerDelay")]
    public double TriggerDelay
    {
        get { return triggerdelay; }
        set { SetProperty(ref triggerdelay, value); }
    }

    private double triggerdelay = 0.0f;


    /// <summary>
    /// 图像高度 
    ///</summary>
    [SugarColumn(ColumnName = "Height")]
    public int Height
    {
        get { return height; }
        set { SetProperty(ref height, value); }

    }
    int height = 0;

    /// <summary>
    /// 图像宽度
    ///</summary>
    [SugarColumn(ColumnName = "Width")]
    public int Width
    {
        get { return width; }
        set { SetProperty(ref width, value); }

    }
    int width = 0;

    /// <summary>
    /// 行频 
    ///</summary>
    [SugarColumn(ColumnName = "LineRate")]
    public uint LineRate
    {
        get { return lineRate; }
        set { SetProperty(ref lineRate, value); }

    }
    uint lineRate = 10000u;


    /// <summary>
    /// 默认曝光值，初始化用<br/>
    /// 默认值: 3000.000f
    ///</summary>
    [SugarColumn(ColumnName = "ExposureDefault")]
    [Display(Name = "曝光值")]
    [Required(ErrorMessage = "【{0}】:必须填写")]
    [Range(112.000, 707778.000, ErrorMessage = "【{0}】:不在{1}-{2}范围内")]
    public double ExposureDefault
    {
        get { return exposureDefault; }
        set { SetProperty(ref exposureDefault, value); }
    }

    private double exposureDefault = 3000.0f;
    /// <summary>
    /// 曝光值列表 
    ///</summary>
    [SugarColumn(ColumnName = "ExposureList", IsJson = true)]
    public List<double> ExposureList
    {
        get { return exposureJson; }
        set { SetProperty(ref exposureJson, value); }
    }
    private List<double> exposureJson = new List<double>();

    /// <summary>
    /// 是否垂直翻转 
    ///</summary>
    [SugarColumn(ColumnName = "ReverseY")]
    public bool ReverseY
    {
        get { return reverseY; }
        set { SetProperty(ref reverseY, value); }

    }
    bool reverseY = false;


    /// <summary>
    /// 是否水平翻转 
    ///</summary>
    [SugarColumn(ColumnName = "ReverseX")]
    public bool ReverseX
    {
        get { return reverseX; }
        set { SetProperty(ref reverseX, value); }

    }
    bool reverseX = false;

    /// <summary>
    /// 预分频器
    /// </summary>
    [Display(Name = "预分频器")]
    [Required(ErrorMessage = "【{0}】:必须填写")]
    [Range(1, 128, ErrorMessage = "【{0}】:不在{1}-{2}范围内")]
    public int PreDivider
    {
        get { return preDivider; }
        set { SetProperty(ref preDivider, value); }

    }
    int preDivider = 1;

    /// <summary>
    /// 乘法器
    /// </summary>
    [Display(Name = "乘法器")]
    [Required(ErrorMessage = "【{0}】:必须填写")]
    [Range(1, 128, ErrorMessage = "【{0}】:不在{1}-{2}范围内")]
    public int Multiplier
    {
        get { return multiplier; }
        set { SetProperty(ref multiplier, value); }
    }
    int multiplier = 1;

    /// <summary>
    /// 后分频器
    /// </summary>
    [Display(Name = "预分频器")]
    [Required(ErrorMessage = "【{0}】:必须填写")]
    [Range(1, 128, ErrorMessage = "【{0}】:不在{1}-{2}范围内")]
    public int PostDivider
    {
        get { return postDivider; }
        set { SetProperty(ref postDivider, value); }

    }
    int postDivider = 1;

    /// <summary>
    /// 创建时间<br/>
    /// 默认值: CURRENT_TIMESTAMP
    ///</summary>
    [SugarColumn(ColumnName = "UpdateTime")]
    public DateTime UpdateTime { get; set; } = DateTime.Now;



    ///// <summary>
    /////  在平台上的标定数据 
    /////</summary>
    //[SugarColumn(ColumnName = "CAL", IsJson = true)]
    //public CameraCalibrationData? CAL
    //{
    //    get => cAL;
    //    set => SetProperty(ref cAL, value);
    //}
    //CameraCalibrationData? cAL;

    ///// <summary>
    ///// 基准，补偿值
    ///// </summary>
    //[SugarColumn(ColumnName = "CompensationValues", IsJson = true)]
    //public CompensationValue? CompensationValues
    //{
    //    get => compensationValues;
    //    set => SetProperty(ref compensationValues, value);
    //}
    //CompensationValue? compensationValues = new();

    /// <summary>
    /// 最大曝光时间
    ///</summary>
    [SugarColumn(IsIgnore = true)]
    public double MaxExposureTime
    {
        get { return maxExposureTime; }
        set { SetProperty(ref maxExposureTime, value); }

    }
    double maxExposureTime = 0;
    /// <summary>
    /// 最小曝光时间
    ///</summary>
    [SugarColumn(IsIgnore = true)]
    public double MinExposureTime
    {
        get { return minExposureTime; }
        set { SetProperty(ref minExposureTime, value); }

    }
    double minExposureTime = 0;
    /// <summary>
    /// 最大增益
    ///</summary>
    [SugarColumn(IsIgnore = true)]
    public double MaxGain
    {
        get { return maxGain; }
        set { SetProperty(ref maxGain, value); }

    }
    double maxGain = 0;
    /// <summary>
    /// 最小曝增益
    ///</summary>
    [SugarColumn(IsIgnore = true)]
    public double MinGain
    {
        get { return minGain; }
        set { SetProperty(ref minGain, value); }

    }
    double minGain = 0;
    /// <summary>
    /// 最大帧率
    ///</summary>
    [SugarColumn(IsIgnore = true)]
    public double MaxAcquisitionFrameRate
    {
        get { return maxAcquisitionFrameRate; }
        set { SetProperty(ref maxAcquisitionFrameRate, value); }

    }
    double maxAcquisitionFrameRate = 0;
    /// <summary>
    /// 最小帧率
    ///</summary>
    [SugarColumn(IsIgnore = true)]
    public double MinAcquisitionFrameRate
    {
        get { return minAcquisitionFrameRate; }
        set { SetProperty(ref minAcquisitionFrameRate, value); }

    }
    double minAcquisitionFrameRate = 0;
    /// <summary>
    /// 图像类型
    ///</summary>
    [SugarColumn(IsIgnore = true)]
    public string PixType
    {
        get { return pixType; }
        set { SetProperty(ref pixType, value); }

    }
    string pixType = "Mono8";


    /// <summary>
    /// 窗口句柄
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public HWindow? HWindowHanddle { get; set; }
}
