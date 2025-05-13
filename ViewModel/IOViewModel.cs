using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.Core.Module;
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
            var in_labels = IPlatformService.Default.GetSingleton<IPLC>().GetTagInfoByGroup("Input");
            foreach (var tag in in_labels)
            {
                var item = new LabelData<bool> { Label = tag.Description, Data = false, IsReadOnly = true, Address = tag.Tag };
                Input.Add(item);
            }
            var out_labels = IPlatformService.Default.GetSingleton<IPLC>().GetTagInfoByGroup("Output");
            foreach (var tag in out_labels)
            {
                var item = new LabelData<bool> { Label = tag.Description, Data = false, IsReadOnly = true, Address = tag.Tag };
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
