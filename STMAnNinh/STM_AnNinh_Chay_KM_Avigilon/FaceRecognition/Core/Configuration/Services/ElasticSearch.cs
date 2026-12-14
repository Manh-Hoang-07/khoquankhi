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

        public async Task Start_Elasticsearch_service_asynAsync()
        {
            await StartServiceAsyn(Elasticsearch_serviceName, Elasticsearch_serviceTimeOut);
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

        private async Task StartServiceAsyn(string serviceName, int timeoutMilliseconds)
        {

            Action myaction = () => {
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
            };
            Task task = new Task(myaction);
            task.Start();

            await task;

            // Làm gì đó sau khi chạy Task ở đây
            Console.WriteLine("Async2: Làm gì đó sau khi task kết thúc");

            // Không cần trả về vì gốc đồng bộ trả về void, đồng bộ sẽ trả về Task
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
