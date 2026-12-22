// Bản đồ có ghim tại tọa độ sự kiện (Leaflet, ô bản đồ lấy qua /map-tiles, xem routes/map.js).
(function () {
    var map, pin;

    window.showEventMap = function (element, lat, lng) {
        if (!map) {
            map = L.map(element);
            L.tileLayer('/map-tiles/{z}/{x}/{y}.png', { maxZoom: 19, attribution: '© OpenStreetMap contributors' }).addTo(map);
            pin = L.circleMarker([lat, lng], { radius: 9, color: '#fff', weight: 2, fillColor: '#e53935', fillOpacity: 1 });
        }
        map.setView([lat, lng], 16);
        pin.setLatLng([lat, lng]).addTo(map);
        return map;
    };

    // trang /map: hiện ngay
    var page = document.getElementById('map');
    if (page && page.getAttribute('data-lat')) window.showEventMap(page, +page.getAttribute('data-lat'), +page.getAttribute('data-lng'));
})();
