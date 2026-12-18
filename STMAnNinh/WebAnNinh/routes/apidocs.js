// Trang tài liệu API (Swagger UI) ở /api-docs. Phải đăng nhập web như các trang khác.
const express = require('express');
const path = require('path');
const router = express.Router();
const { isLoggedIn } = require('../middleware');
const spec = require('../docs/openapi');

const uiDir = path.dirname(require.resolve('swagger-ui-dist/package.json'));

router.use('/api-docs', isLoggedIn);
router.get('/api-docs/openapi.json', function (req, res) { res.json(spec); });
router.get(['/api-docs', '/api-docs/'], function (req, res) {
    res.type('html').send('<!DOCTYPE html><html><head><meta charset="utf-8"><title>API</title>' +
        '<link rel="stylesheet" href="/api-docs/ui/swagger-ui.css"></head><body><div id="ui"></div>' +
        '<script src="/api-docs/ui/swagger-ui-bundle.js"></script>' +
        '<script src="/api-docs/ui/init.js"></script></body></html>');
});
router.get('/api-docs/ui/init.js', function (req, res) {
    res.type('js').send("window.ui = SwaggerUIBundle({ url: '/api-docs/openapi.json', dom_id: '#ui', deepLinking: true, docExpansion: 'list', persistAuthorization: false });");
});
router.use('/api-docs/ui', express.static(uiDir));

module.exports = router;
