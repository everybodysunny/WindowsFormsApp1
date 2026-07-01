using System;
using System.Collections.Concurrent;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Client.Options;
using MQTTnet.Client.Connecting;
using MQTTnet.Client.Disconnecting;
using Newtonsoft.Json;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// MQTT 客户端服务 - 用于向服务器发送游隙数据 (MQTTnet 4.x)
    /// </summary>
    public class MqttClientService : IDisposable
    {
        private IMqttClient? _mqttClient;
        private readonly MqttFactory _factory;
        private readonly ConcurrentQueue<ClearanceUploadRequest> _offlineQueue;
        private readonly object _lockObj = new object();
        private CancellationTokenSource? _reconnectCts;
        private bool _isDisposed;
        
        // MQTT Topics
        public const string TopicClearanceUpload = "factory/clearance/upload";
        public const string TopicClearanceResponse = "factory/clearance/response";

        // 配置
        public string ServerAddress { get; set; } = "127.0.0.1";
        public int ServerPort { get; set; } = 1883;
        public string ClientId { get; set; } = $"ClearanceClient_{Environment.MachineName}";
        public string? Username { get; set; }
        public string? Password { get; set; }
        
        // 状态
        public bool IsConnected => _mqttClient?.IsConnected ?? false;

        // 事件
        public event EventHandler<bool>? ConnectionStateChanged;
        public event EventHandler<MqttResponse>? ResponseReceived;
        public event EventHandler<string>? LogMessage;

        public MqttClientService()
        {
            _factory = new MqttFactory();
            _offlineQueue = new ConcurrentQueue<ClearanceUploadRequest>();
        }

        /// <summary>
        /// 连接 MQTT 服务器
        /// </summary>
        public async Task<bool> ConnectAsync()
        {
            try
            {
                if (_mqttClient?.IsConnected == true)
                {
                    Log("已连接到 MQTT 服务器");
                    return true;
                }

                Log($"正在连接到 {ServerAddress}:{ServerPort}...");

                _mqttClient = _factory.CreateMqttClient();

                // 连接选项
                var optionsBuilder = new MqttClientOptionsBuilder()
                    .WithTcpServer(ServerAddress, ServerPort)
                    .WithClientId(ClientId)
                    .WithCleanSession(true)
                    .WithTimeout(TimeSpan.FromSeconds(10));

                // 添加认证（如果有）
                if (!string.IsNullOrEmpty(Username))
                {
                    optionsBuilder.WithCredentials(Username, Password ?? "");
                }

                var options = optionsBuilder.Build();

                // 连接事件
                _mqttClient.DisconnectedCallbackAsync += OnDisconnectedAsync;
                _mqttClient.ApplicationMessageReceivedHandler = new MqttClientApplicationMessageReceivedHandlerDelegate(OnMessageReceived);

                var result = await _mqttClient.ConnectAsync(options, CancellationToken.None);

                if (result.ResultCode == MqttClientConnectResultCode.Success)
                {
                    Log("MQTT 连接成功");
                    ConnectionStateChanged?.Invoke(this, true);

                    // 订阅响应主题
                    await SubscribeAsync(TopicClearanceResponse);

                    // 发送离线队列中的消息
                    await SendOfflineQueueAsync();

                    return true;
                }
                else
                {
                    Log($"MQTT 连接失败: {result.ResultCode}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log($"MQTT 连接异常: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 订阅主题
        /// </summary>
        public async Task SubscribeAsync(string topic)
        {
            if (_mqttClient?.IsConnected != true)
            {
                Log("未连接，无法订阅");
                return;
            }

            try
            {
                var options = new MqttTopicFilterBuilder()
                    .WithTopic(topic)
                    .Build();

                await _mqttClient.SubscribeAsync(options, CancellationToken.None);
                Log($"已订阅主题: {topic}");
            }
            catch (Exception ex)
            {
                Log($"订阅失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 发布游隙数据
        /// </summary>
        public async Task<bool> PublishClearanceAsync(ClearanceUploadRequest request)
        {
            // 生成追踪ID
            request.TraceId = Guid.NewGuid().ToString("N")[..12];
            request.ClientId = ClientId;
            request.RecordTime = DateTime.Now;

            var payload = JsonConvert.SerializeObject(request);
            return await PublishAsync(TopicClearanceUpload, payload);
        }

        /// <summary>
        /// 发布消息
        /// </summary>
        public async Task<bool> PublishAsync(string topic, string payload)
        {
            try
            {
                if (_mqttClient?.IsConnected != true)
                {
                    Log("未连接，无法发送");
                    return false;
                }

                var message = new MqttApplicationMessageBuilder()
                    .WithTopic(topic)
                    .WithPayload(payload)
                    .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce)
                    .Build();

                var result = await _mqttClient.PublishAsync(message, CancellationToken.None);
                
                Log($"已发送: {topic} (TraceId: {ExtractTraceId(payload)})");
                return result.ReasonCode == MQTTnet.Client.Publishing.MqttClientPublishReasonCode.Success;
            }
            catch (Exception ex)
            {
                Log($"发送失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 添加消息到离线队列
        /// </summary>
        public void EnqueueOfflineMessage(ClearanceUploadRequest request)
        {
            _offlineQueue.Enqueue(request);
            Log($"消息已加入离线队列，当前队列: {_offlineQueue.Count}");
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        public async Task DisconnectAsync()
        {
            try
            {
                _reconnectCts?.Cancel();
                
                if (_mqttClient?.IsConnected == true)
                {
                    await _mqttClient.DisconnectAsync();
                    Log("已断开 MQTT 连接");
                }
                
                ConnectionStateChanged?.Invoke(this, false);
            }
            catch (Exception ex)
            {
                Log($"断开连接异常: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取离线队列数量
        /// </summary>
        public int GetOfflineQueueCount() => _offlineQueue.Count;

        private Task OnDisconnectedAsync(MqttClientDisconnectedEventArgs e)
        {
            Log($"MQTT 连接断开: {e.Reason}");
            ConnectionStateChanged?.Invoke(this, false);
            
            // 自动重连
            StartReconnectTimer();
            
            return Task.CompletedTask;
        }

        private void OnMessageReceived(MqttClientApplicationMessageReceivedEventArgs e)
        {
            try
            {
                var payload = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
                var response = JsonConvert.DeserializeObject<MqttResponse>(payload);
                
                if (response != null)
                {
                    Log($"收到响应: {response.ProductSN} - {response.Message}");
                    ResponseReceived?.Invoke(this, response);
                }
            }
            catch (Exception ex)
            {
                Log($"解析响应失败: {ex.Message}");
            }
        }

        private void StartReconnectTimer()
        {
            lock (_lockObj)
            {
                _reconnectCts?.Cancel();
                _reconnectCts = new CancellationTokenSource();
            }

            Task.Run(async () =>
            {
                while (!_reconnectCts.Token.IsCancellationRequested)
                {
                    try
                    {
                        await Task.Delay(5000, _reconnectCts.Token);
                    }
                    catch (TaskCanceledException)
                    {
                        break;
                    }
                    
                    if (_reconnectCts.Token.IsCancellationRequested)
                        break;
                    
                    if (_mqttClient?.IsConnected != true)
                    {
                        Log("尝试重新连接...");
                        await ConnectAsync();
                    }
                    else
                    {
                        break;
                    }
                }
            });
        }

        private async Task SendOfflineQueueAsync()
        {
            while (_offlineQueue.TryDequeue(out var request))
            {
                await PublishClearanceAsync(request);
                await Task.Delay(100); // 避免发送过快
            }
        }

        private string ExtractTraceId(string payload)
        {
            try
            {
                var obj = JsonConvert.DeserializeObject<dynamic>(payload);
                return obj?.TraceId ?? "unknown";
            }
            catch
            {
                return "unknown";
            }
        }

        private void Log(string message)
        {
            LogMessage?.Invoke(this, $"[MQTT] {message}");
        }

        public void Dispose()
        {
            _isDisposed = true;
            _reconnectCts?.Cancel();
            _mqttClient?.Dispose();
        }
    }
}
