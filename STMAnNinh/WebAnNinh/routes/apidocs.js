// Trang tài liệu API (Swagger UI) ở /api-docs. Công khai, không cần đăng nhập (chỉ là mô tả đường dẫn, không có dữ liệu).
const express = require('express');
const path = require('path');
const router = express.Router();
const full = require('../docs/openapi');

// Tài liệu chỉ nêu biển số và an ninh (khói cháy), không phụ thuộc features.json; khuôn mặt không đưa vào.
const TAG_ENABLED = {
    'Báo cáo biển số': true,
    'Báo cáo an ninh': true,
    'Thống kê': true,
    'Báo cáo khuôn mặt': false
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
