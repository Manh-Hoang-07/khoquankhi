using MQTTnet;
using MQTTnet.Client.Connecting;
using MQTTnet.Client.Disconnecting;
using MQTTnet.Client.Options;
using MQTTnet.Client.Receiving;
using MQTTnet.Extensions.ManagedClient;
using MQTTnet.Formatter;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Integration.Mqtt;

namespace STM_KhaiThac_AnNinh.Integration.Mqtt
{
    public delegate void NewAIEventHandler(object sender, string topic, string eventString);


    public class MqttClient_Subscriber
    {
        public event NewAIEventHandler NewAIEvent = null;

        /// <summary>
        /// The managed subscriber client.
        /// </summary>
        private IManagedMqttClient managedMqttClientSubscriber;

        private string clientID = "";
        public string ClientID
        {
            get { return clientID; }
            set { clientID = value; }
        }

        private string serverIP = "127.0.0.1";
        public string ServerIP
        {
            get { return serverIP; }
            set { serverIP = value; }
        }

        public int serverPort = 10241;
        public int ServerPort
        {
            get { return serverPort; }
            set { serverPort = value; }
        }

        public bool UseTls { get; set; }

        private string serverUserName = "";
        public string ServerUserName
        {
            get { return serverUserName; }
            set { serverUserName = value; }
        }

        private string serverPassword = "";
        public string ServerPassword
        {
            get { return serverPassword; }
            set { serverPassword = value; }
        }

        private string topic = "view100/anpr";
        public string Topic
        {
            get { return topic; }
            set { topic = value; }
        }

        private int qosMode = 0;
        public int QoSMode
        {
            get { return qosMode; }
            set { qosMode = value; }
        }

        // constructor
        public MqttClient_Subscriber()
        {
            
        }

        public MqttClient_Subscriber(string serverIP, int serverPort)
        {
            this.serverIP = serverIP;
            this.serverPort = serverPort;
        }

        // Một đối tượng chỉ giữ một client: Start khi đang chạy thì bỏ qua (trước đây tạo thêm client cùng ClientId, hai client
        // đá nhau liên tục và client mới mất các topic đã đăng ký). Topic được nhớ lại để Start sau Stop tự đăng ký lại.
        readonly object gate = new object();
        readonly HashSet<string> topics = new HashSet<string>();
        bool clientIdTuSinh;

        /// <summary>Đang chạy (đã Start, chưa Stop).</summary>
        public bool IsStarted { get { lock (gate) return managedMqttClientSubscriber != null; } }

        public void Start()
        {
            try
            {
                IManagedMqttClient client;
                List<string> dangKy;
                ManagedMqttClientOptions managedOptions;
                lock (gate)
                {
                    if (managedMqttClientSubscriber != null) return;

                    // ClientId tự sinh thì đổi mỗi lần Start: client cũ đang dừng dở không đá client mới
                    if (string.IsNullOrEmpty(clientID) || clientIdTuSinh)
                    {
                        clientID = "ClientSubscriber_" + EventSubscription.GetSyncID();
                        clientIdTuSinh = true;
                    }

                    var options = new MqttClientOptions
                    {
                        ClientId = clientID,
                        ProtocolVersion = MqttProtocolVersion.V311,
                        ChannelOptions = new MqttClientTcpOptions
                        {
                            Server = serverIP,
                            Port = serverPort,
                            TlsOptions = new MqttClientTlsOptions
                            {
                                UseTls = UseTls,
                                IgnoreCertificateRevocationErrors = true   // mạng nội bộ thường không có CRL; chứng chỉ vẫn phải hợp lệ
                            }
                        },
                        Credentials = string.IsNullOrEmpty(serverUserName) ? null : new MqttClientCredentials
                        {
                            Username = serverUserName,
                            Password = Encoding.UTF8.GetBytes(serverPassword ?? "")
                        },
                        CleanSession = true,
                        KeepAlivePeriod = TimeSpan.FromSeconds(5)
                    };
                    managedOptions = new ManagedMqttClientOptions { ClientOptions = options };

                    client = new MqttFactory().CreateManagedMqttClient();
                    client.ConnectedHandler = new MqttClientConnectedHandlerDelegate(OnSubscriberConnected);
                    client.DisconnectedHandler = new MqttClientDisconnectedHandlerDelegate(OnSubscriberDisconnected);
                    client.ApplicationMessageReceivedHandler = new MqttApplicationMessageReceivedHandlerDelegate(OnSubscriberMessageReceived);
                    managedMqttClientSubscriber = client;
                    dangKy = topics.ToList();
                }

                RunInBackground("Start", async () =>
                {
                    // client "managed" giữ danh sách đăng ký và tự đăng ký lại sau mỗi lần kết nối lại
                    if (dangKy.Count > 0)
                        await client.SubscribeAsync(dangKy.Select(TaoBoLoc).ToArray());
                    await client.StartAsync(managedOptions);
                });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi trong Start", ex);
            }
        }

        public void Stop()
        {
            IManagedMqttClient client;
            lock (gate)
            {
                client = managedMqttClientSubscriber;
                managedMqttClientSubscriber = null;   // gỡ ngay: Start gọi liền sau sẽ tạo client mới, không bị lệnh Stop này xóa mất
            }
            if (client == null) return;

            RunInBackground("Stop", async () =>
            {
                try
                {
                    await client.StopAsync();
                }
                finally
                {
                    client.Dispose();
                }
            });
        }

        /// <summary>Đăng ký topic mặc định (thuộc tính Topic).</summary>
        public void Subscribe()
        {
            Subscribe(topic);
        }

        /// <summary>Đăng ký topic; gọi trước hay sau Start đều được, đăng ký lại một topic không có tác dụng gì thêm.</summary>
        public void Subscribe(string topic)
        {
            if (string.IsNullOrEmpty(topic)) return;
            IManagedMqttClient client;
            lock (gate)
            {
                if (!topics.Add(topic)) return;
                client = managedMqttClientSubscriber;
            }
            if (client != null)
                RunInBackground("Subscribe " + topic, () => client.SubscribeAsync(TaoBoLoc(topic)));
        }

        MqttTopicFilter TaoBoLoc(string t)
        {
            return new MqttTopicFilter
            {
                Topic = t,
                QualityOfServiceLevel = qosMode == 2 ? MQTTnet.Protocol.MqttQualityOfServiceLevel.ExactlyOnce : (qosMode == 1 ? MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce : MQTTnet.Protocol.MqttQualityOfServiceLevel.AtMostOnce)
            };
        }

        // chạy tác vụ MQTT không chờ; lỗi chỉ ghi log (trước đây là async void: lỗi làm sập cả phần mềm)
        void RunInBackground(string viec, Func<Task> tacVu)
        {
            Task.Run(tacVu).ContinueWith(t =>
                AppLog.Add(LogType.Error, LogModule.Mqtt, "MQTT lỗi", t.Exception.GetBaseException(), new { task = viec, server = serverIP, port = serverPort }),
                TaskContinuationOptions.OnlyOnFaulted);
        }

        /// <summary>
        /// Handles the subscriber connected event.
        /// </summary>
        /// <param name="x">The MQTT client connected event args.</param>
        private void OnSubscriberConnected(MqttClientConnectedEventArgs x)
        {
            AppLog.Add(LogType.Info, LogModule.Mqtt, "MQTT subscriber đã kết nối", data: new { serverIP = serverIP, serverPort = serverPort });
        }

        /// <summary>
        /// Handles the subscriber disconnected event.
        /// </summary>
        /// <param name="x">The MQTT client disconnected event args.</param>
        private void OnSubscriberDisconnected(MqttClientDisconnectedEventArgs x)
        {
            AppLog.Add(LogType.Warning, LogModule.Mqtt, "MQTT subscriber mất kết nối", data: new { server = serverIP, port = serverPort, error = x != null && x.Exception != null ? x.Exception.Message : "" });
        }

        /// <summary>
        /// </summary>
        /// <param name="x">The MQTT application message received event args.</param>
        private void OnSubscriberMessageReceived(MqttApplicationMessageReceivedEventArgs x)
        {
            try
            {
                AppLog.Add(LogType.Debug, LogModule.Mqtt, "MQTT nhận topic", data: new { topic = x.ApplicationMessage.Topic });
                string item = x.ApplicationMessage.ConvertPayloadToString();
                string topic = x.ApplicationMessage.Topic;

                NewAIEventHandler handlers = NewAIEvent;
                if (handlers == null) return;
                // từng nơi nhận riêng: một nơi lỗi không làm mất bản tin của các nơi khác
                foreach (NewAIEventHandler h in handlers.GetInvocationList())
                {
                    try { h(this, topic, item); }
                    catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi xử lý bản tin MQTT", ex, new { topic = topic }); }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi trong OnSubscriberMessageReceived", ex);
            }
        }
    }
}
