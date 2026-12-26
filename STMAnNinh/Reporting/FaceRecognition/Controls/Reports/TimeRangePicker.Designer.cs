namespace STM_KhaiThac_AnNinh.Controls.Reports
{
    partial class TimeRangePicker
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.flowRoot = new System.Windows.Forms.FlowLayoutPanel();
            this.flowQuick = new System.Windows.Forms.FlowLayoutPanel();
            this.lblQuick = new System.Windows.Forms.Label();
            this.btnToday = new System.Windows.Forms.Button();
            this.btnYesterday = new System.Windows.Forms.Button();
            this.btnLast3Days = new System.Windows.Forms.Button();
            this.btnThisWeek = new System.Windows.Forms.Button();
            this.btnThisMonth = new System.Windows.Forms.Button();
            this.btnCustom = new System.Windows.Forms.Button();
            this.flowCustom = new System.Windows.Forms.FlowLayoutPanel();
            this.flowKind = new System.Windows.Forms.FlowLayoutPanel();
            this.lblKind = new System.Windows.Forms.Label();
            this.cbxKind = new System.Windows.Forms.ComboBox();
            this.dtpAnchor = new System.Windows.Forms.DateTimePicker();
            this.cbxMonth = new System.Windows.Forms.ComboBox();
            this.cbxQuarter = new System.Windows.Forms.ComboBox();
            this.numYear = new System.Windows.Forms.NumericUpDown();
            this.lblFromTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblArrow = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblRange = new System.Windows.Forms.Label();
            this.flowRoot.SuspendLayout();
            this.flowQuick.SuspendLayout();
            this.flowKind.SuspendLayout();
            this.flowCustom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();
            this.SuspendLayout();
            //
            // flowRoot
            //
            this.flowRoot.AutoSize = true;
            this.flowRoot.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowRoot.Controls.Add(this.flowQuick);
            this.flowRoot.Controls.Add(this.flowKind);
            this.flowRoot.Controls.Add(this.lblRange);
            this.flowRoot.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowRoot.Location = new System.Drawing.Point(0, 0);
            this.flowRoot.Margin = new System.Windows.Forms.Padding(0);
            this.flowRoot.Name = "flowRoot";
            this.flowRoot.Size = new System.Drawing.Size(560, 90);
            this.flowRoot.TabIndex = 0;
            this.flowRoot.WrapContents = false;
            //
            // flowQuick
            //
            this.flowQuick.AutoSize = true;
            this.flowQuick.Controls.Add(this.lblQuick);
            this.flowQuick.Controls.Add(this.btnToday);
            this.flowQuick.Controls.Add(this.btnYesterday);
            this.flowQuick.Controls.Add(this.btnLast3Days);
            this.flowQuick.Controls.Add(this.btnThisWeek);
            this.flowQuick.Controls.Add(this.btnThisMonth);
            this.flowQuick.Controls.Add(this.btnCustom);
            this.flowQuick.Location = new System.Drawing.Point(0, 0);
            this.flowQuick.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.flowQuick.Name = "flowQuick";
            this.flowQuick.Size = new System.Drawing.Size(470, 26);
            this.flowQuick.TabIndex = 0;
            this.flowQuick.WrapContents = false;
            //
            // lblQuick
            //
            this.lblQuick.Location = new System.Drawing.Point(0, 1);
            this.lblQuick.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
            this.lblQuick.Name = "lblQuick";
            this.lblQuick.Size = new System.Drawing.Size(80, 24);
            this.lblQuick.TabIndex = 0;
            this.lblQuick.Text = "Chọn nhanh:";
            this.lblQuick.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnToday
            //
            this.btnToday.AutoSize = true;
            this.btnToday.Margin = new System.Windows.Forms.Padding(0, 1, 4, 0);
            this.btnToday.Name = "btnToday";
            this.btnToday.Size = new System.Drawing.Size(70, 25);
            this.btnToday.TabIndex = 1;
            this.btnToday.Tag = STM_KhaiThac_AnNinh.Core.Reports.QuickRange.Today;
            this.btnToday.Text = "Hôm nay";
            this.btnToday.UseVisualStyleBackColor = true;
            this.btnToday.Click += new System.EventHandler(this.btnQuick_Click);
            //
            // btnYesterday
            //
            this.btnYesterday.AutoSize = true;
            this.btnYesterday.Margin = new System.Windows.Forms.Padding(0, 1, 4, 0);
            this.btnYesterday.Name = "btnYesterday";
            this.btnYesterday.Size = new System.Drawing.Size(70, 25);
            this.btnYesterday.TabIndex = 2;
            this.btnYesterday.Tag = STM_KhaiThac_AnNinh.Core.Reports.QuickRange.Yesterday;
            this.btnYesterday.Text = "Hôm qua";
            this.btnYesterday.UseVisualStyleBackColor = true;
            this.btnYesterday.Click += new System.EventHandler(this.btnQuick_Click);
            //
            // btnLast3Days
            //
            this.btnLast3Days.AutoSize = true;
            this.btnLast3Days.Margin = new System.Windows.Forms.Padding(0, 1, 4, 0);
            this.btnLast3Days.Name = "btnLast3Days";
            this.btnLast3Days.Size = new System.Drawing.Size(85, 25);
            this.btnLast3Days.TabIndex = 3;
            this.btnLast3Days.Tag = STM_KhaiThac_AnNinh.Core.Reports.QuickRange.Last3Days;
            this.btnLast3Days.Text = "3 ngày trước";
            this.btnLast3Days.UseVisualStyleBackColor = true;
            this.btnLast3Days.Click += new System.EventHandler(this.btnQuick_Click);
            //
            // btnThisWeek
            //
            this.btnThisWeek.AutoSize = true;
            this.btnThisWeek.Margin = new System.Windows.Forms.Padding(0, 1, 4, 0);
            this.btnThisWeek.Name = "btnThisWeek";
            this.btnThisWeek.Size = new System.Drawing.Size(70, 25);
            this.btnThisWeek.TabIndex = 4;
            this.btnThisWeek.Tag = STM_KhaiThac_AnNinh.Core.Reports.QuickRange.ThisWeek;
            this.btnThisWeek.Text = "Tuần này";
            this.btnThisWeek.UseVisualStyleBackColor = true;
            this.btnThisWeek.Click += new System.EventHandler(this.btnQuick_Click);
            //
            // btnThisMonth
            //
            this.btnThisMonth.AutoSize = true;
            this.btnThisMonth.Margin = new System.Windows.Forms.Padding(0, 1, 4, 0);
            this.btnThisMonth.Name = "btnThisMonth";
            this.btnThisMonth.Size = new System.Drawing.Size(70, 25);
            this.btnThisMonth.TabIndex = 5;
            this.btnThisMonth.Tag = STM_KhaiThac_AnNinh.Core.Reports.QuickRange.ThisMonth;
            this.btnThisMonth.Text = "Tháng này";
            this.btnThisMonth.UseVisualStyleBackColor = true;
            this.btnThisMonth.Click += new System.EventHandler(this.btnQuick_Click);
            //
            // btnCustom
            //
            this.btnCustom.AutoSize = true;
            this.btnCustom.Margin = new System.Windows.Forms.Padding(0, 1, 4, 0);
            this.btnCustom.Name = "btnCustom";
            this.btnCustom.Size = new System.Drawing.Size(70, 25);
            this.btnCustom.TabIndex = 6;
            this.btnCustom.Text = "Tùy chọn";
            this.btnCustom.UseVisualStyleBackColor = true;
            this.btnCustom.Click += new System.EventHandler(this.btnCustom_Click);
            //
            // flowKind
            //
            this.flowKind.AutoSize = true;
            this.flowKind.Controls.Add(this.lblKind);
            this.flowKind.Controls.Add(this.cbxKind);
            this.flowKind.Controls.Add(this.dtpAnchor);
            this.flowKind.Controls.Add(this.cbxMonth);
            this.flowKind.Controls.Add(this.cbxQuarter);
            this.flowKind.Controls.Add(this.numYear);
            this.flowKind.Controls.Add(this.flowCustom);
            this.flowKind.Location = new System.Drawing.Point(0, 30);
            this.flowKind.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.flowKind.Name = "flowKind";
            this.flowKind.Size = new System.Drawing.Size(560, 28);
            this.flowKind.TabIndex = 1;
            this.flowKind.WrapContents = false;
            //
            // lblKind
            //
            this.lblKind.Location = new System.Drawing.Point(0, 1);
            this.lblKind.Margin = new System.Windows.Forms.Padding(0, 1, 2, 0);
            this.lblKind.Name = "lblKind";
            this.lblKind.Size = new System.Drawing.Size(80, 24);
            this.lblKind.TabIndex = 0;
            this.lblKind.Text = "Theo kỳ:";
            this.lblKind.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cbxKind
            //
            this.cbxKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxKind.FormattingEnabled = true;
            this.cbxKind.Name = "cbxKind";
            this.cbxKind.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxKind.Size = new System.Drawing.Size(95, 25);
            this.cbxKind.TabIndex = 1;
            this.cbxKind.SelectedIndexChanged += new System.EventHandler(this.cbxKind_SelectedIndexChanged);
            //
            // dtpAnchor
            //
            this.dtpAnchor.CustomFormat = "dd/MM/yyyy";
            this.dtpAnchor.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAnchor.Name = "dtpAnchor";
            this.dtpAnchor.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpAnchor.Size = new System.Drawing.Size(110, 23);
            this.dtpAnchor.TabIndex = 2;
            this.dtpAnchor.ValueChanged += new System.EventHandler(this.Input_Changed);
            //
            // cbxMonth
            //
            this.cbxMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMonth.FormattingEnabled = true;
            this.cbxMonth.Name = "cbxMonth";
            this.cbxMonth.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxMonth.Size = new System.Drawing.Size(90, 25);
            this.cbxMonth.TabIndex = 3;
            this.cbxMonth.SelectedIndexChanged += new System.EventHandler(this.Input_Changed);
            //
            // cbxQuarter
            //
            this.cbxQuarter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxQuarter.FormattingEnabled = true;
            this.cbxQuarter.Name = "cbxQuarter";
            this.cbxQuarter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxQuarter.Size = new System.Drawing.Size(80, 25);
            this.cbxQuarter.TabIndex = 4;
            this.cbxQuarter.SelectedIndexChanged += new System.EventHandler(this.Input_Changed);
            //
            // numYear
            //
            this.numYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.numYear.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            this.numYear.Name = "numYear";
            this.numYear.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.numYear.Size = new System.Drawing.Size(65, 23);
            this.numYear.TabIndex = 5;
            this.numYear.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            this.numYear.ValueChanged += new System.EventHandler(this.Input_Changed);
            //
            // flowCustom
            //
            this.flowCustom.AutoSize = true;
            this.flowCustom.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowCustom.Controls.Add(this.lblFromTo);
            this.flowCustom.Controls.Add(this.dtpFrom);
            this.flowCustom.Controls.Add(this.lblArrow);
            this.flowCustom.Controls.Add(this.dtpTo);
            this.flowCustom.Margin = new System.Windows.Forms.Padding(0);
            this.flowCustom.Name = "flowCustom";
            this.flowCustom.Size = new System.Drawing.Size(360, 28);
            this.flowCustom.TabIndex = 6;
            this.flowCustom.WrapContents = false;
            //
            // lblFromTo
            //
            this.lblFromTo.AutoSize = true;
            this.lblFromTo.Margin = new System.Windows.Forms.Padding(6, 6, 2, 0);
            this.lblFromTo.Name = "lblFromTo";
            this.lblFromTo.Size = new System.Drawing.Size(21, 15);
            this.lblFromTo.TabIndex = 6;
            this.lblFromTo.Text = "Từ";
            //
            // dtpFrom
            //
            this.dtpFrom.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpFrom.Size = new System.Drawing.Size(150, 23);
            this.dtpFrom.TabIndex = 7;
            this.dtpFrom.ValueChanged += new System.EventHandler(this.Input_Changed);
            //
            // lblArrow
            //
            this.lblArrow.AutoSize = true;
            this.lblArrow.Margin = new System.Windows.Forms.Padding(2, 6, 2, 0);
            this.lblArrow.Name = "lblArrow";
            this.lblArrow.Size = new System.Drawing.Size(19, 15);
            this.lblArrow.TabIndex = 8;
            this.lblArrow.Text = "→";
            //
            // dtpTo
            //
            this.dtpTo.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpTo.Size = new System.Drawing.Size(150, 23);
            this.dtpTo.TabIndex = 9;
            this.dtpTo.ValueChanged += new System.EventHandler(this.Input_Changed);
            //
            // lblRange
            //
            this.lblRange.AutoSize = true;
            this.lblRange.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRange.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblRange.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblRange.Name = "lblRange";
            this.lblRange.Size = new System.Drawing.Size(0, 15);
            this.lblRange.TabIndex = 2;
            //
            // TimeRangePicker
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.flowRoot);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "TimeRangePicker";
            this.Size = new System.Drawing.Size(560, 90);
            this.flowRoot.ResumeLayout(false);
            this.flowRoot.PerformLayout();
            this.flowQuick.ResumeLayout(false);
            this.flowQuick.PerformLayout();
            this.flowCustom.ResumeLayout(false);
            this.flowCustom.PerformLayout();
            this.flowKind.ResumeLayout(false);
            this.flowKind.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowRoot;
        private System.Windows.Forms.FlowLayoutPanel flowQuick;
        private System.Windows.Forms.Label lblQuick;
        private System.Windows.Forms.Button btnToday;
        private System.Windows.Forms.Button btnYesterday;
        private System.Windows.Forms.Button btnLast3Days;
        private System.Windows.Forms.Button btnThisWeek;
        private System.Windows.Forms.Button btnThisMonth;
        private System.Windows.Forms.Button btnCustom;
        private System.Windows.Forms.FlowLayoutPanel flowCustom;
        private System.Windows.Forms.FlowLayoutPanel flowKind;
        private System.Windows.Forms.Label lblKind;
        private System.Windows.Forms.ComboBox cbxKind;
        private System.Windows.Forms.DateTimePicker dtpAnchor;
        private System.Windows.Forms.ComboBox cbxMonth;
        private System.Windows.Forms.ComboBox cbxQuarter;
        private System.Windows.Forms.NumericUpDown numYear;
        private System.Windows.Forms.Label lblFromTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblArrow;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblRange;
    }
}
