namespace STM_CanhBao.Controls.Devices
{
    partial class TuKyThuatControl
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblTenTu = new System.Windows.Forms.Label();
            this.checkIPWorker = new System.ComponentModel.BackgroundWorker();
            this.timerCheckIP = new System.Windows.Forms.Timer(this.components);
            this.lblUpdateTime = new System.Windows.Forms.Label();
            this.lblViTri = new System.Windows.Forms.Label();
            this.pnlItems = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            //
            // timer1
            //
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            //
            // lblTenTu
            //
            this.lblTenTu.BackColor = System.Drawing.Color.LightGreen;
            this.lblTenTu.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenTu.ForeColor = System.Drawing.Color.Black;
            this.lblTenTu.Location = new System.Drawing.Point(-1, 0);
            this.lblTenTu.Name = "lblTenTu";
            this.lblTenTu.Size = new System.Drawing.Size(242, 39);
            this.lblTenTu.TabIndex = 239;
            this.lblTenTu.Text = "TỦ KỸ THUẬT 01";
            this.lblTenTu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // checkIPWorker
            //
            this.checkIPWorker.WorkerReportsProgress = true;
            this.checkIPWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.checkIPWorker_DoWork);
            //
            // timerCheckIP
            //
            this.timerCheckIP.Enabled = true;
            this.timerCheckIP.Interval = 10000;
            this.timerCheckIP.Tick += new System.EventHandler(this.timerCheckIP_Tick);
            //
            // lblUpdateTime
            //
            this.lblUpdateTime.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpdateTime.ForeColor = System.Drawing.Color.Black;
            this.lblUpdateTime.Location = new System.Drawing.Point(140, 346);
            this.lblUpdateTime.Name = "lblUpdateTime";
            this.lblUpdateTime.Size = new System.Drawing.Size(99, 20);
            this.lblUpdateTime.TabIndex = 268;
            this.lblUpdateTime.Text = "HH:mm:ss";
            this.lblUpdateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblViTri
            //
            this.lblViTri.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblViTri.ForeColor = System.Drawing.Color.Black;
            this.lblViTri.Location = new System.Drawing.Point(-1, 39);
            this.lblViTri.Name = "lblViTri";
            this.lblViTri.Size = new System.Drawing.Size(242, 20);
            this.lblViTri.TabIndex = 284;
            this.lblViTri.Text = "...";
            this.lblViTri.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlItems
            //
            this.pnlItems.Location = new System.Drawing.Point(0, 62);
            this.pnlItems.Name = "pnlItems";
            this.pnlItems.Size = new System.Drawing.Size(240, 280);
            this.pnlItems.TabIndex = 285;
            //
            // TuKyThuatControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlItems);
            this.Controls.Add(this.lblViTri);
            this.Controls.Add(this.lblUpdateTime);
            this.Controls.Add(this.lblTenTu);
            this.Name = "TuKyThuatControl";
            this.Size = new System.Drawing.Size(242, 370);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        public System.Windows.Forms.Label lblTenTu;
        private System.ComponentModel.BackgroundWorker checkIPWorker;
        private System.Windows.Forms.Timer timerCheckIP;
        public System.Windows.Forms.Label lblUpdateTime;
        public System.Windows.Forms.Label lblViTri;
        private System.Windows.Forms.Panel pnlItems;
    }
}
