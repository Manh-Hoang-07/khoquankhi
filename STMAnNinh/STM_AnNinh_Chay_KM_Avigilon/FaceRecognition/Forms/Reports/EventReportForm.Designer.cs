namespace STM_AnNinh.Forms.Reports
{
    partial class EventReportForm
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

        #region Windows Form Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.split = new System.Windows.Forms.SplitContainer();
            this.grid = new System.Windows.Forms.DataGridView();
            this.preview = new System.Windows.Forms.TableLayoutPanel();
            this.picMain = new System.Windows.Forms.PictureBox();
            this.picPlate = new System.Windows.Forms.PictureBox();
            this.lblInfo = new System.Windows.Forms.Label();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnView = new System.Windows.Forms.Button();
            this.btnDetail = new System.Windows.Forms.Button();
            this.btnRegBlack = new System.Windows.Forms.Button();
            this.pager = new STM_AnNinh.Controls.Reports.ReportPager();
            this.filter = new STM_AnNinh.Controls.Reports.ReportFilterBar();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            this.split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.preview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPlate)).BeginInit();
            this.flowActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // menu
            // 
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(61, 4);
            this.menu.Opening += new System.ComponentModel.CancelEventHandler(this.menu_Opening);
            // 
            // split
            // 
            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.split.Location = new System.Drawing.Point(0, 199);
            this.split.Name = "split";
            // 
            // split.Panel1
            // 
            this.split.Panel1.Controls.Add(this.grid);
            // 
            // split.Panel2
            // 
            this.split.Panel2.Controls.Add(this.preview);
            this.split.Panel2.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.split.Size = new System.Drawing.Size(1000, 405);
            this.split.SplitterDistance = 580;
            this.split.TabIndex = 0;
            // 
            // grid
            // 
            this.grid.ContextMenuStrip = this.menu;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 0);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(580, 405);
            this.grid.TabIndex = 0;
            this.grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellDoubleClick);
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            // 
            // preview
            // 
            this.preview.ColumnCount = 1;
            this.preview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.preview.Controls.Add(this.picMain, 0, 0);
            this.preview.Controls.Add(this.picPlate, 0, 1);
            this.preview.Controls.Add(this.lblInfo, 0, 2);
            this.preview.Controls.Add(this.flowActions, 0, 3);
            this.preview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.preview.Location = new System.Drawing.Point(4, 0);
            this.preview.Name = "preview";
            this.preview.RowCount = 4;
            this.preview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.preview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.preview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.preview.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.preview.Size = new System.Drawing.Size(412, 405);
            this.preview.TabIndex = 0;
            // 
            // picMain
            // 
            this.picMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.picMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picMain.Location = new System.Drawing.Point(3, 3);
            this.picMain.Name = "picMain";
            this.picMain.Size = new System.Drawing.Size(406, 169);
            this.picMain.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMain.TabIndex = 0;
            this.picMain.TabStop = false;
            // 
            // picPlate
            // 
            this.picPlate.BackColor = System.Drawing.Color.White;
            this.picPlate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPlate.Location = new System.Drawing.Point(3, 178);
            this.picPlate.Name = "picPlate";
            this.picPlate.Size = new System.Drawing.Size(406, 74);
            this.picPlate.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPlate.TabIndex = 1;
            this.picPlate.TabStop = false;
            // 
            // lblInfo
            // 
            this.lblInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInfo.Location = new System.Drawing.Point(3, 255);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Padding = new System.Windows.Forms.Padding(4);
            this.lblInfo.Size = new System.Drawing.Size(406, 107);
            this.lblInfo.TabIndex = 2;
            // 
            // flowActions
            // 
            this.flowActions.AutoSize = true;
            this.flowActions.Controls.Add(this.btnView);
            this.flowActions.Controls.Add(this.btnDetail);
            this.flowActions.Controls.Add(this.btnRegBlack);
            this.flowActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowActions.Location = new System.Drawing.Point(3, 365);
            this.flowActions.Name = "flowActions";
            this.flowActions.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flowActions.Size = new System.Drawing.Size(406, 37);
            this.flowActions.TabIndex = 3;
            // 
            // btnView
            // 
            this.btnView.AutoSize = true;
            this.btnView.Location = new System.Drawing.Point(3, 4);
            this.btnView.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(84, 28);
            this.btnView.TabIndex = 0;
            this.btnView.Text = "Xem ảnh lớn";
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnDetail
            // 
            this.btnDetail.AutoSize = true;
            this.btnDetail.Location = new System.Drawing.Point(93, 4);
            this.btnDetail.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.btnDetail.Name = "btnDetail";
            this.btnDetail.Size = new System.Drawing.Size(80, 28);
            this.btnDetail.TabIndex = 1;
            this.btnDetail.Text = "Xem chi tiết";
            this.btnDetail.UseVisualStyleBackColor = true;
            this.btnDetail.Click += new System.EventHandler(this.btnDetail_Click);
            // 
            // btnRegBlack
            // 
            this.btnRegBlack.AutoSize = true;
            this.btnRegBlack.Location = new System.Drawing.Point(179, 4);
            this.btnRegBlack.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.btnRegBlack.Name = "btnRegBlack";
            this.btnRegBlack.Size = new System.Drawing.Size(153, 28);
            this.btnRegBlack.TabIndex = 2;
            this.btnRegBlack.Text = "Đăng ký biển số cảnh báo";
            this.btnRegBlack.UseVisualStyleBackColor = true;
            this.btnRegBlack.Click += new System.EventHandler(this.btnRegBlack_Click);
            // 
            // pager
            // 
            this.pager.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.pager.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pager.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pager.Location = new System.Drawing.Point(0, 604);
            this.pager.Name = "pager";
            this.pager.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.pager.PageSize = 100;
            this.pager.Size = new System.Drawing.Size(1000, 36);
            this.pager.TabIndex = 1;
            this.pager.PageRequested += new System.EventHandler<int>(this.pager_PageRequested);
            // 
            // filter
            // 
            this.filter.AutoSize = true;
            this.filter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.filter.Dock = System.Windows.Forms.DockStyle.Top;
            this.filter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.filter.Location = new System.Drawing.Point(0, 36);
            this.filter.Name = "filter";
            this.filter.Padding = new System.Windows.Forms.Padding(8, 6, 8, 4);
            this.filter.Size = new System.Drawing.Size(1000, 163);
            this.filter.TabIndex = 2;
            this.filter.SearchClicked += new System.EventHandler(this.filter_SearchClicked);
            this.filter.ExportClicked += new System.EventHandler<STM_AnNinh.Core.Reports.Export.ExportFormat>(this.filter_ExportClicked);
            this.filter.SourceChanged += new System.EventHandler(this.filter_SourceChanged);
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(159)))));
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1000, 36);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "BÁO CÁO SỰ KIỆN";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // EventReportForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.split);
            this.Controls.Add(this.pager);
            this.Controls.Add(this.filter);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "EventReportForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "BÁO CÁO SỰ KIỆN";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.EventReportForm_KeyDown);
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            this.split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.preview.ResumeLayout(false);
            this.preview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPlate)).EndInit();
            this.flowActions.ResumeLayout(false);
            this.flowActions.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip menu;
        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.TableLayoutPanel preview;
        private System.Windows.Forms.PictureBox picMain;
        private System.Windows.Forms.PictureBox picPlate;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnDetail;
        private System.Windows.Forms.Button btnRegBlack;
        private STM_AnNinh.Controls.Reports.ReportPager pager;
        private STM_AnNinh.Controls.Reports.ReportFilterBar filter;
        private System.Windows.Forms.Label lblTitle;
    }
}
