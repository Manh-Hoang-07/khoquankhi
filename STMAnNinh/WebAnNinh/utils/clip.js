// Cắt riêng đoạn quanh sự kiện khỏi file ghi hình 15 phút (như phần mềm C#) bằng ffmpeg đặt ở máy web.
// Tìm ffmpeg: FFMPEG_PATH trong .env, không thì ffmpeg.exe cạnh app.js, không thì ffmpeg trong PATH.
const fs = require('fs');
const os = require('os');
const path = require('path');
const crypto = require('crypto');
const { execFile, spawnSync } = require('child_process');

const DIR = path.join(os.tmpdir(), 'stm-web-video');
const TIMEOUT = 60000;
const pending = {};   // tên đoạn đang cắt -> Promise (trình duyệt gọi nhiều lần thì chỉ cắt một lần)
let ffmpeg;           // undefined: chưa tìm; '': không có

function findFfmpeg() {
    if (ffmpeg === undefined) {
        var list = [process.env.FFMPEG_PATH, path.join(require('./secrets').baseDir, 'ffmpeg.exe'), 'ffmpeg'];
        ffmpeg = list.find(function (f) { return f && spawnSync(f, ['-version'], { windowsHide: true }).status === 0; }) || '';
        if (!ffmpeg) console.log('Không có ffmpeg: video sự kiện phát từ cả file ghi hình. Khai báo FFMPEG_PATH trong .env.');
    }
    return ffmpeg;
}

// dọn đoạn cắt cũ hơn một ngày
function cleanUp() {
    fs.readdirSync(DIR).forEach(function (name) {
        try {
            var file = path.join(DIR, name);
            if (Date.now() - fs.statSync(file).mtimeMs > 86400000) fs.unlinkSync(file);
        } catch (err) { /* đang phát thì để lại */ }
    });
}

function run(source, from, seconds, output) {
    // nén lại thành H.264: đúng số giây (chép luồng thì bị kéo về khung hình chính) và trình duyệt nào cũng phát được
    var args = ['-nostdin', '-loglevel', 'error', '-y', '-ss', String(from), '-i', source, '-t', String(seconds),
        '-c:v', 'libx264', '-preset', 'ultrafast', '-crf', '23', '-pix_fmt', 'yuv420p', '-c:a', 'aac', '-movflags', '+faststart', '-f', 'mp4', output];
    return new Promise(function (resolve, reject) {
        execFile(findFfmpeg(), args, { timeout: TIMEOUT, windowsHide: true }, function (err, stdout, stderr) {
            if (!err) return resolve();
            // không ghi token vào log
            reject(new Error(String(stderr || err.code || 'quá thời gian chờ').split(source).join(source.split('?')[0]).trim()));
        });
    });
}

// key: nhận dạng đoạn (máy, file, giây). getSource: Promise trả địa chỉ file ghi hình kèm token.
// Trả đường dẫn file đã cắt.
function cut(key, from, seconds, getSource) {
    var output = path.join(DIR, crypto.createHash('sha1').update(key + '\n' + from + '\n' + seconds).digest('hex') + '.mp4');
    if (fs.existsSync(output)) return Promise.resolve(output);
    if (!pending[output]) {
        var part = output + '.part';
        pending[output] = Promise.resolve().then(async function () {
            fs.mkdirSync(DIR, { recursive: true });
            cleanUp();
            await run(await getSource(), from, seconds, part);
            fs.renameSync(part, output);
            return output;
        }).finally(function () {
            delete pending[output];
            fs.rmSync(part, { force: true });
        });
    }
    return pending[output];
}

module.exports = { available: function () { return !!findFfmpeg(); }, cut: cut };
