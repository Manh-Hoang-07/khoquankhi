using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace STM_CanhBao.Forms.Main
{
    public partial class frmMessage : Form
    {
        int count = 20;
        public frmMessage()
        {
            InitializeComponent();
        }

        private string message = "";
        public string Message
        {
            set { message = value; }
        }

        private void frmMessage_Load(object sender, EventArgs e)
        {
            this.TopMost = true;        

            labelMessage.Text = message;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            count--;
            if (count <= 0)
            {
                this.Close();
            }
        }
    }
}
