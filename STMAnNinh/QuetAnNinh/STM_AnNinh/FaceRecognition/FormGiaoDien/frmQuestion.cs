using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace STM_AnNinh
{
    public partial class frmQuestion : Form
    {
        public frmQuestion()
        {
            InitializeComponent();
        }

        private string message = "";
        public string Message
        {
            set { message = value; }
        }
        private bool isMonitor2 = false;
        public bool IsMonitor2
        {
            get { return isMonitor2; }
            set { isMonitor2 = value; }
        }

        private int countTimeToExit = 0;
        public int CountTimeToExit
        {
            set { countTimeToExit = value; }
        }

        private void frmQuestion_Load(object sender, EventArgs e)
        {
            this.TopMost = true;
            timer1.Stop();

            if (countTimeToExit > 0)
            {
                labelCount.Visible = true;
                labelCount.Text = countTimeToExit.ToString();
                index = countTimeToExit;
                timer1.Start();
            }

            if (isMonitor2)
            {
                Screen[] sc = Screen.AllScreens;  // monitor 1 is sc[0], monitor 2 is sc[1]...
                if (sc.Length > 1)
                {
                    Point p = new Point(sc[1].Bounds.Location.X + (sc[1].WorkingArea.Width - this.Width) / 2, (sc[1].WorkingArea.Height - this.Height) / 2);
                    this.Location = p;
                }
            }    

            labelMessage.Text = message;
        }

        private int index = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            index--;
            labelCount.SafeInvoke(d => d.Text = index.ToString());
            if (index <= 0)
            {
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

        }
    }
}
