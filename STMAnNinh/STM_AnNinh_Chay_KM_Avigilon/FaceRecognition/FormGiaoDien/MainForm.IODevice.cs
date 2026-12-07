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
using STM_AnNinh.ObjectControl;

#endregion

namespace STM_AnNinh
{
    public partial class MainForm
    {
        #region io device
        // start io device
        private void StartIODevice(int index)
        {
            try
            {
                if (configs.ioDevices[index].Enable)
                {
                    configs.ioDevices[index].NewStateEvent += ioDevice_NewStateEvent;
                    configs.ioDevices[index].Start();

                    configs.ioDevices[index].SetOutputState(0, 0);
                    configs.ioDevices[index].SetOutputState(1, 0);
                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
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
                            Configuration.logger.Information(curentIO.Description + ": mo cua A");
                        }
                        if (e.DOState[1])
                        {
                            Configuration.logger.Information(curentIO.Description + ": mo cua B");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void timerAdam_Tick(object sender, EventArgs e)
        {
            try
            {
                if (configs.isKhoaAdamKhiKhongCoSuKien)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        if (configs.ioDevices[i].Enable)
                        {
                            //if (configs.thoiGianPhatHienCoKM[i].AddSeconds(30) < DateTime.Now && configs.ioDevices[configs.IODieuKhienCuas[i]].IsConnected)
                            //{
                            //    //ra lenh khoa Adam (khong tac dong toi cua)
                            //    configs.ioDevices[configs.IODieuKhienCuas[i]].SetOutputState(configs.OutPutDieuKhienCuas[i], 0);
                            //}
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        // stop io device
        private void StopIODevice(int index)
        {
            try
            {
                configs.ioDevices[index].SetOutputState(0, 0);
                configs.ioDevices[index].SetOutputState(1, 0);
                //configs.ioDevices[index].SetOutputState(2, 0);
                //configs.ioDevices[index].SetOutputState(3, 0);
                //configs.ioDevices[index].SetOutputState(4, 0);
                //configs.ioDevices[index].SetOutputState(5, 0);

                configs.ioDevices[index].SignalToStop();
                configs.ioDevices[index].NewStateEvent -= ioDevice_NewStateEvent;
                //configs.ioDevices[index].NewVehicleCountEvent -= ioDevice_NewVehicleCountEvent;
                //configs.ioDevices[index].NewErrorEvent -= ioDevice_NewErrorEvent;
                configs.ioDevices[index].Stop();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        #endregion
    }
}
