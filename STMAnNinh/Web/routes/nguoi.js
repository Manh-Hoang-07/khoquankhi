// Báo cáo Người (PAR) — đọc Elasticsearch tblpar_yyyy_MM.
// Riêng với khuôn mặt (SQL) và biển số (tbleventbs_yyyy_MM). Người là toàn
// thân + đặc trưng (gender, top, bottom, hat, bag), không nhận dạng danh tính.
var express = require("express"),
    moment = require('moment');

var router = express.Router();
const middleware = require("../middleware");
const { isLoggedIn, isLoggedInApi } = middleware;
const { yeuCau } = require("../middleware/quyen");
const { Client } = require('@elastic/elasticsearch');
// Địa chỉ và tài khoản Elasticsearch lấy từ biến môi trường (xem .env.example)
const client = new Client({
  node: process.env.ES_URL || 'http://127.0.0.1:9200',
  auth: {
    username: process.env.ES_USER,
    password: process.env.ES_PASSWORD
  }
});

var configFile = require("../config").web;

// Chỉ nhận đúng dạng tblpar_yyyy_MM do trình duyệt gửi lại
function indexHopLe(req, res, next) {
    if (/^tblpar_\d{4}(_\d{2}){1,2}$/.test(String(req.body.tenbangsql || ''))) return next();
    res.status(400).send('Tên dữ liệu không hợp lệ');
}

function monthIndices(from, to) {
    var list = [];
    var m = moment(from).startOf('month');
    var end = moment(to).startOf('month');
    while (m.isSameOrBefore(end)) {
        list.push('tblpar_' + m.format('YYYY_MM'));
        m = m.add(1, 'month');
    }
    return list;
}

async function timKiemNguoi(req, res) {
    try {
        var datefrom = moment((req.body.datefrom || moment().format("YYYY-MM-DD")) + " " + (req.body.timefrom || "00:00:00"));
        var dateto = moment((req.body.dateto || moment().format("YYYY-MM-DD")) + " " + (req.body.timeto || "23:59:59"));
        if (!datefrom.isValid() || !dateto.isValid()) {
            if (!res.headersSent) res.status(400).send('Ngày giờ không hợp lệ');
            return;
        }

        var must = [
            { range: { ngaygio: { gte: datefrom.format('YYYY-MM-DDTHH:mm:ss.SSSZ'), lte: dateto.format('YYYY-MM-DDTHH:mm:ss.SSSZ') } } }
        ];
        var cameraId = parseInt(req.body.slCameraID, 10);
        if (Number.isInteger(cameraId) && cameraId >= 0) must.push({ term: { CameraID: cameraId } });
        if (req.body.slGender) must.push({ term: { gender: req.body.slGender } });
        if (req.body.slTop) must.push({ term: { top: req.body.slTop } });
        if (req.body.slBottom) must.push({ term: { bottom: req.body.slBottom } });
        if (req.body.slHat === 'true' || req.body.slHat === 'false') must.push({ term: { hat: req.body.slHat === 'true' } });
        if (req.body.slBag === 'true' || req.body.slBag === 'false') must.push({ term: { bag: req.body.slBag === 'true' } });

        var indices = monthIndices(datefrom, dateto);
        if (!indices.length) {
            if (!res.headersSent) res.status(400).send('Khoảng thời gian không hợp lệ');
            return;
        }

        var pageSize = configFile.pageSize || 20;
        var currentPage = Math.max(1, parseInt(req.body.page, 10) || 1);
        var found = await client.search({
            index: indices.join(','),
            ignore_unavailable: true,
            allow_no_indices: true,
            track_total_hits: true,
            from: (currentPage - 1) * pageSize,
            size: pageSize,
            query: { bool: { must: must } },
            sort: [
                { ngaygio: { order: 'desc', unmapped_type: 'date' } },
                { CameraID: { order: 'desc', unmapped_type: 'long' } }
            ]
        });

        var total = found.hits.total.value;
        var nguois = found.hits.hits.map(function (h) {
            var s = h._source || {};
            return {
                ID: h._id,
                bangdb: h._index,
                CameraID: s.CameraID || 0,
                camera_name: s.camera_name || '',
                ngaygio: s.ngaygio || '',
                event_date_time: s.event_date_time || '',
                detection_score: s.detection_score || 0,
                gender: s.gender || '',
                top: s.top || '',
                bottom: s.bottom || '',
                hat: !!s.hat,
                bag: !!s.bag,
                recPerson: s.recPerson || '',
                fileAnhCrop: s.fileAnhCrop || '',
                fileAnhGoc: s.fileAnhGoc || '',
                IPMayXuLy: s.IPMayXuLy || ''
            };
        });

        res.json({
            nguois: nguois,
            total: total,
            pageSize: pageSize,
            pageCount: Math.ceil(total / pageSize),
            currentPage: currentPage
        });
    } catch (e) {
        console.log(e);
        if (!res.headersSent) res.status(500).send('Lỗi tải dữ liệu người');
    }
}

router.get("/nguoi", isLoggedIn, yeuCau("nguoi"), function (req, res) {
    res.json({ ok: true, hint: "POST /nguoi với datefrom, dateto, timefrom, timeto, page; tùy chọn slCameraID, slGender, slTop, slBottom, slHat, slBag" });
});

router.post("/nguoi", isLoggedIn, yeuCau("nguoi"), timKiemNguoi);

router.post("/nguoi/count", isLoggedInApi, yeuCau("nguoi"), async function (req, res) {
    try {
        var datefrom = moment((req.body.datefrom || moment().format("YYYY-MM-DD")) + " " + (req.body.timefrom || "00:00:00"));
        var dateto = moment((req.body.dateto || moment().format("YYYY-MM-DD")) + " " + (req.body.timeto || "23:59:59"));
        var indices = monthIndices(datefrom, dateto);
        if (!indices.length) return res.status(400).send('Khoảng thời gian không hợp lệ');
        var r = await client.count({
            index: indices.join(','),
            ignore_unavailable: true,
            allow_no_indices: true,
            query: { range: { ngaygio: { gte: datefrom.format('YYYY-MM-DDTHH:mm:ss.SSSZ'), lte: dateto.format('YYYY-MM-DDTHH:mm:ss.SSSZ') } } }
        });
        res.json({ total: r.count });
    } catch (e) {
        console.log(e);
        if (!res.headersSent) res.status(500).send('Lỗi đếm dữ liệu người');
    }
});

module.exports = router;
