using HandyControl.Controls;
using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.Core.Module;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace IModule.FDLPT.ViewModel
{
    public partial class IOViewModel : ObservableRecipient, IHandle
    {
        [ObservableProperty]
        private List<LabelDataBase> _output = new List<LabelDataBase>();
        [ObservableProperty]
        private List<LabelDataBase> _input = new List<LabelDataBase>();
        System.Timers.Timer timer;
        IPLC plc;

        public IOViewModel()
        {
            plc = IPlatformService.Default.GetSingleton<IPLC>();
            plc.BitDescriptionHashTable.TryGetValue("Input", out List<string> InDescList);
            foreach (var desc in InDescList)
            {
                if (desc == "备用")
                {
                    continue;
                }
                var input = new LabelData<bool> { Label = desc, Data = false, IsReadOnly = desc != "备用" };
                Input.Add(input);
            }
            plc.BitDescriptionHashTable.TryGetValue("Output", out List<string> outDescList);
            foreach (var desc in outDescList)
            {
                if (desc == "备用")
                {
                    continue;
                }
                var output = new LabelData<bool> { Label = desc, Data = false, IsReadOnly = desc != "备用" };
                Output.Add(output);
            }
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
                var index = plc.BitDescriptionHashTable["Output"].FindIndex(o => o == ld.Label);
                var tag = plc.GetTagInfoByGroup("Output").FirstOrDefault();

                string add = tag.Members[index / 8].TT;

                var r_op = plc.Read<byte>(add);
                if (r_op.IsSuccess)
                {
                    var b = (byte)(r_op.Content ^ (1 << index % 8));
                    var w_op = plc.Write<byte>(add, b);
                    if (w_op.IsSuccess)
                    {
                        IPlatformService.Default.ShowToastMessage("状态切换成功");
                    }
                    else
                    {
                        IPlatformService.Default.ShowToastMessage("状态切换失败" + w_op.Message);
                    }
                }
                else
                {
                    IPlatformService.Default.ShowToastMessage("状态切换失败" + r_op.Message);
                }
            }
           
        }

        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }

        public void Load()
        {
            timer = new System.Timers.Timer();
            timer.Elapsed += Timer_Elapsed;
            timer.Interval = 1000 * 1;
            timer.Start();
        }

        private void Timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                //刷新Input状态
                BitArray inBits;
                var inTag = plc.GetTagInfoByGroup("Input").FirstOrDefault();
                var op1 = ((OPC)plc).ReadArray<byte>(inTag.TT);
                if (op1.IsSuccess)
                {
                    inBits = new BitArray(op1.Content);
                    foreach (var item in Input)
                    {
                        //找到对应的描述语句
                        var index = plc.BitDescriptionHashTable["Input"].FindIndex(o => o == item.Label);
                        ((LabelData<bool>)item).Data = inBits[index];
                    }
                }

                //刷新Output状态
                BitArray outBits;
                var outTag = plc.GetTagInfoByGroup("Output").FirstOrDefault();
                var op2 = ((OPC)plc).ReadArray<byte>(outTag.TT);
                if (op2.IsSuccess)
                {
                    outBits = new BitArray(op2.Content);
                    foreach (var item in Output)
                    {
                        //找到对应的描述语句
                        var index = plc.BitDescriptionHashTable["Output"].FindIndex(o => o == item.Label);
                        ((LabelData<bool>)item).Data = outBits[index];
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        public void Unload()
        {
            timer.Stop();
        }
    }
}
