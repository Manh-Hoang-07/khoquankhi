// Trang tài liệu API (Swagger UI) ở /api-docs. Công khai, không cần đăng nhập (chỉ là mô tả đường dẫn, không có dữ liệu).
const express = require('express');
const path = require('path');
const router = express.Router();
const full = require('../docs/openapi');
const features = require('../features');
const { ENABLED_AI_TYPES } = require('../db/events');

// chỉ liệt kê chức năng đang bật trên hệ thống này (cùng điều kiện với middleware/quyen.js, đọc một lần lúc khởi động)
const TAG_ENABLED = {
    'Báo cáo biển số': features.enabled('LicensePlate'),
    'Báo cáo khuôn mặt': features.enabled('FaceRecognition'),
    'Báo cáo an ninh': ENABLED_AI_TYPES.length > 0,
    'Thống kê': features.enabled('LicensePlate') || features.enabled('FaceRecognition') || ENABLED_AI_TYPES.length > 0
};
const isOn = function (tag) { return !Object.prototype.hasOwnProperty.call(TAG_ENABLED, tag) || TAG_ENABLED[tag]; };

const spec = Object.assign({}, full, {
    tags: full.tags.filter(function (t) { return isOn(t.name); }),
    paths: Object.keys(full.paths).reduce(function (kept, p) {
        var ops = full.paths[p], on = {};
        Object.keys(ops).forEach(function (m) { if (ops[m].tags.every(isOn)) on[m] = ops[m]; });
        if (Object.keys(on).length) kept[p] = on;
        return kept;
    }, {})
});

const uiDir = path.dirname(require.resolve('swagger-ui-dist/package.json'));

router.get('/api-docs/openapi.json', function (req, res) { res.json(spec); });
router.get(['/api-docs', '/api-docs/'], function (req, res) {
    res.type('html').send('<!DOCTYPE html><html><head><meta charset="utf-8"><title>API</title>' +
        '<link rel="stylesheet" href="/api-docs/ui/swagger-ui.css"><style>.swagger-ui .info{display:none}</style></head><body><div id="ui"></div>' +
        '<script src="/api-docs/ui/swagger-ui-bundle.js"></script>' +
        '<script src="/api-docs/ui/init.js"></script></body></html>');
});
router.get('/api-docs/ui/init.js', function (req, res) {
    res.type('js').send("window.ui = SwaggerUIBundle({ url: '/api-docs/openapi.json', dom_id: '#ui', deepLinking: true, docExpansion: 'list', persistAuthorization: false });");
});
router.use('/api-docs/ui', express.static(uiDir));

module.exports = router;
