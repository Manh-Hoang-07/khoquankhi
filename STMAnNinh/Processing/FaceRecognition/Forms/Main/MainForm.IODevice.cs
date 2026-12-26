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
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

#endregion

namespace STM_AnNinh.Forms.Main
{
    public partial class MainForm
    {
        #region io device
        // start io device
        private void StartIODevice(int index)
        {
            try
            {
                if (AppState.configs.ioDevices[index].Enable)
                {
                    AppState.configs.ioDevices[index].NewStateEvent += ioDevice_NewStateEvent;
                    AppState.configs.ioDevices[index].Start();

                    AppState.configs.ioDevices[index].SetOutputState(0, 0);
                    AppState.configs.ioDevices[index].SetOutputState(1, 0);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Io, "Lỗi trong StartIODevice", ex);
            }
        }

        // io device event
        private void ioDevice_NewStateEvent(object sender, SilverSea.IODevice.NewStateEventArgs e)
        {
            try
            {
                if (e.DOState != null && e.DOState.Length > 0)
                {
                    IODeviceSource curentIO = (IODeviceSource)sender;
                    if (curentIO != null)
                    {
                        if (e.DOState[0])
                        {
                            AppLog.Add(LogType.Info, LogModule.Io, "mo cua A", data: new { curentIODescription = curentIO.Description });
                        }
                        if (e.DOState[1])
                        {
                            AppLog.Add(LogType.Info, LogModule.Io, "mo cua B", data: new { curentIODescription = curentIO.Description });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Io, "Lỗi trong ioDevice_NewStateEvent", ex);
            }
        }

        private void timerAdam_Tick(object sender, EventArgs e)
        {
            try
            {
                if (AppState.configs.isKhoaAdamKhiKhongCoSuKien)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        if (AppState.configs.ioDevices[i].Enable)
                        {
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Io, "Lỗi trong timerAdam_Tick", ex);
            }
        }

        // stop io device
        private void StopIODevice(int index)
        {
            try
            {
                AppState.configs.ioDevices[index].SetOutputState(0, 0);
                AppState.configs.ioDevices[index].SetOutputState(1, 0);

                AppState.configs.ioDevices[index].SignalToStop();
                AppState.configs.ioDevices[index].NewStateEvent -= ioDevice_NewStateEvent;
                AppState.configs.ioDevices[index].Stop();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Io, "Lỗi trong StopIODevice", ex);
            }
        }
        #endregion
    }
}
