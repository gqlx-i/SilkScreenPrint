using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Log;
using Master.Core;
using Opc.Ua;
using Opc.Ua.Client;
using Opc.Ua.Configuration;
using SqlSugar;
using System.Diagnostics;
using System.Threading.Tasks;

namespace IModule.FDLPT.PLC
{
    public class OPC : PLCBase
    {
        private SessionReconnectHandler reconnectHandler;
        Session session;
        string userName = "user";
        string passWord = "1";
        private static readonly object reConnectLock = new object();
        private List<MonitorModel> monitors = new List<MonitorModel>();
        private List<SubscribeModel> cache = new List<SubscribeModel>();

        /// <summary>
        /// 值变化事件委托
        /// </summary>
        public delegate void ValueChangedEventHandler(string name, object value, DateTime timestamp, StatusCode status);
        /// <summary>
        /// 值变化事件
        /// </summary>
        public event ValueChangedEventHandler ValueChanged;

        public OPC()
        {

        }


        /// <summary>
        /// 关闭连接
        /// </summary>
        /// <returns></returns>
        public override OperateResult ConnectClose()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;
            try
            {
                // 停止重连
                reconnectHandler?.Dispose();
                reconnectHandler = null;

                if (session != null)
                {
                    session.KeepAlive -= Session_KeepAlive;
                    session.Close();
                    session.Dispose();
                    session = null;
                }

                OnConnectStatusChanged(MachineConnectStatus.Disconnect);
            }
            catch (Exception ex)
            {
                op.IsSuccess = false;
                LogManager.GetInstance().Log(ELogType.Error, "断开连接失败: {0}", ex.Message);
            }
            return op;
        }

        /// <summary>
        /// 初始化连接
        /// </summary>
        /// <returns></returns>
        public async Task InitAsync()
        {
            try
            {
                Debug.WriteLine(typeof(System.Formats.Asn1.Asn1Tag).Name);
                // 创建应用配置
                var config = new ApplicationConfiguration()
                {
                    ApplicationName = "Client",
                    ApplicationUri = Utils.Format(@"urn:{0}:Client", System.Net.Dns.GetHostName()),
                    ApplicationType = ApplicationType.Client,
                    SecurityConfiguration = new SecurityConfiguration
                    {
                        ApplicationCertificate = new CertificateIdentifier
                        {
                            StoreType = @"Directory",
                            StorePath = @"%CommonApplicationData%\OPC Foundation\CertificateStores\MachineDefault",
                            SubjectName = Utils.Format(@"CN={0}, DC={1}", "Client", System.Net.Dns.GetHostName())
                        },
                        TrustedIssuerCertificates = new CertificateTrustList
                        {
                            StoreType = @"Directory",
                            StorePath = @"%CommonApplicationData%\OPC Foundation\CertificateStores\UA Certificate Authorities"
                        },
                        TrustedPeerCertificates = new CertificateTrustList
                        {
                            StoreType = @"Directory",
                            StorePath = @"%CommonApplicationData%\OPC Foundation\CertificateStores\UA Applications"
                        },
                        RejectedCertificateStore = new CertificateStoreIdentifier
                        {
                            StoreType = @"Directory",
                            StorePath = @"%CommonApplicationData%\OPC Foundation\CertificateStores\RejectedCertificates"
                        },
                        AutoAcceptUntrustedCertificates = true,
                        RejectSHA1SignedCertificates = false,
                        MinimumCertificateKeySize = 2048,  // 增加密钥大小
                        NonceLength = 32,
                    },
                    TransportQuotas = new TransportQuotas
                    {
                        OperationTimeout = 60000,
                        MaxStringLength = 1048576,
                        MaxByteStringLength = 4194304,
                        MaxArrayLength = 65535,
                        MaxMessageSize = 4194304,
                        MaxBufferSize = 65535,
                        ChannelLifetime = 300000,
                        SecurityTokenLifetime = 3600000
                    },
                    ClientConfiguration = new ClientConfiguration
                    {
                        DefaultSessionTimeout = 60000,
                        MinSubscriptionLifetime = 10000
                    },
                    TraceConfiguration = new Opc.Ua.TraceConfiguration()
                };

                // 验证配置
                await config.Validate(ApplicationType.Client);

                // 证书验证处理
                config.CertificateValidator.CertificateValidation += (s, e) =>
                {
                    if (e.Error.StatusCode == StatusCodes.BadCertificateUntrusted)
                    {
                        e.Accept = true;
                    }
                };

                // 创建应用实例
                var application = new ApplicationInstance(config);

                // 检查证书
                bool certCheck = await application.CheckApplicationInstanceCertificates(false);


                // 选择终结点
                var selectedEndpoint = CoreClientUtils.SelectEndpoint($"opc.tcp://{RemoteIPAddr.Value}:{Port.Value}", useSecurity: false, 1 * 1000);
                //var selectedEndpoint = CoreClientUtils.SelectEndpoint($"opc.tcp://192.168.1.88:4840", useSecurity: false, 2 * 1000);
                //var selectedEndpoint = CoreClientUtils.SelectEndpoint($" opc.tcp://127.0.0.1:49320", useSecurity: true);
                //var selectedEndpoint = CoreClientUtils.SelectEndpoint($" opc.tcp://lhtcoding:53530/OPCUA/SimulationServer", useSecurity: true, 1 * 1000);

                // 配置终结点
                var endpointConfiguration = EndpointConfiguration.Create(config);
                var endpoint = new ConfiguredEndpoint(null, selectedEndpoint, endpointConfiguration);

                // 创建用户身份令牌
                IUserIdentity userIdentity = new UserIdentity(userName, passWord);

                // 创建会话
                session = await Session.Create(
                    config,
                    endpoint,
                    false,
                    false,
                    "DataCollector",
                    60000,
                    null,
                    null).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"初始化失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 会话保持处理
        /// </summary>
        /// <param name="session"></param>
        /// <param name="e"></param>
        private void Session_KeepAlive(ISession session, KeepAliveEventArgs e)
        {
            if (e.Status != null && ServiceResult.IsNotGood(e.Status))
            {

                lock (reConnectLock)
                {
                    if (reconnectHandler == null)
                    {
                        IsConnected = false;
                        OnConnectStatusChanged(MachineConnectStatus.Disconnect);

                        // 开始重连
                        reconnectHandler = new SessionReconnectHandler();
                        reconnectHandler.BeginReconnect(session, 1000, Client_ReconnectComplete);
                    }
                }
            }
            //Write<string>("ns=3;s=1008", "123", 1);
        }

        /// <summary>
        /// 会话重连完成处理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Client_ReconnectComplete(object sender, EventArgs e)
        {
            var temp = session;
            session = (Session)reconnectHandler.Session;
            session.KeepAlive += Session_KeepAlive;
            //关闭原有会话
            temp.KeepAlive -= Session_KeepAlive;
            //temp.Close();
            temp = null;
            reconnectHandler = null;
            IsConnected = true;
            OnConnectStatusChanged(MachineConnectStatus.Connecting);
        }
        /// <summary>
        /// 连接服务器
        /// </summary>
        /// <returns></returns>
        public override OperateResult ConnectServer()
        {
            OperateResult op = new OperateResult();
            op.IsSuccess = true;    
            try
            {
                InitAsync().ConfigureAwait(false).GetAwaiter().GetResult();

                if (session != null && session.Connected)
                {
                    op.Message = "连接成功！";
                    IsConnected = true;
                    // 添加会话保持处理
                    session.KeepAlive += Session_KeepAlive;
                    OnConnectStatusChanged(MachineConnectStatus.Connecting);
                    //添加订阅
                    foreach (var item in cache)
                    {
                        Subscribe(item);
                    }
                }
            }
            catch (Exception ex)
            {
                op.IsSuccess = false;
                op.Message = $"连接失败: {ex.Message}";
                OnConnectStatusChanged(MachineConnectStatus.Disconnect);
                LogManager.GetInstance().Log(ELogType.Error, $"连接OPC服务失败: {ex.Message}");
            }
            return op;
        }

        /// <summary>
        /// 数据读取
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="nodeId">节点</param>
        /// <returns></returns>
        public override OperateResult<T> Read<T>(string nodeId)
        {
            OperateResult<T> op = new OperateResult<T>();
            if (!IsConnected)
            {
                op.SetFailure("设备未连接");
                return op;
            }
            op.IsSuccess = true;
            try
            {
                NodeId node = NodeId.Parse(nodeId);
                DataValue value = session.ReadValue(node);
                op.Content = (T)value.Value;
            }
            catch (Exception ex)
            {
                string err = $"读取节点:{nodeId}失败: {ex.Message}";
                op.SetFailure(err);
                return op;
            }
            return op;
        }

        /// <summary>
        /// 异步数据读取
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="nodeId">节点</param>
        /// <returns></returns>
        public override async Task<OperateResult<T>> ReadAsync<T>(string nodeId)
        {
            OperateResult<T> op = new OperateResult<T>();
            if (!IsConnected)
            {
                op.SetFailure("设备未连接");
                return op;
            }
            op.IsSuccess = true;
            try
            {
                NodeId node = NodeId.Parse(nodeId);
                DataValue value = await session.ReadValueAsync(node);
                op.Content = (T)value.Value;
            }
            catch (Exception ex)
            {
                string err = $"读取节点:{nodeId}失败: {ex.Message}";
                op.SetFailure(err);
                return op;
            }
            return op;
        }

        /// <summary>
        /// 数据读取
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="nodeId">节点</param>
        /// <returns></returns>
        public override OperateResult<T[]> ReadArray<T>(string nodeId, ushort length = 0) => Read<T[]>(nodeId);

        /// <summary>
        /// 异步数据读取
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="nodeId">节点</param>
        /// <returns></returns>
        public override async Task<OperateResult<T[]>> ReadArrayAsync<T>(string nodeId, ushort length = 0) => await ReadAsync<T[]>(nodeId);

        /// <summary>
        /// 数据写入
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="nodeId">节点地址类似："ns=2;s=通道 1.设备 2.tag1"</param>
        /// <param name="value">写入的目标值</param>
        /// <returns></returns>
        public override OperateResult Write<T>(string nodeId, T value)
        {
            OperateResult op = new OperateResult();
            if (!IsConnected)
            {
                op.SetFailure("设备未连接");
                return op;
            }
            op.IsSuccess = true;
            try
            {
                WriteValue val = new WriteValue()
                {
                    NodeId = nodeId,
                    AttributeId = Attributes.Value,
                    Value = new DataValue(new Variant(value))
                };
                ResponseHeader response = session.Write(null, new WriteValueCollection { val }, out StatusCodeCollection flag, out var xxx);
                if (!StatusCode.IsGood(flag[0].Code))
                {
                    op.SetFailure("写入失败");
                    return op;
                }
            }
            catch (Exception ex)
            {
                var err = $"写入节点:{nodeId}失败: {ex.Message}"; 
                op.SetFailure(err);
                return op;
            }
            return op;
        }

        /// <summary>
        /// 异步数据写入
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="nodeId">节点地址类似："ns=2;s=通道 1.设备 2.tag1"</param>
        /// <param name="value">写入的目标值</param>
        /// <returns></returns>
        public override async Task<OperateResult> WriteAsync<T>(string nodeId, T value)
        {
            OperateResult op = new OperateResult();
            if (!IsConnected)
            {
                op.SetFailure("设备未连接");
                return op;
            }
            op.IsSuccess = true;
            try
            {
                WriteValue val = new WriteValue()
                {
                    NodeId = nodeId,
                    AttributeId = Attributes.Value,
                    Value = new DataValue(new Variant(value))
                };
                var response = await session.WriteAsync(null, new WriteValueCollection { val }, new CancellationTokenSource(1000).Token);
                if (!StatusCode.IsGood(response.Results[0].Code))
                {
                    op.SetFailure("写入失败");
                    return op;
                }
            }
            catch (Exception ex)
            {
                string err = $"读取节点:{nodeId}失败: {ex.Message}";
                op.SetFailure(err);
                return op;
            }
            return op;
        }

        /// <summary>
        /// 数据写入
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="nodeId">节点地址类似："ns=2;s=通道 1.设备 2.tag1"</param>
        /// <param name="value">写入的目标值</param>
        /// <returns></returns>
        public override OperateResult WriteArray<T>(string nodeId, T[] value) => Write<T[]>(nodeId, value);

        /// <summary>
        /// 异步数据写入
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="nodeId">节点地址类似："ns=2;s=通道 1.设备 2.tag1"</param>
        /// <param name="value">写入的目标值</param>
        /// <returns></returns>
        public override async Task<OperateResult> WriteArrayAsync<T>(string nodeId, T[] value) => await WriteAsync<T[]>(nodeId, value);


        /// <summary>
        /// 订阅节点值变化
        /// </summary>
        public void Subscribe(params SubscribeModel[] models)
        {
            try
            {
                foreach (var model in models)
                {
                    if (session == null || !session.Connected)
                    {
                        cache.Add(model);
                        continue;
                        //throw new Exception("Session not connected");
                    }

                    // 检查是否已存在订阅
                    if (monitors.Any(o => o.Name == model.Name))
                    {
                        LogManager.GetInstance().LogError($"Subscription '{model.Name}' already exists");
                        continue;
                    }

                    // 创建订阅对象
                    var sub = new Subscription(session.DefaultSubscription)
                    {
                        PublishingInterval = model.SamplingInterval,
                        KeepAliveCount = 10,
                        LifetimeCount = 30,
                        MaxNotificationsPerPublish = 1000,
                        Priority = 100,
                        PublishingEnabled = true
                    };

                    session.AddSubscription(sub);
                    sub.Create();

                    // 创建监视项
                    var item = new MonitoredItem(sub.DefaultItem)
                    {
                        DisplayName = model.Name,
                        StartNodeId = model.NodeId,
                        SamplingInterval = model.SamplingInterval,
                        QueueSize = model.QueueSize,
                        DiscardOldest = true,
                        MonitoringMode = MonitoringMode.Reporting
                    };

                    // 添加通知事件处理
                    item.Notification += OnMonitoredItemNotification;

                    // 添加到订阅中
                    sub.AddItem(item);
                    sub.ApplyChanges();

                    // 保存引用
                    MonitorModel monitor = new MonitorModel(model.Name, sub, item);
                    monitors.Add(monitor);

                    LogManager.GetInstance().LogInfo($"Subscribed to {model.Name} ({model.NodeId})");
                }
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError($"Subscribe error: {ex.Message}");
            }
        }

        /// <summary>
        /// 取消订阅
        /// </summary>
        /// <param name="name">订阅名称</param>
        public void Unsubscribe(params string[] names)
        {
            try
            {
                foreach (var name in names)
                {
                    var monitor = monitors.FirstOrDefault(o => o.Name == name);
                    if (monitor != null)
                    {
                        // 移除通知事件处理
                        monitor.MonitoredItem.Notification -= OnMonitoredItemNotification;

                        // 从订阅中移除
                        monitor.Subscription.RemoveItem(monitor.MonitoredItem);
                        monitor.Subscription.ApplyChanges();

                        // 如果订阅没有其他监视项，则删除订阅
                        if (monitor.Subscription.MonitoredItemCount == 0)
                        {
                            session.RemoveSubscription(monitor.Subscription);
                            monitor.Subscription.Delete(true);
                        }

                        monitors.Remove(monitor);
                        LogManager.GetInstance().LogInfo($"Unsubscribed {name}");
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError($"Unsubscribe error: {ex.Message}");
            }
        }

        /// <summary>
        /// 取消所有订阅
        /// </summary>
        public void UnsubscribeAll()
        {
            try
            {
                Unsubscribe(monitors.Select(o => o.Name).ToArray());
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError($"UnsubscribeAll error: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 监视项通知事件处理
        /// </summary>
        private void OnMonitoredItemNotification(MonitoredItem item, MonitoredItemNotificationEventArgs e)
        {
            try
            {
                foreach (var value in item.DequeueValues())
                {
                    ValueChanged?.Invoke(
                        item.DisplayName,
                        value.Value,
                        value.SourceTimestamp,
                        value.StatusCode);

                    Debug.WriteLine($"{item.DisplayName}: {value.Value}, {value.SourceTimestamp}, {value.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Notification error: {ex.Message}");
            }
        }
    }
    public class MonitorModel
    {
        /// <summary>
        /// 名称，监控对象键
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 订阅对象
        /// </summary>
        public Subscription Subscription { get; set; }
        /// <summary>
        /// 监控对象
        /// </summary>
        public MonitoredItem MonitoredItem { get; set; }

        public MonitorModel(string name, Subscription subscription, MonitoredItem monitoredItem)
        {
            Name = name;
            Subscription = subscription;
            MonitoredItem = monitoredItem;
        }
    }
    public class SubscribeModel
    {
        /// <summary>
        /// 名称，用于订阅取消订阅
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 数据节点
        /// </summary>
        public string NodeId { get; set; }
        /// <summary>
        /// 刷新周期
        /// </summary>
        public int SamplingInterval { get; set; }
        /// <summary>
        /// 队列大小
        /// </summary>
        public uint QueueSize { get; set; }

        public SubscribeModel(string name, string nodeId, int samplingInterval = 100, uint queueSize = 1)
        {
            Name = name;
            NodeId = nodeId;
            SamplingInterval = samplingInterval;
            QueueSize = queueSize;
        }
    }
}
