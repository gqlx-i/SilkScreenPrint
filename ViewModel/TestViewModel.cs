using IModule.FDLPT.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class TestViewModel : ObservableRecipient
    {
        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    SetProperty(ref _name, value);
                }
            }
        }




        [RelayCommand]
        public void fun()
        {
            Debug.WriteLine(Name);
        }
    }
}
