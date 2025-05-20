using HarfBuzzSharp;
using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using IModule.FDLPT.View;
using Master.Core;
using Master.Core.Module;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using NPOI.XSSF.UserModel;
using System.Threading.Tasks;
using NPOI.SS.Formula.Functions;
using System.Data;

namespace IModule.FDLPT.ViewModel.QuickAccessToolBar
{
    public partial class QuickAccessToolBarViewModel : ObservableRecipient
    {
        [ObservableProperty]
        private DateTime _now;

        [RelayCommand]
        public void OpenBaseDirectory()
        {
            // 方法1：使用 ProcessStartInfo 设置参数
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = AppDomain.CurrentDomain.BaseDirectory,
                UseShellExecute = true
            };
            Process.Start(startInfo);
        }

        [RelayCommand]
        public void OpenLogWindow()
        {
            HelperWindowModel.GetInstance().Show<LogView>();
        }

        [RelayCommand]
        public void OpenAlarmWindow()
        {
            HelperWindowModel.GetInstance().Show<AlarmView>();
        }

        [RelayCommand]
        private async void Test()
        {
            try
            {
                IPlatformService.Default.GetSingleton<IPLC>().PLCHashTable.Clear();
                List<string> InList = new List<string>();
                List<string> OutList = new List<string>();
                List<string> ModuleList = new List<string>();
                using (var fs = new FileStream(@"C:\Users\Lenovo\Desktop\test.xlsx", FileMode.Open, FileAccess.Read))
                {
                    var workbook = new XSSFWorkbook(fs);
                    var sheet = workbook.GetSheetAt(0);
                    //数据  
                    for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                    {
                        var row = sheet.GetRow(i);
                        var cell_1 = row.GetCell(0);
                        var cell_2 = row.GetCell(1);
                        var cell_3 = row.GetCell(2);
                        InList.Add(cell_1?.StringCellValue);
                        OutList.Add(cell_2?.StringCellValue);
                        ModuleList.Add(cell_3?.StringCellValue);
                    }

                    List<string> temp = new List<string>();
                    
                    
                    foreach (var item in InList)
                    {
                        int lastUnderscore = item.LastIndexOf('_');
                        int colon = item.IndexOf(':');
                        if (lastUnderscore != -1 && colon != -1 && colon > lastUnderscore)
                        {
                            string result = item.Substring(lastUnderscore + 1, colon - lastUnderscore - 1);
                            temp.Add(result);
                        }
                    }
                    for (int i = 0; i < temp.Count; i++)
                    {
                        PlcTag tag = new PlcTag()
                        {
                            ByteLength = -1,
                            DataType = PlcDataType.Bool,
                            Description = temp[i],
                            ElemenCount = 1,
                            Group = "Input",
                            Members = new List<PlcTag>(),
                            Tag = $"IO_Input[{i / 8}].{i % 8}",
                            TagPrefix = "Application.GVL_Motion"
                        };
                        IPlatformService.Default.GetSingleton<IPLC>().PLCHashTable.Add(tag.Tag, tag);
                    }

                    temp.Clear();
                    foreach (var item in OutList)
                    {
                        int lastUnderscore = item.LastIndexOf('_');
                        int colon = item.IndexOf(':');
                        if (lastUnderscore != -1 && colon != -1 && colon > lastUnderscore)
                        {
                            string result = item.Substring(lastUnderscore + 1, colon - lastUnderscore - 1);
                            temp.Add(result);
                        }
                    }
                    for (int i = 0; i < temp.Count; i++)
                    {
                        PlcTag tag = new PlcTag()
                        {
                            ByteLength = -1,
                            DataType = PlcDataType.Bool,
                            Description = temp[i],
                            ElemenCount = 1,
                            Group = "Output",
                            Members = new List<PlcTag>(),
                            Tag = $"IO_Output[{i / 8}].{i % 8}",
                            TagPrefix = "Application.GVL_Motion"
                        };
                        IPlatformService.Default.GetSingleton<IPLC>().PLCHashTable.Add(tag.Tag, tag);
                    }

                    temp.Clear();
                    foreach (var item in ModuleList)
                    {
                        if (item == null)
                        {
                            break;
                        }
                        int lastUnderscore = item.LastIndexOf('_');
                        int colon = item.IndexOf(':');
                        if (lastUnderscore != -1 && colon != -1 && colon > lastUnderscore)
                        {
                            string result = item.Substring(lastUnderscore + 1, colon - lastUnderscore - 1);
                            temp.Add(result);
                        }
                    }
                    for (int i = 0; i < temp.Count; i++)
                    {
                        PlcTag tag = new PlcTag()
                        {
                            ByteLength = -1,
                            DataType = PlcDataType.Bool,
                            Description = temp[i],
                            ElemenCount = 1,
                            Group = "Module",
                            Members = new List<PlcTag>(),
                            Tag = $"IO_Module[{i / 8}].{i % 8}",
                            TagPrefix = "Application.GVL_Motion"
                        };
                        IPlatformService.Default.GetSingleton<IPLC>().PLCHashTable.Add(tag.Tag, tag);
                    }
                }
            }
            catch (Exception ex)
            {

            }
            //var x = ((EIP)IPlatformService.Default.GetSingleton<IPLC>()).ReadStruct("application__GVL10__STTest");
            //double[] y = ((LabelData<double[]>)x.Content[3]).Data;
            //HelperWindowModel.GetInstance().Show<BenchmarkTeachingView>("ass", ECustomWindowSize.L);
        }
    }
}
