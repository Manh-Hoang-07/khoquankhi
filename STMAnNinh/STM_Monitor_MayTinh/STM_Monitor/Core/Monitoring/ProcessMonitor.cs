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
using STM_Monitor.Core.Ui;
using STM_Monitor.Models.Results;

namespace STM_Monitor.Core.Monitoring
{
    public static class ProcessMonitor
    {
        public static bool checkRunning(string processName)
        {
            foreach (Process p in Process.GetProcesses("."))
            {
                try
                {
                    string processNameDangChay = p.ProcessName.ToString().ToUpper();
                    string processNameUpper = processName.ToUpper();
                    if (string.Equals(processNameUpper, processNameDangChay))
                    {

                        if (p.Responding)
                        {
                            //MessageBox.Show(" is reponding.");
                        }
                        else
                        {
                            try
                            {
                                if(AppState.configs.isDongPMKhiNotResponding)
                                    //kill ứng dung
                                    p.Kill();
                            }
                            catch { }
                            
                            //MessageBox.Show(" IS NOT RESPONDING.");
                        }
                        
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    //MessageBox.Show(ex.ToString());
                }
            }

            return false;
        }

    }
}
