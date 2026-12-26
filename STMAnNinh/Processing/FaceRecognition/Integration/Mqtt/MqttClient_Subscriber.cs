using MQTTnet;
using MQTTnet.Client.Connecting;
using MQTTnet.Client.Disconnecting;
using MQTTnet.Client.Options;
using MQTTnet.Client.Receiving;
using MQTTnet.Extensions.ManagedClient;
using MQTTnet.Formatter;
using Newtonsoft.Json;
using STM_AnNinh;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Integration.Mqtt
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

        public async void Start()
        {
            try
            {
                if (string.IsNullOrEmpty(clientID))
                {
                    clientID = "ClientSubscriber_" + ImageService.GetSyncID();
                }

                var mqttFactory = new MqttFactory();

                var tlsOptions = new MqttClientTlsOptions
                {
                    UseTls = UseTls,
                    IgnoreCertificateRevocationErrors = true   // mạng nội bộ thường không có CRL; chứng chỉ vẫn phải hợp lệ
                };

                var options = new MqttClientOptions
                {
                    ClientId = clientID,
                    ProtocolVersion = MqttProtocolVersion.V311,
                    ChannelOptions = new MqttClientTcpOptions
                    {
                        Server = serverIP,
                        Port = serverPort,
                        TlsOptions = tlsOptions
                    }
                };

                if (options.ChannelOptions == null)
                {
                    throw new InvalidOperationException();
                }

                if (!string.IsNullOrEmpty(serverUserName))
                    options.Credentials = new MqttClientCredentials
                {
                    Username = serverUserName,
                    Password = Encoding.UTF8.GetBytes(serverPassword ?? "")
                };

                options.CleanSession = true;
                options.KeepAlivePeriod = TimeSpan.FromSeconds(5);

                this.managedMqttClientSubscriber = mqttFactory.CreateManagedMqttClient();
                this.managedMqttClientSubscriber.ConnectedHandler = new MqttClientConnectedHandlerDelegate(OnSubscriberConnected);
                this.managedMqttClientSubscriber.DisconnectedHandler = new MqttClientDisconnectedHandlerDelegate(OnSubscriberDisconnected);
                this.managedMqttClientSubscriber.ApplicationMessageReceivedHandler = new MqttApplicationMessageReceivedHandlerDelegate(this.OnSubscriberMessageReceived);

                await this.managedMqttClientSubscriber.StartAsync(
                    new ManagedMqttClientOptions
                    {
                        ClientOptions = options
                    });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi trong Start", ex);
            }
        }

        public async void Stop()
        {
            try
            {
                if (this.managedMqttClientSubscriber == null)
                {
                    return;
                }

                await this.managedMqttClientSubscriber.StopAsync();
                this.managedMqttClientSubscriber = null;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi trong Stop", ex);
            }
        }

        public async void Subscribe()
        {
            var topicFilter = new MqttTopicFilter
            {
                Topic = topic,
                QualityOfServiceLevel = qosMode == 2 ? MQTTnet.Protocol.MqttQualityOfServiceLevel.ExactlyOnce : (qosMode == 1 ? MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce : MQTTnet.Protocol.MqttQualityOfServiceLevel.AtMostOnce)
            };
            await this.managedMqttClientSubscriber.SubscribeAsync(topicFilter);
        }
        public async void Subscribe(string topic)
        {
            var topicFilter = new MqttTopicFilter
            {
                Topic = topic,
                QualityOfServiceLevel = qosMode == 2 ? MQTTnet.Protocol.MqttQualityOfServiceLevel.ExactlyOnce : (qosMode == 1 ? MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce : MQTTnet.Protocol.MqttQualityOfServiceLevel.AtMostOnce)
            };
            await this.managedMqttClientSubscriber.SubscribeAsync(topicFilter);
        }

        /// <summary>
        /// Handles the subscriber connected event.
        /// </summary>
        /// <param name="x">The MQTT client connected event args.</param>
        private void OnSubscriberConnected(MqttClientConnectedEventArgs x)
        {
        }

        /// <summary>
        /// Handles the subscriber disconnected event.
        /// </summary>
        /// <param name="x">The MQTT client disconnected event args.</param>
        private void OnSubscriberDisconnected(MqttClientDisconnectedEventArgs x)
        {
        }

        /// <summary>
        /// Handles the received subscriber message event.
        /// </summary>
        /// <param name="x">The MQTT application message received event args.</param>
        private void OnSubscriberMessageReceived(MqttApplicationMessageReceivedEventArgs x)
        {
            string item = x.ApplicationMessage.ConvertPayloadToString();
            string topic = x.ApplicationMessage.Topic;

            if (NewAIEvent != null)
                NewAIEvent(this, topic, item);

            ////AppState.configs.mqtt_Subscriber.Subscribe("DenXanhDo");
            ////AppState.configs.mqtt_Subscriber.Subscribe("DuongCam");
            ////AppState.configs.mqtt_Subscriber.Subscribe("SaiLan");
            ////AppState.configs.mqtt_Subscriber.Subscribe("NguocChieu");
            ////AppState.configs.mqtt_Subscriber.Subscribe("DungDo");
            ////AppState.configs.mqtt_Subscriber.Subscribe("MuBaoHiem");
            ////AppState.configs.mqtt_Subscriber.Subscribe("QuaSoNguoi");
            ////AppState.configs.mqtt_Subscriber.Subscribe("DeVach");
        }
    }
}
