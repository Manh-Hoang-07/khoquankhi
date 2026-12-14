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
using STM_CanhBao.Core;
using STM_CanhBao.Core.Common;
using STM_CanhBao.Core.Logging;

namespace STM_CanhBao.Integration.Mqtt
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

        private string serverUserName = "username";
        public string ServerUserName
        {
            get { return serverUserName; }
            set { serverUserName = value; }
        }

        private string serverPassword = "password";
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
                    clientID = "ClientSubscriber_" + AppState.configs.GetSyncID();
                }

                var mqttFactory = new MqttFactory();

                var tlsOptions = new MqttClientTlsOptions
                {
                    UseTls = false,
                    IgnoreCertificateChainErrors = true,
                    IgnoreCertificateRevocationErrors = true,
                    AllowUntrustedCertificates = true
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

                options.Credentials = new MqttClientCredentials
                {
                    Username = serverUserName,
                    Password = Encoding.UTF8.GetBytes(serverPassword)
                };

                options.CleanSession = true;
                options.KeepAlivePeriod = TimeSpan.FromSeconds(5);

                managedMqttClientSubscriber = mqttFactory.CreateManagedMqttClient();
                managedMqttClientSubscriber.ConnectedHandler = new MqttClientConnectedHandlerDelegate(OnSubscriberConnected);
                managedMqttClientSubscriber.DisconnectedHandler = new MqttClientDisconnectedHandlerDelegate(OnSubscriberDisconnected);
                managedMqttClientSubscriber.ApplicationMessageReceivedHandler = new MqttApplicationMessageReceivedHandlerDelegate(OnSubscriberMessageReceived);

                await managedMqttClientSubscriber.StartAsync(
                    new ManagedMqttClientOptions
                    {
                        ClientOptions = options
                    });
            }
            catch (Exception ex)
            {
                //AppState.configs.ErrorLog(ex.ToString());
                AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi trong Start", ex);
            }
        }

        public async void Stop()
        {
            try
            {
                if (managedMqttClientSubscriber == null)
                {
                    return;
                }

                await managedMqttClientSubscriber.StopAsync();
                managedMqttClientSubscriber = null;
            }
            catch (Exception ex)
            {
                //   AppState.configs.ErrorLog(ex.ToString());
                AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi trong Stop", ex);
            }
        }

        public async void Subscribe()
        {
            var topicFilter = new MqttTopicFilter
            {
                Topic = topic,
                QualityOfServiceLevel = qosMode == 2 ? MQTTnet.Protocol.MqttQualityOfServiceLevel.ExactlyOnce : qosMode == 1 ? MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce : MQTTnet.Protocol.MqttQualityOfServiceLevel.AtMostOnce
            };
            await managedMqttClientSubscriber.SubscribeAsync(topicFilter);
        }
        public async void Subscribe(string topic)
        {
            var topicFilter = new MqttTopicFilter
            {
                Topic = topic,
                QualityOfServiceLevel = qosMode == 2 ? MQTTnet.Protocol.MqttQualityOfServiceLevel.ExactlyOnce : qosMode == 1 ? MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce : MQTTnet.Protocol.MqttQualityOfServiceLevel.AtMostOnce
            };
            await managedMqttClientSubscriber.SubscribeAsync(topicFilter);
        }

        /// <summary>
        /// Handles the subscriber connected event.
        /// </summary>
        /// <param name="x">The MQTT client connected event args.</param>
        private void OnSubscriberConnected(MqttClientConnectedEventArgs x)
        {
            //MessageBox.Show("Subscriber Connected", "ConnectHandler", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //this.BeginInvoke((MethodInvoker)delegate { label1.Text = "Subscriber Connected"; });
        }

        /// <summary>
        /// Handles the subscriber disconnected event.
        /// </summary>
        /// <param name="x">The MQTT client disconnected event args.</param>
        private void OnSubscriberDisconnected(MqttClientDisconnectedEventArgs x)
        {
            //MessageBox.Show("Subscriber Disconnected", "ConnectHandler", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //this.BeginInvoke((MethodInvoker)delegate {
            //    label1.Text = "Subscriber Connected";
            //});
        }

        /// <summary>
        /// Handles the received subscriber message event.
        /// </summary>
        /// <param name="x">The MQTT application message received event args.</param>
        private void OnSubscriberMessageReceived(MqttApplicationMessageReceivedEventArgs x)
        {
            //var item = $"Timestamp: {DateTime.Now:O} | Topic: {x.ApplicationMessage.Topic} | Payload: {x.ApplicationMessage.ConvertPayloadToString()} | QoS: {x.ApplicationMessage.QualityOfServiceLevel}";
            //this.BeginInvoke((MethodInvoker)delegate { this.TextBoxSubscriber.Text = item + Environment.NewLine + this.TextBoxSubscriber.Text; });
            string item = x.ApplicationMessage.ConvertPayloadToString();
            string topic = x.ApplicationMessage.Topic;

            if (NewAIEvent != null)
                NewAIEvent(this, topic, item);

            //AppState.configs.mqtt_Subscriber.Subscribe("BienSo");
            //AppState.configs.mqtt_Subscriber.Subscribe("BienSoCanhBao");
            //AppState.configs.mqtt_Subscriber.Subscribe("KhuonMat");
            //AppState.configs.mqtt_Subscriber.Subscribe("KhuonMatCanhBao");
            //AppState.configs.mqtt_Subscriber.Subscribe("DanhNhau");
            //AppState.configs.mqtt_Subscriber.Subscribe("DamDong");
            //AppState.configs.mqtt_Subscriber.Subscribe("VuKhi");
            //AppState.configs.mqtt_Subscriber.Subscribe("Nga");
            //AppState.configs.mqtt_Subscriber.Subscribe("KhoiChay");
            //AppState.configs.mqtt_Subscriber.Subscribe("CamChe");
            //AppState.configs.mqtt_Subscriber.Subscribe("TaiNan");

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
