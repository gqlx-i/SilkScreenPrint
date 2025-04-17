using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using MasterServices.Reflection;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.ViewModel
{
    public partial class PLCDataInteractionViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private List<LabelData<List<LabelDataBase>>> _pLCDatas = new List<LabelData<List<LabelDataBase>>>();
        [ObservableProperty]
        private int _selectedIndex;
        [ObservableProperty]
        private List<ObjectSelect<string>> _pLCDataItems;

        public PLCDataInteractionViewModel()
        {
            //工艺参数
            foreach (var item in GlobalService.PrintParamSetList)
            {
                var print_param = new LabelData<List<LabelDataBase>>();
                print_param.Label = item.Side.ToString();
                print_param.Data = new List<LabelDataBase>();
                ProcessProperties(item, print_param.Data);
                PLCDatas.Add(print_param);
            }
            //轴原点状态
            var axis_staus = new LabelData<List<LabelDataBase>>();
            axis_staus.Label = "轴原点状态";
            axis_staus.Data = new List<LabelDataBase>();
            foreach (var axis in Enum.GetValues<EAxisName>())
            {
                axis_staus.Data.Add(new PLCDataInteractionModel<bool>(false, false) { Label = axis.ToString() });
            }
            PLCDatas.Add(axis_staus);
            //皮带参数
            var belt_param = new LabelData<List<LabelDataBase>>();
            belt_param.Label = "皮带参数";
            belt_param.Data = new List<LabelDataBase>();
            belt_param.Data.Add(new PLCDataInteractionModel<double>(0, 0) { Label = "CV1停片位置" });
            belt_param.Data.Add(new PLCDataInteractionModel<double>(0, 0) { Label = "CV3停片位置" });
            belt_param.Data.Add(new PLCDataInteractionModel<double>(0, 0) { Label = "CV4停片位置" });
            belt_param.Data.Add(new PLCDataInteractionModel<double>(0, 0) { Label = "CV5停片位置" });
            PLCDatas.Add(belt_param);
            //系统参数
            var system_param = new LabelData<List<LabelDataBase>>();
            system_param.Label = "系统参数";
            system_param.Data = new List<LabelDataBase>();
            system_param.Data.Add(new PLCDataInteractionModel<int>(0, 0) { Label = "进片距离" });
            system_param.Data.Add(new PLCDataInteractionModel<int>(0, 0) { Label = "进片速度" });
            system_param.Data.Add(new PLCDataInteractionModel<int>(0, 0) { Label = "出片距离" });
            system_param.Data.Add(new PLCDataInteractionModel<int>(0, 0) { Label = "接炉速度" });
            PLCDatas.Add(system_param);

            PLCDataItems = PLCDatas.Select(o => new ObjectSelect<string>(o.Label)).ToList();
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
                return new PLCDataInteractionModel<double>((double)value, 0.0);
            }
            else if (propertyType == typeof(string))
            {
                return new PLCDataInteractionModel<string>((string)value, string.Empty);
            }
            else if (propertyType == typeof(bool))
            {
                return new PLCDataInteractionModel<bool>((bool)value, false);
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
                else if (IsSimpleType(property.PropertyType))
                {
                    var plcModel = CreatePLCModel(property.PropertyType, value);
                    if (plcModel != null)
                    {
                        plcModel.Label = property.Name;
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
        public void WriteSingleToPLC(object param)
        {
            if (param is string label)
            {
                var data = PLCDatas[SelectedIndex].Data.FirstOrDefault(o => o.Label == label);
                data.Write();
                //switch (data)
                //{
                //    case PLCDataInteractionModel<int> intData:
                //        GlobalService.PLC.Write(intData.Address, intData.Data);
                //        break;
                //    case PLCDataInteractionModel<double> doubleData:
                //        GlobalService.PLC.Write(doubleData.Address, doubleData.Data);
                //        break;
                //    case PLCDataInteractionModel<bool> boolData:
                //        GlobalService.PLC.Write(boolData.Address, boolData.Data);
                //        break;
                //    case PLCDataInteractionModel<float> floatData:
                //        GlobalService.PLC.Write(floatData.Address, floatData.Data);
                //        break;
                //    default:
                //        break;
                //}
                //var val = data.GetType().GetProperty("Data")?.GetValue(data);
                //GlobalService.PLC.Write(data.Address, val);
            }
        }

        /// <summary>
        /// 从PLC读取
        /// </summary>
        [RelayCommand]
        public void ReadSingleFromPLC(object param)
        {
            if (param is string label)
            {
                var data = PLCDatas[SelectedIndex].Data.FirstOrDefault(o => o.Label == label);
                data.Read();
                //switch (data)
                //{
                //    case PLCDataInteractionModel<int> intData:
                //        var intOp = GlobalService.PLC.Read<int>(intData.Address);
                //        if (intOp.IsSuccess)
                //        {
                //            intData.RemoteData = intOp.Content;
                //        }
                //        else
                //        {
                //            MasterStatus.ShowAlertMessage($"读取{data.Description}失败: {intOp.Message}", AlertMessageType.Warn);
                //        }
                //        break;
                //    case PLCDataInteractionModel<double> doubleData:
                //        var doubleOp = GlobalService.PLC.Read<double>(doubleData.Address);
                //        if (doubleOp.IsSuccess)
                //        {
                //            doubleData.RemoteData = doubleOp.Content;
                //        }
                //        else
                //        {
                //            MasterStatus.ShowAlertMessage($"读取{data.Description}失败: {doubleOp.Message}", AlertMessageType.Warn);
                //        }
                //        break;
                //    case PLCDataInteractionModel<bool> boolData:
                //        var boolOp = GlobalService.PLC.Read<bool>(boolData.Address);
                //        if (boolOp.IsSuccess)
                //        {
                //            boolData.RemoteData = boolOp.Content;
                //        }
                //        else
                //        {
                //            MasterStatus.ShowAlertMessage($"读取{data.Description}失败: {boolOp.Message}", AlertMessageType.Warn);
                //        }
                //        break;
                //    case PLCDataInteractionModel<float> floatData:
                //        var floatOp = GlobalService.PLC.Read<float>(floatData.Address);
                //        if (floatOp.IsSuccess)
                //        {
                //            floatData.RemoteData = floatOp.Content;
                //        }
                //        else
                //        {
                //            MasterStatus.ShowAlertMessage($"读取{data.Description}失败: {floatOp.Message}", AlertMessageType.Warn);
                //        }
                //        break;
                //    default:
                //        break;
                //}
            }
        }

        /// <summary>
        /// 下发到PLC
        /// </summary>
        [RelayCommand]
        public void WriteAllToPLC()
        {
            bool res = PLCDataItems.Any(o => o.IsChecked);
            if (!res)
            {
                MasterStatus.ShowAlertMessage("请先选中想要操作的参数", AlertMessageType.Info);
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
            bool res = PLCDataItems.Any(o => o.IsChecked);
            if (!res)
            {
                MasterStatus.ShowAlertMessage("请先选中想要操作的参数", AlertMessageType.Info);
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
                        item.Read();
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
            HelperWindowModel.GetInstance().HideWindow();
        }
    }
}
