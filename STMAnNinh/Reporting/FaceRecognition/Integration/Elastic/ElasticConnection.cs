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
using STM_KhaiThac_AnNinh;

namespace STM_KhaiThac_AnNinh.Integration.Elastic
{
    public static class ElasticConnection
    {
        /// <summary>Mục elasticsearch trong connections.json; chưa cấu hình hoặc lỗi thì null, error = lý do.</summary>
        static ElasticsearchConnection LoadElasticsearchConnection(out string error)
        {
            AppConnections s = ConnectionStore.Load(out error);
            if (error != null) return null;
            if (s == null || s.Elasticsearch == null)
            {
                error = Lang.T("Chưa cấu hình Elasticsearch (vào Hệ thống > Cấu hình CSDL).");
                return null;
            }
            return s.Elasticsearch;
        }

        /// <summary>
        /// Tạo clientES từ mục elasticsearch trong %ProgramData%\Silver Sea Software\CMS-AIS_Reporting\connections.json. Không ném lỗi: chưa cấu hình, file sai, thiếu địa chỉ
        /// thì clientES = null, trả false và lý do trong error (đã ghi log). Tạo client không mở kết nối mạng nên không làm chậm khởi động.
        /// </summary>
        public static bool ConnectElasticsearch(out string error)
        {
            AppState.configs.clientES = null;
            try
            {
                var es = LoadElasticsearchConnection(out error);
                Uri uri;
                if (es == null) { }
                else if (string.IsNullOrWhiteSpace(es.Uri) || !Uri.TryCreate(es.Uri.Trim(), UriKind.Absolute, out uri))
                    error = Lang.T("Địa chỉ Elasticsearch (elasticsearch.uri) trống hoặc không hợp lệ: '") + es.Uri + "'";
                else
                {
                    AppState.configs.clientES = CreateElasticClient(es, uri);
                }
            }
            catch (Exception ex)
            {
                error = Lang.T("Không tạo được kết nối Elasticsearch: ") + UserError.Text(ex);
            }

            if (error != null) AppLog.Add(LogType.Error, LogModule.App, "Lỗi kết nối Elasticsearch", data: new { error = error });
            return AppState.configs.clientES != null;
        }
        public static ElasticClient CreateElasticClient(ElasticsearchConnection es, Uri uri)
        {
            var settings = new ConnectionSettings(uri).BasicAuthentication(es.Username ?? "", ConnectionSecret.Unprotect(es.Password));
            if (uri.Scheme == Uri.UriSchemeHttps)
                settings = settings.CertificateFingerprint(es.CertificateFingerprint ?? "");
            return new ElasticClient(settings);
        }
    }
}
