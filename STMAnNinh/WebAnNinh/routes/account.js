// Đổi mật khẩu của tài khoản đang đăng nhập (dùng chung tbl_users với phần mềm C#).
const express = require('express');
const router = express.Router();
const middleware = require('../middleware');
const catalog = require('../db/catalog');
const User = require('../models/user');

const MIN_LENGTH = 6, MAX_LENGTH = 128;

router.post('/account/password', middleware.isLoggedInApi, express.json(), async function (req, res) {
    const fail = function (message) { res.status(400).json({ message: message }); };
    // chỉ nhận JSON: trang web khác không tự gửi được yêu cầu này kèm phiên đăng nhập
    if (!req.is('application/json')) return fail('Yêu cầu không hợp lệ.');
    const body = req.body || {};
    const current = body.currentPassword, next = body.newPassword;
    if (typeof current !== 'string' || typeof next !== 'string' || !current) return fail('Hãy nhập mật khẩu hiện tại.');
    if (next.length < MIN_LENGTH || next.length > MAX_LENGTH) return fail('Mật khẩu mới dài từ ' + MIN_LENGTH + ' đến ' + MAX_LENGTH + ' ký tự.');
    if (next === current) return fail('Mật khẩu mới phải khác mật khẩu hiện tại.');
    try {
        const stored = await catalog.getPasswordHash(req.user.ID);
        if (!(await User.VerifyPassword(current, stored))) return fail('Mật khẩu hiện tại không đúng.');
        if (!(await catalog.updatePassword(req.user.ID, await User.HashPassword(next), stored)))
            return fail('Tài khoản vừa được thay đổi ở nơi khác, hãy thử lại.');
        res.json({ message: 'Đã đổi mật khẩu.' });
    }
    catch (err) {
        console.log('Không đổi được mật khẩu: ' + err.message);
        res.status(500).json({ message: 'Không đổi được mật khẩu, hãy thử lại sau.' });
    }
});

module.exports = router;
