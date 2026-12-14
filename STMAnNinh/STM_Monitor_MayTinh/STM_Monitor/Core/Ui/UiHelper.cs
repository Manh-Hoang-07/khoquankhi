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

namespace STM_Monitor.Core.Ui
{
    public static class UiHelper
    {
        delegate void SetControlValueCallback(Control control, string propertyName, object propertyValue);
        public static void SetControlPropertyValue(Control control, string propertyName, object propertyValue)
        {
            if (control.InvokeRequired)
            {
                SetControlValueCallback d = new SetControlValueCallback(SetControlPropertyValue);
                control.Invoke(d, new object[] { control, propertyName, propertyValue });
            }
            else
            {
                Type t = control.GetType();
                PropertyInfo[] props = t.GetProperties();
                foreach (PropertyInfo p in props)
                {
                    if (p.Name.ToUpper() == propertyName.ToUpper())
                    {
                        p.SetValue(control, propertyValue, null);
                    }
                }
            }
        }
    }
}
