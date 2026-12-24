// Mã hóa bí mật trong .env và ssl\private.key bằng key\master.key, cùng cách với phần mềm C# (Shared\Security\MasterKey.cs):
// AES-256-GCM, key = SHA-256 của nội dung master.key, bản mã = base64(nonce 12 byte | tag 16 byte | dữ liệu).
// Trong .env và private.key, giá trị đã mã hóa có tiền tố "enc:" để phân biệt với giá trị người cài vừa gõ vào.
// Chỉ bản .exe tự mã hóa và ghi lại file; chạy `node app.js` thì chỉ đọc (cả giá trị rõ lẫn đã mã hóa).
const crypto = require('crypto');
const fs = require('fs');
const path = require('path');

const PREFIX = 'enc:';
const SECRET_NAMES = ['PGPASSWORD', 'SESSION_SECRET', 'JWT_SECRET', 'WEB_AES_KEY', 'WEB_AES_IV', 'FACE_API_KEY', 'ES_PASSWORD', 'VMS_PASSWORD', 'VMS_PGPASSWORD'];

// thư mục chứa .env, key\, ssl\, configFile\: cạnh .exe khi đã build, cạnh app.js khi chạy từ source
const packaged = !!process.pkg;
const baseDir = packaged ? path.dirname(process.execPath) : path.join(__dirname, '..');
const keyPath = path.join(baseDir, 'key', 'master.key');

function readKey() {
    if (!fs.existsSync(keyPath)) return null;
    var text = fs.readFileSync(keyPath, 'utf8').replace(/^﻿/, '').trim();
    if (text.length < 16) throw new Error('File ' + keyPath + ' rỗng hoặc quá ngắn (cần ít nhất 16 ký tự).');
    return crypto.createHash('sha256').update(text, 'utf8').digest();
}

function createKey() {
    const alphabet = 'ABCDEFGHJKLMNPQRSTUVWXYZ23456789';
    var text = Array.from(crypto.randomBytes(32), function (b, i) { return (i && i % 4 === 0 ? '-' : '') + alphabet[b % 32]; }).join('');
    fs.mkdirSync(path.dirname(keyPath), { recursive: true });
    fs.writeFileSync(keyPath, text, { flag: 'wx' });
    return readKey();
}

function encrypt(key, plain) {
    var nonce = crypto.randomBytes(12);
    var c = crypto.createCipheriv('aes-256-gcm', key, nonce);
    var data = Buffer.concat([c.update(plain, 'utf8'), c.final()]);
    return PREFIX + Buffer.concat([nonce, c.getAuthTag(), data]).toString('base64');
}

function decrypt(key, stored, what) {
    if (!key) throw new Error('Thiếu file ' + keyPath + ' trong khi ' + what + ' đã được mã hóa. Chép master.key đã dùng để mã hóa vào đúng chỗ đó.');
    try {
        var all = Buffer.from(stored.slice(PREFIX.length), 'base64');
        var d = crypto.createDecipheriv('aes-256-gcm', key, all.subarray(0, 12), { authTagLength: 16 });
        d.setAuthTag(all.subarray(12, 28));
        return Buffer.concat([d.update(all.subarray(28)), d.final()]).toString('utf8');
    } catch (err) {
        throw new Error('Không giải mã được ' + what + ': master.key không đúng hoặc giá trị đã bị sửa.');
    }
}

function isEncrypted(value) {
    return typeof value === 'string' && value.indexOf(PREFIX) === 0;
}

// ghi qua file tạm rồi đổi tên: mất điện giữa chừng không để lại file cụt
function replaceFile(file, content) {
    fs.writeFileSync(file + '.tmp', content);
    fs.renameSync(file + '.tmp', file);
}

function unquote(v) {
    var q = v.charAt(0);
    return v.length >= 2 && (q === '"' || q === "'") && v.charAt(v.length - 1) === q ? v.slice(1, -1) : v;
}

// Nạp .env vào process.env (không ghi đè biến đã có) và giải mã các giá trị enc:
function loadEnv() {
    var file = path.join(baseDir, '.env');
    var key = readKey();
    if (fs.existsSync(file)) {
        var changed = false;
        var parts = fs.readFileSync(file, 'utf8').split(/(\r?\n)/).map(function (line) {
            var m = line.match(/^(\s*([A-Za-z_][A-Za-z0-9_]*)\s*=\s*)(.*?)\s*$/);
            if (!m) return line;
            var name = m[2], value = unquote(m[3]);
            if (process.env[name] === undefined) process.env[name] = value;
            if (!packaged || !value || isEncrypted(value) || SECRET_NAMES.indexOf(name) === -1) return line;
            if (!key) {
                if (/=\s*["']?enc:/.test(fs.readFileSync(file, 'utf8'))) decrypt(null, '', '.env');
                key = createKey();
            }
            changed = true;
            return m[1] + encrypt(key, value);
        });
        if (changed) replaceFile(file, parts.join(''));
    }
    SECRET_NAMES.forEach(function (name) {
        if (isEncrypted(process.env[name])) process.env[name] = decrypt(key, process.env[name], name + ' trong .env');
    });
}

// Nội dung private key dạng PEM; bản .exe gặp file còn để rõ thì mã hóa lại tại chỗ.
function readPrivateKey(file) {
    var text = fs.readFileSync(file, 'utf8').trim();
    if (isEncrypted(text)) return decrypt(readKey(), text, file);
    if (packaged) replaceFile(file, encrypt(readKey() || createKey(), text));
    return text;
}

module.exports = { baseDir, loadEnv, readPrivateKey, encrypt, decrypt, readKey };
