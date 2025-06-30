using HandyControl.Controls;
using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.Core.Module;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace IModule.FDLPT.ViewModel
{
    public partial class IOViewModel : ObservableRecipient, ILoad
    {
        [ObservableProperty]
        private List<LabelDataBase> _output = new List<LabelDataBase>();
        [ObservableProperty]
        private List<LabelDataBase> _input = new List<LabelDataBase>();
        [ObservableProperty]
        private List<LabelDataBase> _rollPaperIO = new List<LabelDataBase>();

        System.Timers.Timer timer;
        IPLCOperation plc;
        private static readonly object _locker = new object();

        public IOViewModel()
        {
            //plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
            //plc.BitDescriptionHashTable.TryGetValue("Input", out List<string> InDescList);
            //foreach (var desc in InDescList)
            //{
            //    if (desc == "备用")
            //    {
            //        continue;
            //    }
            //    var input = new LabelData<bool> { Label = desc, Data = false };
            //    Input.Add(input);
            //}
            //plc.BitDescriptionHashTable.TryGetValue("Output", out List<string> outDescList);
            //foreach (var desc in outDescList)
            //{
            //    if (desc == "备用")
            //    {
            //        continue;
            //    }
            //    var output = new LabelData<bool> { Label = desc, Data = false };
            //    Output.Add(output);
            //}
            //plc.BitDescriptionHashTable.TryGetValue("RollPaperIO", out List<string> rollPaperIODescList);
            //int i = 0;
            //foreach (var desc in rollPaperIODescList)
            //{
            //    if (desc == "备用")
            //    {
            //        i++;
            //        continue;
            //    }
            //    var io = new LabelData<bool> { Label = desc, Data = false};
            //    if (i++ % 32 < 16)
            //    {
            //        io.IsReadOnly = true;
            //    }
            //    RollPaperIO.Add(io);
            //}
        }

        /// <summary>
        /// 切换IO状态
        /// </summary>
        [RelayCommand]
        public void SwitchIOStatus(object param)
        {
            //找到对应的描述语句
            if (param is LabelData<bool> ld)
            {
                //var index = plc.BitDescriptionHashTable["Output"].FindIndex(o => o == ld.Label);
                //var tag = plc.GetTagInfoByGroup("Output").FirstOrDefault();

                //string add = tag.Members[index / 8].TT;

                //var r_op = plc.Read<byte>(add);
                //if (r_op.IsSuccess)
                //{
                //    var b = (byte)(r_op.Content ^ (1 << index % 8));
                //    var w_op = plc.Write<byte>(add, b);
                //    if (w_op.IsSuccess)
                //    {
                //        IPlatformService.Default.ShowToastMessage("状态切换成功");
                //    }
                //    else
                //    {
                //        IPlatformService.Default.ShowToastMessage("状态切换失败" + w_op.Message);
                //    }
                //}
                //else
                //{
                //    IPlatformService.Default.ShowToastMessage("状态切换失败" + r_op.Message);
                //}
            }
        }

        [RelayCommand]
        public void SwitchRollPaperIOStatus(object param)
        {
            //找到对应的描述语句
            if (param is LabelData<bool> ld)
            {
                //var index = plc.BitDescriptionHashTable["RollPaperIO"].FindIndex(o => o == ld.Label);
                //var tag = plc.GetTagInfoByGroup("RollPaperIO").FirstOrDefault();

                //var datas = ((IPLCOperation)plc).ReadArray<uint>(tag.TT).GetValue();

                //if (datas != null)
                //{
                //    var b = (uint)(datas[index / 32] ^ (1 << index % 32));
                //    var w_op = plc.Write<uint>(tag.Members[index / 32].TT, b);
                //    if (w_op.IsSuccess)
                //    {
                //        IPlatformService.Default.ShowToastMessage("状态切换成功");
                //    }
                //    else
                //    {
                //        IPlatformService.Default.ShowToastMessage("状态切换失败" + w_op.Message);
                //    }
                //}
                //else
                //{
                //    IPlatformService.Default.ShowToastMessage("状态切换失败" + "读取原状态失败");
                //}
            }
        }

        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            timer.Stop();
            HelperWindowModel.GetInstance().HideWindow();
        }

        public void PreLoad()
        {
            timer = new System.Timers.Timer();
            timer.Elapsed += Timer_Elapsed;
            timer.Interval = 1000 * 2;
            timer.Start();
        }

        private void Timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                ////刷新Input状态
                //BitArray inBits;
                //var inTag = plc.GetTagInfoByGroup("Input").FirstOrDefault();
                //var op1 = ((IPLCOperation)plc).ReadArray<byte>(inTag.TT);
                //if (op1.IsSuccess)
                //{
                //    inBits = new BitArray(op1.Content);
                //    foreach (var item in Input)
                //    {
                //        //找到对应的描述语句
                //        var index = plc.BitDescriptionHashTable["Input"].FindIndex(o => o == item.Label);
                //        ((LabelData<bool>)item).Data = inBits[index];
                //    }
                //}

                ////刷新Output状态
                //BitArray outBits;
                //var outTag = plc.GetTagInfoByGroup("Output").FirstOrDefault();
                //var op2 = ((IPLCOperation)plc).ReadArray<byte>(outTag.TT);
                //if (op2.IsSuccess)
                //{
                //    outBits = new BitArray(op2.Content);
                //    foreach (var item in Output)
                //    {
                //        //找到对应的描述语句
                //        var index = plc.BitDescriptionHashTable["Output"].FindIndex(o => o == item.Label);
                //        ((LabelData<bool>)item).Data = outBits[index];
                //    }
                //}

                ////刷新RollPaperIO状态
                //var rollPaperIOTag = plc.GetTagInfoByGroup("RollPaperIO").FirstOrDefault();
                //List<BitArray> rollPaperIOBits = new List<BitArray>();
                //var op3 = ((IPLCOperation)plc).ReadArray<uint>(rollPaperIOTag.TT);
                //if (op3.IsSuccess)
                //{
                //    op3.Content.ForEach(o =>
                //    {
                //        rollPaperIOBits.Add(new BitArray(BitConverter.GetBytes(o)));
                //    });
                //}
                //foreach (var item in RollPaperIO)
                //{
                //    //找到对应的描述语句
                //    var index = plc.BitDescriptionHashTable["RollPaperIO"].FindIndex(o => o == item.Label);
                //    ((LabelData<bool>)item).Data = rollPaperIOBits[index / 32][index % 32];
                //}
            }
            catch (Exception ex)
            {

            }
        }
    }
}
