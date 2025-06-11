using IModule.FDLPT.CustomAttribute;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.Common
{
    public class CustomWindow : Window
    {
        private bool isExit = false;

        public void Exit()
        {
            
            if (IsLoaded)
            {
                isExit = true;
                Close();
            }
        }
        protected override void OnClosing(CancelEventArgs e)
        {
            if (!isExit)
            {
                e.Cancel = true;
                if (CommonInfo.Demo)
                {
                    Hide();
                }
            }
        }
    }
}
