// Ảnh, video và tọa độ của một sự kiện, dùng chung cho các báo cáo.
const crypto = require('crypto');
const os = require('os');
const fs = require('fs');

// máy đang chạy web (ảnh nằm ngay trên đĩa, được app.js phát trực tiếp)
function isThisMachine(ip) {
    if (!ip || ['127.0.0.1', 'localhost', '::1'].indexOf(ip) !== -1) return true;
    var nets = os.networkInterfaces();
    return Object.keys(nets).some(function (n) { return nets[n].some(function (a) { return a.address === ip; }); });
}

// "ip" hoặc "ip:port" (tên máy cũng được)
const HOST_PORT = /^[A-Za-z0-9.-]+(:\d{1,5})?$/;
var badServer;

// máy ảnh riêng khai trong IMAGE_URL: nếu có, MỌI ảnh/video lấy từ đây, bất kể máy xử lý nào ghi sự kiện
function imageServer() {
    var v = String(process.env.IMAGE_URL || '').trim().replace(/^http:\/\//i, '').replace(/\/+$/, '');
    if (v && !HOST_PORT.test(v)) {
        if (v !== badServer) console.log('IMAGE_URL không đúng dạng http://ip:port, bỏ qua');
        badServer = v;
        return '';
    }
    return v;
}

// chữ ký cho địa chỉ máy xử lý: web chỉ tải hộ từ máy mà chính nó đã đưa vào link, không phải địa chỉ tùy ý
function signHost(host) {
    return crypto.createHmac('sha256', process.env.SESSION_SECRET || '').update('media:' + host).digest('hex').slice(0, 16);
}

// "D:\\DuLieuAnh\\2026_...\\a.jpg" -> link cho trình duyệt. Giống phần mềm: sự kiện của máy xử lý khác thì lấy
// http://<máy xử lý>:85/<phần sau thư mục DuLieuAnh*>, ở đây web tải hộ qua /remote-media (xem routes/media.js).
function imageLink(path, host) {
    if (typeof path !== 'string' || !path) return '';
    var m = path.match(/^[A-Za-z]:[\\/]+DuLieuAnh[A-Za-z]*[\\/]+(.+)$/i);
    if (!m) return path;
    var server = imageServer();
    host = server || String(host || '').trim();
    if (!server && (isThisMachine(host) || !HOST_PORT.test(host))) return m[1];
    return '/remote-media/' + host + '/' + signHost(host) + '/' + m[1].split(/[\\/]+/).map(encodeURIComponent).join('/');
}

// chiều ngược lại, cho dịch vụ khuôn mặt (nhận đường dẫn trên đĩa của máy xử lý)
function diskPath(link, root) {
    if (!link || /^[A-Za-z]:/.test(link)) return link;
    var rel = String(link).replace(/^\/remote-media\/[^/]+\/[a-f0-9]+\//, '').replace(/^https?:\/\/[^/\\]+/, '').replace(/^[\\/]+/, '');
    try { rel = decodeURIComponent(rel); } catch (e) { /* tên file có dấu % */ }
    rel = rel.replace(/\//g, '\\');
    if (fs.existsSync(root + rel) || rel.split('\\').indexOf('..') !== -1) return root + rel;
    // ảnh của camera lưu ở ổ khác: tìm trong <ổ>:\DuLieuAnh
    var drive = 'CDEFGHIJKLMNOPQRSTUVWXYZ'.split('').find(function (d) { return fs.existsSync(d + ':\\DuLieuAnh\\' + rel); });
    return drive ? drive + ':\\DuLieuAnh\\' + rel : root + rel;
}

// "vĩ độ, kinh độ"; rỗng khi thiếu hoặc bằng 0 (camera chưa gắn tọa độ)
function formatGps(lat, lon) {
    var a = parseFloat(String(lat == null ? '' : lat).replace(',', '.'));
    var b = parseFloat(String(lon == null ? '' : lon).replace(',', '.'));
    if (!isFinite(a) || !isFinite(b) || (a === 0 && b === 0)) return '';
    return +a.toFixed(6) + ', ' + +b.toFixed(6);
}

// Giống phần mềm khai thác: video là file .mp4 nằm cạnh ảnh toàn cảnh (<ảnh>.mp4)
function videoOfImage(imageLink) {
    return imageLink ? imageLink + '.mp4' : '';
}

module.exports = { formatGps, videoOfImage, imageLink, diskPath, signHost };
