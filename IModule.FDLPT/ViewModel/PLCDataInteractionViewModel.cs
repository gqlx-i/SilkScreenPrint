using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.Core;
using Master.Core.Extensions;
using Master.Core.Module;
using System.Collections;
using System.Diagnostics;
using System.Windows;

namespace IModule.FDLPT.ViewModel
{
    public partial class PLCDataInteractionViewModel : ObservableRecipient, ILoad
    {
        [ObservableProperty]
        private List<LabelData<List<LabelDataBase>>> _pLCDatas = new List<LabelData<List<LabelDataBase>>>();
        [ObservableProperty]
        private int _selectedIndex;
        [ObservableProperty]
        private List<ObjectSelect<string>> _pLCDataItems;

        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        private IPLCOperation _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
        private System.Timers.Timer _timer;

        public PLCDataInteractionViewModel()
        {
            //工艺参数
            var print = _service.PrintParamSet;
            var print_param = new LabelData<List<LabelDataBase>>();
            print_param.Label = "印刷头" + print.Side;
            print_param.Data = new List<LabelDataBase>();
            ProcessProperties(print, print_param.Data);
            PLCDatas.Add(print_param);
            //轴原点状态
            var axis_staus = new LabelData<List<LabelDataBase>>();
            axis_staus.Label = "轴原点状态";
            axis_staus.Data = new List<LabelDataBase>();
            var axes = SqlSugarHelper.DB.Queryable<Axis>().ToList();
            foreach (var axis in axes)
            {
                axis_staus.Data.Add(new PLCDataInteractionModel<bool>(axis.IsHomed, false) { Label = axis.AxisName, IsReadOnly = true });
            }
            PLCDatas.Add(axis_staus);
            //皮带参数
            var belt = SqlSugarHelper.DB.Queryable<InSheetBeltParameter>().Single();
            var belt_param = new LabelData<List<LabelDataBase>>();
            belt_param.Label = "皮带参数";
            belt_param.Data = new List<LabelDataBase>();
            ProcessProperties(belt, belt_param.Data);
            PLCDatas.Add(belt_param);
            //系统参数
            var system = SqlSugarHelper.DB.Queryable<MoveParameter>().Single();
            var system_param = new LabelData<List<LabelDataBase>>();
            system_param.Label = "系统参数";
            system_param.Data = new List<LabelDataBase>();
            ProcessProperties(system, system_param.Data);
            PLCDatas.Add(system_param);

            PLCDataItems = PLCDatas.Select(o => new ObjectSelect<string>(o.Label)).ToList();

            //初始化地址
            List<string> groups = ["Print", "AxisParam", "Move", "Belt"];
            List<PlcTag> plcTags = new List<PlcTag>();
            foreach (var group in groups)
            {
                //foreach (var tag in _plc.GetTagInfoByGroup(group))
                //{
                //    plcTags.Add(tag);
                //}
            }
            int tagIndex = -1;
            int memberIndex = 0;
            for (int i = 0; i < PLCDatas.Count; i++)
            {
                if (i == 2)
                {
                    tagIndex = plcTags.Count - 3;
                }
                tagIndex++;
                for (int j = 0; j < PLCDatas[i].Data.Count; j++)
                {
                    memberIndex = j;
                    if (i == 0 && j >= 25)
                    {
                        memberIndex = j + 15; // 跳过不需要的项
                    }
                    else if (i == 1)
                    {
                        memberIndex = 0; // 零点信号
                        string desc;
                        if (j > 6 && j < 15 || j == 24)
                        {
                            desc = "CV共有";
                        }
                        else
                        {
                            desc = ((EAxisName)j+1).GetDescription();
                        }
                        tagIndex = plcTags.FindIndex(o => o.Description == desc);
                    }
                    else if (i == 3 && j >= 38)
                    {
                        memberIndex = j+1; // 跳过不需要的项
                    }
                    //PLCDatas[i].Data[j].Address = plcTags[tagIndex].Members[memberIndex].TT; 
                }
            }

            _timer = new System.Timers.Timer();
            _timer.Elapsed += _timer_Elapsed;
            _timer.Interval = CommonInfo.RefreshInterval;
        }

        /// <summary>
        /// 创建PLCDataInteractionModel的辅助方法
        /// </summary>
        /// <param name="propertyType"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private LabelDataBase CreatePLCModel(Type propertyType, object value)
        {
            // 根据属性类型创建对应的PLCDataInteractionModel
            if (propertyType == typeof(int))
            {
                return new PLCDataInteractionModel<int>((int)value, 0);
            }
            else if (propertyType == typeof(double))
            {
                return new PLCDataInteractionModel<float>(Convert.ToSingle(value), 0f);
            }
            else if (propertyType == typeof(string))
            {
                return new PLCDataInteractionModel<string>((string)value, string.Empty);
            }
            else if (propertyType == typeof(bool))
            {
                return new PLCDataInteractionModel<float>((bool)value ? 1f : 0f, 0f);
            }
            // 添加其他类型的处理...

            return null;
        }

        /// <summary>
        /// 处理对象属性
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="dataList"></param>
        private void ProcessProperties(object obj, List<LabelDataBase> dataList)
        {
            if (obj == null)
            {
                return;
            }
            foreach (var property in obj.GetType().GetProperties())
            {
                var value = property.GetValue(obj);
                if (value == null) continue;

                // 检查是否是简单集合类型
                if (IsCollectionType(property.PropertyType))
                {
                    ProcessCollection(property.Name, value, dataList);
                }
                // 基本类型直接创建PLCDataInteractionModel
                else if (IsSimpleType(property.PropertyType) && property.Name != "Id")
                {
                    var plcModel = CreatePLCModel(property.PropertyType, value);
                    if (plcModel != null)
                    {
                        plcModel.Label = property.GetDisplayName();
                        dataList.Add(plcModel);
                    }
                }
            }
        }

        /// <summary>
        /// 处理集合属性
        /// </summary>
        /// <param name="name"></param>
        /// <param name="collection"></param>
        /// <param name="dataList"></param>
        private void ProcessCollection(string name, object collection, List<LabelDataBase> dataList)
        {
            // 处理IEnumerable类型的集合
            if (collection is IEnumerable enumerable)
            {
                int i = 0;
                foreach (var item in enumerable)
                {
                    if (item == null) continue;

                    // 如果集合元素是基本类型
                    if (IsSimpleType(item.GetType()))
                    {
                        var plcModel = CreatePLCModel(item.GetType(), item);
                        if (plcModel != null)
                        {
                            plcModel.Label = name + i++;
                            dataList.Add(plcModel);
                        }
                    }
                    // 如果集合元素是复杂类型，递归处理
                    else
                    {
                        ProcessProperties(item, dataList);
                    }
                }
            }
        }

        /// <summary>
        /// 是否简单集合类型
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private bool IsCollectionType(Type type)
        {
            return typeof(IEnumerable).IsAssignableFrom(type)
                && type != typeof(string) && IsSimpleType(type.GenericTypeArguments[0]);
        }

        /// <summary>
        /// 是否基本类型
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private bool IsSimpleType(Type type)
        {
            return type.IsPrimitive
                || type == typeof(string)
                || type == typeof(decimal)
                || type == typeof(DateTime);
        }

        /// <summary>
        /// 下发到PLC
        /// </summary>
        [RelayCommand]
        public void WriteAllToPLC()
        {
            if (!((IPLCInfo)_plc).IsConnected)
            {
                IPlatformService.Default.ShowAlertMessage("PLC未连接", AlertMessageType.Info);
                return;
            }
            bool res = PLCDataItems.Any(o => o.IsChecked);
            if (!res)
            {
                IPlatformService.Default.ShowAlertMessage("请先选中想要操作的参数", AlertMessageType.Info);
                return;
            }
            var str = "\n";
            foreach (var item in PLCDataItems)
            {
                if (item.IsChecked)
                {
                    str += item.Obj + '\n';
                }
            }
            if (HandyControl.Controls.MessageBox.Show($"确定下发{str}所有参数到PLC吗？", "警告", MessageBoxButton.OKCancel, MessageBoxImage.Warning) == MessageBoxResult.Cancel)
            {
                return;
            }
            for (int i = 0; i < PLCDatas.Count; i++)
            {
                if (PLCDataItems[i].IsChecked)
                {
                    foreach (var item in PLCDatas[i].Data)
                    {
                        item.Write();
                    }
                }
            }
        }

        /// <summary>
        /// 从PLC读取
        /// </summary>
        [RelayCommand]
        public void ReadAllFromPLC()
        {
            if (!((IPLCInfo)_plc).IsConnected)
            {
                IPlatformService.Default.ShowAlertMessage("PLC未连接", AlertMessageType.Info);
                return;
            }
            bool res = PLCDataItems.Any(o => o.IsChecked);
            if (!res)
            {
                IPlatformService.Default.ShowAlertMessage("请先选中想要操作的参数", AlertMessageType.Info);
                return;
            }
            var str = "\n";
            foreach (var item in PLCDataItems)
            {
                if (item.IsChecked)
                {
                    str += item.Obj + '\n';
                }
            }
            if (HandyControl.Controls.MessageBox.Show($"确定上传{str}所有参数到本地吗？", "警告", MessageBoxButton.OKCancel, MessageBoxImage.Warning) == MessageBoxResult.Cancel)
            {
                return;
            }
            for (int i = 0; i < PLCDatas.Count; i++)
            {
                if (PLCDataItems[i].IsChecked)
                {
                    foreach (var item in PLCDatas[i].Data)
                    {
                        item.Read(true);
                    }
                }
            }

            //保存到对应的数据库
        }

        /// <summary>
        /// 退出
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            _timer.Stop();
            HelperWindowModel.GetInstance().HideWindow();
        }

        public void PreLoad()
        {
            _timer.Start();
        }

        private void _timer_Elapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            if (!((IPLCInfo)_plc).IsConnected)
            {
                return;
            }
            for (int i = 0; i < PLCDatas.Count; i++)
            {
                foreach (var item in PLCDatas[i].Data)
                {
                    //item.Read(false);
                }
            }
        }
    }
}
