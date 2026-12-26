using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Forms.Main
{
    public partial class frmHome : Form
    {
        public frmHome()
        {
            InitializeComponent();
            Lang.Apply(this);
        }

        private void frmHome_Load(object sender, EventArgs e)
        {
            this.BackColor = StaticPool.SilverSeaColors.Color_MainFormBackground;
            pictureBox1.BackColor = StaticPool.SilverSeaColors.Color_MainFormBackground;


            if (AppState.configs.oemInfo != "")
            {

                pictureBox1.Image = STM_KhaiThac_AnNinh.Properties.Resources.LoginPageImage;
               
            }
        }
    }
}
