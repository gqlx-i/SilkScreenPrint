using HalconDotNet;
using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.View;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Printing;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using static HalconDotNet.HDrawingObject;

namespace IModule.FDLPT.ViewModel
{
    public partial class ROIViewModel : ObservableRecipient, IViewModelParam<ParamBase>
    {
        public bool IsConfirmed { get; set; }
        public ParamBase Result { get; set; }
        public object Expanded { get; set; }

        List<HDrawingObject> drawingObjects = new List<HDrawingObject>();
        HDrawingObject? SelectedHDrawingObject = null;
        public HRegion ROIs { get; set; } = new HRegion();

        bool _isProductDataParams = false;
        /// <summary>
        /// 当前ROI对应的图像
        /// </summary>

        public List<ROIData> ROIDatas { get; set; } = new();
        HSmartWindowControlWPF hSmartWindow;
        [ObservableProperty]
        HImage _image;
        [ObservableProperty]
        string _errorMsg;
        /// <summary>
        /// 保存ROI数据
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<DisplayROIData> _rOIDataList = new ObservableCollection<DisplayROIData>();
        [ObservableProperty]
        private int _selectedIndex = 0;
        [ObservableProperty]
        private bool _isEnabled = true;
        [ObservableProperty]
        private GlobalService _service = IPlatformService.Default.GetSingleton<GlobalService>();
        public ROIViewModel()
        {

        }

        public ROIViewModel(HImage? image, List<ROIData>? roiDatas, int selectedCameraid, bool isProductDataParams)
        {
            _isProductDataParams = isProductDataParams;

            //HOperatorSet.SetSystem("clip_region", "false");
            if (image != null)
            {
                Image = image;

            }

            drawingObjects.Clear();
            if (roiDatas is { Count: > 0 })
            {
                ROIDatas = roiDatas;
                for (int i = 0; i < roiDatas.Count; i++)
                {
                    drawingObjects.Add(HDrawingObject.CreateDrawingObject(roiDatas[i].ROIType, roiDatas[i].Data!.Select(p => new HTuple(p)).ToArray()));

                    drawingObjects[i].SetDrawingObjectParams("color", roiDatas[i].Color);
                    drawingObjects[i].OnDrag(HDrawingObjectCallbackClass);
                    drawingObjects[i].OnResize(HDrawingObjectCallbackClass);

                    drawingObjects[i].OnAttach(HDrawingObjectCallbackClass);
                    drawingObjects[i].OnSelect(HDrawingObjectCallbackClass);

                }
            }

            SelectedIndex = selectedCameraid;
            IsEnabled = !_isProductDataParams;
        }

        public void HInitWindow(HSmartWindowControlWPF e)
        {
            hSmartWindow = e;
            if (Image != null)
            {
                hSmartWindow.HalconWindow.DetachBackgroundFromWindow();
                hSmartWindow.HalconWindow.AttachBackgroundToWindow(Image);
                //hSmartWindow.HalconWindow.DispObj(Image);
                //hSmartWindow.HalconWindow.DispImage(Image);
                //自动适应图片（相当于控件上面的双击操作）
                hSmartWindow.HalconWindow.SetPart(0, 0, -2, -2);
                drawingObjects?.ForEach(i => {
                    if (i != null)
                    {
                        hSmartWindow.HalconWindow.AttachDrawingObjectToWindow(i);

                    }
                });

            }
        }
        [RelayCommand]
        private void DrawRectangle2()
        {
            try
            {
                int W, H;
                if (Image != null)
                {
                    Image.GetImageSize(out W, out H);
                }
                else
                {
                    hSmartWindow.HalconWindow.GetWindowBackgroundImage().GetImageSize(out W, out H);
                }

                HDrawingObject drawobj = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.RECTANGLE2, W / 2, H / 2, 0, H / 4, W / 4);
                drawobj.SetDrawingObjectParams("color", "yellow");
                drawobj.OnDrag(HDrawingObjectCallbackClass);
                drawobj.OnResize(HDrawingObjectCallbackClass);
                drawobj.OnSelect(HDrawingObjectCallbackClass);
                drawobj.OnAttach(HDrawingObjectCallbackClass);
                drawingObjects.Add(drawobj);
                hSmartWindow.HalconWindow.AttachDrawingObjectToWindow(drawobj);
            }
            catch (Exception ee)
            {
                LogManager.GetInstance().Log(ELogType.Error, ee.Message);
            }
        }

        [RelayCommand]
        private void DrawCircle()
        {
            try
            {
                int W, H;
                if (Image != null)
                {
                    Image.GetImageSize(out W, out H);
                }
                else
                {
                    hSmartWindow.HalconWindow.GetWindowBackgroundImage().GetImageSize(out W, out H);
                }
                HDrawingObject drawobj = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.CIRCLE, H / 2, W / 2, H / 4);
                drawobj.SetDrawingObjectParams("color", "magenta");
                drawobj.OnDrag(HDrawingObjectCallbackClass);
                drawobj.OnResize(HDrawingObjectCallbackClass);
                drawobj.OnSelect(HDrawingObjectCallbackClass);
                drawobj.OnAttach(HDrawingObjectCallbackClass);
                drawingObjects.Add(drawobj);
                hSmartWindow.HalconWindow.AttachDrawingObjectToWindow(drawobj);
            }
            catch (Exception ee)
            {
                LogManager.GetInstance().Log(ELogType.Error, ee.Message);
            }
        }

        [RelayCommand]
        private void DrawEllipse()
        {
            try
            {
                int W, H;
                if (Image != null)
                {
                    Image.GetImageSize(out W, out H);
                }
                else
                {
                    hSmartWindow.HalconWindow.GetWindowBackgroundImage().GetImageSize(out W, out H);
                }
                HDrawingObject drawobj = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.ELLIPSE, H / 2, W / 2, 0, W / 4, H / 4);
                drawobj.SetDrawingObjectParams("color", "aquamarine");
                drawobj.OnDrag(HDrawingObjectCallbackClass);
                drawobj.OnResize(HDrawingObjectCallbackClass);
                drawobj.OnSelect(HDrawingObjectCallbackClass);
                drawobj.OnAttach(HDrawingObjectCallbackClass);
                drawingObjects.Add(drawobj);
                hSmartWindow.HalconWindow.AttachDrawingObjectToWindow(drawobj);
            }
            catch (Exception ee)
            {
                LogManager.GetInstance().Log(ELogType.Error, "{0},\n{1}", ee, ee.Source);
            }
        }

        [RelayCommand]
        private void DrawRectangle1()
        {
            try
            {
                int W, H;
                if (Image != null)
                {
                    Image.GetImageSize(out W, out H);
                }
                else
                {
                    hSmartWindow.HalconWindow.GetWindowBackgroundImage().GetImageSize(out W, out H);
                }
                HDrawingObject drawobj = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.RECTANGLE1, W / 4, H / 4, H * 0.75, W * 0.75);
                drawobj.SetDrawingObjectParams("color", "green");
                drawobj.OnDrag(HDrawingObjectCallbackClass);
                drawobj.OnResize(HDrawingObjectCallbackClass);
                drawobj.OnSelect(HDrawingObjectCallbackClass);
                drawobj.OnAttach(HDrawingObjectCallbackClass);

                drawingObjects.Add(drawobj);
                hSmartWindow.HalconWindow.AttachDrawingObjectToWindow(drawobj);



            }
            catch (Exception ee)
            {
                LogManager.GetInstance().Log(ELogType.Error, ee.Message);
            }
        }

        /// <summary>
        /// 画线按钮
        /// </summary>
        [RelayCommand]
        private void DrawLine()
        {
            try
            {
                int W, H;
                if (Image != null)
                {
                    Image.GetImageSize(out W, out H);
                }
                else
                {
                    hSmartWindow.HalconWindow.GetWindowBackgroundImage().GetImageSize(out W, out H);
                }

                HDrawingObject drawobj = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.LINE, H / 2, 3 * W / 4, H / 2, W / 4);
                drawobj.SetDrawingObjectParams("color", "green");
                drawobj.OnDrag(HDrawingObjectCallbackClass);
                drawobj.OnResize(HDrawingObjectCallbackClass);
                drawobj.OnSelect(HDrawingObjectCallbackClass);
                drawobj.OnAttach(HDrawingObjectCallbackClass);
                drawingObjects.Add(drawobj);
                hSmartWindow.HalconWindow.AttachDrawingObjectToWindow(drawobj);
            }
            catch (Exception ee)
            {
                LogManager.GetInstance().Log(ELogType.Error, ee.Message);
            }
        }

        private string SelectedROItype = string.Empty;

        /// <summary>
        /// 画区域时的触发事件
        /// </summary>
        /// <param name="drawobj"></param>
        /// <param name="window"></param>
        /// <param name="type1">事件类型</param>
        private void HDrawingObjectCallbackClass(HDrawingObject drawobj, HWindow window, string type1)
        {

            if (SelectedHDrawingObject == null || SelectedHDrawingObject.TupleIsValidHandle().I != 1 || drawobj.ID != SelectedHDrawingObject.ID)
            {
                SelectedHDrawingObject = drawobj;
            }


            var type = drawobj.GetDrawingObjectParams("type");
            if (type == "circle")//圆形
            {
                if (ROIDataList.Count == 0 || type != SelectedROItype)
                {
                    SelectedROItype = type;
                    ROIDataList.Clear();
                    ROIDataList.AddRange(
                        new DisplayROIData("Row"),
                        new DisplayROIData("Column"),
                        new DisplayROIData("Radius"));
                }
                ROIDataList[0].Value = drawobj.GetDrawingObjectParams("row").D;
                ROIDataList[1].Value = drawobj.GetDrawingObjectParams("column").D;
                ROIDataList[2].Value = drawobj.GetDrawingObjectParams("radius").D;
            }
            else if (type == "ellipse")//椭圆
            {
                if (ROIDataList.Count == 0 || type != SelectedROItype)
                {
                    SelectedROItype = type;
                    ROIDataList.Clear();
                    ROIDataList.AddRange(
                   new DisplayROIData("Row"),
                    new DisplayROIData("Column"),
                    new DisplayROIData("Radius1"),
                    new DisplayROIData("Radius2"),
                    new DisplayROIData("Phi"));
                }
                ROIDataList[0].Value = drawobj.GetDrawingObjectParams("row").D;
                ROIDataList[1].Value = drawobj.GetDrawingObjectParams("column").D;
                ROIDataList[2].Value = drawobj.GetDrawingObjectParams("radius1").D;
                ROIDataList[3].Value = drawobj.GetDrawingObjectParams("radius2").D;
                ROIDataList[4].Value = drawobj.GetDrawingObjectParams("phi").D;
            }
            else if (type == "rectangle2")//仿距
            {
                if (ROIDataList.Count == 0 || type != SelectedROItype)
                {
                    SelectedROItype = type;
                    ROIDataList.Clear();
                    ROIDataList.AddRange(
                   new DisplayROIData("Row"),
                    new DisplayROIData("Column"),
                    new DisplayROIData("Length1"),
                    new DisplayROIData("Length2"),
                    new DisplayROIData("Phi"));
                }
                ROIDataList[0].Value = drawobj.GetDrawingObjectParams("row").D;
                ROIDataList[1].Value = drawobj.GetDrawingObjectParams("column").D;
                ROIDataList[2].Value = drawobj.GetDrawingObjectParams("length1").D;
                ROIDataList[3].Value = drawobj.GetDrawingObjectParams("length2").D;
                ROIDataList[4].Value = drawobj.GetDrawingObjectParams("phi").D;
            }
            else if (ROIDataList.Count == 0 || type == "rectangle1")//矩形
            {
                if (ROIDataList.Count == 0 || type != SelectedROItype)
                {
                    SelectedROItype = type;
                    ROIDataList.Clear();
                    ROIDataList.AddRange(
                    new DisplayROIData("Row1"),
                    new DisplayROIData("Column1"),
                    new DisplayROIData("Row2"),
                    new DisplayROIData("Column2"));
                }
                ROIDataList[0].Value = drawobj.GetDrawingObjectParams("row1").D;
                ROIDataList[1].Value = drawobj.GetDrawingObjectParams("column1").D;
                ROIDataList[2].Value = drawobj.GetDrawingObjectParams("row2").D;
                ROIDataList[3].Value = drawobj.GetDrawingObjectParams("column2").D;
            }
            else if (ROIDataList.Count == 0 || type == "line")//直线
            {
                if (type != SelectedROItype)
                {
                    SelectedROItype = type;
                    ROIDataList.Clear();
                    ROIDataList.AddRange(
                        new DisplayROIData("Row1"),
                        new DisplayROIData("Column1"),
                        new DisplayROIData("Row2"),
                        new DisplayROIData("Column2"));
                }
                ROIDataList[0].Value = drawobj.GetDrawingObjectParams("row1").D;
                ROIDataList[1].Value = drawobj.GetDrawingObjectParams("column1").D;
                ROIDataList[2].Value = drawobj.GetDrawingObjectParams("row2").D;
                ROIDataList[3].Value = drawobj.GetDrawingObjectParams("column2").D;

            }
            //showRowColumn.Text = string.Join(",", ROIDataList.Select(i=>i.Value));
        }

        /// <summary>
        /// 删除选中的ROI
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        [RelayCommand]
        private void DeleteSelectedRegion()
        {
            if (SelectedHDrawingObject != null)
            {

                var count = drawingObjects.RemoveAll(i => i.ID == SelectedHDrawingObject.ID);
                if (count > 0)
                {
                    hSmartWindow.HalconWindow.DetachDrawingObjectFromWindow(SelectedHDrawingObject);
                    SelectedHDrawingObject.ClearDrawingObject();
                    SelectedHDrawingObject.Dispose();
                    SelectedHDrawingObject = null;
                }

                if (drawingObjects.Count == 0)
                {
                    ROIDataList.Clear();
                }



            }
            else
            {
                IPlatformService.Default.ShowToastMessage("请先选择ROI");
            }
        }

        [RelayCommand]
        private void DeleteAllRegion()
        {
            foreach (var dobj in drawingObjects)
            {
                hSmartWindow.HalconWindow.DetachDrawingObjectFromWindow(dobj);
                dobj.Dispose();
            }
            drawingObjects.Clear();
            ROIDataList.Clear();
        }

        [RelayCommand]
        private void Cancel()
        {
            DeleteAllRegion();
            HelperWindowModel.GetInstance().CloseDialog();
        }

        [RelayCommand]
        public void GroupDoubleMouseClick()
        {
            if (ROIDataList is { Count: > 0 })
            {
                Clipboard.SetDataObject(string.Join(",", ROIDataList.Select(i => i.Value)));
                IPlatformService.Default.ShowToastMessage("数据已经复制到剪贴板");
            }

        }

        [RelayCommand]
        public void CameraAcquisition()
        {
            var op = Service.Cameras![SelectedIndex].GetOneFrame();
            if (op.IsSuccess)
            {
                Image?.Dispose();
                Image = op.Content1;
            }
            else
            {
                IPlatformService.Default.ShowToastMessage(op.Message);
            }
        }

        [RelayCommand]
        private async void LocalImage()
        {
            await Task.Run(() => {

                try
                {

                    Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog
                    {
                        Title = "加载本地图像文件",
                        DefaultExt = ".jpg", // Default file extension
                        Filter = "图像文件|*.hobj;*.ima;*.tif;*.tiff;*.gif;*.bmp;*.jpg;*.jpeg;*.jp2;*.jxr;*.png;*.pcx;*.ras;*.xwd;*.pbm;*.pnm;*.pgm;*.ppm|所有文件|*.*", // Filter files by extension
                        Multiselect = false
                    };
                    // Process open file dialog box results
                    if (dlg.ShowDialog() == true)
                    {
                        // Open document
                        Image?.Dispose();
                        Image = new HImage(dlg.FileName);

                        //o!.Image = (byte[])image.SerializeImage();

                        //o.CreateTime = DateTime.Now;
                        //Common.SqlSugarHelper.db.Storageable(o).ExecuteCommand();//新版才支持
                        //DisplayImage = image;
                    }
                }
                catch (Exception ee)
                {
                    IPlatformService.Default.ShowToastMessage(ee.Message);
                    LogManager.GetInstance().Log(ELogType.Error, "加载本地图像文件");
                }

            });
        }
        [RelayCommand]
        private void Save()
        {
            //将绘制好的ROI 以Hregion方式保存
            //更新产品
            ROIs.Dispose();
            ROIs.GenEmptyObj();
            if (drawingObjects.Count == 0)
            {
                IPlatformService.Default.ShowToastMessage("请先设置ROI");
                return;
            }

            drawingObjects?.ForEach(i =>
            {

                if (i.GetDrawingObjectParams("type") == "line")
                {
                    HRegion lineregion = new HRegion();

                    lineregion.GenRegionLine(
                        i.GetDrawingObjectParams("row1"),
                        i.GetDrawingObjectParams("column1"),
                        i.GetDrawingObjectParams("row2"),
                        i.GetDrawingObjectParams("column2")
                        );
                    ROIs = ROIs.ConcatObj(lineregion);
                }
                else
                {
                    ROIs = ROIs.ConcatObj(new HRegion(i.GetDrawingObjectIconic()));
                }

            });

            //保存ROI数据

            ROIDatas.Clear();
            drawingObjects?.ForEach(i =>
            {


                if (i.GetDrawingObjectParams("type") == "circle")//圆形
                {
                    //row,  column,  radius
                    ROIDatas.Add(new Model.ROIData()
                    {
                        ROIType = HDrawingObject.HDrawingObjectType.CIRCLE,
                        Color = i.GetDrawingObjectParams("color"),
                        Data = new double[] {
                                 i.GetDrawingObjectParams("row"),
                                 i.GetDrawingObjectParams("column"),
                                 i.GetDrawingObjectParams("radius") }
                    });
                }
                else if (i.GetDrawingObjectParams("type") == "ellipse")//椭圆
                {
                    //public void CreateDrawingObjectEllipse(double row, double column, double phi, double radius1, double radius2)
                    ROIDatas.Add(new ROIData()
                    {
                        ROIType = HDrawingObject.HDrawingObjectType.ELLIPSE,
                        Color = i.GetDrawingObjectParams("color"),
                        Data = new double[] {
                                 i.GetDrawingObjectParams("row"),
                                 i.GetDrawingObjectParams("column"),
                                 i.GetDrawingObjectParams("phi"),
                                 i.GetDrawingObjectParams("radius1"),
                                 i.GetDrawingObjectParams("radius2")
                            }
                    });
                }
                else if (i.GetDrawingObjectParams("type") == "rectangle2")//仿距
                {
                    //CreateDrawingObjectRectangle2(double row, double column, double phi, double length1, double length2)
                    ROIDatas.Add(new ROIData()
                    {
                        ROIType = HDrawingObject.HDrawingObjectType.RECTANGLE2,
                        Color = i.GetDrawingObjectParams("color"),
                        Data = new double[] {
                                 i.GetDrawingObjectParams("row"),
                                 i.GetDrawingObjectParams("column"),
                                 i.GetDrawingObjectParams("phi"),
                                 i.GetDrawingObjectParams("length1"),
                                 i.GetDrawingObjectParams("length2")
                            }
                    });
                }
                else if (i.GetDrawingObjectParams("type") == "rectangle1")//矩形
                {
                    //CreateDrawingObjectRectangle1(double row1, double column1, double row2, double column2)
                    ROIDatas.Add(new ROIData()
                    {
                        ROIType = HDrawingObject.HDrawingObjectType.RECTANGLE1,
                        Color = i.GetDrawingObjectParams("color"),
                        Data = new double[] {
                                 i.GetDrawingObjectParams("row1"),
                                 i.GetDrawingObjectParams("column1"),
                                 i.GetDrawingObjectParams("row2"),
                                 i.GetDrawingObjectParams("column2")
                            }
                    });
                }
                else if (i.GetDrawingObjectParams("type") == "line")//直线
                {
                    //CreateDrawingObjectLine(double row1, double column1, double row2, double column2)
                    ROIDatas.Add(new ROIData()
                    {
                        ROIType = HDrawingObject.HDrawingObjectType.LINE,
                        Color = i.GetDrawingObjectParams("color"),
                        Data = new double[] {
                                 i.GetDrawingObjectParams("row1"),
                                 i.GetDrawingObjectParams("column1"),
                                 i.GetDrawingObjectParams("row2"),
                                 i.GetDrawingObjectParams("column2")

                            }
                    });
                }


            });

            Result = new ParamBase();
            Result.ParamValue = (byte[])(ROIs.SerializeRegion());
            Result.EditValue1 = Encoding.UTF8.GetBytes(ROIDatas.ToJsonString());
            Result.EditValue2 = (byte[])Image?.SerializeImage();
            Result.UpdateTime = DateTime.Now;
            IsConfirmed = true;
            HelperWindowModel.GetInstance().CloseDialog();

            //SqlSugarHelper.HistoricalData.Storageable(CurrentModel).ExecuteCommand();//新版才支持
            //this.Image?.Dispose();
        }

        //[RelayCommand]
        //private void View_Loaded()
        //{
        //    if (drawingObjects is { Count: > 0 })
        //    {
        //        HDrawingObjectCallbackClass(drawingObjects[0], hSmartWindow.HalconWindow, "");
        //    }

        //}

        public void Dispose()
        {
            DeleteAllRegion();
            this.Image?.Dispose();
            ROIs?.Dispose();
        }
    }
}
