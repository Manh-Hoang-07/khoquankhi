using MQTTnet;
using MQTTnet.Client.Receiving;
using MQTTnet.Protocol;
using MQTTnet.Server;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using STM_CanhBao.Core;
using STM_CanhBao.Core.Logging;

namespace STM_CanhBao.Integration.Mqtt
{
    public class MqttServer
    {
        /// <summary>
        /// The MQTT server.
        /// </summary>
        private IMqttServer mqttServer;

        private string serverIP = "127.0.0.1";
        public string ServerIP
        {
            get { return serverIP; }
            set { serverIP = value; }
        }

        public int serverPort = 1883;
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

        // constructor
        public MqttServer()
        {
            
        }

        public async void Start()
        {
            if (this.mqttServer != null)
            {
                return;
            }

            var storage = new JsonServerStorage();
            storage.Clear();
            this.mqttServer = new MqttFactory().CreateMqttServer();
            var options = new MqttServerOptions();
            options.DefaultEndpointOptions.Port = serverPort;
            options.Storage = storage;
            options.EnablePersistentSessions = true;
            options.ConnectionValidator = new MqttServerConnectionValidatorDelegate(
                c =>
                {
                    if (c.ClientId.Length < 10)
                    {
                        c.ReasonCode = MqttConnectReasonCode.ClientIdentifierNotValid;
                        return;
                    }

                    if (c.Username != serverUserName)
                    {
                        c.ReasonCode = MqttConnectReasonCode.BadUserNameOrPassword;
                        return;
                    }

                    if (c.Password != serverPassword)
                    {
                        c.ReasonCode = MqttConnectReasonCode.BadUserNameOrPassword;
                        return;
                    }

                    c.ReasonCode = MqttConnectReasonCode.Success;
                });

            // lọc các tin nhắn gửi đến, có thể xử lý hoặc xem xét có publish hay không
            options.ApplicationMessageInterceptor = new MqttServerApplicationMessageInterceptorDelegate(
                c =>
                {
                    //if (c.ApplicationMessage.Topic == "my/custom/topic")
                    //{
                    //    c.ApplicationMessage.Payload = Encoding.UTF8.GetBytes("The server injected payload.");
                    //}

                    //// It is possible to disallow the sending of messages for a certain client id like this:
                    //if (c.ClientId != "Someone")
                    //{
                    //    c.AcceptPublish = false;
                    //    return;
                    //}
                    // It is also possible to read the payload and extend it. For example by adding a timestamp in a JSON document.
                    // This is useful when the IoT device has no own clock and the creation time of the message might be important.
                });

            // cho phép/không cho phép client subscribe
            options.SubscriptionInterceptor = new MqttServerSubscriptionInterceptorDelegate(
                c =>
                {
                    //if (c.ClientId != "theAdmin")
                    //{
                    //    c.AcceptSubscription = false;
                    //}

                    //if (c.TopicFilter.Topic.StartsWith("the/secret/stuff") && c.ClientId != "Imperator")
                    //{
                    //    c.AcceptSubscription = false;
                    //    c.CloseConnection = true;
                    //}
                });

            mqttServer.ApplicationMessageReceivedHandler = new MqttApplicationMessageReceivedHandlerDelegate(this.OnMessageReceived);

            try
            {
                await this.mqttServer.StartAsync(options);
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message, "Error Occurs", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi trong Start", ex);
                await this.mqttServer.StopAsync();
                this.mqttServer = null;
            }
        }

        public async void Stop()
        {
            try
            {
                if (this.mqttServer == null)
                {
                    return;
                }

                await this.mqttServer.StopAsync();
                this.mqttServer = null;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi trong Stop", ex);
            }
        }

        private void OnMessageReceived(MqttApplicationMessageReceivedEventArgs x)
        {
            //var item = $"Timestamp: {DateTime.Now:O} | Topic: {x.ApplicationMessage.Topic} | Payload: {x.ApplicationMessage.ConvertPayloadToString()} | QoS: {x.ApplicationMessage.QualityOfServiceLevel}";
            //this.BeginInvoke((MethodInvoker)delegate { this.TextBoxSubscriber.Text = item + Environment.NewLine + this.TextBoxSubscriber.Text; });
        }
    }

    /// <inheritdoc cref="IMqttServerStorage"/>
    /// <summary>
    /// The JSON server storage.
    /// </summary>
    /// <seealso cref="IMqttServerStorage"/>
    public class JsonServerStorage : IMqttServerStorage
    {
        /// <summary>
        /// The file name.
        /// </summary>
        private readonly string filename = Path.Combine(Directory.GetCurrentDirectory(), "Retained.json");

        /// <summary>
        /// Clears the file.
        /// </summary>
        public void Clear()
        {
            if (File.Exists(this.filename))
            {
                File.Delete(this.filename);
            }
        }

        /// <inheritdoc cref="IMqttServerStorage"/>
        /// <summary>
        /// Loads the retained messages.
        /// </summary>
        /// <returns>A <see cref="IList{T}"/> of <see cref="MqttApplicationMessage"/>.</returns>
        /// <seealso cref="IMqttServerStorage"/>
        public async Task<IList<MqttApplicationMessage>> LoadRetainedMessagesAsync()
        {
            await Task.CompletedTask;

            if (!File.Exists(this.filename))
            {
                return new List<MqttApplicationMessage>();
            }

            try
            {
                //var json = await File.ReadAllTextAsync(this.filename);
                var json = File.ReadAllText(this.filename);
                return JsonConvert.DeserializeObject<List<MqttApplicationMessage>>(json);
            }
            catch
            {
                return new List<MqttApplicationMessage>();
            }
        }

        /// <inheritdoc cref="IMqttServerStorage"/>
        /// <summary>
        /// Saves the retained messages to a file.
        /// </summary>
        /// <param name="messages">The messages.</param>
        /// <returns>A <see cref="Task"/> representing any asynchronous operation.</returns>
        /// <seealso cref="IMqttServerStorage"/>
        public async Task SaveRetainedMessagesAsync(IList<MqttApplicationMessage> messages)
        {
            await Task.CompletedTask;
            var json = JsonConvert.SerializeObject(messages);
            //await File.WriteAllTextAsync(this.filename, json);
            File.WriteAllText(this.filename, json);
        }
    }
}
