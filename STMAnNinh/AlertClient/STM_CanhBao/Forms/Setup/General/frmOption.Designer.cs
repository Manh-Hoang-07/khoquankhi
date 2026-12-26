namespace STM_CanhBao.Forms.Setup.General
{
    partial class frmOption
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelBody = new System.Windows.Forms.Panel();
            this.lblSectionMQ = new System.Windows.Forms.Label();
            this.lineSectionMQ = new System.Windows.Forms.Label();
            this.chkDaySuKienLenMQTT = new System.Windows.Forms.CheckBox();
            this.chkKhoiDongLai = new System.Windows.Forms.CheckBox();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lineFooter = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelBody.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // panelBody
            //
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.lblSectionMQ);
            this.panelBody.Controls.Add(this.lineSectionMQ);
            this.panelBody.Controls.Add(this.chkDaySuKienLenMQTT);
            this.panelBody.Controls.Add(this.chkKhoiDongLai);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 0);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(520, 120);
            this.panelBody.TabIndex = 0;
            //
            // lblSectionMQ
            //
            this.lblSectionMQ.AutoSize = true;
            this.lblSectionMQ.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSectionMQ.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblSectionMQ.Location = new System.Drawing.Point(16, 12);
            this.lblSectionMQ.Name = "lblSectionMQ";
            this.lblSectionMQ.Size = new System.Drawing.Size(115, 17);
            this.lblSectionMQ.TabIndex = 0;
            this.lblSectionMQ.Text = "Thiết lập chung";
            //
            // lineSectionMQ
            //
            this.lineSectionMQ.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(222)))));
            this.lineSectionMQ.Location = new System.Drawing.Point(140, 21);
            this.lineSectionMQ.Name = "lineSectionMQ";
            this.lineSectionMQ.Size = new System.Drawing.Size(364, 1);
            this.lineSectionMQ.TabIndex = 1;
            //
            // chkDaySuKienLenMQTT
            //
            this.chkDaySuKienLenMQTT.AutoSize = true;
            this.chkDaySuKienLenMQTT.Location = new System.Drawing.Point(30, 44);
            this.chkDaySuKienLenMQTT.Name = "chkDaySuKienLenMQTT";
            this.chkDaySuKienLenMQTT.Size = new System.Drawing.Size(233, 21);
            this.chkDaySuKienLenMQTT.TabIndex = 2;
            this.chkDaySuKienLenMQTT.Text = "Nhận sự kiện thời gian thực từ MQTT";
            this.chkDaySuKienLenMQTT.UseVisualStyleBackColor = true;
            //
            // chkKhoiDongLai
            //
            this.chkKhoiDongLai.AutoSize = true;
            this.chkKhoiDongLai.Location = new System.Drawing.Point(30, 78);
            this.chkKhoiDongLai.Name = "chkKhoiDongLai";
            this.chkKhoiDongLai.Size = new System.Drawing.Size(220, 21);
            this.chkKhoiDongLai.TabIndex = 9;
            this.chkKhoiDongLai.Text = "Khởi động lại phần mềm lúc 0 giờ";
            this.chkKhoiDongLai.UseVisualStyleBackColor = true;
            //
            // panelFooter
            //
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 120);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(520, 48);
            this.panelFooter.TabIndex = 1;
            //
            // lineFooter
            //
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(222)))));
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Name = "lineFooter";
            this.lineFooter.Size = new System.Drawing.Size(520, 1);
            this.lineFooter.TabIndex = 0;
            //
            // btnOK
            //
            this.btnOK.Location = new System.Drawing.Point(322, 11);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "Lưu";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(416, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            //
            // frmOption
            //
            this.AcceptButton = this.btnOK;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 168);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(43)))), ((int)(((byte)(60)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmOption";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tùy chọn";
            this.Load += new System.EventHandler(this.frmTimerChange_Load);
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Label lblSectionMQ;
        private System.Windows.Forms.Label lineSectionMQ;
        private System.Windows.Forms.CheckBox chkDaySuKienLenMQTT;
        private System.Windows.Forms.CheckBox chkKhoiDongLai;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label lineFooter;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}
