using IModule.FDLPT.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Common
{
    public static class PLCLabel
    {

        //印刷参数结构体标签
        public const string Print_Param_Struct = "印刷.参数";
        // 转台台面参数结构体标签
        public const string Turntable_Param_Struct = "转台.台面参数";
        // 进片参数结构体标签
        public const string InSheet_Param_Struct = "进片.参数";
        // 出片参数结构体标签
        public const string OutSheet_Param_Struct = "出片.参数";
        // 点位状态结构体标签
        public const string Position_Status_Struct = "印刷.状态.印刷头";
        // 点位下发结构体标签
        public const string Position_Issue_Struct = "印刷.下发.印刷头";

        // 系统下发
        public const string System_Issue_AllowOutUnPrint = "系统.下发.未印刷允许出片";
        public const string System_Issue_SqueegeeAdvanceAction = "系统.下发.刮墨刀提前动作";
        public const string System_Issue_NoPrintMode = "系统.下发.无片印刷模式";
        public const string System_Issue_InkReturnBeforePrint = "系统.下发.先回墨再印刷";
        public const string System_Issue_ScreenDetectIgnore = "系统.下发.丝网检测忽略";
        public const string System_Issue_AutoPaperRoll = "系统.下发.自动卷纸功能";
        public const string System_Issue_TopLightEnable = "系统.下发.上光源启用";
        public const string System_Issue_IndicatorFlash = "系统.下发.指示灯闪烁";
        public const string System_Issue_OverprintMode = "系统.下发.叠印模式";
        public const string System_Issue_CameraOn = "系统.下发.相机开启";
        public const string System_Issue_DoorCheckIgnore = "系统.下发.门检忽略";
        public const string System_Issue_BeltClean = "系统.下发.皮带清洁";
        public const string System_Issue_StatisticsClear = "系统.下发.统计清零";
        public const string System_Issue_MachineReset = "系统.下发.整机复位";
        public const string System_Issue_Chiller = "系统.下发.冷水机";
        public const string System_Issue_NoSheet = "系统.下发.不要片";
        public const string System_Issue_MainPower = "系统.下发.主供电";
        public const string System_Issue_Direct = "系统.下发.直通";

        // 系统状态
        public const string System_Status_Running = "系统.状态.运行";
        public const string System_Status_Stop = "系统.状态.停止";
        public const string System_Status_Debugging = "系统.状态.调试中";
        public const string System_Status_Starting = "系统.状态.启动中";
        public const string System_Status_Homing = "系统.状态.回原中";
        public const string System_Status_Alarming = "系统.状态.报警中";
        public const string System_Status_Heartbeat = "系统.状态.心跳包";
        public const string System_Status_DeviceSafety = "系统.状态.设备安全";
        public const string System_Status_HomeComplete = "系统.状态.回原完成";

        // 系统报警
        public const string System_Alarm_LwWord = "系统.报警.lwWORD";
        public const string System_Alarm_XBit = "系统.报警.xBit";

        // 转台台面状态
        //public const string Turntable_Status_SheetInComplete1 = "转台.台面状态[1].进片完成";
        //public const string Turntable_Status_SheetInComplete2 = "转台.台面状态[2].进片完成";
        //public const string Turntable_Status_SheetInComplete3 = "转台.台面状态[3].进片完成";
        //public const string Turntable_Status_SheetInComplete4 = "转台.台面状态[4].进片完成";

        //public const string Turntable_Status_PhotoComplete1 = "转台.台面状态[1].拍照完成";
        //public const string Turntable_Status_PhotoComplete2 = "转台.台面状态[2].拍照完成";
        //public const string Turntable_Status_PhotoComplete3 = "转台.台面状态[3].拍照完成";
        //public const string Turntable_Status_PhotoComplete4 = "转台.台面状态[4].拍照完成";

        //public const string Turntable_Status_AlignComplete1 = "转台.台面状态[1].纠偏完成";
        //public const string Turntable_Status_AlignComplete2 = "转台.台面状态[2].纠偏完成";
        //public const string Turntable_Status_AlignComplete3 = "转台.台面状态[3].纠偏完成";
        //public const string Turntable_Status_AlignComplete4 = "转台.台面状态[4].纠偏完成";

        //public const string Turntable_Status_PrintComplete1 = "转台.台面状态[1].印刷完成";
        //public const string Turntable_Status_PrintComplete2 = "转台.台面状态[2].印刷完成";
        //public const string Turntable_Status_PrintComplete3 = "转台.台面状态[3].印刷完成";
        //public const string Turntable_Status_PrintComplete4 = "转台.台面状态[4].印刷完成";

        //public const string Turntable_Status_SheetOutComplete1 = "转台.台面状态[1].出片完成";
        //public const string Turntable_Status_SheetOutComplete2 = "转台.台面状态[2].出片完成";
        //public const string Turntable_Status_SheetOutComplete3 = "转台.台面状态[3].出片完成";
        //public const string Turntable_Status_SheetOutComplete4 = "转台.台面状态[4].出片完成";

        //public const string Turntable_Status_WaitingPrint1 = "转台.台面状态[1].等待印刷";
        //public const string Turntable_Status_WaitingPrint2 = "转台.台面状态[2].等待印刷";
        //public const string Turntable_Status_WaitingPrint3 = "转台.台面状态[3].等待印刷";
        //public const string Turntable_Status_WaitingPrint4 = "转台.台面状态[4].等待印刷";

        //public const string Turntable_Status_HomeComplete1 = "转台.台面状态[1].回原完成";
        //public const string Turntable_Status_HomeComplete2 = "转台.台面状态[2].回原完成";
        //public const string Turntable_Status_HomeComplete3 = "转台.台面状态[3].回原完成";
        //public const string Turntable_Status_HomeComplete4 = "转台.台面状态[4].回原完成";

        //public const string Turntable_Status_HasSheet1 = "转台.台面状态[1].台面有片";
        //public const string Turntable_Status_HasSheet2 = "转台.台面状态[2].台面有片";
        //public const string Turntable_Status_HasSheet3 = "转台.台面状态[3].台面有片";
        //public const string Turntable_Status_HasSheet4 = "转台.台面状态[4].台面有片";

        //public const string Turntable_Status_SheetInProcess1 = "转台.台面状态[1].正在进片";
        //public const string Turntable_Status_SheetInProcess2 = "转台.台面状态[2].正在进片";
        //public const string Turntable_Status_SheetInProcess3 = "转台.台面状态[3].正在进片";
        //public const string Turntable_Status_SheetInProcess4 = "转台.台面状态[4].正在进片";

        //public const string Turntable_Status_SheetOutProcess1 = "转台.台面状态[1].正在出片";
        //public const string Turntable_Status_SheetOutProcess2 = "转台.台面状态[2].正在出片";
        //public const string Turntable_Status_SheetOutProcess3 = "转台.台面状态[3].正在出片";
        //public const string Turntable_Status_SheetOutProcess4 = "转台.台面状态[4].正在出片";

        //public const string Turntable_Status_AlignProcess1 = "转台.台面状态[1].正在纠偏";
        //public const string Turntable_Status_AlignProcess2 = "转台.台面状态[2].正在纠偏";
        //public const string Turntable_Status_AlignProcess3 = "转台.台面状态[3].正在纠偏";
        //public const string Turntable_Status_AlignProcess4 = "转台.台面状态[4].正在纠偏";

        //public const string Turntable_Status_PrintProcess1 = "转台.台面状态[1].正在印刷";
        //public const string Turntable_Status_PrintProcess2 = "转台.台面状态[2].正在印刷";
        //public const string Turntable_Status_PrintProcess3 = "转台.台面状态[3].正在印刷";
        //public const string Turntable_Status_PrintProcess4 = "转台.台面状态[4].正在印刷";

        //public const string Turntable_Status_PrintAbort1 = "转台.台面状态[1].印刷终止";
        //public const string Turntable_Status_PrintAbort2 = "转台.台面状态[2].印刷终止";
        //public const string Turntable_Status_PrintAbort3 = "转台.台面状态[3].印刷终止";
        //public const string Turntable_Status_PrintAbort4 = "转台.台面状态[4].印刷终止";

        public const string Turntable_Status_InnerRollDiameter1 = "转台.台面状态[1].内轴当前卷径";
        public const string Turntable_Status_InnerRollDiameter2 = "转台.台面状态[2].内轴当前卷径";
        public const string Turntable_Status_InnerRollDiameter3 = "转台.台面状态[3].内轴当前卷径";
        public const string Turntable_Status_InnerRollDiameter4 = "转台.台面状态[4].内轴当前卷径";

        public const string Turntable_Status_OuterRollDiameter1 = "转台.台面状态[1].外轴当前卷径";
        public const string Turntable_Status_OuterRollDiameter2 = "转台.台面状态[2].外轴当前卷径";
        public const string Turntable_Status_OuterRollDiameter3 = "转台.台面状态[3].外轴当前卷径";
        public const string Turntable_Status_OuterRollDiameter4 = "转台.台面状态[4].外轴当前卷径";

        public const string Turntable_Status_PrintPosition1 = "转台.台面状态[1].印刷位置";
        public const string Turntable_Status_PrintPosition2 = "转台.台面状态[2].印刷位置";
        public const string Turntable_Status_PrintPosition3 = "转台.台面状态[3].印刷位置";
        public const string Turntable_Status_PrintPosition4 = "转台.台面状态[4].印刷位置";

        public const string Turntable_Status_SheetOutPosition1 = "转台.台面状态[1].出片位置";
        public const string Turntable_Status_SheetOutPosition2 = "转台.台面状态[2].出片位置";
        public const string Turntable_Status_SheetOutPosition3 = "转台.台面状态[3].出片位置";
        public const string Turntable_Status_SheetOutPosition4 = "转台.台面状态[4].出片位置";

        public const string Turntable_Status_StandbyPosition1 = "转台.台面状态[1].待机位置";
        public const string Turntable_Status_StandbyPosition2 = "转台.台面状态[2].待机位置";
        public const string Turntable_Status_StandbyPosition3 = "转台.台面状态[3].待机位置";
        public const string Turntable_Status_StandbyPosition4 = "转台.台面状态[4].待机位置";

        public const string Turntable_Status_SheetInPosition1 = "转台.台面状态[1].进片位置";
        public const string Turntable_Status_SheetInPosition2 = "转台.台面状态[2].进片位置";
        public const string Turntable_Status_SheetInPosition3 = "转台.台面状态[3].进片位置";
        public const string Turntable_Status_SheetInPosition4 = "转台.台面状态[4].进片位置";

        // 转台台面下发
        public const string Turntable_Issue_PaperRollReset1 = "转台.台面下发[1].卷纸复位";
        public const string Turntable_Issue_PaperRollReset2 = "转台.台面下发[2].卷纸复位";
        public const string Turntable_Issue_PaperRollReset3 = "转台.台面下发[3].卷纸复位";
        public const string Turntable_Issue_PaperRollReset4 = "转台.台面下发[4].卷纸复位";

        public const string Turntable_Issue_SheetIn1 = "转台.台面下发[1].进纸";
        public const string Turntable_Issue_SheetIn2 = "转台.台面下发[2].进纸";
        public const string Turntable_Issue_SheetIn3 = "转台.台面下发[3].进纸";
        public const string Turntable_Issue_SheetIn4 = "转台.台面下发[4].进纸";

        public const string Turntable_Issue_SheetOut1 = "转台.台面下发[1].退纸";
        public const string Turntable_Issue_SheetOut2 = "转台.台面下发[2].退纸";
        public const string Turntable_Issue_SheetOut3 = "转台.台面下发[3].退纸";
        public const string Turntable_Issue_SheetOut4 = "转台.台面下发[4].退纸";

        public const string Turntable_Issue_ChangePaperRoll1 = "转台.台面下发[1].更换卷纸";
        public const string Turntable_Issue_ChangePaperRoll2 = "转台.台面下发[2].更换卷纸";
        public const string Turntable_Issue_ChangePaperRoll3 = "转台.台面下发[3].更换卷纸";
        public const string Turntable_Issue_ChangePaperRoll4 = "转台.台面下发[4].更换卷纸";

        public const string Turntable_Issue_Disable1 = "转台.台面下发[1].禁用";
        public const string Turntable_Issue_Disable2 = "转台.台面下发[2].禁用";
        public const string Turntable_Issue_Disable3 = "转台.台面下发[3].禁用";
        public const string Turntable_Issue_Disable4 = "转台.台面下发[4].禁用";

        public const string Turntable_Issue_FeedOnePaper1 = "转台.台面下发[1].进一段纸";
        public const string Turntable_Issue_FeedOnePaper2 = "转台.台面下发[2].进一段纸";
        public const string Turntable_Issue_FeedOnePaper3 = "转台.台面下发[3].进一段纸";
        public const string Turntable_Issue_FeedOnePaper4 = "转台.台面下发[4].进一段纸";

        public const string Turntable_Issue_SetVaccum1 = "转台.台面下发[1].吸真空";
        public const string Turntable_Issue_SetVaccum2 = "转台.台面下发[2].吸真空";
        public const string Turntable_Issue_SetVaccum3 = "转台.台面下发[3].吸真空";
        public const string Turntable_Issue_SetVaccum4 = "转台.台面下发[4].吸真空";

        public const string Turntable_Issue_ResetVaccum1 = "转台.台面下发[1].破真空";
        public const string Turntable_Issue_ResetVaccum2 = "转台.台面下发[2].破真空";
        public const string Turntable_Issue_ResetVaccum3 = "转台.台面下发[3].破真空";
        public const string Turntable_Issue_ResetVaccum4 = "转台.台面下发[4].破真空";

        public const string Turntable_Issue_Valve1 = "转台.台面下发[1].大小气";
        public const string Turntable_Issue_Valve2 = "转台.台面下发[2].大小气";
        public const string Turntable_Issue_Valve3 = "转台.台面下发[3].大小气";
        public const string Turntable_Issue_Valve4 = "转台.台面下发[4].大小气";

        public const string Turntable_Issue_Light1 = "转台.台面下发[1].开台面光源";
        public const string Turntable_Issue_Light2 = "转台.台面下发[2].开台面光源";
        public const string Turntable_Issue_Light3 = "转台.台面下发[3].开台面光源";
        public const string Turntable_Issue_Light4 = "转台.台面下发[4].开台面光源";

        // 转台转台状态
        public const string Turntable_Status_CTTime = "转台.转台状态.CT时间";
        public const string Turntable_Status_InitialPositionTime = "转台.转台状态.初定位时间";
        public const string Turntable_Status_FinalPositionTime = "转台.转台状态.终定位时间";
        public const string Turntable_Status_Busy = "转台.转台状态.Busy";

        // 转台转台下发
        public const string Turntable_Issue_Start = "转台.转台下发.转台启动";

        // 转台转台参数
        public const string Turntable_Param_MotionTime = "转台.转台参数.转台运动时间";
        public const string Turntable_Param_CTLimitTime = "转台.转台参数.CT限制时间";

        // 转台报警
        public const string Turntable_Alarm_LwWord = "转台.报警.lwWORD";
        public const string Turntable_Alarm_XBit = "转台.报警.xBit";

        // 印刷状态
        public const string Print_Status_PrintHead_LiftAxis_StandbyPos = "印刷.状态.印刷头.升降轴.待机位置";
        public const string Print_Status_PrintHead_LiftAxis_PrintReadyPos = "印刷.状态.印刷头.升降轴.印刷准备位置";
        public const string Print_Status_PrintHead_LiftAxis_PrintPos = "印刷.状态.印刷头.升降轴.印刷位置";
        public const string Print_Status_PrintHead_LiftAxis_ScreenCalibPos = "印刷.状态.印刷头.升降轴.丝网标定位置";
        public const string Print_Status_PrintHead_LiftAxis_HeightMeasurePos = "印刷.状态.印刷头.升降轴.测高位置";

        public const string Print_Status_PrintHead_TransAxis_StandbyPos = "印刷.状态.印刷头.平移轴.待机位置";
        public const string Print_Status_PrintHead_TransAxis_PrintStartPos = "印刷.状态.印刷头.平移轴.印刷起始位置";
        public const string Print_Status_PrintHead_TransAxis_PrintEndPos = "印刷.状态.印刷头.平移轴.印刷终止位置";
        public const string Print_Status_PrintHead_TransAxis_ChangeSqueegeeInk = "印刷.状态.印刷头.平移轴.更换刮刀墨刀";
        public const string Print_Status_PrintHead_TransAxis_ChangeScreenPos = "印刷.状态.印刷头.平移轴.更换丝网位置";

        public const string Print_Status_PrintHead_SqueegeeAxis_StandbyPos = "印刷.状态.印刷头.刮刀轴.待机位置";
        public const string Print_Status_PrintHead_SqueegeeAxis_PrintReadyPos = "印刷.状态.印刷头.刮刀轴.印刷准备位置";
        public const string Print_Status_PrintHead_SqueegeeAxis_PrintPos = "印刷.状态.印刷头.刮刀轴.印刷位置";
        public const string Print_Status_PrintHead_SqueegeeAxis_ChangePos = "印刷.状态.印刷头.刮刀轴.更换刮刀位置";

        public const string Print_Status_PrintHead_InkAxis_StandbyPos = "印刷.状态.印刷头.墨刀轴.待机位置";
        public const string Print_Status_PrintHead_InkAxis_ReturnReadyPos = "印刷.状态.印刷头.墨刀轴.回墨准备位置";
        public const string Print_Status_PrintHead_InkAxis_ReturnPos = "印刷.状态.印刷头.墨刀轴.回墨位置";
        public const string Print_Status_PrintHead_InkAxis_ChangePos = "印刷.状态.印刷头.墨刀轴.更换墨刀位置";

        public const string Print_Status_PrintHead_XAxis_StandbyPos = "印刷.状态.印刷头.X轴.待机位置";
        public const string Print_Status_PrintHead_XAxis_AlignPos = "印刷.状态.印刷头.X轴.定位位置";
        public const string Print_Status_PrintHead_YAxis_StandbyPos = "印刷.状态.印刷头.Y轴.待机位置";
        public const string Print_Status_PrintHead_YAxis_AlignPos = "印刷.状态.印刷头.Y轴.定位位置";
        public const string Print_Status_PrintHead_TAxis_StandbyPos = "印刷.状态.印刷头.T轴.待机位置";
        public const string Print_Status_PrintHead_TAxis_AlignPos = "印刷.状态.印刷头.T轴.定位位置";

        public const string Print_Status_PrintCount = "印刷.状态.印刷计数";
        public const string Print_Status_PrintTime = "印刷.状态.印刷时间";
        public const string Print_Status_Printing = "印刷.状态.正在印刷";
        public const string Print_Status_InkReturning = "印刷.状态.正在回墨";
        public const string Print_Status_UnprintedCount = "印刷.状态.未印刷计数";
        public const string Print_Status_SqueegeeCompression = "印刷.状态.刮刀压缩量";

        // 印刷下发
        public const string Print_Issue_PrintHead_LiftAxis_StandbyPos = "印刷.下发.印刷头.升降轴.待机位置";
        public const string Print_Issue_PrintHead_LiftAxis_PrintReadyPos = "印刷.下发.印刷头.升降轴.印刷准备位置";
        public const string Print_Issue_PrintHead_LiftAxis_PrintPos = "印刷.下发.印刷头.升降轴.印刷位置";
        public const string Print_Issue_PrintHead_LiftAxis_ScreenCalibPos = "印刷.下发.印刷头.升降轴.丝网标定位置";
        public const string Print_Issue_PrintHead_LiftAxis_HeightMeasurePos = "印刷.下发.印刷头.升降轴.测高位置";

        public const string Print_Issue_PrintHead_TransAxis_StandbyPos = "印刷.下发.印刷头.平移轴.待机位置";
        public const string Print_Issue_PrintHead_TransAxis_PrintStartPos = "印刷.下发.印刷头.平移轴.印刷起始位置";
        public const string Print_Issue_PrintHead_TransAxis_PrintEndPos = "印刷.下发.印刷头.平移轴.印刷终止位置";
        public const string Print_Issue_PrintHead_TransAxis_ChangeSqueegeeInk = "印刷.下发.印刷头.平移轴.更换刮刀墨刀";
        public const string Print_Issue_PrintHead_TransAxis_ChangeScreenPos = "印刷.下发.印刷头.平移轴.更换丝网位置";

        public const string Print_Issue_PrintHead_SqueegeeAxis_StandbyPos = "印刷.下发.印刷头.刮刀轴.待机位置";
        public const string Print_Issue_PrintHead_SqueegeeAxis_PrintReadyPos = "印刷.下发.印刷头.刮刀轴.印刷准备位置";
        public const string Print_Issue_PrintHead_SqueegeeAxis_PrintPos = "印刷.下发.印刷头.刮刀轴.印刷位置";
        public const string Print_Issue_PrintHead_SqueegeeAxis_ChangePos = "印刷.下发.印刷头.刮刀轴.更换刮刀位置";

        public const string Print_Issue_PrintHead_InkAxis_StandbyPos = "印刷.下发.印刷头.墨刀轴.待机位置";
        public const string Print_Issue_PrintHead_InkAxis_ReturnReadyPos = "印刷.下发.印刷头.墨刀轴.回墨准备位置";
        public const string Print_Issue_PrintHead_InkAxis_ReturnPos = "印刷.下发.印刷头.墨刀轴.回墨位置";
        public const string Print_Issue_PrintHead_InkAxis_ChangePos = "印刷.下发.印刷头.墨刀轴.更换墨刀位置";

        public const string Print_Issue_PrintHead_XAxis_StandbyPos = "印刷.下发.印刷头.X轴.待机位置";
        public const string Print_Issue_PrintHead_XAxis_AlignPos = "印刷.下发.印刷头.X轴.定位位置";
        public const string Print_Issue_PrintHead_YAxis_StandbyPos = "印刷.下发.印刷头.Y轴.待机位置";
        public const string Print_Issue_PrintHead_YAxis_AlignPos = "印刷.下发.印刷头.Y轴.定位位置";
        public const string Print_Issue_PrintHead_TAxis_StandbyPos = "印刷.下发.印刷头.T轴.待机位置";
        public const string Print_Issue_PrintHead_TAxis_AlignPos = "印刷.下发.印刷头.T轴.定位位置";

        public const string Print_Issue_SinglePrint = "印刷.下发.单次印刷";
        public const string Print_Issue_SingleSqueegee = "印刷.下发.单次刮";
        public const string Print_Issue_SingleInkReturn = "印刷.下发.单次回墨";
        public const string Print_Issue_ChangeScreen = "印刷.下发.更换丝网";
        public const string Print_Issue_ClampScreen = "印刷.下发.夹紧丝网";
        public const string Print_Issue_ChangeSqueegeeInk = "印刷.下发.刮刀墨刀更换";
        public const string Print_Issue_SqueegeeInkReturn = "印刷.下发.刮刀墨刀回位";
        public const string Print_Issue_SqueegeeCompressionCalib = "印刷.下发.刮刀压缩量标定";

        

        // 印刷报警
        public const string Print_Alarm_LwWord = "印刷.报警.lwWORD";
        public const string Print_Alarm_XBit = "印刷.报警.xBit";

        // 纠偏状态
        public const string Align_Status_Aligning = "纠偏.状态.正在纠偏";
        public const string Align_Status_AlignComplete = "纠偏.状态.纠偏完成";
        public const string Align_Status_PositionComplete = "纠偏.状态.定位完成";
        public const string Align_Status_XAxisActualPos = "纠偏.状态.X轴实际位置";
        public const string Align_Status_YAxisActualPos = "纠偏.状态.Y轴实际位置";
        public const string Align_Status_TAxisActualPos = "纠偏.状态.T轴实际位置";
        public const string Align_Status_XAxisPosError = "纠偏.状态.X轴到位误差";
        public const string Align_Status_YAxisPosError = "纠偏.状态.Y轴到位误差";
        public const string Align_Status_TAxisPosError = "纠偏.状态.T轴到位误差";

        // 纠偏下发
        public const string Align_Issue_CameraTrigger = "纠偏.下发.相机触发";
        public const string Align_Issue_CorrectionTrigger = "纠偏.下发.校正触发";
        public const string Align_Issue_TablePreCalibNG = "纠偏.下发.台面预校NG";
        public const string Align_Issue_XAxisOffset = "纠偏.下发.X轴偏移量";
        public const string Align_Issue_YAxisOffset = "纠偏.下发.Y轴偏移量";
        public const string Align_Issue_TAxisOffset = "纠偏.下发.T轴偏移量";

        // 纠偏参数
        public const string Align_Param_Camera6ExposureDelay = "纠偏.参数.相机6曝光延时";
        public const string Align_Param_Camera0145ExposureDelay = "纠偏.参数.相机0145曝光延时";
        public const string Align_Param_Camera0145LightDelay = "纠偏.参数.相机0145光源延时";

        // 纠偏报警
        public const string Align_Alarm_DwWord = "纠偏.报警.dwWORD";
        public const string Align_Alarm_XBit = "纠偏.报警.xBit";

        // 进片参数
        public const string SheetIn_Param_CVSpeed = "进片.参数.CV速度";
        public const string SheetIn_Param_CVAccel = "进片.参数.CV加速度";
        public const string SheetIn_Param_CVDecel = "进片.参数.CV减速度";
        public const string SheetIn_Param_CV0SheetInDistance = "进片.参数.CV0进片距离";
        public const string SheetIn_Param_CV0StopDistance = "进片.参数.CV0停片距离";
        public const string SheetIn_Param_CV1SheetInDistance = "进片.参数.CV1进片距离";
        public const string SheetIn_Param_CV1StopDistance = "进片.参数.CV1停片距离";
        public const string SheetIn_Param_CV2SheetInDistance = "进片.参数.CV2进片距离";
        public const string SheetIn_Param_CV2StopDistance = "进片.参数.CV2停片距离";
        public const string SheetIn_Param_CV3SheetInDistance = "进片.参数.CV3进片距离";
        public const string SheetIn_Param_CV3StopDistance = "进片.参数.CV3停片距离";

        // 进片状态
        public const string SheetIn_Status_CV3ClampPos = "进片.状态.CV3夹紧位置";
        public const string SheetIn_Status_CV3ReleasePos = "进片.状态.CV3松开位置";
        public const string SheetIn_Status_CVDate = "进片.状态.CVDate";
        public const string SheetIn_Status_CVDateBuffer = "进片.状态.CVDateBuffer";
        public const string SheetIn_Status_TransferDate = "进片.状态.TransferDate";
        public const string SheetIn_Status_SheetInTime = "进片.状态.进片时间";
        public const string SheetIn_Status_SheetInCount = "进片.状态.进片计数";
        public const string SheetIn_Status_SheetInProcess = "进片.状态.正在进片";

        // 进片下发
        public const string SheetIn_Issue_CV3ClampClamp = "进片.下发.CV3夹片夹紧";
        public const string SheetIn_Issue_CV3ClampRelease = "进片.下发.CV3夹片松开";

        // 进片报警
        public const string SheetIn_Alarm_LwWord = "进片.报警.lwWORD";
        public const string SheetIn_Alarm_XBit = "进片.报警.xBit";

        // 出片状态
        public const string SheetOut_Status_CVDate = "出片.状态.CVDate";
        public const string SheetOut_Status_CVDateBuffer = "出片.状态.CVDateBuffer";
        public const string SheetOut_Status_TransferDate = "出片.状态.TransferDate";
        public const string SheetOut_Status_CylinderUpInPos = "出片.状态.气缸上升到位";
        public const string SheetOut_Status_CylinderDownInPos = "出片.状态.气缸下降到位";
        public const string SheetOut_Status_SheetOutTime = "出片.状态.出片时间";
        public const string SheetOut_Status_SheetOutCount = "出片.状态.出片计数";

        // 出片下发
        public const string SheetOut_Issue_CylinderUp = "出片.下发.气缸上升";
        public const string SheetOut_Issue_CylinderDown = "出片.下发.气缸下降";
        public const string SheetOut_Issue_AOICameraTrigger = "出片.下发.AOI相机触发";
        public const string SheetOut_Issue_AOILightTrigger = "出片.下发.AOI光源触发";

        // 出片参数
        public const string SheetOut_Param_CVSpeed = "出片.参数.CV速度";
        public const string SheetOut_Param_CVAccel = "出片.参数.CV加速度";
        public const string SheetOut_Param_CVDecel = "出片.参数.CV减速度";
        public const string SheetOut_Param_CVSheetOutDistance = "出片.参数.CV出片距离";
        public const string SheetOut_Param_CVStopDistance = "出片.参数.CV停片距离";

        // 出片报警
        public const string SheetOut_Alarm_LwWord = "出片.报警.lwWORD";
        public const string SheetOut_Alarm_XBit = "出片.报警.xBit";

        public static readonly Dictionary<string, string[]> TableLabels = new Dictionary<string, string[]>
        {
            { "内轴当前卷径", new string[] { PLCLabel.Turntable_Status_InnerRollDiameter1, PLCLabel.Turntable_Status_InnerRollDiameter2, PLCLabel.Turntable_Status_InnerRollDiameter3, PLCLabel.Turntable_Status_InnerRollDiameter4 } },
            { "外轴当前卷径", new string[] { PLCLabel.Turntable_Status_OuterRollDiameter1, PLCLabel.Turntable_Status_OuterRollDiameter2, PLCLabel.Turntable_Status_OuterRollDiameter3, PLCLabel.Turntable_Status_OuterRollDiameter4 } },
            { "印刷位置", new string[] { PLCLabel.Turntable_Status_PrintPosition1, PLCLabel.Turntable_Status_PrintPosition2, PLCLabel.Turntable_Status_PrintPosition3, PLCLabel.Turntable_Status_PrintPosition4 } },
            { "出片位置", new string[] { PLCLabel.Turntable_Status_SheetOutPosition1, PLCLabel.Turntable_Status_SheetOutPosition2, PLCLabel.Turntable_Status_SheetOutPosition3, PLCLabel.Turntable_Status_SheetOutPosition4 } },
            { "待机位置", new string[] { PLCLabel.Turntable_Status_StandbyPosition1, PLCLabel.Turntable_Status_StandbyPosition2, PLCLabel.Turntable_Status_StandbyPosition3, PLCLabel.Turntable_Status_StandbyPosition4 } },
            { "进片位置", new string[] { PLCLabel.Turntable_Status_SheetInPosition1, PLCLabel.Turntable_Status_SheetInPosition2, PLCLabel.Turntable_Status_SheetInPosition3, PLCLabel.Turntable_Status_SheetInPosition4 } },
            { "卷纸复位", new string[] { PLCLabel.Turntable_Issue_PaperRollReset1, PLCLabel.Turntable_Issue_PaperRollReset2, PLCLabel.Turntable_Issue_PaperRollReset3, PLCLabel.Turntable_Issue_PaperRollReset4 } },
            { "进纸", new string[] { PLCLabel.Turntable_Issue_SheetIn1, PLCLabel.Turntable_Issue_SheetIn2, PLCLabel.Turntable_Issue_SheetIn3, PLCLabel.Turntable_Issue_SheetIn4 } },
            { "退纸", new string[] { PLCLabel.Turntable_Issue_SheetOut1, PLCLabel.Turntable_Issue_SheetOut2, PLCLabel.Turntable_Issue_SheetOut3, PLCLabel.Turntable_Issue_SheetOut4 } },
            { "更换卷纸", new string[] { PLCLabel.Turntable_Issue_ChangePaperRoll1, PLCLabel.Turntable_Issue_ChangePaperRoll2, PLCLabel.Turntable_Issue_ChangePaperRoll3, PLCLabel.Turntable_Issue_ChangePaperRoll4 } },
            { "禁用", new string[] { PLCLabel.Turntable_Issue_Disable1, PLCLabel.Turntable_Issue_Disable2, PLCLabel.Turntable_Issue_Disable3, PLCLabel.Turntable_Issue_Disable4 } },
            { "进一段纸", new string[] { PLCLabel.Turntable_Issue_FeedOnePaper1, PLCLabel.Turntable_Issue_FeedOnePaper2, PLCLabel.Turntable_Issue_FeedOnePaper3, PLCLabel.Turntable_Issue_FeedOnePaper4 } },
            { "吸真空", new string[] { PLCLabel.Turntable_Issue_SetVaccum1, PLCLabel.Turntable_Issue_SetVaccum2, PLCLabel.Turntable_Issue_SetVaccum3, PLCLabel.Turntable_Issue_SetVaccum4 } },
            { "破真空", new string[] { PLCLabel.Turntable_Issue_ResetVaccum1, PLCLabel.Turntable_Issue_ResetVaccum2, PLCLabel.Turntable_Issue_ResetVaccum3, PLCLabel.Turntable_Issue_ResetVaccum4 } },
            { "大小气", new string[] { PLCLabel.Turntable_Issue_Valve1, PLCLabel.Turntable_Issue_Valve2, PLCLabel.Turntable_Issue_Valve3, PLCLabel.Turntable_Issue_Valve4 } },
            { "开台面光源", new string[] { PLCLabel.Turntable_Issue_Light1, PLCLabel.Turntable_Issue_Light2, PLCLabel.Turntable_Issue_Light3, PLCLabel.Turntable_Issue_Light4 } },
        };

        public static string GetTableLabel(string info, TableId tableId)
        {
            if(TableLabels.TryGetValue(info, out string[] labels))
            {
                return labels[(int)tableId];
            }
            return "";
        }

        public static string BuildLabel(params string[] strs)
        {
            StringBuilder builder = new StringBuilder();
            foreach (var item in strs)
            {
                builder.Append(item);
            }
            return builder.ToString();
        }

        public static string GetVacuumLabel(TableId tableId, TableSide side, bool flag)
        {
            string info = flag ? "吸真空" : "破真空";
            return BuildLabel(GetTableLabel(info, tableId), "[", ((int)side + 1).ToString(), "]");
        }
    }
}
