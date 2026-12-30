using System;
using System.Collections.Generic;
using System.Globalization;
using GMap.NET;
using GMap.NET.Geometry;

namespace STM_AnNinh.Core.Maps
{
    /// <summary>
    /// Trang báº£n Ä‘á»“ cá»§a mÃ¡y chá»§ trong máº¡ng LAN (MapLibre váº½ tá»« dá»¯ liá»‡u vector, cÃ³ tÃªn Ä‘Æ°á»ng vÃ  Ä‘á»‹a Ä‘iá»ƒm),
    /// má»Ÿ trong trÃ¬nh duyá»‡t nhÃºng (xem WebMapView). Trang Ä‘Ã³ khai bÃ¡o biáº¿n toÃ n cá»¥c "map" vÃ  khung bÃªn trÃ¡i "#sidebar".
    /// </summary>
    public static class MapWebPage
    {
        /// <summary>Tin nháº¯n trang gá»­i vá» khi báº¥m Esc trÃªn báº£n Ä‘á»“.</summary>
        public const string CloseMessage = "close";

        /// <summary>Äáº§u tin nháº¯n trang gá»­i vá» khi báº¥m chuá»™t pháº£i chá»n Ä‘iá»ƒm: "pick:vÄ© Ä‘á»™,kinh Ä‘á»™".</summary>
        public const string PickPrefix = "pick:";

        /// <summary>Äáº§u tin nháº¯n trang gá»­i vá» khi báº¥m Ä‘Ãºp vÃ o má»™t Ä‘iá»ƒm hÃ nh trÃ¬nh: "open:index".</summary>
        public const string OpenPrefix = "open:";

        /// <summary>Äá»‹a chá»‰ trang báº£n Ä‘á»“ (gá»‘c cá»§a mÃ¡y chá»§); chuá»—i rá»—ng khi chÆ°a cáº¥u hÃ¬nh.</summary>
        public static string Url(string address)
        {
            string template = MapServer.TileTemplate(address);
            if (template == "") return "";
            return new Uri(MapServer.TileUrl(template, 0, 0, 0)).GetLeftPart(UriPartial.Authority) + "/";
        }

        /// <summary>
        /// Script cháº¡y sau khi trang táº£i xong: chá»‰ Ä‘á»ƒ láº¡i báº£n Ä‘á»“, bá» cÃ¡c camera minh há»a cÃ³ sáºµn trÃªn trang
        /// Ä‘á»ƒ khÃ´ng nháº§m vá»›i camera tháº­t. Káº¿t quáº£ lÃ  true khi báº£n Ä‘á»“ váº½ Ä‘Æ°á»£c.
        /// compact: Ã´ nhá», áº©n cáº£ nÃºt phÃ³ng to thu nhá». pickable: báº¥m chuá»™t pháº£i Ä‘á»ƒ chá»n Ä‘iá»ƒm.
        /// </summary>
        public static string PrepareScript(bool compact, bool pickable)
        {
            return Prepare.Replace("$compact", compact ? "true" : "false").Replace("$pickable", pickable ? "true" : "false")
                .Replace("$close", CloseMessage).Replace("$pick", PickPrefix).Replace("$open", OpenPrefix);
        }

        /// <summary>Váº½ hÃ nh trÃ¬nh lÃªn báº£n Ä‘á»“ (thay hÃ nh trÃ¬nh Ä‘ang cÃ³).</summary>
        public static string TrackScript(IList<TrackPoint> points, int active)
        {
            return "return window.appTrack(" + STM_AnNinh.Core.Common.Json.Serialize(points) + ", " + active.ToString(CultureInfo.InvariantCulture) + ");";
        }

        /// <summary>ÄÆ°a báº£n Ä‘á»“ tá»›i Ä‘iá»ƒm (pin: cáº¯m ghim táº¡i Ä‘Ã³); xong khi báº£n Ä‘á»“ á»Ÿ chá»— má»›i Ä‘Ã£ váº½.</summary>
        public static string MoveScript(PointLatLng point, int zoom, bool pin)
        {
            return string.Format(CultureInfo.InvariantCulture,
                "return window.appMove({0}, {1}, {2}, {3});", point.Lng, point.Lat, zoom, pin ? "true" : "false");
        }

        const string Prepare = @"
return new Promise(function (resolve) {
    var tries = 0;
    function prepare(m) {
        var css = document.createElement('style');
        css.textContent = '#sidebar, .maplibregl-ctrl-fullscreen { display: none !important; }'
            + ($compact ? ' .maplibregl-control-container { display: none !important; }' : '');
        document.head.appendChild(css);
        var full = document.querySelector('.maplibregl-ctrl-fullscreen');
        if (full) full.parentElement.style.display = 'none';
        m.resize();

        var pin = null;
        window.appPin = function (lngLat) {
            if (pin) pin.remove();
            pin = lngLat ? new maplibregl.Marker({ color: '#e53935' }).setLngLat(lngLat).addTo(m) : null;
        };
        window.appMove = function (lng, lat, zoom, showPin) {
            m.resize();
            m.jumpTo({ center: [lng, lat], zoom: zoom });
            window.appPin(showPin ? [lng, lat] : null);
            return new Promise(function (done) {
                var n = 0, wait = setInterval(function () {
                    if (m.loaded() || ++n > 100) { clearInterval(wait); done(true); }
                }, 50);
            });
        };
        // ----- hÃ nh trÃ¬nh -----
        var trackMarkers = [], trackKey = '';
        window.appTrack = function (points, active) {
            m.resize();
            window.appPin(null);
            trackMarkers.forEach(function (t) { t.remove(); });
            trackMarkers = [];
            function add(marker) { trackMarkers.push(marker.addTo(m)); return marker; }
            function el(tag, style, text) {
                var e = document.createElement(tag);
                e.style.cssText = style;
                if (text) e.textContent = text;
                return e;
            }

            var line = { type: 'Feature', geometry: { type: 'LineString', coordinates: points.map(function (p) { return [p.lng, p.lat]; }) } };
            if (m.getSource('track')) m.getSource('track').setData(line);
            else {
                m.addSource('track', { type: 'geojson', data: line });
                m.addLayer({ id: 'track', type: 'line', source: 'track', layout: { 'line-cap': 'round', 'line-join': 'round' },
                    paint: { 'line-color': '#00008b', 'line-width': 4 } });
            }

            // mÅ©i tÃªn chá»‰ hÆ°á»›ng á»Ÿ giá»¯a má»—i Ä‘oáº¡n
            for (var i = 1; i < points.length; i++) {
                var a = maplibregl.MercatorCoordinate.fromLngLat([points[i - 1].lng, points[i - 1].lat]);
                var b = maplibregl.MercatorCoordinate.fromLngLat([points[i].lng, points[i].lat]);
                if (a.x === b.x && a.y === b.y) continue;
                var middle = new maplibregl.MercatorCoordinate((a.x + b.x) / 2, (a.y + b.y) / 2).toLngLat();
                var arrow = el('div', 'width:0;height:0;border-left:8px solid transparent;border-right:8px solid transparent;border-bottom:15px solid #00008b;');
                add(new maplibregl.Marker({ element: arrow, rotationAlignment: 'map',
                    rotation: Math.atan2(b.x - a.x, a.y - b.y) * 180 / Math.PI }).setLngLat(middle));
            }

            // cÃ¡c sá»± kiá»‡n cÃ¹ng tá»a Ä‘á»™ gá»™p vÃ o má»™t Ä‘iá»ƒm
            var places = {}, order = [];
            points.forEach(function (p) {
                var key = p.lat + ',' + p.lng;
                if (!places[key]) { places[key] = []; order.push(key); }
                places[key].push(p);
            });
            order.forEach(function (key) {
                var list = places[key], chosen = list.filter(function (p) { return p.index === active; })[0];
                var label = list.map(function (p) { return p.number; });
                if (label.length > 4) label = label.slice(0, 3).concat('â€¦');
                var badge = el('div', 'min-width:26px;height:26px;padding:0 5px;border-radius:13px;box-sizing:border-box;cursor:pointer;'
                    + 'border:2px solid #fff;box-shadow:0 1px 4px rgba(0,0,0,.5);color:#fff;font:bold 12px/22px Segoe UI,sans-serif;text-align:center;'
                    + 'background:' + (chosen ? '#e53935' : '#1565c0'), label.join(', '));

                var box = el('div', 'color:#1f2937;font:12px Segoe UI,sans-serif;max-height:180px;overflow:auto;');
                list.forEach(function (p) {
                    var row = el('div', 'padding:2px 0;cursor:pointer;');
                    row.appendChild(el('div', 'font-weight:600;', p.title));
                    row.appendChild(el('div', '', p.detail));
                    row.ondblclick = function () { CefSharp.PostMessage('$open' + p.index); };
                    box.appendChild(row);
                });
                var popup = new maplibregl.Popup({ offset: 16, closeButton: false, closeOnClick: false }).setDOMContent(box);
                var position = [list[0].lng, list[0].lat], pinned = !!chosen;
                function open() { if (!popup.isOpen()) { popup.setLngLat(position).addTo(m); trackMarkers.push(popup); } }
                badge.onmouseenter = open;
                badge.onmouseleave = function () { if (!pinned) popup.remove(); };
                badge.onclick = function (e) { e.stopPropagation(); pinned = !pinned; if (pinned) open(); else popup.remove(); };
                badge.ondblclick = function (e) {
                    e.stopPropagation();
                    CefSharp.PostMessage('$open' + (chosen || list[0]).index);
                };
                var marker = add(new maplibregl.Marker({ element: badge }).setLngLat(position));
                if (chosen) { marker.getElement().style.zIndex = 2; open(); }
            });

            // hÃ nh trÃ¬nh má»›i thÃ¬ thu phÃ³ng cho vá»«a; chá»‰ Ä‘á»•i Ä‘iá»ƒm Ä‘ang chá»n thÃ¬ Ä‘Æ°a nÃ³ ra giá»¯a
            var newKey = JSON.stringify(points.map(function (p) { return [p.lat, p.lng, p.number]; }));
            var activePoint = points.filter(function (p) { return p.index === active; })[0];
            if (activePoint) m.jumpTo({ center: [activePoint.lng, activePoint.lat], zoom: newKey === trackKey ? m.getZoom() : 16 });
            else if (points.length) {
                var bounds = new maplibregl.LngLatBounds();
                points.forEach(function (p) { bounds.extend([p.lng, p.lat]); });
                m.fitBounds(bounds, { padding: 60, maxZoom: 16, animate: false });
            }
            trackKey = newKey;

            return new Promise(function (done) {
                var n = 0, wait = setInterval(function () {
                    if (m.loaded() || ++n > 100) { clearInterval(wait); done(true); }
                }, 50);
            });
        };
        document.addEventListener('keydown', function (e) { if (e.key === 'Escape') CefSharp.PostMessage('$close'); });
        if ($pickable) m.on('contextmenu', function (e) {
            window.appPin(e.lngLat);
            CefSharp.PostMessage('$pick' + e.lngLat.lat.toFixed(6) + ',' + e.lngLat.lng.toFixed(6));
        });
    }
    // Chá»‰ cáº§n kiá»ƒu báº£n Ä‘á»“ Ä‘Ã£ náº¡p lÃ  Ä‘Æ°a tá»›i Ä‘iá»ƒm cáº§n xem ngay, khÃ´ng chá» váº½ xong vá»‹ trÃ­ máº·c Ä‘á»‹nh cá»§a trang.
    var timer = setInterval(function () {
        var m = typeof map !== 'undefined' && map && map.jumpTo ? map : null;
        var styled = false;
        try { styled = !!(m && m.getStyle()); } catch (e) { }
        if (styled) {
            clearInterval(timer);
            prepare(m);
            // camera minh há»a cÃ³ thá»ƒ Ä‘Æ°á»£c trang thÃªm sau: gá»¡ ngay khi xuáº¥t hiá»‡n
            function removeDemo() {
                document.querySelectorAll('.maplibregl-marker').forEach(function (e) {
                    if (e.textContent.indexOf('ðŸ“¹') >= 0) e.remove();
                });
            }
            removeDemo();
            new MutationObserver(removeDemo).observe(m.getContainer(), { childList: true, subtree: true });
            resolve(true);
        } else if (++tries > 300) {
            clearInterval(timer);
            resolve(false);
        }
    }, 50);
});";
    }
}
