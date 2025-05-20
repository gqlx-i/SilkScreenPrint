using IModule.FDLPT.Common;
using IModule.FDLPT.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.Vision
{
    public class HalconHelper
    {
        /// <summary>
        /// 将二进制数值转换成对应类型的Htuple数值
        /// </summary>
        /// <param name="parmname">参数名称</param>
        /// <param name="value">参数值</param>
        /// <param name="type">参数类型</param>
        /// <returns></returns>
        public static HTuple TransHtuple(string parmname, byte[]? value, EDataType type)
        {
            try
            {
                if (value == null)
                {
                    return new HTuple();
                }
                else
                {
                    switch (type)
                    {
                        case EDataType.String:
                            return new HTuple(Encoding.Unicode.GetString(value));
                        case EDataType.Int:
                            return new HTuple(int.Parse(Encoding.Unicode.GetString(value)));
                        case EDataType.Long:
                            return new HTuple(long.Parse(Encoding.Unicode.GetString(value)));
                        case EDataType.Float:
                            return new HTuple(float.Parse(Encoding.Unicode.GetString(value)));
                        case EDataType.Double:
                            return new HTuple(double.Parse(Encoding.Unicode.GetString(value)));
                        case EDataType.DoubleArry:
                            return new HTuple(Encoding.Unicode.GetString(value).FromJSON<double[]>());
                        case EDataType.HShapeModel:
                            HShapeModel shapemodel = new HShapeModel();
                            shapemodel.DeserializeHandle(new HSerializedItem(value));
                            return shapemodel;
                        case EDataType.HNCCModel:
                            HNCCModel nccmodel = new HNCCModel();
                            nccmodel.DeserializeHandle(new HSerializedItem(value));

                            return nccmodel;
                        case EDataType.HCamPar:
                            HCamPar hcampar = new HCamPar();
                            hcampar.DeserializeCamPar(new HSerializedItem(value));
                            return hcampar;
                        case EDataType.HTuple:
                            return HTuple.DeserializeTuple(new HSerializedItem(value));
                        case EDataType.HDlModel:
                            HDlModel hDlModel = new HDlModel();
                            hDlModel.DeserializeHandle(new HSerializedItem(value));
                            return hDlModel;
                        default:
                            throw new Exception("类型错误:" + type);
                    }
                }
            }
            catch (Exception ex)
            {
                HandyControl.Controls.MessageBox.Show($"参数名:{parmname}{Environment.NewLine}数据类型:{type}{Environment.NewLine}转换异常ParmValue:{value}{Environment.NewLine}{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return new HTuple();
            }
        }

        /// <summary>
        /// 将二进制数值转换成对应类型的Hobject数值
        /// </summary>
        /// <param name="parmname">参数名称</param>
        /// <param name="value">参数值</param>
        /// <param name="type">参数类型</param>
        /// <returns></returns>
        public static HObject TransHobject(string parmname, byte[]? value, EDataType type)
        {
            try
            {
                if (value != null)
                {
                    switch (type)
                    {
                        case EDataType.HRegion:
                            HRegion f = new HRegion();

                            f.DeserializeRegion(new HSerializedItem(value));

                            return f;

                        case EDataType.HImage:
                            HImage hImage = new HImage();
                            hImage.DeserializeImage(new HSerializedItem(value));
                            return hImage;

                        case EDataType.HXLD:
                            HObject hObject = new HObject();
                            hObject.DeserializeObject(new HSerializedItem(value));
                            return hObject;

                        default:
                            throw new Exception("类型错误:" + type);
                    }
                }
                else
                {
                    HObject hObject = new HObject();
                    hObject.GenEmptyObj();
                    return hObject;
                }
            }
            catch (Exception ex)
            {
                HandyControl.Controls.MessageBox.Show($"参数名:{parmname}{Environment.NewLine}数据类型:{type}{Environment.NewLine}转换异常ParmValue:{value}{Environment.NewLine}{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                HObject hObject = new HObject();
                hObject.GenEmptyObj();
                return hObject;
            }
        }

        /// <summary>
        /// 将二进制数值转换成Hregion类型
        /// </summary>
        /// <param name="parmname">参数名称</param>
        /// <param name="value">参数值</param>
        /// <returns></returns>
        public static HRegion? TransHRegion(string parmname, byte[]? value)
        {
            try
            {
                if (value != null)
                {
                    HRegion f = new HRegion();
                    f.DeserializeRegion(new HSerializedItem(value));
                    return f;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                HandyControl.Controls.MessageBox.Show($"参数名:{parmname}{Environment.NewLine}数据类型:HRegion{Environment.NewLine}转换异常ParmValue:{value}{Environment.NewLine}{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

                return null;
            }
        }


        /// <summary>
        /// 将二进制数值转换成HImage类型
        /// </summary>
        /// <param name="parmname">参数名称</param>
        /// <param name="value">参数值</param>
        /// <returns></returns>
        public static HImage? TransHImage(string parmname, byte[]? value)
        {
            try
            {
                if (value != null)
                {
                    HImage f = new();
                    f.DeserializeImage(new HSerializedItem(value));
                    return f;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                HandyControl.Controls.MessageBox.Show($"参数名:{parmname}{Environment.NewLine}数据类型:HImage{Environment.NewLine}转换异常ParmValue:{value}{Environment.NewLine}{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

                return null;
            }
        }

        /// <summary>
        /// 将二进制数值转换成HShapeModel类型
        /// </summary>
        /// <param name="parmname">参数名称</param>
        /// <param name="value">参数值</param>
        /// <returns></returns>
        public static HShapeModel? TransHShapeModel(string parmname, byte[]? value)
        {
            try
            {
                if (value != null)
                {
                    HShapeModel f = new HShapeModel();

                    f.DeserializeShapeModel(new HSerializedItem(value));

                    return f;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                HandyControl.Controls.MessageBox.Show($"参数名:{parmname}{Environment.NewLine}数据类型:HShapeModel{Environment.NewLine}转换异常ParmValue:{value}{Environment.NewLine}{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

                return null;
            }
        }


        /// <summary>
        /// 将二进制数值转换成HShapeModel类型
        /// </summary>
        /// <param name="parmname">参数名称</param>
        /// <param name="value">参数值</param>
        /// <returns></returns>
        public static HCamPar? TransHCamPar(string parmname, byte[]? value)
        {
            try
            {
                if (value != null)
                {
                    HCamPar f = new HCamPar();

                    f.DeserializeCamPar(new HSerializedItem(value));

                    return f;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                HandyControl.Controls.MessageBox.Show($"参数名:{parmname}{Environment.NewLine}数据类型:HCamPar{Environment.NewLine}转换异常ParmValue:{value}{Environment.NewLine}{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

                return null;
            }
        }
        /// <summary>
        /// 保存图片
        /// </summary>
        /// <param name="image"></param>
        /// <param name="imagepath"></param>
        public static Task SaveImageAsync(HImage image, string imagepath)
        {
            return Task.Run(() =>
            {
                //默认在 Directory.CreateDirectory 方法里面已包含了判断文件夹是否存在，如果存在就不重复判断的逻辑，因此在 Directory.CreateDirectory 之前判断文件夹是否存在的代码可以删除

                Directory.CreateDirectory(Path.GetDirectoryName(imagepath)!);

                //E:Images/日期/camera1/OK/时间org.png
                image.WriteImage("png", 0, imagepath);
            });


        }
        /// <summary>
        /// 保存图片
        /// </summary>
        /// <param name="image"></param>
        /// <param name="imagepath"></param>
        public static Task SaveImageAsync(HWindow window, string imagepath)
        {
            return Task.Run(() =>
            {
                //默认在 Directory.CreateDirectory 方法里面已包含了判断文件夹是否存在，如果存在就不重复判断的逻辑，因此在 Directory.CreateDirectory 之前判断文件夹是否存在的代码可以删除

                Directory.CreateDirectory(Path.GetDirectoryName(imagepath)!);
                HOperatorSet.DumpWindowImage(out HObject image, window);

                //E:Images/日期/camera1/OK/时间org.png
                HImage hImage = new HImage(image);
                hImage.WriteImage("png", 0, imagepath);
            });


        }
    }
}
