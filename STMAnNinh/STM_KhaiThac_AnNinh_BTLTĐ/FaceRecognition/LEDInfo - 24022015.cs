using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
using System.Windows.Forms;

namespace SPM
{
    public class LEDInfo
    {
        // ComPort (or IPAddress) property
        private string comPort = "COM1";
        public string ComPort
        {
            get { return comPort; }
            set { comPort = value; }
        }

        // BaudRate (or PortNumber) property
        private int baudRate = 9600;
        public int BaudRate
        {
            get { return baudRate; }
            set { baudRate = value; }
        }

        private int money = 0;
        public int Money
        {
            set { money = value; }
        }

        private int thoiGianHienThi = 5;
        public int ThoiGianHienThi
        {
            get { return thoiGianHienThi; }
            set { thoiGianHienThi = value; }
        }

        public bool IsConnected
        {
            get { return port.IsOpen; }
        }

        SerialPort port = new SerialPort();
        Timer timerResetInfo = new Timer();
        Timer timerDisplayInfo = new Timer();

        // Mở công COM
        private void OpenPort(string portName, int baudRate, int timeout)
        {
            if (this.port == null)
            {
                this.port = new SerialPort();
            }
            else if (this.port.IsOpen)
            {
                return;
            }
            try
            {
                this.port.PortName = portName;
                this.port.BaudRate = baudRate;
                this.port.DataBits = 8;
                this.port.StopBits = StopBits.One;
                this.port.Parity = Parity.None;
                this.port.ReadBufferSize = 4096;
                this.port.WriteBufferSize = 4096;
                this.port.ReadTimeout = timeout;
                this.port.WriteTimeout = timeout;
                this.port.Encoding = Encoding.GetEncoding(0x4e4);
                this.port.Open();
                this.port.DtrEnable = true;
                this.port.RtsEnable = true;
            }
            catch (Exception ex)
            {
                if (this.port.IsOpen)
                {
                    this.port.Close();
                }
                throw;
            }
        }

        int index = -1;
        private void timerResetInfo_Tick(object sender, EventArgs e)
        {
            if (index >= 0)
            {
                index++;
                if (index >= thoiGianHienThi)
                {
                    ResetDisplayMoney();
                    index = -1;
                }
            }
        }

        int i = -1;
        private void timerDisplayInfo_Tick(object sender, EventArgs e)
        {
            if (i >= 0)
            {
                i++;
                if (i == 1)
                {
                    ResetDisplayMoney();
                }
                else if (i == 2)
                    DisplayMoney();
                else
                    i = -1;
            }
        }

        public void Open()
        {
            try
            {
                this.OpenPort(comPort, baudRate, -1);

                // Enable Timer
                if (port.IsOpen)
                {
                    timerResetInfo.Interval = 1000;
                    timerResetInfo.Tick += new System.EventHandler(timerResetInfo_Tick);
                    timerResetInfo.Start();

                    timerDisplayInfo.Interval = 500;
                    timerDisplayInfo.Tick += new System.EventHandler(timerDisplayInfo_Tick);
                    timerDisplayInfo.Start();
                    
                }
            }
            catch
            { }
        }

        public void Close()
        {
            if (this.port.IsOpen)
                this.port.Close();

            if (timerResetInfo.Enabled)
            {
                timerResetInfo.Tick -= timerResetInfo_Tick;
                timerResetInfo.Stop();
            }
        }

        private void DisplayMoney()
        {
            try
            {
                if (this.port.IsOpen)
                {
                    string moneyString = money.ToString();
                    int length = moneyString.Length;
                    moneyString = "------" + moneyString;
                    moneyString = moneyString.Substring(moneyString.Length - 5, 5);

                    this.port.Write("$" + moneyString);

                    index = 0; // bắt đầu tính giờ hiển thị sự kiện
                }
            }
            catch(Exception ex)
            {
                MainForm.configs.ErrorLog("Error while display Info on Led board: " + ex.ToString());                
            }
        }

        public void DisplayMoneyInfo()
        {
            i = 0;
        }

        public void ResetDisplayMoney()
        {
            try
            {
                if (this.port.IsOpen)
                {
                    this.port.Write("$-----");
                    this.port.DiscardOutBuffer();
                }
            }
            catch (Exception ex)
            {
                MainForm.configs.ErrorLog("Error while RESET Led: " + ex.ToString());
            }
        }
    }
}
