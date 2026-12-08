namespace STM_CanhBao.Forms.Setup
{
    partial class frmOption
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
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.groupBox12 = new System.Windows.Forms.GroupBox();
            this.chkDaySuKienLenMQTT = new System.Windows.Forms.CheckBox();
            this.label46 = new System.Windows.Forms.Label();
            this.numPortServerMQ = new System.Windows.Forms.NumericUpDown();
            this.txtIPServerMQ = new System.Windows.Forms.TextBox();
            this.label50 = new System.Windows.Forms.Label();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.chkKhoiDongLai = new System.Windows.Forms.CheckBox();
            this.tabControl1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.groupBox12.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPortServerMQ)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(554, 440);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(150, 50);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Hủy bỏ";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOK.Location = new System.Drawing.Point(398, 440);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(150, 50);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "Đồng ý";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(12, 11);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(711, 427);
            this.tabControl1.TabIndex = 10;
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.SystemColors.Control;
            this.tabPage3.Controls.Add(this.chkKhoiDongLai);
            this.tabPage3.Controls.Add(this.groupBox12);
            this.tabPage3.Location = new System.Drawing.Point(4, 29);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(703, 394);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Hệ thống";
            // 
            // groupBox12
            // 
            this.groupBox12.Controls.Add(this.chkDaySuKienLenMQTT);
            this.groupBox12.Controls.Add(this.label46);
            this.groupBox12.Controls.Add(this.numPortServerMQ);
            this.groupBox12.Controls.Add(this.txtIPServerMQ);
            this.groupBox12.Controls.Add(this.label50);
            this.groupBox12.Location = new System.Drawing.Point(15, 20);
            this.groupBox12.Name = "groupBox12";
            this.groupBox12.Size = new System.Drawing.Size(480, 130);
            this.groupBox12.TabIndex = 322;
            this.groupBox12.TabStop = false;
            this.groupBox12.Text = "Máy chủ sự kiện";
            // 
            // chkDaySuKienLenMQTT
            // 
            this.chkDaySuKienLenMQTT.AutoSize = true;
            this.chkDaySuKienLenMQTT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkDaySuKienLenMQTT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.chkDaySuKienLenMQTT.ForeColor = System.Drawing.Color.Black;
            this.chkDaySuKienLenMQTT.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkDaySuKienLenMQTT.Location = new System.Drawing.Point(15, 33);
            this.chkDaySuKienLenMQTT.Margin = new System.Windows.Forms.Padding(4);
            this.chkDaySuKienLenMQTT.Name = "chkDaySuKienLenMQTT";
            this.chkDaySuKienLenMQTT.Size = new System.Drawing.Size(281, 24);
            this.chkDaySuKienLenMQTT.TabIndex = 308;
            this.chkDaySuKienLenMQTT.Text = "Nhận sự kiện thời gian thực từ MQTT";
            this.chkDaySuKienLenMQTT.UseVisualStyleBackColor = true;
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label46.ForeColor = System.Drawing.Color.Black;
            this.label46.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label46.Location = new System.Drawing.Point(15, 98);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(101, 20);
            this.label46.TabIndex = 296;
            this.label46.Text = "Cổng sự kiện";
            // 
            // numPortServerMQ
            // 
            this.numPortServerMQ.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.numPortServerMQ.ForeColor = System.Drawing.Color.Black;
            this.numPortServerMQ.Location = new System.Drawing.Point(198, 95);
            this.numPortServerMQ.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numPortServerMQ.Name = "numPortServerMQ";
            this.numPortServerMQ.Size = new System.Drawing.Size(89, 26);
            this.numPortServerMQ.TabIndex = 297;
            this.numPortServerMQ.Value = new decimal(new int[] {
            1883,
            0,
            0,
            0});
            // 
            // txtIPServerMQ
            // 
            this.txtIPServerMQ.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIPServerMQ.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtIPServerMQ.Location = new System.Drawing.Point(198, 64);
            this.txtIPServerMQ.Name = "txtIPServerMQ";
            this.txtIPServerMQ.Size = new System.Drawing.Size(202, 26);
            this.txtIPServerMQ.TabIndex = 310;
            this.txtIPServerMQ.Text = "127.0.0.1";
            // 
            // label50
            // 
            this.label50.AutoSize = true;
            this.label50.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label50.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label50.Location = new System.Drawing.Point(15, 67);
            this.label50.Name = "label50";
            this.label50.Size = new System.Drawing.Size(180, 20);
            this.label50.TabIndex = 309;
            this.label50.Text = "IP máy chủ sự kiện (MQ)";
            // 
            // chkKhoiDongLai
            // 
            this.chkKhoiDongLai.AutoSize = true;
            this.chkKhoiDongLai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkKhoiDongLai.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.chkKhoiDongLai.ForeColor = System.Drawing.Color.Black;
            this.chkKhoiDongLai.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkKhoiDongLai.Location = new System.Drawing.Point(30, 157);
            this.chkKhoiDongLai.Margin = new System.Windows.Forms.Padding(4);
            this.chkKhoiDongLai.Name = "chkKhoiDongLai";
            this.chkKhoiDongLai.Size = new System.Drawing.Size(177, 24);
            this.chkKhoiDongLai.TabIndex = 308;
            this.chkKhoiDongLai.Text = "Khởi động lại lúc 0 giờ";
            this.chkKhoiDongLai.UseVisualStyleBackColor = true;
            // 
            // frmOption
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(735, 496);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmOption";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tùy chọn";
            this.Load += new System.EventHandler(this.frmTimerChange_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.groupBox12.ResumeLayout(false);
            this.groupBox12.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPortServerMQ)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.GroupBox groupBox12;
        private System.Windows.Forms.CheckBox chkDaySuKienLenMQTT;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.NumericUpDown numPortServerMQ;
        private System.Windows.Forms.TextBox txtIPServerMQ;
        private System.Windows.Forms.Label label50;
        private System.Windows.Forms.CheckBox chkKhoiDongLai;
    }
}