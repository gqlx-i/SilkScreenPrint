using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.ViewModel
{
    public partial class BeltParameterViewModel : ObservableRecipient, ILoad
    {
        [ObservableProperty]
        private InSheetBeltParameter _inSheetBeltParameter;
        [ObservableProperty]
        private OutSheetBeltParameter _outSheetBeltParameter;
        private IPLCOperation _plc = IPlatformService.Default.GetSingleton<IPLCOperation>(); 

        public BeltParameterViewModel()
        {
            InSheetBeltParameter = SqlSugarHelper.DB.Queryable<InSheetBeltParameter>().Single();
            if (InSheetBeltParameter == null)
            {
                InSheetBeltParameter = new InSheetBeltParameter
                {
                    InSheetDistance = [],
                    StopSheetDistance = []
                };

                for (int i = 0; i < 4; i++)
                {
                    InSheetBeltParameter.InSheetDistance.Add([.. Enumerable.Repeat(0f, 2)]);
                    InSheetBeltParameter.StopSheetDistance.Add([.. Enumerable.Repeat(0f, 2)]);
                }
            }
            OutSheetBeltParameter = SqlSugarHelper.DB.Queryable<OutSheetBeltParameter>().Single();
            if (OutSheetBeltParameter == null)
            {
                OutSheetBeltParameter = new OutSheetBeltParameter
                {
                    InSheetDistance = [],
                    StopSheetDistance = []
                };

                for (int i = 0; i < 7; i++)
                {
                    OutSheetBeltParameter.InSheetDistance.Add([.. Enumerable.Repeat(0f, 2)]);
                    OutSheetBeltParameter.StopSheetDistance.Add([.. Enumerable.Repeat(0f, 2)]);
                }
            }
        }

        public async void ReadParameterFromPLC()
        {
            try
            {
                (await ((CIP)_plc).ReadStructAsync<InSheetBeltParameter>(PLCLabel.InSheet_Param_Struct, InSheetBeltParameter)).Check("进片参数读取");
                (await ((CIP)_plc).ReadStructAsync<OutSheetBeltParameter>(PLCLabel.OutSheet_Param_Struct, OutSheetBeltParameter)).Check("出片参数读取");

                //存入数据库
                SqlSugarHelper.DB.Storageable<InSheetBeltParameter>(InSheetBeltParameter).ExecuteCommand();
                SqlSugarHelper.DB.Storageable<OutSheetBeltParameter>(OutSheetBeltParameter).ExecuteCommand();
            }
            catch (Exception ex)
            {
                MessageBox.Show("读取进出片参数失败\n" + ex.Message);
            }
        }

        /// <summary>
        /// 保存参数
        /// </summary>
        [RelayCommand]
        public async Task SaveParam()
        {
            //存入数据库
            SqlSugarHelper.DB.Storageable<InSheetBeltParameter>(InSheetBeltParameter).ExecuteCommand();
            SqlSugarHelper.DB.Storageable<OutSheetBeltParameter>(OutSheetBeltParameter).ExecuteCommand();

            //写入PLC
            (await ((CIP)_plc).WriteStructAsync<InSheetBeltParameter>(PLCLabel.InSheet_Param_Struct, InSheetBeltParameter)).Check("进片参数写入");
            (await ((CIP)_plc).WriteStructAsync<OutSheetBeltParameter>(PLCLabel.OutSheet_Param_Struct, OutSheetBeltParameter)).Check("出片参数写入");
        }

        /// <summary>
        /// 退出
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }

        public void PreLoad()
        {
            ReadParameterFromPLC();
        }
    }
}
