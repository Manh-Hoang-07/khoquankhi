// Bản .exe: ghi lỗi (console.error và lỗi làm sập tiến trình) ra error.log cạnh .exe, vì cửa sổ tắt ngay hoặc web chạy ẩn thì không đọc được.
// Quá 5 MB thì file cũ đổi thành error.log.old.
const fs = require('fs');
const path = require('path');
const util = require('util');

const MAX_SIZE = 5 * 1024 * 1024;

if (process.pkg) {
    const file = path.join(path.dirname(process.execPath), 'error.log');
    const write = function (text) {
        // không ghi được log thì thôi, không được làm web dừng vì việc này
        try {
            if (fs.existsSync(file) && fs.statSync(file).size > MAX_SIZE) fs.renameSync(file, file + '.old');
            var d = new Date(), p = function (n) { return String(n).padStart(2, '0'); };
            var time = d.getFullYear() + '-' + p(d.getMonth() + 1) + '-' + p(d.getDate()) + ' ' + p(d.getHours()) + ':' + p(d.getMinutes()) + ':' + p(d.getSeconds());
            fs.appendFileSync(file, '[' + time + '] ' + text + '\r\n');
        } catch (err) { /* bỏ qua */ }
    };
    const original = console.error;
    console.error = function () {
        write(util.format.apply(util, arguments));
        original.apply(console, arguments);
    };
    // chỉ quan sát: tiến trình vẫn xử lý lỗi như cũ (kể cả promise bị từ chối mà không ai bắt)
    process.on('uncaughtExceptionMonitor', function (err) {
        write(err && err.stack ? err.stack : String(err));
    });
}
