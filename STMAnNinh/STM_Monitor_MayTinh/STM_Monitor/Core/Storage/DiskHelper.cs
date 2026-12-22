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

namespace STM_Monitor.Core.Storage
{
    public static class DiskHelper
    {
        public static bool CreateDirectory(string path)
        {
            try
            {
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                return true;
            }
            catch (Exception ex)
            {
                ErrorReporter.Report("Không tạo được thư mục dữ liệu. " + UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong CreateDirectory", ex);
            }
            return false;
        }

        public static bool CheckDungLuongFreeOCung(string tenOCung, ref double freespace)
        {
            try
            {
                //DriveInfo di = new DriveInfo("D");
                DriveInfo di = new DriveInfo(tenOCung);

                if (di.IsReady)
                {
                    freespace = di.TotalFreeSpace / 1024.00 / 1024.00 / 1024.00; //don vi Gb
                    //lblTotalFreeSize.Text = freespace.ToString();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch { return false; }
        }
    }
}
