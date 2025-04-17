using IModule.FDLPT.Common;
using Microsoft.Xaml.Behaviors.Media;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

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
        public virtual void Read()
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

        public LabelData()
        {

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

        public override void Read()
        {
            var op = GlobalService.PLC.Read<T>(Address);
            if (op.IsSuccess)
            {
                Data = op.Content;
                OnPropertyChanged(nameof(IsEqual));
            }
            else
            {
                MasterStatus.ShowAlertMessage($"读取{Description}失败: {op.Message}", AlertMessageType.Warn);
            }
        }

        public override void Write()
        {
            var op = GlobalService.PLC.Write<T>(Address, Data);
            if (op.IsSuccess)
            {
                RemoteData = Data;
                OnPropertyChanged(nameof(IsEqual));
            }
            else
            {
                MasterStatus.ShowAlertMessage($"读取{Description}失败: {op.Message}", AlertMessageType.Warn);
            }
        }
    }
}