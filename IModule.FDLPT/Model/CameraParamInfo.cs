using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Model
{
    /// <summary>
    /// 内参导入信息类
    /// </summary>
    public class CameraParamInfo : ObservableObject
    {
        /// <summary>
        /// 相机名称
        /// </summary>
        public string CameraName { get; set; } = string.Empty;
        /// <summary>
        /// 相机ID
        /// </summary>
        public int CameraID { get; set; } = -1;

        /// <summary>
        /// 相机内参路径
        /// </summary>
        public string? ParamPath
        {
            get { return paramPath; }
            set
            {
                SetProperty(ref paramPath, value);
                OnPropertyChanged(nameof(ParamFile));

            }
        }

        string? paramPath = null;

        /// <summary>
        /// 相机内参文件名
        /// </summary>
        public string? ParamFile => Path.GetFileName(ParamPath);
    }
}
