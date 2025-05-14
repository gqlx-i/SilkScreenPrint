using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using IModule.FDLPT.CustomAttribute;

namespace IModule.FDLPT.Common
{
    public static class SingletonRegistry
    {
        // 存储单例实例
        //private static readonly ConcurrentDictionary<Type, object> _instances = new();
        private static readonly Dictionary<Type, object> _instances = new();
        private static readonly Dictionary<Type, UserControl> _views  = new();
        private static readonly object _lock = new object();

        // 注册带有 [Singleton] 特性的类
        public static void RegisterSingletons()
        {
            // 获取当前程序集中所有类型
            var typesWithSingleton = Assembly.GetExecutingAssembly()
                                             .GetTypes()
                                             .Where(t => t.GetCustomAttribute<SingletonAttribute>() != null);

            // 为每个类型创建单例并存储
            foreach (var type in typesWithSingleton)
            {
                lock (_lock)
                {
                    if (!_instances.ContainsKey(type))
                    {
                        // 确保类型有公共无参构造函数
                        var instance = Activator.CreateInstance(type);
                        if (type.BaseType == typeof(UserControl))
                        {
                            _views[type] = (UserControl)instance;
                            Debug.WriteLine(type.Name);
                        }
                        else
                        {
                            _instances[type] = instance;
                        }
                    }
                }
            }
        }

        // 获取单例实例
        public static T GetInstance<T>() where T : class
        {
            var type = typeof(T);
            lock (_lock)
            {
                if (_instances.TryGetValue(type, out var instance))
                {
                    return instance as T;
                }
            }
            throw new InvalidOperationException($"Type {type.FullName} is not registered as a singleton.");
        }

        public static T GetView<T>() where T : UserControl
        {
            var type = typeof(T);
            lock (_lock)
            {
                if (_views.TryGetValue(type, out var instance))
                {
                    return instance as T;
                }
            }
            throw new InvalidOperationException($"Type {type.FullName} is not registered as a singleton.");
        }
    }
}
