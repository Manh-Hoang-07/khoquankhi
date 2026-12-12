using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Forms.Main
{
    public partial class frmDelayStartLane : Form
    {
        public frmDelayStartLane()
        {
            InitializeComponent();
        }

        private int timeDelay = 20;//giay
        public int TimeDelay
        {
            get { return timeDelay; }
            set { timeDelay = value; }
        }

        private void frmDelayStartLane_Load(object sender, EventArgs e)
        {
            labelSystemName.Text = StaticPool.SystemName;

            lblTime.Text = timeDelay.ToString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {            
            timeDelay--;
            lblTime.Text = timeDelay.ToString();
            if (timeDelay <= 0)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

        }
    }
}
