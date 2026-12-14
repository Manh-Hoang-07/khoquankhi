using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Xml;
using System.Data;
using System.Reflection;
using Serilog;
using System.Management;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Threading.Tasks;
using Pg;
using SilverSea.Registration;
using STM_Monitor.Data.Repository;
using STM_Monitor.Core.Storage;
using STM_Monitor.Models.Settings;
using STM_Monitor.Core.Logging;
using STM_Monitor.Data.Connection;
using STM_Monitor;
using STM_Monitor.Core;
using STM_Monitor.Core.Common;
using STM_Monitor.Core.Machine;
using STM_Monitor.Core.Monitoring;
using STM_Monitor.Core.Ui;
using STM_Monitor.Models.Results;

namespace STM_Monitor.Integration.Camera
{
    public static class InfraredControl
    {
        public static LinkCGIAxis linkCGIAxis = new LinkCGIAxis();
        public static void batHongNgoai()
        {
            try
            {
                if (linkCGIAxis.linkDem != "")
                {
                    WebRequest req = WebRequest.Create(linkCGIAxis.linkDem);
                    req.Credentials = new System.Net.NetworkCredential("BienBac", "SocTrang12345");
                    req.GetResponse();
                    System.Threading.Thread.Sleep(3000);
                }
                if (linkCGIAxis.linkWDRON != "")
                {
                    WebRequest req = WebRequest.Create(linkCGIAxis.linkWDRON);
                    req.Credentials = new System.Net.NetworkCredential("BienBac", "SocTrang12345");
                    req.GetResponse();
                    System.Threading.Thread.Sleep(3000);
                }
                AppLog.Add(LogType.Info, LogModule.App, "BatHongNgoai");
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong batHongNgoai", ex);
            }
        }
        public static void tatHongNgoai()
        {
            try
            {
                if (linkCGIAxis.linkNgay != "")
                {
                    WebRequest req = WebRequest.Create(linkCGIAxis.linkNgay);
                    req.Credentials = new System.Net.NetworkCredential("BienBac", "SocTrang12345");
                    req.GetResponse();
                    System.Threading.Thread.Sleep(3000);
                }
                if (linkCGIAxis.linkWDROFF != "")
                {
                    WebRequest req = WebRequest.Create(linkCGIAxis.linkWDROFF);
                    req.Credentials = new System.Net.NetworkCredential("BienBac", "SocTrang12345");
                    req.GetResponse();
                    System.Threading.Thread.Sleep(3000);
                }
                AppLog.Add(LogType.Info, LogModule.App, "TatHongNgoai");
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong tatHongNgoai", ex);
            }
        }
    }
}
