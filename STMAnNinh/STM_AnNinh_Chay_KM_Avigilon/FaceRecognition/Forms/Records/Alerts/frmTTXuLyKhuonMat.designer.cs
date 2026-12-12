namespace STM_AnNinh.Forms.Records.Alerts
{
    partial class frmTTXuLyKhuonMat
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTTXuLyKhuonMat));
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.picAnhDoiTuong = new System.Windows.Forms.PictureBox();
            this.timerSQL = new System.Windows.Forms.Timer(this.components);
            this.labelMessage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhDoiTuong)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            resources.ApplyResources(this.lblTieuDe, "lblTieuDe");
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            // 
            // saveFileDialog1
            // 
            resources.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
            // 
            // picAnhDoiTuong
            // 
            resources.ApplyResources(this.picAnhDoiTuong, "picAnhDoiTuong");
            this.picAnhDoiTuong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnhDoiTuong.Name = "picAnhDoiTuong";
            this.picAnhDoiTuong.TabStop = false;
            this.picAnhDoiTuong.DoubleClick += new System.EventHandler(this.picAnhDoiTuong_DoubleClick);
            // 
            // timerSQL
            // 
            this.timerSQL.Interval = 300;
            this.timerSQL.Tick += new System.EventHandler(this.timerSQL_Tick);
            // 
            // labelMessage
            // 
            resources.ApplyResources(this.labelMessage, "labelMessage");
            this.labelMessage.Name = "labelMessage";
            // 
            // frmTTXuLyKhuonMat
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.labelMessage);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.picAnhDoiTuong);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTTXuLyKhuonMat";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.ThongTinDoiTuong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picAnhDoiTuong)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox picAnhDoiTuong;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Timer timerSQL;
        private System.Windows.Forms.Label labelMessage;
    }
}