using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class IOViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private List<LabelDataBase> _output = new List<LabelDataBase>();
        [ObservableProperty]
        private List<LabelDataBase> _input = new List<LabelDataBase>();

        public IOViewModel()
        {
            //var in_labels = GlobalService.PLC.GetPLCLabelByKey("input");
            var in_labels = new List<string>()
            {
                "1213",
                "1213131",
                "lamc",
                "acvd"
            };
            foreach (var label in in_labels)
            {
                var item = new LabelData<bool> { Label = label, Data = false };
                if (label == "lamc")
                {
                    item.Data = true;
                    item.IsReadOnly = true;
                }
                else
                {
                    item.IsReadOnly = false;
                }
                Input.Add(item);
            }
            //var out_labels = GlobalService.PLC.GetPLCLabelByKey("output");
            var out_labels = new List<string>()
            {
                "1213",
                "1213131",
                "lamc",
                "acvd",
                "ss",
                "das",
                "lkg",
                "domclv",
                "obj"
            };
            foreach (var label in out_labels)
            {
                var item = new LabelData<bool> { Label = label, Data = false };
                if (label == "lamc")
                {
                    item.Data = true;
                    item.IsReadOnly = false;
                }
                else
                {
                    item.IsReadOnly = true;
                }
                Output.Add(item);
            }
        }

        /// <summary>
        /// 切换IO状态
        /// </summary>
        [RelayCommand]
        public void SwitchIOStatus()
        {

        }

        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }
    }
}
