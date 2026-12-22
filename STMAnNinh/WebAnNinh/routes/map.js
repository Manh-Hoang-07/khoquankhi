// Bản đồ: web tải hộ ô bản đồ từ máy chủ trong mạng LAN (web chạy HTTPS, máy bản đồ thường chỉ có HTTP),
// và trang /map?lat=..&lng=.. xem vị trí cỡ lớn.
const express = require('express');
const http = require('http');
const https = require('https');
const router = express.Router();
const { isLoggedIn } = require('../middleware');
const { tileTemplate, tileUrl } = require('../utils/map');

const template = tileTemplate(process.env.MAP_URL);
if (process.env.MAP_URL && !template) console.log('MAP_URL không đúng dạng http://ip:port, không hiện bản đồ');

router.get(/^\/map-tiles\/(\d{1,2})\/(\d{1,8})\/(\d{1,8})\.png$/, isLoggedIn, function (req, res) {
    if (!template) return res.sendStatus(404);
    var url = tileUrl(template, req.params[0], req.params[1], req.params[2]);
    var upstream = (url.indexOf('https:') === 0 ? https : http).get(url, { timeout: 6000 }, function (remote) {
        if (remote.statusCode !== 200) {
            remote.resume();
            return res.sendStatus(404);
        }
        res.setHeader('content-type', remote.headers['content-type'] || 'image/png');
        res.setHeader('cache-control', 'private, max-age=86400');
        remote.pipe(res);
    });
    upstream.on('timeout', function () { upstream.destroy(new Error('quá thời gian chờ')); });
    upstream.on('error', function (err) {
        if (res.destroyed) return;
        console.log('Không tải được bản đồ: ' + err.message);
        if (!res.headersSent) res.sendStatus(404); else res.destroy();
    });
    res.on('close', function () { upstream.destroy(); });
});

router.get('/map', isLoggedIn, function (req, res) {
    var lat = parseFloat(req.query.lat), lng = parseFloat(req.query.lng);
    if (!template || !(Math.abs(lat) <= 90) || !(Math.abs(lng) <= 180)) return res.sendStatus(404);
    res.type('html').send('<!DOCTYPE html><html lang="vi"><head><meta charset="utf-8">' +
        '<meta name="viewport" content="width=device-width, initial-scale=1"><title>Bản đồ</title>' +
        '<link rel="stylesheet" href="/node_modules/leaflet/dist/leaflet.css">' +
        '<style>html,body,#map{height:100%;margin:0}</style></head><body>' +
        '<div id="map" data-lat="' + lat + '" data-lng="' + lng + '"></div>' +
        '<script src="/node_modules/leaflet/dist/leaflet.js"></script>' +
        '<script src="/js/event-map.js"></script></body></html>');
});

module.exports = router;
