using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using Master.Core.Module;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class ImportCameraParamViewModel : ObservableRecipient
    {
        /// <summary>
        /// 相机列表
        /// </summary>
        public List<CameraParamInfo> Lists { get; }
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();

        /// <summary>
        /// 异常消息
        /// </summary>
        [ObservableProperty]
        string errorMsg = string.Empty;

        public ImportCameraParamViewModel()
        {
            Lists = _service.CameraParamList.Select(i => new CameraParamInfo() { CameraID = i.ParamID, CameraName = i.Name }).ToList();
        }


        [RelayCommand]
        void LoadFiles()
        {

            Microsoft.Win32.OpenFileDialog od = new Microsoft.Win32.OpenFileDialog();
            od.Multiselect = true;
            od.Filter = "Camera Parameter(.cal)|*.cal";
            if (od.ShowDialog() == true)
            {
                Lists.ForEach(i => {

                    var temp = od.FileNames.ToList().Find(j => Path.GetFileNameWithoutExtension(j).ToUpper() == i.CameraName.ToUpper());
                    if (!string.IsNullOrWhiteSpace(temp))
                    {
                        i.ParamPath = temp;

                    }
                    else
                    {
                        i.ParamPath = null;
                    }

                });


            }

        }

        [RelayCommand]
        public void Cancel()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }

        [RelayCommand]
        async Task Save()
        {
            await Task.Run(() => {

                ErrorMsg = string.Empty;
                try
                {
                    List<Tuple<string, HTuple>> hCamPars = new List<Tuple<string, HTuple>>();
                    bool isDuplicate = false;
                    //判断是否有重复内参
                    Lists.ForEach(i => {

                        if (!string.IsNullOrWhiteSpace(i.ParamPath) && File.Exists(i.ParamPath))
                        {


                            var temp = new HCamPar();

                            temp.ReadCamPar(i.ParamPath);
                            var index = hCamPars.FindIndex(i => i.Item2.TupleEqual(temp.RawData));
                            if (index < 0 || true)
                            {
                                //没有找到 说明不重复
                                hCamPars.Add(new Tuple<string, HTuple>(i.CameraName, temp.RawData));

                            }
                            else
                            {
                                //找到重复

                                HandyControl.Controls.MessageBox.Error($"存在相同的相机内参,请再次检查{Environment.NewLine}{hCamPars[index].Item1}{Environment.NewLine}{i.CameraName}");
                                isDuplicate = true;


                            }


                        }



                    });

                    hCamPars.ForEach(i => i.Item2.Dispose());//释放资源
                    if (isDuplicate)
                    {
                        return;
                    }




                    //没有重复内参，则保存数据
                    List<Tuple<int, byte[]>> values = new();
                    Lists.ForEach(i => {

                        if (!string.IsNullOrWhiteSpace(i.ParamPath) && File.Exists(i.ParamPath))
                        {

                            var temp = new HCamPar();

                            temp.ReadCamPar(i.ParamPath);
                            var byte_temp = (byte[])temp.SerializeCamPar();
                            var item = _service.CurrentProduct?.VisionParams.Find(j => j.CameraID == i.CameraID && j.ParamName == "CamParam" && j.ParamType == EDataType.HCamPar);
                            if (item is not null)
                            {
                                item.ParamValue = byte_temp;
                                item.UpdateTime = DateTime.Now;
                                values.Add(new Tuple<int, byte[]>(i.CameraID, byte_temp));

                                SqlSugarHelper.DB.Updateable(item).UpdateColumns(it => new { it.ParamValue, it.UpdateTime }).ExecuteCommand();



                                if (_service.CurrentHProduct.HCamerasDataParm[i.CameraID].ControlParameters.ContainsKey("CamParam"))
                                {
                                    _service.CurrentHProduct.HCamerasDataParm[i.CameraID].ControlParameters["CamParam"] = temp;
                                }

                            }
                            else
                            {
                                VisionParam vision = new VisionParam()
                                {
                                    ProductID = _service.CurrentProduct.Id,
                                    CameraID = i.CameraID,
                                    ParamName = "CamParam",
                                    ParamType = EDataType.HCamPar,
                                    ParamValue = byte_temp,
                                    UpdateTime = DateTime.Now,
                                };
                                values.Add(new Tuple<int, byte[]>(i.CameraID, byte_temp));

                                SqlSugarHelper.DB.Insertable(vision).ExecuteCommand();
                            }
                            _service.CameraCalibrationData.IntrinsicDatas.TryGetValue((CameraId)i.CameraID, out var data);
                            if (data != null)
                            {
                                data.CamParam = temp.RawData.ToOArr();
                            }
                            else
                            {
                                data = new IntrinsicData();
                                data.CamParam = temp.RawData.ToOArr();
                                _service.CameraCalibrationData.IntrinsicDatas.Add((CameraId)i.CameraID, data);
                            }
                        }
                        // 获取应用程序执行路径下的calibration文件夹
                        string calibrationPath = CommonInfo.CalibrationFileDirectory;

                        // 确保calibration文件夹存在
                        if (!Directory.Exists(calibrationPath))
                        {
                            Directory.CreateDirectory(calibrationPath);
                        }

                        // 序列化整个标定数据
                        var jsonSettings = new JsonSerializerSettings
                        {
                            Formatting = Formatting.Indented,
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        };
                        var jsonData = JsonConvert.SerializeObject(_service.CameraCalibrationData.IntrinsicDatas, jsonSettings);
                        File.WriteAllText(Path.Combine(calibrationPath, "IntrinsicCalibrationData.json"), jsonData);

                    });


                    //通知产品编辑界面,更新新的$SetCamParamValue值
                    if (values is { Count: > 0 })
                    {
                        this.Messenger.Send(values, "$SetCamParamValue");
                    }
                }
                catch (Exception ex)
                {

                    ErrorMsg = ex.Message;
                    LogManager.GetInstance().Log(ELogType.Error, ex.Message);
                }

            });



        }

        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }
    }
}
