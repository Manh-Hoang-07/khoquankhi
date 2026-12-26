// Máy chủ bản đồ trong mạng LAN (ảnh ô bản đồ {z}/{x}/{y}), cùng cách với phần mềm (Core/Maps/MapServer.cs).
// MAP_URL: chỉ cần "http://máy:cổng", hoặc cả đường dẫn mẫu có {z} {x} {y}. Không khai thì cửa sổ chi tiết dùng Google Maps.
const DEFAULT_TILE_PATH = '/styles/light/{z}/{x}/{y}.png';

function tileUrl(template, z, x, y) {
    return template.replace('{z}', z).replace('{x}', x).replace('{y}', y);
}

// đường dẫn mẫu; chuỗi rỗng khi chưa khai hoặc sai dạng
function tileTemplate(address) {
    var url = String(address || '').trim();
    if (!url) return '';
    if (url.indexOf('://') < 0) url = 'http://' + url;
    if (url.indexOf('{z}') < 0) url = url.replace(/\/+$/, '') + DEFAULT_TILE_PATH;
    if (url.indexOf('{x}') < 0 || url.indexOf('{y}') < 0) return '';
    try { return /^https?:$/.test(new URL(tileUrl(url, 0, 0, 0)).protocol) ? url : ''; }
    catch (e) { return ''; }
}

module.exports = { tileTemplate, tileUrl };
