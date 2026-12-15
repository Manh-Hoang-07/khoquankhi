namespace STM_AnNinh.Forms.Maps
{
    partial class LocationMapForm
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
            this.map = new GMap.NET.WindowsForms.GMapControl();
            this.browser = new CefSharp.WinForms.ChromiumWebBrowser();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblCoordinates = new System.Windows.Forms.Label();
            this.lblAttribution = new System.Windows.Forms.Label();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            //
            // map
            //
            this.map.Bearing = 0F;
            this.map.CanDragMap = true;
            this.map.Dock = System.Windows.Forms.DockStyle.Fill;
            this.map.DragButton = System.Windows.Forms.MouseButtons.Left;
            this.map.EmptyTileColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.map.GrayScaleMode = false;
            this.map.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.map.LevelsKeepInMemory = 5;
            this.map.MarkersEnabled = true;
            this.map.MaxZoom = 19;
            this.map.MinZoom = 5;
            this.map.MouseWheelZoomEnabled = true;
            this.map.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            this.map.Name = "map";
            this.map.NegativeMode = false;
            this.map.PolygonsEnabled = true;
            this.map.RetryLoadTile = 0;
            this.map.RoutesEnabled = true;
            this.map.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.map.ShowCenter = false;
            this.map.ShowTileGridLines = false;
            this.map.TabIndex = 0;
            this.map.Zoom = 16D;
            //
            // browser
            //
            this.browser.ActivateBrowserOnCreation = false;
            this.browser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.browser.Name = "browser";
            this.browser.TabIndex = 2;
            //
            // panelBottom
            //
            this.panelBottom.BackColor = System.Drawing.Color.White;
            this.panelBottom.Controls.Add(this.lblCoordinates);
            this.panelBottom.Controls.Add(this.lblAttribution);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.panelBottom.Size = new System.Drawing.Size(900, 30);
            this.panelBottom.TabIndex = 1;
            //
            // lblCoordinates
            //
            this.lblCoordinates.AutoSize = true;
            this.lblCoordinates.Location = new System.Drawing.Point(12, 7);
            this.lblCoordinates.Name = "lblCoordinates";
            this.lblCoordinates.Text = "—";
            //
            // lblAttribution
            //
            this.lblAttribution.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblAttribution.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblAttribution.Name = "lblAttribution";
            this.lblAttribution.Size = new System.Drawing.Size(340, 30);
            this.lblAttribution.Text = "© OpenStreetMap contributors, Silver Sea Software";
            this.lblAttribution.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // LocationMapForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.map);
            this.Controls.Add(this.browser);
            this.Controls.Add(this.panelBottom);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.MinimizeBox = false;
            this.Name = "LocationMapForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bản đồ";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LocationMapForm_KeyDown);
            this.Shown += new System.EventHandler(this.LocationMapForm_Shown);
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private GMap.NET.WindowsForms.GMapControl map;
        private CefSharp.WinForms.ChromiumWebBrowser browser;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblCoordinates;
        private System.Windows.Forms.Label lblAttribution;
    }
}
