using IModule.FDLPT.Common;
using IModule.FDLPT.Interface;
using IModule.FDLPT.Log;
using IModule.FDLPT.PLC;
using Master.Core;
using Master.Core.Module;
using NPOI.SS.Formula.Functions;
using SqlSugar.Extensions;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;

namespace IModule.FDLPT.Model
{
    public partial class LabelDataBase : ObservableObject
    {
        protected IPLCOperation _plc;

        private string _label;
        public string Label
        {
            get => _label;
            set => SetProperty(ref _label, value);
        }

        private string _description;
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public string Address { get; set; }

        [RelayCommand]
        public virtual void Read(object param)
        {
            throw new NotImplementedException();
        }

        [RelayCommand]
        public virtual void Write()
        {
            throw new NotImplementedException();
        }

        public LabelDataBase()
        {
            Description = Label;
            _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
        }
    }

    public class LabelData<T> : LabelDataBase
    {
        private T _data;
        public T Data
        {
            get => _data;
            set => SetProperty(ref _data, value);
        }
        private bool _isReadOnly = false;
        public bool IsReadOnly
        {
            get => _isReadOnly;
            set => SetProperty(ref _isReadOnly, value);
        }

        public LabelData(T data)
        {
            _data = data;
        }
        public LabelData(string label, T data)
        {
            Label = label;
            _data = data;
        }

        public LabelData()
        {

        }

        public override async void Write()
        {
            try
            {
                var op = await _plc.WriteAsync(Address, true);
                if (!op.IsSuccess)
                {
                    LogManager.GetInstance().LogError("写入失败,Address:{0}\n{1}", Address, op.Message);
                    MessageBox.Show(op.Message);
                }
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError("写入失败,Address:{0}\n{1}", Address, ex.Message);
                MessageBox.Show(ex.Message);
            }
        }
    }

    public class PLCDataInteractionModel<T> : LabelData<T>
    {
        private T _remoteData;
        public T RemoteData
        {
            get => _remoteData;
            set => SetProperty(ref _remoteData, value);
        }
        private bool _isReadOnly = false;
        public bool IsReadOnly
        {
            get => _isReadOnly;
            set => SetProperty(ref _isReadOnly, value);
        }
        public bool IsEqual
        {
            get => EqualityComparer<T>.Default.Equals(RemoteData, Data);
        }
        public PLCDataInteractionModel(T data, T dataRemote)
        {
            Data = data;
            RemoteData = dataRemote;
        }

        public override void Read(object param)
        {
            var op = _plc.Read<T>(Address);
            if (op.IsSuccess)
            {
                if (param.ObjToBool())
                {
                    Data = op.Content;
                }
                RemoteData = op.Content;
                OnPropertyChanged(nameof(IsEqual));
            }
            else
            {
                //IPlatformService.Default.ShowAlertMessage($"读取{Description}失败: {op.Message}", AlertMessageType.Warn);
            }
        }

        public override void Write()
        {
            var op = _plc.Write<T>(Address, Data);
            if (op.IsSuccess)
            {
                RemoteData = Data;
                OnPropertyChanged(nameof(IsEqual));
            }
            else
            {
                //IPlatformService.Default.ShowAlertMessage($"读取{Description}失败: {op.Message}", AlertMessageType.Warn);
            }
        }
    }

    //public class PLCDataInteractionModel<TLocal, TRemote> : PLCDataInteractionModel<TLocal>
    //{
    //    private TRemote _remoteData;
    //    public TRemote RemoteData
    //    {
    //        get => _remoteData;
    //        set => SetProperty(ref _remoteData, value);
    //    }
    //    public PLCDataInteractionModel(TLocal data, TRemote dataRemote) : base(data, dataRemote)
    //    {

    //    }
    //}
}