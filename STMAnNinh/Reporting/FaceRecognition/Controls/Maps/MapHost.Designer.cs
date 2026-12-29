namespace STM_KhaiThac_AnNinh.Controls.Maps
{
    partial class MapHost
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
            this.webMap = new STM_KhaiThac_AnNinh.Controls.Maps.WebMapView();
            this.googleMap = new GMap.NET.WindowsForms.GMapControl();
            this.SuspendLayout();
            //
            // webMap
            //
            this.webMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webMap.Name = "webMap";
            this.webMap.TabIndex = 0;
            //
            // googleMap
            //
            this.googleMap.Bearing = 0F;
            this.googleMap.CanDragMap = true;
            this.googleMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.googleMap.EmptyTileColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.googleMap.GrayScaleMode = false;
            this.googleMap.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.googleMap.LevelsKeepInMemory = 5;
            this.googleMap.MarkersEnabled = true;
            this.googleMap.MaxZoom = 20;
            this.googleMap.MinZoom = 2;
            this.googleMap.MouseWheelZoomEnabled = true;
            this.googleMap.MouseWheelZoomType = GMap.NET.Controls.MouseWheelZoomType.MousePositionAndCenter;
            this.googleMap.Name = "googleMap";
            this.googleMap.NegativeMode = false;
            this.googleMap.PolygonsEnabled = true;
            this.googleMap.RetryLoadTile = 0;
            this.googleMap.RoutesEnabled = true;
            this.googleMap.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.googleMap.SelectedAreaFillColor = System.Drawing.Color.FromArgb(33, 65, 105, 225);
            this.googleMap.ShowTileGridLines = false;
            this.googleMap.TabIndex = 1;
            this.googleMap.Visible = false;
            this.googleMap.Zoom = 12D;
            //
            // MapHost
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.webMap);
            this.Controls.Add(this.googleMap);
            this.Name = "MapHost";
            this.Size = new System.Drawing.Size(256, 190);
            this.ResumeLayout(false);

        }

        #endregion

        private STM_KhaiThac_AnNinh.Controls.Maps.WebMapView webMap;
        private GMap.NET.WindowsForms.GMapControl googleMap;
    }
}
