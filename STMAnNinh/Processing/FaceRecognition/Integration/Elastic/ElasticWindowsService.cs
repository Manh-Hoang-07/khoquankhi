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
using Pg;
using Serilog;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Data.Connection;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Models.Settings;

namespace STM_AnNinh.Integration.Elastic
{
    public static class ElasticWindowsService
    {
        // ElasticSearch service
        private static readonly string Elasticsearch_serviceName = "elasticsearch-service-x64";
        private static readonly int Elasticsearch_serviceTimeOut = 5000;

        #region ElasticSearch

        private static bool isRemoteElasticsearchDown = false;

        /// <summary>
        /// Tráº¡ng thÃ¡i Elasticsearch Ä‘ang cáº¥u hÃ¬nh: ES trÃªn mÃ¡y nÃ y thÃ¬ xem Windows service,
        /// ES á»Ÿ mÃ¡y khÃ¡c thÃ¬ gá»i thá»­ Ä‘á»‹a chá»‰. Gá»i á»Ÿ luá»“ng ná»n vÃ¬ cÃ³ thá»ƒ chá» máº¡ng vÃ i giÃ¢y.
        /// </summary>
        public static string GetElasticsearchStatus()
        {
            return IsLocalElasticsearch()
                ? GetStatus_Elasticsearch_service()
                : PingElasticsearch();
        }

        /// <summary>NhÆ° GetElasticsearchStatus, nhÆ°ng ES trÃªn mÃ¡y nÃ y chÆ°a cháº¡y thÃ¬ khá»Ÿi Ä‘á»™ng service.</summary>
        public static string EnsureElasticsearchRunning()
        {
            string status = GetElasticsearchStatus();
            if (status != "Running" && IsLocalElasticsearch())
            {
                Start_Elasticsearch_service();
                status = GetStatus_Elasticsearch_service();
            }
            return status;
        }

        private static bool IsLocalElasticsearch()
        {
            try
            {
                Uri uri = new Uri(Configuration.uriES);
                if (uri.IsLoopback || string.Equals(uri.Host, Environment.MachineName, StringComparison.OrdinalIgnoreCase))
                    return true;

                IPAddress[] localAddresses = Dns.GetHostAddresses(Dns.GetHostName());
                return Dns.GetHostAddresses(uri.DnsSafeHost).Any(address => localAddresses.Contains(address));
            }
            catch (Exception)
            {
                // Ä‘á»‹a chá»‰ sai hoáº·c khÃ´ng phÃ¢n giáº£i Ä‘Æ°á»£c tÃªn mÃ¡y: khÃ´ng Ä‘á»¥ng tá»›i service trÃªn mÃ¡y nÃ y
                return false;
            }
        }

        private static string PingElasticsearch()
        {
            string status;
            string error = null;
            try
            {
                var response = AppState.configs.clientES.Ping(p => p.RequestConfiguration(r => r.RequestTimeout(TimeSpan.FromSeconds(3))));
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

            // chá»‰ ghi log lÃºc má»›i máº¥t káº¿t ná»‘i, khÃ´ng láº·p láº¡i á»Ÿ má»—i láº§n kiá»ƒm tra
            bool isDown = status != "Running";
            if (isDown && !isRemoteElasticsearchDown)
                AppLog.Add(LogType.Error, LogModule.App, "KhÃ´ng káº¿t ná»‘i Ä‘Æ°á»£c Elasticsearch", data: new { uri = Configuration.uriES, status, error });
            isRemoteElasticsearchDown = isDown;
            return status;
        }

        public static void Start_Elasticsearch_service()
        {
            StartService(Elasticsearch_serviceName, Elasticsearch_serviceTimeOut);
        }

        public static string GetStatus_Elasticsearch_service()
        {
           return GetServiceStatus(Elasticsearch_serviceName);
        }

        //start service
        private static void StartService(string serviceName, int timeoutMilliseconds)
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
                AppLog.Add(LogType.Error, LogModule.App, "Lá»—i khá»Ÿi Ä‘á»™ng service", ex, new { service = serviceName });
            }
        }
        
        //kiá»ƒm tra tráº¡ng thÃ¡i cá»§a service
        private static string GetServiceStatus(string serviceName)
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
                AppLog.Add(LogType.Error, LogModule.App, "Lá»—i láº¥y tráº¡ng thÃ¡i service", ex, new { service = serviceName });
            }

            return "Get Status Fail";
        }

        #endregion
    }
}
