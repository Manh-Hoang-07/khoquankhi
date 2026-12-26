namespace STM_AnNinh.Forms.Reports.Common
{
    partial class ImageReportForm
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
            this.tiles = new STM_AnNinh.Controls.Reports.ImageTileGrid();
            this.pager = new STM_AnNinh.Controls.Reports.ReportPager();
            this.filter = new STM_AnNinh.Controls.Reports.ReportFilterBar();
            this.SuspendLayout();
            // 
            // menu
            // 
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(61, 4);
            this.menu.Opening += new System.ComponentModel.CancelEventHandler(this.menu_Opening);
            // 
            // tiles
            // 
            this.tiles.AutoScroll = true;
            this.tiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.tiles.ContextMenuStrip = this.menu;
            this.tiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tiles.Location = new System.Drawing.Point(0, 203);
            this.tiles.Name = "tiles";
            this.tiles.Padding = new System.Windows.Forms.Padding(6);
            this.tiles.Size = new System.Drawing.Size(1000, 401);
            this.tiles.TabIndex = 0;
            this.tiles.ItemActivated += new System.EventHandler<STM_AnNinh.Core.Reports.EventItem>(this.tiles_ItemActivated);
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
            this.filter.Padding = new System.Windows.Forms.Padding(12, 8, 12, 10);
            this.filter.ShowDeletedOption = true;
            this.filter.Size = new System.Drawing.Size(1000, 203);
            this.filter.TabIndex = 2;
            this.filter.SearchClicked += new System.EventHandler(this.filter_SearchClicked);
            this.filter.ExportClicked += new System.EventHandler<STM_Shared.Reports.ExportFormat>(this.filter_ExportClicked);
            // 
            // 
            // 
            // ImageReportForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.tiles);
            this.Controls.Add(this.pager);
            this.Controls.Add(this.filter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "ImageReportForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "BÁO CÁO ẢNH";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ImageReportForm_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip menu;
        private STM_AnNinh.Controls.Reports.ImageTileGrid tiles;
        private STM_AnNinh.Controls.Reports.ReportPager pager;
        private STM_AnNinh.Controls.Reports.ReportFilterBar filter;
    }
}
