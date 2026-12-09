namespace STM_AnNinh.Controls.Reports
{
    partial class ReportFilterBar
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
            this.time = new STM_AnNinh.Controls.Reports.TimeRangePicker();
            this.flowRow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSource = new System.Windows.Forms.Label();
            this.cbxSource = new System.Windows.Forms.ComboBox();
            this.lblCamera = new System.Windows.Forms.Label();
            this.cbxCamera = new System.Windows.Forms.ComboBox();
            this.lblSort = new System.Windows.Forms.Label();
            this.cbxSort = new System.Windows.Forms.ComboBox();
            this.platePanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPlate = new System.Windows.Forms.Label();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.lblVehicle = new System.Windows.Forms.Label();
            this.cbxVehicleType = new System.Windows.Forms.ComboBox();
            this.lblPlateColor = new System.Windows.Forms.Label();
            this.cbxPlateColor = new System.Windows.Forms.ComboBox();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnPdf = new System.Windows.Forms.Button();
            this.btnCsv = new System.Windows.Forms.Button();
            this.flowRoot.SuspendLayout();
            this.flowRow.SuspendLayout();
            this.platePanel.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowRoot
            // 
            this.flowRoot.AutoSize = true;
            this.flowRoot.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowRoot.Controls.Add(this.time);
            this.flowRoot.Controls.Add(this.flowRow);
            this.flowRoot.Controls.Add(this.platePanel);
            this.flowRoot.Controls.Add(this.flowButtons);
            this.flowRoot.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowRoot.Location = new System.Drawing.Point(8, 6);
            this.flowRoot.Name = "flowRoot";
            this.flowRoot.Size = new System.Drawing.Size(900, 200);
            this.flowRoot.TabIndex = 0;
            this.flowRoot.WrapContents = false;
            // 
            // time
            // 
            this.time.AutoSize = true;
            this.time.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.time.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.time.Location = new System.Drawing.Point(3, 3);
            this.time.Name = "time";
            this.time.Size = new System.Drawing.Size(560, 90);
            this.time.TabIndex = 0;
            // 
            // flowRow
            // 
            this.flowRow.AutoSize = true;
            this.flowRow.Controls.Add(this.lblSource);
            this.flowRow.Controls.Add(this.cbxSource);
            this.flowRow.Controls.Add(this.lblCamera);
            this.flowRow.Controls.Add(this.cbxCamera);
            this.flowRow.Controls.Add(this.lblSort);
            this.flowRow.Controls.Add(this.cbxSort);
            this.flowRow.Location = new System.Drawing.Point(3, 99);
            this.flowRow.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.flowRow.Name = "flowRow";
            this.flowRow.Size = new System.Drawing.Size(800, 28);
            this.flowRow.TabIndex = 1;
            this.flowRow.WrapContents = false;
            // 
            // lblSource
            // 
            this.lblSource.Margin = new System.Windows.Forms.Padding(0, 2, 2, 0);
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(80, 24);
            this.lblSource.TabIndex = 0;
            this.lblSource.Text = "Loại sự kiện:";
            this.lblSource.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbxSource
            // 
            this.cbxSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxSource.FormattingEnabled = true;
            this.cbxSource.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.cbxSource.Name = "cbxSource";
            this.cbxSource.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxSource.Size = new System.Drawing.Size(190, 25);
            this.cbxSource.TabIndex = 1;
            this.cbxSource.SelectedIndexChanged += new System.EventHandler(this.cbxSource_SelectedIndexChanged);
            // 
            // lblCamera
            // 
            this.lblCamera.AutoSize = true;
            this.lblCamera.Margin = new System.Windows.Forms.Padding(6, 2, 2, 0);
            this.lblCamera.MinimumSize = new System.Drawing.Size(0, 24);
            this.lblCamera.Name = "lblCamera";
            this.lblCamera.Size = new System.Drawing.Size(48, 24);
            this.lblCamera.TabIndex = 2;
            this.lblCamera.Text = "Camera:";
            this.lblCamera.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbxCamera
            // 
            this.cbxCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCamera.FormattingEnabled = true;
            this.cbxCamera.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.cbxCamera.Name = "cbxCamera";
            this.cbxCamera.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxCamera.Size = new System.Drawing.Size(200, 25);
            this.cbxCamera.TabIndex = 3;
            // 
            // lblSort
            // 
            this.lblSort.AutoSize = true;
            this.lblSort.Margin = new System.Windows.Forms.Padding(6, 2, 2, 0);
            this.lblSort.MinimumSize = new System.Drawing.Size(0, 24);
            this.lblSort.Name = "lblSort";
            this.lblSort.Size = new System.Drawing.Size(56, 24);
            this.lblSort.TabIndex = 4;
            this.lblSort.Text = "Sắp xếp:";
            this.lblSort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbxSort
            // 
            this.cbxSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxSort.FormattingEnabled = true;
            this.cbxSort.Items.AddRange(new object[] { "Mới nhất trước", "Cũ nhất trước" });
            this.cbxSort.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.cbxSort.Name = "cbxSort";
            this.cbxSort.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxSort.SelectedIndex = 0;
            this.cbxSort.Size = new System.Drawing.Size(130, 25);
            this.cbxSort.TabIndex = 5;
            // 
            // platePanel
            // 
            this.platePanel.AutoSize = true;
            this.platePanel.Controls.Add(this.lblPlate);
            this.platePanel.Controls.Add(this.txtPlate);
            this.platePanel.Controls.Add(this.lblVehicle);
            this.platePanel.Controls.Add(this.cbxVehicleType);
            this.platePanel.Controls.Add(this.lblPlateColor);
            this.platePanel.Controls.Add(this.cbxPlateColor);
            this.platePanel.Location = new System.Drawing.Point(3, 131);
            this.platePanel.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.platePanel.Name = "platePanel";
            this.platePanel.Size = new System.Drawing.Size(600, 28);
            this.platePanel.TabIndex = 2;
            this.platePanel.WrapContents = false;
            // 
            // lblPlate
            // 
            this.lblPlate.Margin = new System.Windows.Forms.Padding(0, 2, 2, 0);
            this.lblPlate.Name = "lblPlate";
            this.lblPlate.Size = new System.Drawing.Size(80, 24);
            this.lblPlate.TabIndex = 0;
            this.lblPlate.Text = "Biển số:";
            this.lblPlate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPlate
            // 
            this.txtPlate.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPlate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.AutoSize = false;
            this.txtPlate.Size = new System.Drawing.Size(120, 25);
            this.txtPlate.TabIndex = 1;
            this.txtPlate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPlate_KeyDown);
            // 
            // lblVehicle
            // 
            this.lblVehicle.AutoSize = true;
            this.lblVehicle.Margin = new System.Windows.Forms.Padding(6, 2, 2, 0);
            this.lblVehicle.MinimumSize = new System.Drawing.Size(0, 24);
            this.lblVehicle.Name = "lblVehicle";
            this.lblVehicle.Size = new System.Drawing.Size(54, 24);
            this.lblVehicle.TabIndex = 2;
            this.lblVehicle.Text = "Loại xe:";
            this.lblVehicle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbxVehicleType
            // 
            this.cbxVehicleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxVehicleType.FormattingEnabled = true;
            this.cbxVehicleType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.cbxVehicleType.Name = "cbxVehicleType";
            this.cbxVehicleType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxVehicleType.Size = new System.Drawing.Size(130, 25);
            this.cbxVehicleType.TabIndex = 3;
            // 
            // lblPlateColor
            // 
            this.lblPlateColor.AutoSize = true;
            this.lblPlateColor.Margin = new System.Windows.Forms.Padding(6, 2, 2, 0);
            this.lblPlateColor.MinimumSize = new System.Drawing.Size(0, 24);
            this.lblPlateColor.Name = "lblPlateColor";
            this.lblPlateColor.Size = new System.Drawing.Size(60, 24);
            this.lblPlateColor.TabIndex = 4;
            this.lblPlateColor.Text = "Màu biển:";
            this.lblPlateColor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbxPlateColor
            // 
            this.cbxPlateColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxPlateColor.FormattingEnabled = true;
            this.cbxPlateColor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.cbxPlateColor.Name = "cbxPlateColor";
            this.cbxPlateColor.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbxPlateColor.Size = new System.Drawing.Size(90, 25);
            this.cbxPlateColor.TabIndex = 5;
            // 
            // flowButtons
            // 
            this.flowButtons.AutoSize = true;
            this.flowButtons.Controls.Add(this.btnSearch);
            this.flowButtons.Controls.Add(this.btnExcel);
            this.flowButtons.Controls.Add(this.btnPdf);
            this.flowButtons.Controls.Add(this.btnCsv);
            this.flowButtons.Location = new System.Drawing.Point(3, 165);
            this.flowButtons.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.flowButtons.Name = "flowButtons";
            this.flowButtons.Size = new System.Drawing.Size(400, 28);
            this.flowButtons.TabIndex = 3;
            this.flowButtons.WrapContents = false;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 25);
            this.btnSearch.TabIndex = 0;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnExcel
            // 
            this.btnExcel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 0);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(90, 25);
            this.btnExcel.TabIndex = 1;
            this.btnExcel.Text = "Xuất Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // btnPdf
            // 
            this.btnPdf.Margin = new System.Windows.Forms.Padding(3, 2, 3, 0);
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Size = new System.Drawing.Size(90, 25);
            this.btnPdf.TabIndex = 2;
            this.btnPdf.Text = "Xuất PDF";
            this.btnPdf.UseVisualStyleBackColor = true;
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);
            // 
            // btnCsv
            // 
            this.btnCsv.Margin = new System.Windows.Forms.Padding(3, 2, 3, 0);
            this.btnCsv.Name = "btnCsv";
            this.btnCsv.Size = new System.Drawing.Size(90, 25);
            this.btnCsv.TabIndex = 3;
            this.btnCsv.Text = "Xuất CSV";
            this.btnCsv.UseVisualStyleBackColor = true;
            this.btnCsv.Click += new System.EventHandler(this.btnCsv_Click);
            // 
            // ReportFilterBar
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.flowRoot);
            this.Dock = System.Windows.Forms.DockStyle.Top;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "ReportFilterBar";
            this.Padding = new System.Windows.Forms.Padding(8, 6, 8, 4);
            this.Size = new System.Drawing.Size(916, 210);
            this.flowRoot.ResumeLayout(false);
            this.flowRoot.PerformLayout();
            this.flowRow.ResumeLayout(false);
            this.flowRow.PerformLayout();
            this.platePanel.ResumeLayout(false);
            this.platePanel.PerformLayout();
            this.flowButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowRoot;
        private STM_AnNinh.Controls.Reports.TimeRangePicker time;
        private System.Windows.Forms.FlowLayoutPanel flowRow;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.ComboBox cbxSource;
        private System.Windows.Forms.Label lblCamera;
        private System.Windows.Forms.ComboBox cbxCamera;
        private System.Windows.Forms.Label lblSort;
        private System.Windows.Forms.ComboBox cbxSort;
        private System.Windows.Forms.FlowLayoutPanel platePanel;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.ComboBox cbxVehicleType;
        private System.Windows.Forms.Label lblPlateColor;
        private System.Windows.Forms.ComboBox cbxPlateColor;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.Button btnPdf;
        private System.Windows.Forms.Button btnCsv;
    }
}
