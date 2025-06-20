using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class LatestSplintersViewModel : ObservableRecipient, ILoad
    {
        public HWindow Window { get; set; }


        [ObservableProperty]
        private string _info;
        [ObservableProperty]
        private bool _isSuccess;
        [ObservableProperty]
        private bool _isSave;
        [ObservableProperty]
        private TableId _selectedTableId;

        partial void OnSelectedTableIdChanged(TableId value)
        {
            UpdateNGImages();
            _index = 0;
            UpdateBackground();
            ShowNGImageInfo();
        }

        private List<FileInfo> images;
        private int _index = 0;
        private int count = 0;
        private SystemConfig _systemConfig;

        public LatestSplintersViewModel()
        {
            _systemConfig = IPlatformService.Default.GetSingleton<GlobalService>().SystemConfig;
        }

        /// <summary>
        /// 上一张
        /// </summary>
        [RelayCommand]
        public void Last()
        {
            if (_index > 0)
            {
                _index--;
                UpdateBackground();
                ShowNGImageInfo();
            }
            else
            {
                SetError("已经是第一张图片");
            }
        }

        /// <summary>
        /// 下一张
        /// </summary>
        [RelayCommand]
        public void Next()
        {
            if (_index < count - 1)
            {
                _index++;
                UpdateBackground();
                ShowNGImageInfo();
            }
            else
            {
                SetError("已经是最后一张图片");
            }
        }

        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            if (_systemConfig.IsSaveNGImage != IsSave)
            {
                _systemConfig.IsSaveNGImage = IsSave;
                SqlSugarHelper.DB.Storageable<SystemConfig>(_systemConfig).ExecuteCommand();
            }
            HelperWindowModel.GetInstance().HideWindow();
        }

        /// <summary>
        /// 设置错误信息
        /// </summary>
        /// <param name="error">错误信息</param>
        public void SetError(string error)
        {
            Info = error;
            IsSuccess = false;
        }

        /// <summary>
        /// 显示NG信息
        /// </summary>
        public void ShowNGImageInfo()
        {
            string name = images[_index].Name;
            string[] infos = name.Split('A');
            StringBuilder builder = new StringBuilder();
            builder.Append("日期:");
            bool result = DateTime.TryParseExact(infos[0], "yyyy_MM_dd_HH_mm_ss_fff", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt);
            if (result)
            {
                builder.AppendLine(dt.ToString("yyyy/MM/dd HH:mm:ss:fff"));
            }
            builder.Append("面积(mm²):");
            string[] area = infos[1].Split('.');
            builder.AppendLine(area[0].Replace('_', '.'));
            Info = builder.ToString();
            IsSuccess = true;
        }

        /// <summary>
        /// 获取NG文件集合
        /// </summary>
        /// <param name="searchPattern">筛选条件</param>
        /// <param name="includeSubdirectories">是否包括文件夹</param>
        /// <returns></returns>
        /// <exception cref="DirectoryNotFoundException">文件夹未找到</exception>
        /// <exception cref="Exception">异常</exception>
        private List<FileInfo> GetFilesByCreationTime(string searchPattern = "*.*", bool includeSubdirectories = false)
        {
            string path = Path.Combine(CommonInfo.NGImageDirectory, SelectedTableId.ToString());
            // 检查目录是否存在
            if (!Directory.Exists(path))
            {
                throw new DirectoryNotFoundException($"目录不存在: {path}");
            }

            try
            {
                DirectoryInfo directory = new DirectoryInfo(path);

                // 获取指定目录下的所有文件
                SearchOption searchOption = includeSubdirectories ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
                FileInfo[] files = directory.GetFiles(searchPattern, searchOption);
                count = files.Length;

                // 按创建时间升序排序
                return files.OrderBy(f => f.CreationTime).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"获取文件列表失败: {ex.Message}");
            }
        }

        private void UpdateNGImages()
        {
            images = GetFilesByCreationTime();
        }

        private void UpdateBackground()
        {
            string file = images[_index].FullName;
            HImage image = new HImage(file);
            Window?.DetachBackgroundFromWindow();
            Window?.AttachBackgroundToWindow(image);
            Window?.SetPart(0, 0, -2, -2);
            image?.Dispose();
            image = null;
        }

        public void PreLoad()
        {
            UpdateNGImages();
            UpdateBackground();
            ShowNGImageInfo();
        }

    }
}
