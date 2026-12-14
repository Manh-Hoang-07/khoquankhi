#region Using 
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Linq;
using System.Drawing.Imaging;
using System.Threading;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using RestSharp;
using ClipperLib;
using System.Timers;
using Serilog.Core;
using System.ServiceProcess;
using System.Runtime.InteropServices;
using CefSharp.DevTools.SystemInfo;
using OfficeOpenXml.FormulaParsing.ExpressionGraph.FunctionCompilers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using FontAwesome.Sharp;
using System.Security.AccessControl;
using System.Globalization;
using STM_AnNinh.Core;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

#endregion

namespace STM_AnNinh.Forms.Main
{
    public partial class MainForm
    {
        private void GuiMQTTEventBS(KetQuaObjectAI kqObjectAI)
        {
            #region Đẩy sự kiện về MQTTServer
            if (AppState.configs.thongTinMQTTServer.isSuDungMQTT)
            {
                try
                {
                    mqtt_publisher.Publish("STM_AnNinh/BienSo", JsonConvert.SerializeObject(kqObjectAI));

                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi trong GuiMQTTEventBS", ex);
                }
            }
            #endregion
        }

        private void GuiMQTTImage(Bitmap bmp)
        {
            #region Đẩy sự kiện về MQTTServer
            if (AppState.configs.thongTinMQTTServer.isSuDungMQTT & bmp != null)
            {
                try
                {
                    Image image = bmp;
                    string base64String = "";
                    using (MemoryStream m = new MemoryStream())
                    {
                        image.Save(m, ImageFormat.Jpeg);
                        byte[] imageBytes = m.ToArray();

                        // Convert byte[] to Base64 String
                        base64String = Convert.ToBase64String(imageBytes);
                    }
                    mqtt_publisher.Publish("STM_AnNinh/Cam", base64String);

                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi trong GuiMQTTImage", ex);
                }
            }
            #endregion
        }

        private void GuiMQTTEventKM(KetQuaObjectAI kqObjectAI)
        {
            #region Đẩy sự kiện về MQTTServer
            if (AppState.configs.thongTinMQTTServer.isSuDungMQTT)
            {
                try
                {
                    mqtt_publisher.Publish("STM_AnNinh/KhuonMat", JsonConvert.SerializeObject(kqObjectAI));

                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi trong GuiMQTTEventKM", ex);
                }
            }
            #endregion
        }

        private void GuiMQTTEventAN(KetQuaObjectAI kqObjectAI)
        {
            #region Đẩy sự kiện về MQTTServer
            if (AppState.configs.thongTinMQTTServer.isSuDungMQTT)
            {
                try
                {
                    mqtt_publisher.Publish("STM_AnNinh/AnNinh", JsonConvert.SerializeObject(kqObjectAI));

                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Mqtt, "Lỗi trong GuiMQTTEventAN", ex);
                }
            }
            #endregion
        }
    }
}
