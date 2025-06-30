using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using Master.Core.Module;
using NPOI.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Timer = System.Timers.Timer;

namespace IModule.FDLPT.ViewModel
{
    public partial class AnimationViewModel : ObservableRecipient
    {
        private IPLCOperation _plc;
        private MoveParameter _moveParameter;
        Timer _timer;
        [ObservableProperty]
        private List<ProductGroup> _inBeltProductInfo = new List<ProductGroup>();
        [ObservableProperty]
        private List<ProductGroup> _tableProductInfo = new List<ProductGroup>();
        [ObservableProperty]
        private List<ProductGroup> _outBeltProductInfo = new List<ProductGroup>();
        private int posNum = 8;
        List<string> table = new List<string>() { "1", "2", "3", "4" };

        [ObservableProperty]
        private double _value = 0;
        public AnimationViewModel()
        {
            _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
            for (int i = 0; i < posNum; i++)
            {
                //test
                var cellInfo = new ProductGroup()
                {
                    ProductLeft = new ProductItem()
                    {
                        //Id = Random.Shared.Next(0, 100).ToString(),
                    },
                    ProductRight = new ProductItem()
                    {
                        //Id = Random.Shared.Next(0, 100).ToString(),
                    }
                };
                cellInfo.ProductLeft.Status = EProductStatus.UnPrint;
                cellInfo.ProductRight.Status = (EProductStatus)Random.Shared.Next(4);
                if (i < 2)
                {
                    cellInfo.Pos = $"CV{i+2}";
                    InBeltProductInfo.Insert(0, cellInfo);
                }
                else if (i > 1 && i < 6)
                {
                    cellInfo.Pos = table[i - 2];
                    TableProductInfo.Add(cellInfo);
                }
                else
                {
                    cellInfo.Pos = $"CV{i - 2}";
                    OutBeltProductInfo.Insert(0, cellInfo);
                }        
            }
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

        public void Load()
        {
            _timer = new Timer();
            _timer.Elapsed += _timer_Elapsed;
            _timer.Interval = 1000 * 2;
            _timer.Start();
        }

        private void _timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                if (!((IPLCInfo)_plc).IsConnected)
                {
                    for (int k = 0; k < TableProductInfo.Count; k++)
                    {
                        TableProductInfo[k].Pos = (k + 1).ToString();
                    }
                    return;
                }
                else
                {
                    int id = 0;
                    //foreach (var item in PLCLabel.TableLabels["进片位置"])
                    //{
                    //    var op = _plc.Read<bool>(item);
                    //    if (op.IsSuccess && op.Content)
                    //    {
                    //        break;
                    //    }
                    //    id++;
                    //}
                    //for (int k = 0; k < TableProductInfo.Count; k++)
                    //{
                    //    TableProductInfo[k].Pos = table[(id + k) % table.Count];
                    //}
                }
                //刷新参数
                //var tag = _plc.GetTagInfoByGroup("Display").FirstOrDefault();
                //float[] datas = ((IPLCOperation)_plc).ReadArray<float>(tag.TT).GetValue();
                //_moveParameter = SqlSugarHelper.DB.Queryable<MoveParameter>().Single();
                //if (_moveParameter != null && !_moveParameter.IsShowWaferId)
                //{
                //    InBeltProductInfo.ForEach(o =>
                //    {
                //        o.ProductLeft = new ProductItem();
                //        o.ProductRight = new ProductItem();
                //    });
                //    OutBeltProductInfo.ForEach(o =>
                //    {
                //        o.ProductLeft = new ProductItem();
                //        o.ProductRight = new ProductItem();
                //    });
                //    TableProductInfo.ForEach(o =>
                //    {
                //        o.ProductLeft = new ProductItem();
                //        o.ProductRight = new ProductItem();
                //    });
                //}
                //else
                //{
                //    int i = 0;
                //    int j = InBeltProductInfo.Count - 1;
                //    foreach (var item in InBeltProductInfo)
                //    {
                //        InBeltProductInfo[j].ProductLeft = new ProductItem() { Id = datas[i++].ToString() };
                //        InBeltProductInfo[j--].ProductRight = new ProductItem() { Id = datas[i++].ToString() };
                //    }
                //    j = OutBeltProductInfo.Count - 1;
                //    foreach (var item in OutBeltProductInfo)
                //    {
                //        OutBeltProductInfo[j].ProductLeft = new ProductItem() { Id = datas[i++].ToString() };
                //        OutBeltProductInfo[j--].ProductRight = new ProductItem() { Id = datas[i++].ToString() };
                //    }
                //    j = 0;
                //    foreach (var item in TableProductInfo)
                //    {
                //        TableProductInfo[j].ProductLeft = new ProductItem() { Id = datas[i++].ToString() };
                //        TableProductInfo[j++].ProductRight = new ProductItem() { Id = datas[i++].ToString() };
                //    }
                //}
            }
            catch (Exception ex)
            {
                IPlatformService.Default.ShowToastMessage(ex.Message);
            }
        }

        public void Unload()
        {
            _timer.Stop();
            _timer.Elapsed -= _timer_Elapsed;
            _timer.Dispose();
        }
    }
}
 