using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MQTTnet;
using MQTTnet.Client.Connecting;
using MQTTnet.Client.Disconnecting;
using MQTTnet.Client.Options;
using MQTTnet.Extensions.ManagedClient;
using MQTTnet.Formatter;
using MQTTnet.Protocol;
using STM_CanhBao.Core;
using STM_CanhBao.Core.Common;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Integration.Mqtt;

namespace STM_CanhBao.Integration.Mqtt
{
    public class MqttClient_Publisher
    {
        /// <summary>
        /// The managed publisher client.
        /// </summary>
        private IManagedMqttClient managedMqttClientPublisher;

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
        public MqttClient_Publisher()
        {
            
        }

        public MqttClient_Publisher(string serverIP, int serverPort)
        {
            this.serverIP = serverIP;
            this.serverPort = serverPort;
        }

        public async void Start()
        {
            if (string.IsNullOrEmpty(clientID))
            {
                clientID = "ClientPublisher_" + MqttClientId.GetSyncID();
            }

            try
            {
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
                this.managedMqttClientPublisher = mqttFactory.CreateManagedMqttClient();
                this.managedMqttClientPublisher.UseApplicationMessageReceivedHandler(this.HandleReceivedApplicationMessage);
                this.managedMqttClientPublisher.ConnectedHandler = new MqttClientConnectedHandlerDelegate(OnPublisherConnected);
                this.managedMqttClientPublisher.DisconnectedHandler = new MqttClientDisconnectedHandlerDelegate(OnPublisherDisconnected);

                await this.managedMqttClientPublisher.StartAsync(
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
                if (this.managedMqttClientPublisher == null)
                {
                    return;
                }

                await this.managedMqttClientPublisher.StopAsync();
                this.managedMqttClientPublisher = null;
            }
            catch (Exception ex)
            {
                //AppState.configs.ErrorLog(ex.ToString());
                AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi trong Stop", ex);
            }
        }

        public async void Publish(string data)
        {
            try
            {
                if (!string.IsNullOrEmpty(data))
                {
                    var payload = Encoding.UTF8.GetBytes(data);
                    //var message = new MqttApplicationMessageBuilder().WithTopic("view100/anpr").WithPayload(payload).WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce).WithRetainFlag().Build();
                    var message = new MqttApplicationMessageBuilder()
                        .WithTopic(topic)
                        .WithPayload(payload)
                        .WithQualityOfServiceLevel(qosMode == 2 ? MqttQualityOfServiceLevel.ExactlyOnce : (qosMode == 1 ? MqttQualityOfServiceLevel.AtLeastOnce : MqttQualityOfServiceLevel.AtMostOnce))
                        //.WithRetainFlag() // 
                        .Build();

                    // QoS - Quality of Service
                    //Khái niệm này ra đời do nhu cầu đảm bảo sự chắc chắn trong việc gửi - nhận message giữa client và broker
                    //MQTT hỗ trợ 3 mức QoS
                    //QoS - 0 là mức đảm bảo thấp nhất, tất cả các message có QoS 0 sau khi được gửi đi bởi publisher sẽ không được kiểm tra xem đã đến broker hay chưa(fire -and - forget)
                    //QoS - 1: message được đảm bảo rằng đã đến nơi nhận ít nhất 1 lần(tức là sự trùng lặp vẫn có thể xảy ra)
                    //QoS - 2: đây là mức đảm bảo cao nhất, broker sẽ đảm bảo các message có QoS-2 sẽ đến nơi nhận chỉ 1 lần duy nhất, không trùng lặp, không thất lạc.Tất nhiên việc xác nhận với QoS - 2 sẽ tốn băng thông hơn 2 cách còn lại.
                    //Retain
                    //Retain là một cờ(flag) được gắn cho một message của giao thức MQTT.
                    //Retain chỉ nhận giá trị 0 hoặc 1(tương ứng 2 giá trị logic false hoặc true).
                    //Nếu retain = 1, broker sẽ lưu lại message cuối cùng của 1 topic kèm theo mức QoS tương ứng.
                    //Khi client bắt đầu subscribe topic có message được lưu lại đó, client ngay lập tức nhận được message.

                    if (this.managedMqttClientPublisher != null)
                    {
                        this.managedMqttClientPublisher.PublishAsync(message);
                    }
                }
            }
            catch (Exception ex)
            {
                //AppState.configs.ErrorLog(ex.ToString());
                AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi trong Publish", ex);
            }
        }
        public async void Publish(string data, string topic)
        {
            try
            {
                if (!string.IsNullOrEmpty(data))
                {
                    var payload = Encoding.UTF8.GetBytes(data);
                    //var message = new MqttApplicationMessageBuilder().WithTopic("view100/anpr").WithPayload(payload).WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce).WithRetainFlag().Build();
                    var message = new MqttApplicationMessageBuilder()
                        .WithTopic(topic)
                        .WithPayload(payload)
                        .WithQualityOfServiceLevel(qosMode == 2 ? MqttQualityOfServiceLevel.ExactlyOnce : (qosMode == 1 ? MqttQualityOfServiceLevel.AtLeastOnce : MqttQualityOfServiceLevel.AtMostOnce))
                        //.WithRetainFlag() // 
                        .Build();

                    // QoS - Quality of Service
                    //Khái niệm này ra đời do nhu cầu đảm bảo sự chắc chắn trong việc gửi - nhận message giữa client và broker
                    //MQTT hỗ trợ 3 mức QoS
                    //QoS - 0 là mức đảm bảo thấp nhất, tất cả các message có QoS 0 sau khi được gửi đi bởi publisher sẽ không được kiểm tra xem đã đến broker hay chưa(fire -and - forget)
                    //QoS - 1: message được đảm bảo rằng đã đến nơi nhận ít nhất 1 lần(tức là sự trùng lặp vẫn có thể xảy ra)
                    //QoS - 2: đây là mức đảm bảo cao nhất, broker sẽ đảm bảo các message có QoS-2 sẽ đến nơi nhận chỉ 1 lần duy nhất, không trùng lặp, không thất lạc.Tất nhiên việc xác nhận với QoS - 2 sẽ tốn băng thông hơn 2 cách còn lại.
                    //Retain
                    //Retain là một cờ(flag) được gắn cho một message của giao thức MQTT.
                    //Retain chỉ nhận giá trị 0 hoặc 1(tương ứng 2 giá trị logic false hoặc true).
                    //Nếu retain = 1, broker sẽ lưu lại message cuối cùng của 1 topic kèm theo mức QoS tương ứng.
                    //Khi client bắt đầu subscribe topic có message được lưu lại đó, client ngay lập tức nhận được message.

                    if (this.managedMqttClientPublisher != null)
                    {
                        this.managedMqttClientPublisher.PublishAsync(message);
                    }
                }
            }
            catch (Exception ex)
            {
                //AppState.configs.ErrorLog(ex.ToString());
                AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi trong Publish", ex);
            }
        }

        /// <summary>
        /// Handles the publisher connected event.
        /// </summary>
        /// <param name="x">The MQTT client connected event args.</param>
        private void OnPublisherConnected(MqttClientConnectedEventArgs x)
        {
            //MessageBox.Show("Publisher Connected", "ConnectHandler", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //this.BeginInvoke((MethodInvoker)delegate { label1.Text = "Publisher Connected"; });
        }

        /// <summary>
        /// Handles the publisher disconnected event.
        /// </summary>
        /// <param name="x">The MQTT client disconnected event args.</param>
        private void OnPublisherDisconnected(MqttClientDisconnectedEventArgs x)
        {
            //MessageBox.Show("Publisher Disconnected", "ConnectHandler", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //this.BeginInvoke((MethodInvoker)delegate { label1.Text = "Publisher Disconnected"; });
        }

        /// <summary>
        /// Handles the received application message event.
        /// </summary>
        /// <param name="x">The MQTT application message received event args.</param>
        private void HandleReceivedApplicationMessage(MqttApplicationMessageReceivedEventArgs x)
        {
            //var item = $"Timestamp: {DateTime.Now:O} | Topic: {x.ApplicationMessage.Topic} | Payload: {x.ApplicationMessage.ConvertPayloadToString()} | QoS: {x.ApplicationMessage.QualityOfServiceLevel}";
            //this.BeginInvoke((MethodInvoker)delegate { this.TextBoxSubscriber.Text = item + Environment.NewLine + this.TextBoxSubscriber.Text; });
        }
    }
}
