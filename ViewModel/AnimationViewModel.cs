using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using Master.Core.Module;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class AnimationViewModel : ObservableRecipient
    {
        public ObservableCollection<ProductGroup> InBeltProductInfo { get; set; } = new ObservableCollection<ProductGroup>();
        public ObservableCollection<ProductGroup> TableProductInfo { get; set; } = new ObservableCollection<ProductGroup>();
        public ObservableCollection<ProductGroup> OutBeltProductInfo { get; set; } = new ObservableCollection<ProductGroup>();
        private int posNum = 15;

        [ObservableProperty]
        private double _value = 0;
        public AnimationViewModel()
        {
            //转台角度监控
            PLCMonitor<double> monitor = new PLCMonitor<double>("", ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).OperationId); //转台角度地址、长度、刷新时间
            //绑定数值变化事件
            //monitor.ValueChanged += TurntableAngleChanged;
            //if (!CommonInfo.Demo)
            //{
            //    monitor.Start();
            //}
            //SubscribeModel model = new SubscribeModel("TurntableAngle", "ns=2;s=通道 1.设备 2.angle");
            //((OPC)IPlatformService.Default.GetSingleton<IPLC>()).Subscribe(model);
            //((OPC)IPlatformService.Default.GetSingleton<IPLC>()).ValueChanged += AnimationViewModel_ValueChanged;

            Queue<string> table = new Queue<string>(new string[] { "A", "B", "C", "D" });
            for (int i = 0; i < posNum; i++)
            {
                //test
                var cellInfo = new ProductGroup()
                {
                    //ProductLeft = new ProductItem()
                    //{
                    //    Id = Random.Shared.Next(0, 100).ToString(),
                    //},
                    ProductRight = new ProductItem()
                    {
                        Id = Random.Shared.Next(0, 100).ToString(),
                    }
                };
                //cellInfo.ProductLeft.Status = (EProductStatus)Random.Shared.Next(4);
                cellInfo.ProductRight.Status = (EProductStatus)Random.Shared.Next(4);
                if (i == 0)
                {
                    cellInfo.Pos = $"CV1";
                    InBeltProductInfo.Add(cellInfo);
                }
                else if (i < 7)
                {
                    cellInfo.Pos = $"CV2_{i}";
                    InBeltProductInfo.Add(cellInfo);
                }
                else if (i == 7)
                {
                    cellInfo.Pos = $"CV3";
                    InBeltProductInfo.Add(cellInfo);
                }
                else if (i > 7 && i < 12)
                {
                    cellInfo.Pos = table.Dequeue();
                    TableProductInfo.Add(cellInfo);
                }
                else
                {
                    cellInfo.Pos = $"CV_{i - 8}";
                    OutBeltProductInfo.Add(cellInfo);
                }        
            }


            WeakReferenceMessenger.Default.Register<string, string>(this, "ValueChanged", OnValueChange);
        }

        private void AnimationViewModel_ValueChanged(string name, object value, DateTime timestamp, Opc.Ua.StatusCode status)
        {
            Value = (double)value;
        }

        private void OnValueChange(object obj, string val)
        {
            Value -= double.Parse(val);
        }

        private void TurntableAngleChanged(object? sender, double e)
        {
            Value = e;
        }

        /// <summary>
        /// 工艺参数窗口打开
        /// </summary>
        [RelayCommand]
        public void OpenPrintParameterWindow()
        {
            HelperWindowModel.GetInstance().Show<PrintParameterView>();
        }

        /// <summary>
        /// 台盘单击触发
        /// </summary>
        /// <param name="param">台盘号</param>
        [RelayCommand]
        public void TableClick(object param)
        {
            if (param is string pos)
            {
                WeakReferenceMessenger.Default.Send(pos, "TableClick");
            }
        }
    }
}
