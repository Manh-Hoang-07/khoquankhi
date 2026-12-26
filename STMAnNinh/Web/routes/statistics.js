// Trang thống kê: GET /statistics?datefrom=&dateto=&group=day|week|month&camera=
const express = require('express');
const moment = require('moment');
const MobileDetect = require('mobile-detect');
const { Client } = require('@elastic/elasticsearch');
const diemGS = require('../models/diemgs');
const stats = require('../db/statistics');
const { toInt } = require('../db/events');
const { isLoggedIn } = require('../middleware');
const { yeuCau } = require('../middleware/quyen');

const router = express.Router();
const client = new Client({
    node: process.env.ES_URL || 'http://127.0.0.1:9200',
    auth: { username: process.env.ES_USER, password: process.env.ES_PASSWORD }
});

const DATE = 'YYYY-MM-DD';

// ngày không hợp lệ thì dùng mặc định
function parseDate(v, def) {
    var d = moment(typeof v === 'string' ? v : '', DATE, true);
    return d.isValid() ? d : def;
}

function cameraName(id) {
    var c = diemGS.GetListDiemGS_all().find(function (x) { return x.MaSoDiemGS === id; });
    return c ? c.MoTaDiemGS : (id < 0 ? '(không rõ camera)' : 'Camera ' + id);
}

router.get('/statistics', isLoggedIn, yeuCau('statistics'), async function (req, res) {
    var today = moment().startOf('day');
    var dFrom = parseDate(req.query.datefrom, moment(today).subtract(29, 'days'));
    var dTo = parseDate(req.query.dateto, today);
    if (dFrom.isAfter(dTo)) { var tmp = dFrom; dFrom = dTo; dTo = tmp; }
    var camera = toInt(req.query.camera, -1);
    if (camera < 0) camera = null;
    var group = stats.chooseGroup(req.query.group, dFrom, dTo);
    var from = dFrom.format(DATE) + ' 00:00:00', to = dTo.format(DATE) + ' 23:59:59';

    var model = {
        filter: { datefrom: dFrom.format(DATE), dateto: dTo.format(DATE), group: group, camera: camera === null ? -1 : camera },
        groups: stats.GROUPS,
        cameras: diemGS.GetListDiemGS_all(),
        sections: [], tiles: [], byCamera: [], sources: [], errors: []
    };

    // chỉ lấy số liệu của chức năng người dùng được xem; một nguồn lỗi thì các nguồn khác vẫn hiện
    var rows = {};
    async function load(key, name, read) {
        try { rows[key] = await read(); return rows[key]; }
        catch (err) {
            console.log('[statistics] ' + name + ': ' + (err && err.message ? err.message : err));
            model.errors.push('Không đọc được dữ liệu ' + name + '.');
            return null;
        }
    }
    try {
        var q = res.locals.quyen;
        var pending = 0;
        var periods = stats.buckets(group, dFrom, dTo);
        var results = await Promise.all([
            !q.anNinh ? null : load('ai', 'cảnh báo an ninh', async function () {
                var r = await stats.aiRows(group, from, to, camera);
                pending = r.pending;
                return r.rows;
            }),
            !q.bienSo ? null : load('plate', 'biển số', function () { return stats.plateRows(client, group, from, to, camera); }),
            !q.khuonMat ? null : load('face', 'khuôn mặt', function () { return stats.faceRows(group, from, to, camera); })
        ]);

        [['ai', 'Cảnh báo an ninh', stats.AI_SERIES], ['plate', 'Biển số', stats.PLATE_SERIES], ['face', 'Khuôn mặt', stats.FACE_SERIES]]
            .forEach(function (d, i) {
                if (!results[i]) return;
                var s = stats.summarize(results[i], d[2], periods);
                s.key = d[0];
                s.title = d[1];
                model.sections.push(s);
                model.sources.push({ key: d[0], name: d[1] });
                model.tiles.push({ name: d[1], value: s.total, note: d[0] === 'ai' ? pending.toLocaleString('vi-VN') + ' chưa xử lý' : '' });
            });

        var found = {};
        model.sources.forEach(function (s) { found[s.key] = rows[s.key]; });
        model.byCamera = stats.byCamera(found, cameraName);
    }
    catch (err) {
        console.log(err);
        model.errors.push('Lỗi tải dữ liệu thống kê.');
    }
    model.mobile = new MobileDetect(req.headers['user-agent']).mobile() != null;
    res.render('statistics', model);
});

module.exports = router;
