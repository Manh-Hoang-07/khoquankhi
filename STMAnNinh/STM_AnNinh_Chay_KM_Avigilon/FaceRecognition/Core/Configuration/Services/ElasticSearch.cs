using System;
using System.Threading;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using AForge.Vision.Motion;
using Nest;
using Newtonsoft.Json;
using Pg;
using Serilog;
using SilverSea.IODevice;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Core
{
    public partial class Configuration
    {
        #region ElasticSearch

        private bool isRemoteElasticsearchDown = false;

        /// <summary>
        /// Trạng thái Elasticsearch đang cấu hình: ES trên máy này thì xem Windows service,
        /// ES ở máy khác thì gọi thử địa chỉ. Gọi ở luồng nền vì có thể chờ mạng vài giây.
        /// </summary>
        public string GetElasticsearchStatus()
        {
            return IsLocalElasticsearch()
                ? GetStatus_Elasticsearch_service()
                : PingElasticsearch();
        }

        /// <summary>Như GetElasticsearchStatus, nhưng ES trên máy này chưa chạy thì khởi động service.</summary>
        public string EnsureElasticsearchRunning()
        {
            string status = GetElasticsearchStatus();
            if (status != "Running" && IsLocalElasticsearch())
            {
                Start_Elasticsearch_service();
                status = GetStatus_Elasticsearch_service();
            }
            return status;
        }

        private bool IsLocalElasticsearch()
        {
            try
            {
                Uri uri = new Uri(uriES);
                if (uri.IsLoopback || string.Equals(uri.Host, Environment.MachineName, StringComparison.OrdinalIgnoreCase))
                    return true;

                IPAddress[] localAddresses = Dns.GetHostAddresses(Dns.GetHostName());
                return Dns.GetHostAddresses(uri.DnsSafeHost).Any(address => localAddresses.Contains(address));
            }
            catch (Exception)
            {
                // địa chỉ sai hoặc không phân giải được tên máy: không đụng tới service trên máy này
                return false;
            }
        }

        private string PingElasticsearch()
        {
            string status;
            string error = null;
            try
            {
                var response = clientES.Ping(p => p.RequestConfiguration(r => r.RequestTimeout(TimeSpan.FromSeconds(3))));
                if (response.IsValid)
                    status = "Running";
                else
                {
                    int? httpCode = response.ApiCall?.HttpStatusCode;
                    status = httpCode == 401 || httpCode == 403 ? "Unauthorized" : "Unreachable";
                    error = response.OriginalException?.Message;
                }
            }
            catch (Exception ex)
            {
                status = "Unreachable";
                error = ex.Message;
            }

            // chỉ ghi log lúc mới mất kết nối, không lặp lại ở mỗi lần kiểm tra
            bool isDown = status != "Running";
            if (isDown && !isRemoteElasticsearchDown)
                AppLog.Add(LogType.Error, LogModule.App, "Không kết nối được Elasticsearch", data: new { uri = uriES, status, error });
            isRemoteElasticsearchDown = isDown;
            return status;
        }

        public void Start_Elasticsearch_service()
        {
            StartService(Elasticsearch_serviceName, Elasticsearch_serviceTimeOut);
        }

        public void Stop_Elasticsearch_service()
        {
            StopService(Elasticsearch_serviceName, Elasticsearch_serviceTimeOut);
        }

        public void Restart_Elasticsearch_service()
        {
            RestartService(Elasticsearch_serviceName, Elasticsearch_serviceTimeOut);
        }

        public bool IsIntalled_Elasticsearch_service()
        {
            return IsServiceInstalled(Elasticsearch_serviceName);
        }

        public string GetStatus_Elasticsearch_service()
        {
           return GetServiceStatus(Elasticsearch_serviceName);
        }

        //start service
        private void StartService(string serviceName, int timeoutMilliseconds)
        {
            try
            {
                ServiceController service = new ServiceController(serviceName);
                if (service.Status == ServiceControllerStatus.Stopped)
                {
                    TimeSpan timeout = TimeSpan.FromMilliseconds(timeoutMilliseconds);
                    service.Start();
                    service.WaitForStatus(ServiceControllerStatus.Running, timeout);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi khởi động service", ex, new { service = serviceName });
            }
        }
        
        //stop service
        private void StopService(string serviceName, int timeoutMilliseconds)
        {
            try
            {
                ServiceController service = new ServiceController(serviceName);
                if (service.Status == ServiceControllerStatus.Running)
                {
                    TimeSpan timeout = TimeSpan.FromMilliseconds(timeoutMilliseconds);

                    service.Stop();
                    service.WaitForStatus(ServiceControllerStatus.Stopped, timeout);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while stop service [" + serviceName + "]" + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi dừng service", ex, new { service = serviceName });
            }
        }
        
        //restart service
        private void RestartService(string serviceName, int timeoutMilliseconds)
        {
            try
            {
                ServiceController service = new ServiceController(serviceName);

                int millisec1 = Environment.TickCount;
                TimeSpan timeout = TimeSpan.FromMilliseconds(timeoutMilliseconds);

                if (service.Status != ServiceControllerStatus.Stopped)
                {
                    service.Stop();
                    service.WaitForStatus(ServiceControllerStatus.Stopped, timeout);
                }

                // count the rest of the timeout
                int millisec2 = Environment.TickCount;
                timeout = TimeSpan.FromMilliseconds(timeoutMilliseconds - (millisec2 - millisec1));

                service.Start();
                service.WaitForStatus(ServiceControllerStatus.Running, timeout);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while restart service [" + serviceName + "]" + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi khởi động lại service", ex, new { service = serviceName }); 
            }
        }
        
        //kiểm tra service đã được cài đặt hay chưa
        private bool IsServiceInstalled(string serviceName)
        {
            ServiceController[] services = ServiceController.GetServices();
            foreach (ServiceController service in services)
                if (service.ServiceName == serviceName) return true;
            return false;
        }

        //kiểm tra trạng thái của service
        private string GetServiceStatus(string serviceName)
        {
            try
            {
                ServiceController sc = new ServiceController(serviceName);

                switch (sc.Status)
                {
                    case ServiceControllerStatus.Running:
                        return "Running";
                    case ServiceControllerStatus.Stopped:
                        return "Stopped";
                    case ServiceControllerStatus.Paused:
                        return "Paused";
                    case ServiceControllerStatus.StopPending:
                        return "Stopping";
                    case ServiceControllerStatus.StartPending:
                        return "Starting";
                    default:
                        return "Status Changing";
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi lấy trạng thái service", ex, new { service = serviceName });
            }

            return "Get Status Fail";
        }

        #endregion
    }
}
