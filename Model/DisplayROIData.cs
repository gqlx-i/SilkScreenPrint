namespace IModule.FDLPT.Model
{
    /// <summary>
    /// ROI数据类
    /// </summary>
    public sealed class DisplayROIData : ObservableObject
    {
        public DisplayROIData(string name, double value = default)
        {
            Name = name;
            Value = value;
        }

        public DisplayROIData(string name)
        {
            Name = name;
        }

        public DisplayROIData()
        {
        }

        /// <summary>
        /// 属性名称
        /// </summary>
        public string Name
        {
            get { return name; }
            set { SetProperty(ref name, value); }
        }

        private string name = string.Empty;

        /// <summary>
        /// 数值
        /// </summary>
        public double Value
        {
            get { return roivalue; }
            set { SetProperty(ref roivalue, value); }
        }

        private double roivalue;
    }
}