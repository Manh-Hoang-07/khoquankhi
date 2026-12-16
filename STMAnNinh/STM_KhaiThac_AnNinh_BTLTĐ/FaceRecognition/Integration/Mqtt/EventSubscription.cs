using Newtonsoft.Json;
using Pg;
using System.ServiceProcess;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using SilverSea.AccessControl;
using System.Drawing.Drawing2D;
using System.Security.Cryptography;
using Serilog;
using Nest;
using System.Collections;
using Renci.SshNet;
using System.Security.Policy;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Integration.Mqtt;
using RestSharp;
using STM_KhaiThac_AnNinh.Core.Live;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Stores;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Data.Connection;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Models.Users;

namespace STM_KhaiThac_AnNinh.Integration.Mqtt
{
    public static class EventSubscription
    {
        public static void StartMQTT_Subcriber()
        {
            try
            {
                StopMQTT_Subcriber();
                MqttEndpoint mqtt = ConnectionStore.LoadMqtt(AppState.configs.thongTinMQTTServer.serverIP, AppState.configs.thongTinMQTTServer.serverPort);
                if (mqtt == null || string.IsNullOrWhiteSpace(mqtt.Host))
                {
                    AppLog.Add(LogType.Warning, LogModule.App, "Chưa nhập máy chủ MQTT trong Cấu hình CSDL, không nhận sự kiện thời gian thực");
                    return;
                }
                AppLog.Add(LogType.Info, LogModule.App, "start MQTT", data: new { serverIP = mqtt.Host });
                Apply(AppState.configs.mqtt_Subscriber, mqtt);
                AppState.configs.mqtt_Subscriber.NewAIEvent += Mqtt_Subscriber_NewAIEvent;
                AppState.configs.mqtt_Subscriber.Start();

                AppState.configs.mqtt_Subscriber.Subscribe(LiveEventHub.TopicPlate);
                AppState.configs.mqtt_Subscriber.Subscribe(LiveEventHub.TopicSecurity);
                AppState.configs.mqtt_Subscriber.Subscribe(LiveEventHub.TopicFace);
                AppState.configs.mqtt_Subscriber.Subscribe(LiveEventHub.TopicCamera);

                // kênh trạng thái thiết bị: màn Trạng thái thiết bị tự Start khi mở; đang chạy thì chạy lại theo máy chủ mới
                MqttClient_Subscriber device = AppState.configs.mqtt_Subscriber_Device;
                bool deviceDangChay = device.IsStarted;
                if (deviceDangChay) device.Stop();
                Apply(device, mqtt);
                if (deviceDangChay) device.Start();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong StartMQTT_Subcriber", ex);
            }

        }
        static void Apply(MqttClient_Subscriber client, MqttEndpoint mqtt)
        {
            client.ServerIP = mqtt.Host;
            client.serverPort = mqtt.Port;
            client.ServerUserName = mqtt.Username;
            client.ServerPassword = ConnectionSecret.Unprotect(mqtt.Password);
            client.UseTls = mqtt.UseTls;
        }

        public static void StopMQTT_Subcriber()
        {
            AppState.configs.mqtt_Subscriber.NewAIEvent -= Mqtt_Subscriber_NewAIEvent;
            AppState.configs.mqtt_Subscriber.Stop();
        }

        private static void Mqtt_Subscriber_NewAIEvent(object sender, string topic, string data)
        {
            try
            {
                // mỗi màn cảnh báo trực tiếp có hàng đợi và bộ lọc riêng (LiveEventHub)
                LiveEventHub.Publish(topic, data);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong Mqtt_Subscriber_NewAIEvent", ex);
            }
        }
        public static string GetSyncID()
        {
            string syncID = System.Guid.NewGuid().ToString();
            if (string.IsNullOrEmpty(syncID))
                syncID = DateTime.Now.Ticks.ToString();

            return syncID;
        }

        public static Int64 CountBienSoTucThoi = 0;
        public static List<ObjectResponseLuuLuongSearch> listLuuLuongTucThois = new List<ObjectResponseLuuLuongSearch>();
    }
}
