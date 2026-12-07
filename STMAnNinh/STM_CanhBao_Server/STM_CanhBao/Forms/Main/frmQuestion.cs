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

        private void frmQuestion_Load(object sender, EventArgs e)
        {
            this.TopMost = true;
            labelMessage.Text = message;
        }
    }
}
