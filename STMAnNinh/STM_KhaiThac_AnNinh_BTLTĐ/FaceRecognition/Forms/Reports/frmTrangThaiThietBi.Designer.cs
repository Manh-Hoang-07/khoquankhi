namespace STM_KhaiThac_AnNinh.Forms.Reports
{
    partial class frmTrangThaiThietBi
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
            this.labelWelcome = new System.Windows.Forms.Label();
            this.flpMayTinhBox = new System.Windows.Forms.FlowLayoutPanel();
            this.flpTrafficeBox = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // labelWelcome
            // 
            this.labelWelcome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.labelWelcome.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWelcome.ForeColor = System.Drawing.Color.White;
            this.labelWelcome.Location = new System.Drawing.Point(0, 0);
            this.labelWelcome.Name = "labelWelcome";
            this.labelWelcome.Size = new System.Drawing.Size(1102, 34);
            this.labelWelcome.TabIndex = 1;
            this.labelWelcome.Text = "QUẢN LÝ TRẠNG THÁI HỆ THỐNG THIẾT BỊ";
            this.labelWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpMayTinhBox
            // 
            this.flpMayTinhBox.AutoScroll = true;
            this.flpMayTinhBox.BackColor = System.Drawing.Color.White;
            this.flpMayTinhBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpMayTinhBox.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpMayTinhBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.flpMayTinhBox.Location = new System.Drawing.Point(795, 34);
            this.flpMayTinhBox.Name = "flpMayTinhBox";
            this.flpMayTinhBox.Size = new System.Drawing.Size(307, 548);
            this.flpMayTinhBox.TabIndex = 23;
            // 
            // flpTrafficeBox
            // 
            this.flpTrafficeBox.AutoScroll = true;
            this.flpTrafficeBox.BackColor = System.Drawing.Color.White;
            this.flpTrafficeBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpTrafficeBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpTrafficeBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.flpTrafficeBox.Location = new System.Drawing.Point(0, 34);
            this.flpTrafficeBox.Name = "flpTrafficeBox";
            this.flpTrafficeBox.Size = new System.Drawing.Size(795, 548);
            this.flpTrafficeBox.TabIndex = 24;
            // 
            // frmTrangThaiThietBi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1102, 582);
            this.Controls.Add(this.flpTrafficeBox);
            this.Controls.Add(this.flpMayTinhBox);
            this.Controls.Add(this.labelWelcome);
            this.Name = "frmTrangThaiThietBi";
            this.Text = "QUẢN LÝ TRẠNG THÁI HỆ THỐNG THIẾT BỊ";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmTrangThaiThietBi_FormClosing);
            this.Load += new System.EventHandler(this.frmTrangThaiThietBi_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelWelcome;
        private System.Windows.Forms.FlowLayoutPanel flpMayTinhBox;
        private System.Windows.Forms.FlowLayoutPanel flpTrafficeBox;
    }
}