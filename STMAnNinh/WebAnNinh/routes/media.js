// Tải hộ ảnh / video nằm trên máy xử lý khác (http://<máy xử lý>:85, như phần mềm C#) hoặc trên máy ảnh riêng (IMAGE_URL).
// Đi qua web để trình duyệt không chặn (web chạy HTTPS, máy xử lý chỉ có HTTP) và người xem không cần vào được mạng máy xử lý.
const express = require('express');
const http = require('http');
const router = express.Router();
const { isLoggedIn } = require('../middleware');
const { signHost } = require('../utils/media');
const vms = require('../utils/vms');
const clip = require('../utils/clip');
const log = require('../utils/vmsLog');
const alertVideoLog = require('../utils/alertVideoLog');

const PORT = parseInt(process.env.IMAGE_PORT, 10) || 85;
const TIMEOUT = 15000;
const PASS_HEADERS = ['content-type', 'content-length', 'content-range', 'accept-ranges', 'last-modified', 'etag'];

router.get(/^\/remote-media\/([A-Za-z0-9.-]+(?::\d{1,5})?)\/([a-f0-9]{16})\/(.+)$/, isLoggedIn, function (req, res) {
    var host = req.params[0], file = req.params[2];
    var parts = file.split('/');
    var address = host.split(':'), port = +address[1] || PORT;
    var isAlertVideo = /\.mp4$/i.test(file);
    var details = { method: req.method, host: host, port: port, file: file };
    if (req.params[1] !== signHost(host)) {
        if (isAlertVideo) alertVideoLog.warn('proxy.request_rejected', Object.assign({ reason: 'invalid_signature' }, details));
        return res.sendStatus(404);
    }
    if (file.indexOf('\\') !== -1 || parts.indexOf('..') !== -1 || !/\.(jpe?g|png|bmp|mp4)$/i.test(file)) {
        if (isAlertVideo) alertVideoLog.warn('proxy.request_rejected', Object.assign({ reason: 'invalid_media_path' }, details));
        return res.sendStatus(404);
    }

    forward(req, res, { host: address[0], port: port, path: '/' + parts.map(encodeURIComponent).join('/') },
        null, isAlertVideo ? 'alert_video' : null);
});

router.post('/media-playback-diagnostic', isLoggedIn, function (req, res) {
    var body = req.body || {};
    var mediaType = body.mediaType;
    var logger = mediaType === 'alert' ? alertVideoLog : (mediaType === 'vms' ? log : null);
    var reasons = ['url_missing', 'preflight_http', 'preflight_failed', 'play_rejected', 'video_error'];
    if (!logger || reasons.indexOf(body.reason) === -1) return res.sendStatus(400);

    logger.warn('browser.playback_diagnostic', {
        mediaType: mediaType,
        reason: body.reason,
        eventId: /^\d+$/.test(String(body.eventId || '')) ? String(body.eventId).slice(0, 20) : '',
        pointCode: /^\d+$/.test(String(body.pointCode || '')) ? String(body.pointCode).slice(0, 12) : '',
        eventCameraId: /^\d+$/.test(String(body.eventCameraId || '')) ? String(body.eventCameraId).slice(0, 12) : '',
        eventAt: String(body.eventAt || '').slice(0, 40),
        statusCode: Number.isInteger(body.statusCode) ? body.statusCode : '',
        errorName: String(body.errorName || '').slice(0, 80),
        errorCode: Number.isInteger(body.errorCode) ? body.errorCode : '',
        errorMessage: String(body.errorMessage || '').slice(0, 300),
        networkState: Number.isInteger(body.networkState) ? body.networkState : '',
        readyState: Number.isInteger(body.readyState) ? body.readyState : ''
    });
    res.sendStatus(204);
});

// onDenied: gọi khi máy đích trả 401 (token hết hạn)
function forward(req, res, target, onDenied, logContext) {
    var headers = {};
    ['range', 'if-modified-since', 'if-none-match'].forEach(function (h) { if (req.headers[h]) headers[h] = req.headers[h]; });
    var startedAt = Date.now();
    var requestLogger = logContext === 'vms' ? log : alertVideoLog;
    var eventPrefix = logContext === 'vms' ? 'record' : 'proxy';
    if (logContext) {
        requestLogger.info(eventPrefix + '.request_started', {
            host: target.host,
            port: target.port,
            file: logContext === 'alert_video' ? target.path : undefined,
            method: req.method,
            range: headers.range || ''
        });
    }
    var upstream = http.request(Object.assign({ method: req.method, headers: headers, timeout: TIMEOUT }, target), function (remote) {
        if (logContext) {
            requestLogger.info(eventPrefix + '.response_received', {
                host: target.host,
                port: target.port,
                method: req.method,
                statusCode: remote.statusCode || 0,
                contentType: remote.headers['content-type'] || '',
                contentLength: remote.headers['content-length'] || '',
                contentRange: remote.headers['content-range'] || '',
                durationMs: Date.now() - startedAt
            });
        }
        if (remote.statusCode === 401 && onDenied) {
            if (logContext) requestLogger.warn(eventPrefix + '.token_rejected', { host: target.host, port: target.port });
            remote.resume();
            return onDenied();
        }
        if ([200, 206, 304, 416].indexOf(remote.statusCode) === -1) {
            if (logContext) {
                requestLogger.warn(eventPrefix + '.unexpected_status', {
                    host: target.host,
                    port: target.port,
                    statusCode: remote.statusCode || 0
                });
            }
            remote.resume();
            return res.sendStatus(404);
        }
        res.status(remote.statusCode);
        PASS_HEADERS.forEach(function (h) { if (remote.headers[h]) res.setHeader(h, remote.headers[h]); });
        remote.pipe(res);
    });
    upstream.on('timeout', function () {
        if (logContext) requestLogger.warn(eventPrefix + '.request_timeout', { host: target.host, port: target.port, timeoutMs: TIMEOUT });
        upstream.destroy(new Error('quá thời gian chờ'));
    });
    upstream.on('error', function (err) {
        if (res.destroyed) return;
        if (logContext) {
            requestLogger.error(eventPrefix + '.request_failed', {
                host: target.host,
                port: target.port,
                code: err.code || '',
                message: err.message,
                durationMs: Date.now() - startedAt
            });
        }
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
    log.info('api.login_started', { host: host, port: API_PORT });
    var statusCode = 0;
    try {
        var r = await fetch('http://' + host + ':' + API_PORT + '/vms/get_token', {
            method: 'POST', headers: { 'content-type': 'application/json' }, signal: AbortSignal.timeout(5000),
            body: JSON.stringify({ username: process.env.VMS_USER, password: process.env.VMS_PASSWORD })
        });
        statusCode = r.status;
        if (!r.ok) {
            log.warn('api.login_http_error', { host: host, port: API_PORT, statusCode: r.status });
        }
        var json = await r.json();
        var token = json && json.data && json.data.token;
        if (!token) {
            log.warn('api.login_rejected', {
                host: host,
                port: API_PORT,
                statusCode: r.status,
                responseCode: json && json.code !== undefined ? String(json.code) : ''
            });
        } else {
            log.info('api.login_succeeded', { host: host, port: API_PORT, statusCode: r.status });
        }
        return token || '';
    } catch (err) {
        log.error('api.login_failed', {
            host: host,
            port: API_PORT,
            statusCode: statusCode,
            name: err.name || '',
            code: err.code || '',
            message: err.message
        });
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
    log.info('clip.request_started', { host: host, port: RECORD_PORT, fromSeconds: from, durationSeconds: seconds });
    try {
        var file = await clip.cut(key, from, seconds, source).catch(function (firstError) {
            log.warn('clip.first_attempt_failed_retrying_login', {
                host: host,
                code: firstError.code || '',
                message: firstError.message
            });
            delete tokens[host];
            return clip.cut(key, from, seconds, source);
        });
        log.info('clip.ready', { host: host, fromSeconds: from, durationSeconds: seconds });
        res.sendFile(file, function (err) {
            if (err) {
                log.error('clip.send_failed', { host: host, code: err.code || '', message: err.message });
                if (!res.headersSent) res.sendStatus(404);
            }
        });
    } catch (err) {
        log.error('clip.failed', {
            host: host,
            fromSeconds: from,
            durationSeconds: seconds,
            code: err.code || '',
            message: err.message
        });
        if (!res.headersSent) res.sendStatus(404);
    }
}

async function sendRecording(req, res, host, location, retry) {
    log.info('record.playback_started', {
        host: host,
        port: RECORD_PORT,
        retryAttempt: retry ? 1 : 2,
        location: location,
        range: req.headers.range || ''
    });
    var token = tokens[host] || (tokens[host] = await login(host));
    if (!token) {
        log.warn('record.playback_stopped_no_token', { host: host, retryAttempt: retry ? 1 : 2 });
        return res.sendStatus(404);
    }
    forward(req, res, { host: host, port: RECORD_PORT, path: recordPath(location, token) }, function () {
        delete tokens[host];
        if (retry) {
            log.info('record.retrying_after_token_rejection', { host: host });
            return sendRecording(req, res, host, location, false);
        }
        log.warn('record.playback_stopped_after_retry', { host: host });
        res.sendStatus(404);
    }, 'vms');
}

router.get(/^\/vms-video\/([A-Za-z0-9.-]+)\/([a-f0-9]{16})\/([A-Za-z0-9_-]+)$/, isLoggedIn, function (req, res) {
    var host = req.params[0], location = Buffer.from(req.params[2], 'base64url').toString('utf8');
    if (!vms.enabled()) {
        log.warn('http.request_rejected_vms_not_enabled', { host: host });
        return res.sendStatus(404);
    }
    if (req.params[1] !== vms.sign(host, location)) {
        log.warn('http.request_rejected_invalid_signature', { host: host, locationLength: location.length });
        return res.sendStatus(404);
    }
    var from = parseInt(req.query.from, 10), seconds = parseInt(req.query.to, 10) - from;
    var canClip = clip.available() && from >= 0 && seconds > 0 && seconds <= 120;
    log.info('http.playback_requested', {
        host: host,
        location: location,
        mode: canClip ? 'clip' : 'full_recording',
        fromSeconds: canClip ? from : '',
        durationSeconds: canClip ? seconds : '',
        range: req.headers.range || ''
    });
    if (canClip) return sendClip(req, res, host, location, from, seconds);
    sendRecording(req, res, host, location, true);
});

module.exports = router;
