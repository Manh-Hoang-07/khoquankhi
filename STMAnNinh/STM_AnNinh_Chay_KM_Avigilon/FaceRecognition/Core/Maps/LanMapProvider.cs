using System;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.Projections;

namespace STM_AnNinh.Core.Maps
{
    /// <summary>Lấy ô bản đồ cho GMap từ máy chủ trong mạng LAN (xem MapServer), không cần internet.</summary>
    public sealed class LanMapProvider : GMapProvider
    {
        public static readonly LanMapProvider Instance = new LanMapProvider();

        readonly Guid id = new Guid("6F1B2C9E-4A57-4D0B-9C3E-2E8A7D5B1F64");
        GMapProvider[] overlays;

        /// <summary>Đường dẫn mẫu {z}/{x}/{y} đang dùng.</summary>
        public string Template = "";

        LanMapProvider()
        {
            MaxZoom = MapView.MaxZoom;
            // máy chủ ở ngay trong mạng LAN: không lưu ô xuống đĩa, để đổi địa chỉ không bị hiện ô cũ
            BypassCache = true;
        }

        public override Guid Id { get { return id; } }
        public override string Name { get { return "LanMap"; } }
        public override PureProjection Projection { get { return MercatorProjection.Instance; } }

        public override GMapProvider[] Overlays
        {
            get { return overlays ?? (overlays = new GMapProvider[] { this }); }
        }

        public override PureImage GetTileImage(GPoint pos, int zoom)
        {
            return Template == "" ? null : GetTileImageUsingHttp(MapServer.TileUrl(Template, zoom, pos.X, pos.Y));
        }
    }
}
