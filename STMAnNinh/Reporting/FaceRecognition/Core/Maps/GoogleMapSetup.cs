using System.Windows.Forms;
using GMap.NET;
using GMap.NET.CacheProviders;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Core.Maps
{
    /// <summary>Cấu hình chung cho các khung bản đồ Google (GMap). Chỉ gọi khi Tùy chọn đang chọn Google Maps.</summary>
    public static class GoogleMapSetup
    {
        public static void Apply(GMapControl map)
        {
            GMapProviders.GoogleMap.ApiKey = AppState.configs == null ? "" : AppState.configs.googleMapsApiKey;
            GMaps.Instance.Mode = AccessMode.ServerAndCache;
            map.CacheLocation = @"cache";
            map.MinZoom = 5;
            map.MaxZoom = 20;
            map.DragButton = MouseButtons.Left;
            map.ShowCenter = false;
            map.MapProvider = GMapProviders.GoogleMap;
        }
    }
}
