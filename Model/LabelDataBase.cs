using IModule.FDLPT.Common;
using IModule.FDLPT.Interface;
using IModule.FDLPT.PLC;
using Master.Core;
using Master.Core.Module;
using NPOI.SS.Formula.Functions;
using SqlSugar.Extensions;
using System.Text.Json.Serialization;

namespace IModule.FDLPT.Model
{
    public partial class LabelDataBase : ObservableObject
    {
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
            
        }

        [RelayCommand]
        public virtual void Write()
        {
            
        }

        public LabelDataBase()
        {
            Description = Label;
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
    }

    public class PLCDataInteractionModel<T> : LabelData<T>
    {
        IPLCOperation _plc;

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
            _plc = IPlatformService.Default.GetSingleton<IPLCOperation>();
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