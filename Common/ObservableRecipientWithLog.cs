using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using OpenTK.Graphics.ES30;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Common
{
    public class ObservableRecipientWithLog : ObservableRecipient
    {
        string info;
        PropertyInfo property;
        string displayName;

        // 用于缓存属性的Display名称
        private static readonly ConcurrentDictionary<(Type, string), string> _displayNameCache = new();

        protected string GetDisplayName(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return string.Empty;

            return _displayNameCache.GetOrAdd((this.GetType(), propertyName), key =>
            {
                var property = key.Item1.GetProperty(key.Item2);
                if (property == null)
                    return propertyName;

                var displayAttribute = property.GetCustomAttribute<DisplayAttribute>();
                return displayAttribute?.Name ?? propertyName;
            });
        }

        public ObservableRecipientWithLog()
        {
            if (!CommonInfo.Demo)
            {
                PropertyChanging -= ObservableRecipientWithLog_PropertyChanging;
                PropertyChanging += ObservableRecipientWithLog_PropertyChanging;
                PropertyChanged -= ObservableRecipientWithLog_PropertyChanged;
                PropertyChanged += ObservableRecipientWithLog_PropertyChanged;
            }
        }

        private void ObservableRecipientWithLog_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            info += $"{property.GetValue(sender)}";
            LogManager.GetInstance().Log(ELogType.Operation, info);
        }

        private void ObservableRecipientWithLog_PropertyChanging(object? sender, System.ComponentModel.PropertyChangingEventArgs e)
        {
            // 获取属性的Display名称
            if (!string.IsNullOrEmpty(e.PropertyName))
            {
                property = GetType().GetProperty(e.PropertyName);
                if (property != null)
                {
                    var displayAttribute = property.GetCustomAttribute<DisplayAttribute>();
                    if (displayAttribute != null)
                    {
                        displayName = displayAttribute.Name ?? e.PropertyName;
                    }
                }
            }
            info += $"{displayName}--oldValue:{property.GetValue(sender)}  ->  newValue:";
        }
    }
}
