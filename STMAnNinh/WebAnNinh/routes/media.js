// Tải hộ ảnh / video nằm trên máy xử lý khác (http://<máy xử lý>:85, như phần mềm C#) hoặc trên máy ảnh riêng (IMAGE_URL).
// Đi qua web để trình duyệt không chặn (web chạy HTTPS, máy xử lý chỉ có HTTP) và người xem không cần vào được mạng máy xử lý.
const express = require('express');
const http = require('http');
const router = express.Router();
const { isLoggedIn } = require('../middleware');
const { signHost } = require('../utils/media');
const vms = require('../utils/vms');
const clip = require('../utils/clip');

const PORT = parseInt(process.env.IMAGE_PORT, 10) || 85;
const TIMEOUT = 15000;
const PASS_HEADERS = ['content-type', 'content-length', 'content-range', 'accept-ranges', 'last-modified', 'etag'];

router.get(/^\/remote-media\/([A-Za-z0-9.-]+(?::\d{1,5})?)\/([a-f0-9]{16})\/(.+)$/, isLoggedIn, function (req, res) {
    var host = req.params[0], file = req.params[2];
    var parts = file.split('/');
    var address = host.split(':'), port = +address[1] || PORT;
    if (req.params[1] !== signHost(host) || file.indexOf('\\') !== -1 || parts.indexOf('..') !== -1 || !/\.(jpe?g|png|bmp|mp4)$/i.test(file))
        return res.sendStatus(404);

    forward(req, res, { host: address[0], port: port, path: '/' + parts.map(encodeURIComponent).join('/') });
});

// onDenied: gọi khi máy đích trả 401 (token hết hạn)
function forward(req, res, target, onDenied) {
    var headers = {};
    ['range', 'if-modified-since', 'if-none-match'].forEach(function (h) { if (req.headers[h]) headers[h] = req.headers[h]; });
    var upstream = http.request(Object.assign({ method: req.method, headers: headers, timeout: TIMEOUT }, target), function (remote) {
        if (remote.statusCode === 401 && onDenied) {
            remote.resume();
            return onDenied();
        }
        if ([200, 206, 304, 416].indexOf(remote.statusCode) === -1) {
            remote.resume();
            return res.sendStatus(404);
        }
        res.status(remote.statusCode);
        PASS_HEADERS.forEach(function (h) { if (remote.headers[h]) res.setHeader(h, remote.headers[h]); });
        remote.pipe(res);
    });
    upstream.on('timeout', function () { upstream.destroy(new Error('quá thời gian chờ')); });
    upstream.on('error', function (err) {
        if (res.destroyed) return;
        console.log('Không tải được ảnh/video từ máy ' + target.host + ':' + target.port + ': ' + err.message);
        if (!res.headersSent) res.sendStatus(404); else res.destroy();
    });
    upstream.end();
    res.on('close', function () { upstream.destroy(); });   // người xem đóng giữa chừng (tua video)
}

// ---------------- video của máy ghi hình (VMS) ----------------
const API_PORT = parseInt(process.env.VMS_API_PORT, 10) || 10243;
const RECORD_PORT = parseInt(process.env.VMS_RECORD_PORT, 10) || 10248;
const tokens = {};   // máy ghi hình -> token đăng nhập (giữ ở máy web, không gửi cho trình duyệt)

async function login(host) {
    try {
        var r = await fetch('http://' + host + ':' + API_PORT + '/vms/get_token', {
            method: 'POST', headers: { 'content-type': 'application/json' }, signal: AbortSignal.timeout(5000),
            body: JSON.stringify({ username: process.env.VMS_USER, password: process.env.VMS_PASSWORD })
        });
        var json = await r.json();
        var token = json && json.data && json.data.token;
        if (!token) console.log('Máy ghi hình ' + host + ' không cấp token: ' + (json && (json.msg || json.code)));
        return token || '';
    } catch (err) {
        console.log('Không đăng nhập được máy ghi hình ' + host + ': ' + err.message);
        return '';
    }
}

// địa chỉ file ghi hình trên máy VMS, kèm token
function recordPath(location, token) {
    return '/record/' + location.replace(/\\/g, '/').split('/').map(function (p) { return encodeURIComponent(p).replace(/%3A/g, ':'); }).join('/') +
        '?token=' + encodeURIComponent(token);
}

// gửi riêng đoạn [from, to] (giây) đã cắt; token hết hạn thì đăng nhập lại và thử thêm một lần
async function sendClip(req, res, host, location, from, seconds) {
    var source = async function () {
        var token = tokens[host] || (tokens[host] = await login(host));
        if (!token) throw new Error('không có token');
        return 'http://' + host + ':' + RECORD_PORT + recordPath(location, token);
    };
    var key = host + '\n' + location;
    try {
        var file = await clip.cut(key, from, seconds, source).catch(function () {
            delete tokens[host];
            return clip.cut(key, from, seconds, source);
        });
        res.sendFile(file, function (err) { if (err && !res.headersSent) res.sendStatus(404); });
    } catch (err) {
        console.log('Không cắt được video của máy ghi hình ' + host + ': ' + err.message);
        if (!res.headersSent) res.sendStatus(404);
    }
}

async function sendRecording(req, res, host, location, retry) {
    var token = tokens[host] || (tokens[host] = await login(host));
    if (!token) return res.sendStatus(404);
    forward(req, res, { host: host, port: RECORD_PORT, path: recordPath(location, token) }, function () {
        delete tokens[host];
        if (retry) return sendRecording(req, res, host, location, false);
        res.sendStatus(404);
    });
}

router.get(/^\/vms-video\/([A-Za-z0-9.-]+)\/([a-f0-9]{16})\/([A-Za-z0-9_-]+)$/, isLoggedIn, function (req, res) {
    var host = req.params[0], location = Buffer.from(req.params[2], 'base64url').toString('utf8');
    if (!vms.enabled() || req.params[1] !== vms.sign(host, location)) return res.sendStatus(404);
    var from = parseInt(req.query.from, 10), seconds = parseInt(req.query.to, 10) - from;
    if (clip.available() && from >= 0 && seconds > 0 && seconds <= 120) return sendClip(req, res, host, location, from, seconds);
    sendRecording(req, res, host, location, true);
});

module.exports = router;
