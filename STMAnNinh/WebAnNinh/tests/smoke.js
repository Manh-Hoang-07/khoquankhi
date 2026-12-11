// Kiểm thử tích hợp WebAnNinh trên PostgreSQL THẬT: tạo database tạm từ Avigilon\Database\01..04, nạp dữ liệu mẫu,
// chạy web (node app.js, HTTPS cổng tạm) rồi gọi từng route như trình duyệt. Xóa database tạm khi xong.
//
//   Đặt biến môi trường PGHOST / PGPORT / PGUSER / PGPASSWORD (tài khoản có quyền CREATE DATABASE), rồi:
//   node tests/smoke.js
const fs = require('fs');
const path = require('path');
const https = require('https');
const assert = require('assert');
const http = require('http');
const vm = require('vm');
const { spawn } = require('child_process');
const { Client } = require('pg');

const ROOT = path.join(__dirname, '..');
const DBDIR = path.join(ROOT, '..', 'STM_AnNinh_Chay_KM_Avigilon', 'Database');
const PORT = 5100 + Math.floor(Math.random() * 800);
const DBNAME = 'web_test_' + Math.random().toString(36).slice(2, 10);
process.env.PGDATABASE = DBNAME;   // db/index.js (cả trong tiến trình test) đọc PGDATABASE
// bí mật của web lấy từ môi trường (config.js): đặt giá trị thử cho cả tiến trình test lẫn web được spawn
Object.assign(process.env, { SESSION_SECRET: 'test-session-secret', JWT_SECRET: 'test-jwt-secret', FACE_API_KEY: 'test-face-key', ES_USER: 'test-es-user', ES_PASSWORD: 'test-es-pass',
    PAGE_SIZE: '3', NAP_LAI_QUYEN_GIAY: '1', TEN_DON_VI: 'Đơn vị <thử>', IP_BIENSO_LAN: '10.0.0.1:85', IP_BIENSO_INTERNET: '1.2.3.4:85', IP_ANNINH_LAN: '10.0.0.2:85', IP_ANNINH_INTERNET: '',
    ES_URL: 'http://127.0.0.1:1',                              // không gọi Elasticsearch thật
    FACE_API_URL: 'http://127.0.0.1:' + (PORT + 1000) });     // dịch vụ khuôn mặt giả bên dưới
// features.json thử: bật mọi chức năng trừ đám đông và vùng cấm (kiểm tra loại tắt bị ẩn / bị thay bằng loại mặc định)
function writeFeatures(name, flags) {
    var file = path.join(require('os').tmpdir(), DBNAME + '-' + name + '.json');
    fs.writeFileSync(file, '﻿' + JSON.stringify(flags));   // có BOM như file do phần mềm C# ghi
    return file;
}
process.env.FEATURES_FILE = writeFeatures('features', { FaceRecognition: true, LicensePlate: true, FireSmoke: true, Crowd: false, RestrictedArea: false,
    Weapon: true, Fall: true, CameraTamper: true, Fight: true, PersonLeftPosition: false });
const User = require('../models/user');

var passed = 0, failed = 0;
async function test(name, fn) {
    try { await fn(); passed++; console.log('  ok   ' + name); }
    catch (e) { failed++; console.log('  FAIL ' + name + '\n       ' + (e && e.message ? e.message.split('\n')[0] : e)); }
}

function admin(db) {
    return new Client({ host: process.env.PGHOST || 'localhost', port: parseInt(process.env.PGPORT || '5432', 10), user: process.env.PGUSER || 'postgres',
                        password: process.env.PGPASSWORD, database: db || 'postgres' });
}

function request(method, p, opts) {
    opts = opts || {};
    return new Promise(function (resolve, reject) {
        var body = opts.form ? new URLSearchParams(opts.form).toString() : null;
        var headers = {};
        if (body) { headers['Content-Type'] = 'application/x-www-form-urlencoded'; headers['Content-Length'] = Buffer.byteLength(body); }
        if (opts.cookie) headers['Cookie'] = opts.cookie;
        if (opts.userAgent) headers['User-Agent'] = opts.userAgent;
        Object.assign(headers, opts.headers || {});
        var req = https.request({ host: '127.0.0.1', port: PORT, path: p, method: method, headers: headers, rejectUnauthorized: false, timeout: 20000 }, function (res) {
            var chunks = [];
            res.on('data', function (c) { chunks.push(c); });
            res.on('end', function () { resolve({ status: res.statusCode, headers: res.headers, body: Buffer.concat(chunks).toString('utf8') }); });
        });
        req.on('error', reject);
        req.on('timeout', function () { req.destroy(new Error('timeout ' + p)); });
        if (body) req.write(body);
        req.end();
    });
}

function startApp(env) {
    return new Promise(function (resolve, reject) {
        var child = spawn(process.execPath, ['app.js'], { cwd: ROOT, env: Object.assign({}, process.env, { PORTWEB: String(PORT), PGDATABASE: DBNAME }, env || {}) });
        var out = '';
        child.stdout.on('data', function (d) { out += d; if (/dang chay o cong/.test(out)) resolve({ child: child, out: function () { return out; } }); });
        child.stderr.on('data', function (d) { out += d; });
        child.on('exit', function (code) { if (!/dang chay o cong/.test(out)) resolve({ child: child, exited: code, out: function () { return out; } }); });
        setTimeout(function () { reject(new Error('web không khởi động: ' + out)); }, 25000);
    });
}

async function login(user, pass) {
    var r = await request('POST', '/login', { form: { username: user, password: pass } });
    var cookie = (r.headers['set-cookie'] || []).map(function (c) { return c.split(';')[0]; }).join('; ');
    return { status: r.status, location: r.headers.location, cookie: cookie };
}

function countMatches(s, re) { return (s.match(re) || []).length; }

(async function main() {
    var a = admin();
    await a.connect();
    await a.query('create database "' + DBNAME + '" encoding \'UTF8\' template template0');
    await a.end();
    var db = admin(DBNAME);
    await db.connect();
    var app = null;
    // dịch vụ khuôn mặt giả: mỗi tháng trả 1 kết quả; tháng 5/2026 báo lỗi
    var faceCalls = [];
    var faceMock = http.createServer(function (req, res) {
        var body = '';
        req.on('data', function (d) { body += d; });
        req.on('end', function () {
            var table = /tblevent_\d{4}_\d{2}/.exec(decodeURIComponent(body));
            table = table ? table[0] : '';
            faceCalls.push(table);
            if (table === 'tblevent_2026_05') { res.writeHead(500); return res.end('loi'); }
            res.writeHead(200, { 'Content-Type': 'application/json' });
            res.end(JSON.stringify([{ event_id: faceCalls.length, cam_name: 'Cam giả', cam_location: '', score: 0.8, event_date_time: '2026-03-04T08:00:00', face_img_path: 'D:/DuLieuAnhKM/2026/' + table + '.jpg' }]));
        });
    });
    await new Promise(function (r) { faceMock.listen(PORT + 1000, '127.0.0.1', r); });
    try {
        for (const f of ['01_rbac.sql', '02_tables.sql', '03_partitions.sql', '04_triggers.sql'])
            await db.query(fs.readFileSync(path.join(DBDIR, f), 'utf8'));

        // quyền và vai trò mặc định như phần mềm C#; bỏ các tài khoản mẫu của file seed, test tự tạo
        await db.query(fs.readFileSync(path.join(DBDIR, '05_rbac_seed.sql'), 'utf8'));
        await db.query('delete from tbl_user_roles'); await db.query('delete from tbl_users');
        async function ganVaiTro(login, role) {
            await db.query('insert into tbl_user_roles (user_id, role_id) select u.id, r.id from tbl_users u, tbl_roles r where u.login = $1 and r.code = $2', [login, role]);
        }

        // ---- dữ liệu mẫu ----
        await db.query("insert into tbl_users (name, login, password) values ($1,$2,$3)", ['Quản trị', ('admin'), await User.HashPassword('P@ss w0rd')]);
        await db.query("insert into tbl_users (name, login, password, is_active) values ('Ngừng', $1, $2, false)", [('u2'), await User.HashPassword('x')]);
        await ganVaiTro('admin', 'admin');
        await db.query("insert into tbl_employees (full_name, main_face_image_file, birth_year, alias, case_name, alert_unit) values ('Nguyễn Văn A','a.jpg','1990','A','Vụ 1','Đơn vị 1'), ('Trần B','b.jpg','1985','B','','')");
        await db.query("insert into tbl_vehicles (plate_number, owner_name, status) values ('30A-12345','Chủ xe 1',0), ('29B-9999','Đã xóa',1)");

        // cảnh báo AI: mỗi loại 5 dòng ngày 2026-03-04 (camera 1..5), 1 dòng tháng 4, 1 dòng đã xóa
        var counts = {};
        for (var type = 1; type <= 7; type++) {
            for (var i = 1; i <= 5; i++)
                await db.query("insert into tbl_events (event_type, event_time, camera_index, camera_name, image_file, original_image_file, alert_content, processing_ip, is_confirmed_delete) " +
                    "values ($1, $2, $3, $4, $5, $6, 'x', '10.0.0.1', false)", [type, '2026-03-04 05:06:0' + i, i, 'Cam ' + i + " ' ; --", 'D:\\DuLieuAnh\\2026\\anh_' + type + '_' + i + '.jpg', 'D:\\DuLieuAnh\\2026\\goc_' + type + '_' + i + '.jpg']);
            await db.query("insert into tbl_events (event_type, event_time, camera_index, camera_name, image_file, original_image_file) values ($1,'2026-04-10 10:00:00',1,'Cam T4','D:\\DuLieuAnh\\2026\\t4_" + type + ".jpg','D:\\DuLieuAnh\\2026\\t4g_" + type + ".jpg')", [type]);
            await db.query("insert into tbl_events (event_type, event_time, camera_index, camera_name, image_file, is_confirmed_delete) values ($1,'2026-03-04 07:00:00',1,'Đã xóa','D:\\DuLieuAnh\\2026\\del.jpg', true)", [type]);
        }
        // camera khai báo ở phần mềm Avigilon
        await db.query("insert into tbl_cameras (id, machine_id, camera_no, enable, name) values (4, 0, 1, true, 'Cổng chính'), (5, 0, 2, false, 'Kho')");
        // id lớn (bigint) và vùng thời gian
        await db.query("insert into tbl_events (id, event_type, event_time, camera_index, camera_name, image_file) overriding system value values (5000000001, 1, '2026-03-05 00:00:00', 9, 'Cam lớn', 'D:\\DuLieuAnh\\2026\\big.jpg')");

        // khuôn mặt: 8 dòng
        var faces = [
            // [time, cam, employee_id, match, gender, age, emotion, mask, glasses, beard, deleted]
            ['2026-03-04 08:00:01', 1, 1, true,  'M', 25, 'vui', 'khau_trang', 'kinh', 'rau', false],
            ['2026-03-04 08:00:02', 1, 1, true,  'M', 26, 'buon', '', '', '', false],
            ['2026-03-04 08:00:03', 2, 2, true,  'F', 35, 'vui', '', 'kinh_ram', '', false],
            ['2026-03-04 08:00:04', 2, null, false, 'F', 5, '', '', '', '', false],
            ['2026-03-04 08:00:05', 3, null, false, 'M', 72, 'ngac_nhien', 'khau_trang', '', 'rau', false],
            ['2026-03-04 08:00:06', 3, null, false, 'M', 45, '', '', '', '', true],
            ['2026-04-02 09:00:00', 1, 1, true,  'M', 25, 'vui', '', '', '', false],
            ['2026-03-04 08:00:08', 1, null, false, 'F', 20, 'tuc_gian', '', 'kinh', '', false]
        ];
        for (var k = 0; k < faces.length; k++) {
            var f = faces[k];
            await db.query("insert into tbl_face_events (event_time, camera_index, camera_id, processing_ip, camera_name, image_file, original_image_file, employee_id, employee_name, is_match_success, gender, age, emotion_text, mask, glasses, beard, is_temp_deleted, detail_json, display_match_score, match_trackbar_threshold, matched_image_file, birth_year, alias, case_name, alert_unit) " +
                "values ($1,$2,$2,'10.0.0.1',$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,'{\"a\":1}',87.456,70,'match.jpg','1990','A','Vụ 1','Đơn vị 1')",
                [f[0], f[1], 'Cam ' + f[1], 'D:\\DuLieuAnhKM\\2026\\km_' + k + '.jpg', 'D:\\DuLieuAnhKM\\2026\\kmg_' + k + '.jpg', f[2], f[2] ? 'Nguyễn Văn A' : '', f[3], f[4], f[5], f[6], f[7], f[8], f[9], f[10]]);
        }

        console.log('DB tạm ' + DBNAME + ', cổng web ' + PORT);

        // ---- khởi động ----
        await test('sai mật khẩu PostgreSQL: web thoát với thông báo rõ', async function () {
            var bad = await startApp({ PGPASSWORD: 'sai-mat-khau-xyz' });
            assert.strictEqual(bad.exited, 1, 'phải thoát mã 1, thực tế: ' + bad.exited);
            assert.ok(/Không kết nối được PostgreSQL/.test(bad.out()), bad.out());
            assert.ok(!/sai-mat-khau-xyz/.test(bad.out()), 'không được in mật khẩu ra log');
        });
        await test('thiếu biến môi trường bí mật: web thoát, nêu tên biến, không in giá trị', async function () {
            var bad = await startApp({ SESSION_SECRET: '', JWT_SECRET: '', FACE_API_KEY: '' });
            assert.strictEqual(bad.exited, 1, 'phải thoát mã 1: ' + bad.out());
            assert.ok(/Thiếu biến môi trường: SESSION_SECRET, JWT_SECRET, FACE_API_KEY/.test(bad.out()), bad.out());
            assert.ok(!/test-face-key|test-session-secret/.test(bad.out()), 'không in giá trị bí mật');
        });
        app = await startApp();
        assert.ok(!app.exited, 'web không khởi động: ' + app.out());
        await test('khởi động: nối PG, nạp tài khoản và xe', async function () {
            assert.ok(/PostgreSQL ok/.test(app.out()));
            assert.ok(/Tài khoản đăng nhập: 1/.test(app.out()), app.out());   // chỉ tài khoản đang hoạt động
            assert.ok(/Xe cần chú ý: 1/.test(app.out()), app.out());    // status = 0
        });

        // ---- đăng nhập ----
        var cookie = '';
        await test('đăng nhập đúng (login chữ, mật khẩu PBKDF2) -> /index', async function () {
            var r = await login('admin', 'P@ss w0rd');
            assert.strictEqual(r.status, 302); assert.strictEqual(r.location, '/index');
            cookie = r.cookie;
        });
        await test('đăng nhập sai / tài khoản ngừng hoạt động -> /login', async function () {
            var r = await login('admin', 'sai'); assert.strictEqual(r.location, '/login');
            r = await login('u2', 'x'); assert.strictEqual(r.location, '/login');
        });
        await test('chưa đăng nhập: /anninh /khuonmat chuyển về /login', async function () {
            for (const p of ['/anninh', '/khuonmat', '/index']) {
                var r = await request('GET', p); assert.strictEqual(r.status, 302, p); assert.strictEqual(r.headers.location, '/login', p);
            }
        });
        await test('tài khoản tạo sau khi web chạy vẫn đăng nhập được (nạp lại từ DB)', async function () {
            await db.query("insert into tbl_users (name, login, password) values ('Mới', $1, $2)", [('moi'), await User.HashPassword('mk-moi')]);
            var r = await login('moi', 'mk-moi'); assert.strictEqual(r.location, '/index');
        });
        await test('/checkuser trả token / từ chối', async function () {
            var ok = JSON.parse((await request('POST', '/checkuser', { form: { login: 'admin', password: 'P@ss w0rd' } })).body);
            assert.strictEqual(ok.success, true); assert.ok(ok.token.length > 20);
            var no = JSON.parse((await request('POST', '/checkuser', { form: { login: 'admin', password: 'x' } })).body);
            assert.strictEqual(no.success, false);
        });
        await test('đăng xuất rồi vào /anninh bị chuyển về /login', async function () {
            var l = await login('admin', 'P@ss w0rd');
            var out = await request('GET', '/logout', { cookie: l.cookie }); assert.strictEqual(out.headers.location, '/login');
            var r = await request('GET', '/anninh', { cookie: l.cookie }); assert.strictEqual(r.headers.location, '/login');
        });

        // ---- bảo vệ route và file ----
        await test('chưa đăng nhập: POST trang báo cáo chuyển về /login', async function () {
            for (const p of ['/anninh', '/khuonmat', '/bienso']) {
                var r = await request('POST', p, { form: { datefrom: '2026-03-04' } });
                assert.strictEqual(r.status, 302, p); assert.strictEqual(r.headers.location, '/login', p);
            }
        });
        await test('chưa đăng nhập: POST AJAX trả 401', async function () {
            for (const p of ['/veTrenAnhBienSo', '/suabienso', '/veTrenAnhKhuonMat', '/detectfacesearch']) {
                var r = await request('POST', p, { form: { idevent: '1' } }); assert.strictEqual(r.status, 401, p);
            }
        });
        await test('không tải được mã nguồn, cấu hình, chứng chỉ', async function () {
            for (const p of ['/app.js', '/config.js', '/config.json', '/.env', '/package.json', '/db/events.js', '/routes/bienso.js', '/views/login.ejs',
                             '/ssl/private.key', '/ssl/cert.crt', '/ssl_baocaoweb.vn.rar', '/ffmpeg.exe', '/node_modules/express/package.json',
                             '/public/js/indexZoomAnh.js', '/js/..%2f..%2fapp.js', '/node_modules/toastr/build/..%2f..%2f..%2fapp.js']) {
                var r = await request('GET', p, { cookie: cookie }); assert.ok(r.status === 404 || r.status === 403, p + ' -> ' + r.status);
            }
        });
        await test('mọi file giao diện mà các trang tham chiếu đều tải được', async function () {
            var seen = new Set();
            var phone = 'Mozilla/5.0 (iPhone; CPU iPhone OS 15_0 like Mac OS X) Mobile/15E148';
            for (const p of ['/login', '/index', '/anninh', '/khuonmat', '/bienso']) {
                for (const ua of ['', phone]) {
                    var html = (await request('GET', p, { cookie: cookie, userAgent: ua })).body.replace(/<!--[\s\S]*?-->/g, '');
                    for (const m of html.matchAll(/(?:src|href)\s*=\s*["']([^"'<>]+\.(?:js|css|jpg|png|gif))["']/g))
                        if (!/^(https?:)?\/\//.test(m[1])) seen.add('/' + m[1].replace(/^\//, ''));
                }
            }
            for (const f of fs.readdirSync(path.join(ROOT, 'public', 'images', 'bg'))) seen.add('/images/bg/' + f);
            seen.add('/images/loading2.gif');
            assert.ok(seen.size > 20, 'tìm được ' + seen.size + ' file');
            var bad = [];
            for (const u of seen) { var r = await request('GET', u); if (r.status !== 200) bad.push(u + ' -> ' + r.status); }
            assert.strictEqual(bad.length, 0, bad.join(', '));
            console.log('       (' + seen.size + ' file giao diện)');
        });

        // ---- lỗi chức năng đã sửa ----
        await test('"Ghi nhớ đăng nhập": có tích thì cookie có hạn, không tích thì cookie phiên', async function () {
            var page = (await request('GET', '/login')).body;
            assert.ok(/name="rememberme"/.test(page));
            var yes = await request('POST', '/login', { form: { username: 'admin', password: 'P@ss w0rd', rememberme: 'on' } });
            var no = await request('POST', '/login', { form: { username: 'admin', password: 'P@ss w0rd' } });
            assert.ok(/Expires=/i.test(String(yes.headers['set-cookie'])), 'có Expires');
            assert.ok(!/Expires=/i.test(String(no.headers['set-cookie'])), 'không có Expires');
        });
        await test('script nằm trong trang đều đúng cú pháp (kể cả khi không khai các địa chỉ IP_...)', async function () {
            var bad = [];
            for (const p of ['/anninh', '/khuonmat', '/bienso']) {
                var html = (await request('GET', p, { cookie: cookie })).body.replace(/<!--[\s\S]*?-->/g, '');
                var i = 0;
                for (const m of html.matchAll(/<script(?![^>]*\bsrc=)[^>]*>([\s\S]*?)<\/script>/g)) {
                    i++;
                    try { new vm.Script(m[1]); } catch (e) { bad.push(p + ' script #' + i + ': ' + e.message); }
                }
            }
            assert.strictEqual(bad.length, 0, bad.join('; '));
        });
        await test('biển số: Elasticsearch không tới được hoặc thiếu tham số vẫn trả trang, không treo', async function () {
            var r1 = await request('GET', '/bienso?biensomoi=1', { cookie: cookie }); assert.strictEqual(r1.status, 200);
            var r2 = await request('POST', '/bienso', { cookie: cookie, form: { datefrom: '2026-03-04', timefrom: '00:00:00', dateto: '2026-03-04', timeto: '23:59:59' } });
            assert.strictEqual(r2.status, 200);
            var r3 = await request('POST', '/bienso', { cookie: cookie, form: {} }); assert.strictEqual(r3.status, 200);
        });
        async function faceSearch(from, to) {
            faceCalls.length = 0;
            return request('POST', '/khuonmat', { cookie: cookie, form: { datefrom: from, timefrom: '00:00:00', dateto: to, timeto: '23:59:59', sldiemgiamsat: '-1', fileAnhKMTimKiem: 'http://10.82.160.131:85/a.jpgKM.jpg', rangenguongfacesearch: '5' } });
        }
        await test('tìm khuôn mặt theo ảnh qua 3 tháng: gọi đủ, gộp kết quả, trả trang một lần', async function () {
            var r = await faceSearch('2026-02-10', '2026-04-20');
            assert.strictEqual(r.status, 200); assert.strictEqual(faceCalls.length, 3, faceCalls.join());
            assert.ok(r.body.includes('3 sự kiện'), 'gộp 3 tháng');
            assert.ok(!/ERR_HTTP_HEADERS_SENT/.test(app.out()));
        });
        await test('tìm khuôn mặt theo ảnh: một tháng lỗi vẫn có kết quả kèm cảnh báo; lỗi hết vẫn trả trang', async function () {
            var r = await faceSearch('2026-04-10', '2026-05-20');
            assert.strictEqual(r.status, 200); assert.ok(r.body.includes('1 sự kiện') && r.body.includes('lỗi 1/2 tháng'));
            var r2 = await faceSearch('2026-05-01', '2026-05-20');
            assert.strictEqual(r2.status, 200); assert.ok(r2.body.includes('lỗi 1/1 tháng'));
            assert.ok(!app.out().includes('test-face-key'), 'không ghi khóa dịch vụ ra log');
        });

        await test('cấu hình lấy từ biến môi trường: số dòng mỗi trang, cặp địa chỉ phải khai đủ hai đầu', async function () {
            var r = await request('POST', '/anninh', { cookie: cookie, form: { datefrom: '2026-03-04', timefrom: '00:00:00', dateto: '2026-03-04', timeto: '23:59:59', sldiemgiamsat: '-1', slloaibaocao: '5' } });
            assert.strictEqual(countMatches(r.body, /<img src=[^>]*data-idevent=/g), 3, 'PAGE_SIZE=3');
            assert.ok(r.body.includes('var ipBienSo = {"lan":"10.0.0.1:85","internet":"1.2.3.4:85"};'));
            assert.ok(r.body.includes('var ipAnNinh = {"lan":"","internet":""};'), 'khai một đầu thì bỏ qua');
        });

        await test('tiêu đề tab theo từng trang, tên đơn vị lấy từ TEN_DON_VI (được mã hóa HTML)', async function () {
            for (const t of [['/login', 'Đăng nhập'], ['/index', 'Trang chủ'], ['/bienso', 'Báo cáo biển số'], ['/anninh', 'Báo cáo an ninh'], ['/khuonmat', 'Báo cáo khuôn mặt']]) {
                var r = await request('GET', t[0], { cookie: cookie });
                assert.ok(r.body.includes('<title>' + t[1] + ' - Đơn vị &lt;thử&gt;</title>'), t[0]);
                assert.ok(!/Xưởng SCTH|Duy Tiên|Bắc Giang/.test(r.body.replace(/<!--[\s\S]*?-->/g, '')), t[0] + ' còn tên viết cứng');
            }
        });

        await test('thông báo đăng nhập hiện đúng một lần; log không có cảnh báo lỗi thời của Node', async function () {
            var bad = await request('POST', '/login', { form: { username: 'admin', password: 'sai' } });
            var c = (bad.headers['set-cookie'] || []).map(function (x) { return x.split(';')[0]; }).join('; ');
            assert.ok((await request('GET', '/login', { cookie: c })).body.includes('Thông tin đăng nhập không đúng.'));
            assert.ok(!(await request('GET', '/login', { cookie: c })).body.includes('Thông tin đăng nhập không đúng.'), 'chỉ hiện một lần');
            var r = await request('GET', '/anninh');
            var c2 = (r.headers['set-cookie'] || []).map(function (x) { return x.split(';')[0]; }).join('; ');
            assert.ok((await request('GET', '/login', { cookie: c2 })).body.includes('Bạn cần đăng nhập vào hệ thống.'));
            assert.ok(!/DeprecationWarning/.test(app.out()), app.out());
        });

        // ---- phân quyền ----
        async function taoNguoiDung(login, role) {
            await db.query('insert into tbl_users (name, login, password) values ($1, $1, $2)', [login, await User.HashPassword('mk')]);
            if (role) await ganVaiTro(login, role);
            return (await dangNhap(login)).cookie;
        }
        function dangNhap(u) { return login(u, 'mk'); }
        async function ma(method, p, c, form, headers) { return (await request(method, p, { cookie: c, form: form, headers: headers })).status; }
        var ajax = { 'X-Requested-With': 'XMLHttpRequest' };
        var cKhaiThac, cCanhBao, cKhong, cChiXem;
        await db.query("insert into tbl_roles (code, name) values ('chixem', 'Chỉ xem')");
        await db.query("insert into tbl_role_permissions (role_id, permission_id) select r.id, p.id from tbl_roles r, tbl_permissions p where r.code = 'chixem' and p.code = 'event_report.view'");
        cKhaiThac = await taoNguoiDung('kt', 'khaithac');
        cCanhBao = await taoNguoiDung('cb', 'canhbao');
        cKhong = await taoNguoiDung('khongvaitro', null);
        cChiXem = await taoNguoiDung('chixem', 'chixem');
        await test('trang báo cáo theo vai trò: admin/khaithac vào được hết, canhbao chỉ an ninh, không vai trò thì không', async function () {
            var bang = [[cookie, 200, 200, 200], [cKhaiThac, 200, 200, 200], [cCanhBao, 403, 403, 200], [cKhong, 403, 403, 403], [cChiXem, 200, 200, 200]];
            for (var i = 0; i < bang.length; i++) {
                var ps = ['/bienso', '/khuonmat', '/anninh'];
                for (var j = 0; j < ps.length; j++) {
                    assert.strictEqual(await ma('GET', ps[j], bang[i][0]), bang[i][j + 1], 'GET ' + ps[j] + ' người ' + i);
                    assert.strictEqual(await ma('POST', ps[j], bang[i][0], { datefrom: '2026-03-04', timefrom: '00:00:00', dateto: '2026-03-04', timeto: '23:59:59' }), bang[i][j + 1], 'POST ' + ps[j] + ' người ' + i);
                }
            }
            assert.ok((await request('GET', '/bienso', { cookie: cCanhBao })).body.includes('không có quyền'));
        });
        await test('sửa biển số cần event_report.update; tên index lạ bị từ chối', async function () {
            var f = { tenbangsql: 'tbleventbs_2026_03', idevent: '1', biensomoi: 'x' };
            assert.strictEqual(await ma('POST', '/suabienso', cCanhBao, f, ajax), 403);
            assert.strictEqual(await ma('POST', '/suabienso', cChiXem, f, ajax), 403);
            assert.strictEqual(await ma('POST', '/suabienso', cKhaiThac, f, ajax), 500, 'qua được phân quyền, lỗi vì không có Elasticsearch');
            for (const p of ['/suabienso', '/veTrenAnhBienSo']) assert.strictEqual(await ma('POST', p, cookie, { tenbangsql: '.security', idevent: '1' }, ajax), 400, p);
        });
        await test('không có match_report.view: không tìm theo ảnh, không lộ đối tượng', async function () {
            assert.strictEqual(await ma('POST', '/detectfacesearch', cChiXem, { fileanhfacesearch: 'x' }, ajax), 403);
            assert.strictEqual(await ma('POST', '/veTrenAnhKhuonMat', cChiXem, { isFaceSearch: '1', vehicleImagePath: 'x' }, ajax), 403);
            assert.strictEqual(await ma('POST', '/khuonmat', cChiXem, { datefrom: '2026-03-04', timefrom: '00:00:00', dateto: '2026-03-04', timeto: '23:59:59', fileAnhKMTimKiem: 'a.jpgKM.jpg' }), 403);
            var form = { datefrom: '2026-03-04', timefrom: '00:00:00', dateto: '2026-03-04', timeto: '23:59:59', sldiemgiamsat: '-1', txtIDDoiTuongKM: 'ID-1' };
            var it = (await request('POST', '/khuonmat', { cookie: cChiXem, form: form })).body;
            assert.ok(!it.includes('Nguyễn Văn A') && !it.includes('Trần B'), 'không lộ tên');
            assert.ok(it.includes('6 sự kiện'), 'bỏ qua lọc theo đối tượng');
            assert.ok((await request('POST', '/khuonmat', { cookie: cKhaiThac, form: form })).body.includes('Nguyễn Văn A'));
        });
        await test('menu và trang chủ chỉ hiện mục được phép', async function () {
            var cb = (await request('GET', '/anninh', { cookie: cCanhBao })).body;
            assert.ok(cb.includes('<a href="/anninh">') && !cb.includes('<a href="/bienso">'));
            var home = (await request('GET', '/index', { cookie: cCanhBao })).body;
            assert.ok(home.includes('href="/anninh"') && !home.includes('<a href="/bienso" class'));
            assert.ok((await request('GET', '/index', { cookie: cKhong })).body.includes('chưa được cấp quyền'));
        });
        await test('đổi quyền hoặc khóa tài khoản có hiệu lực khi đang đăng nhập', async function () {
            var doi = function () { return new Promise(function (r) { setTimeout(r, 2200); }); };
            await db.query("delete from tbl_user_roles where user_id = (select id from tbl_users where login = 'kt')"); await doi();
            assert.strictEqual(await ma('GET', '/anninh', cKhaiThac), 403);
            await db.query("update tbl_users set is_active = false where login = 'cb'"); await doi();
            var r = await request('GET', '/anninh', { cookie: cCanhBao }); assert.strictEqual(r.headers.location, '/login');
        });

        // ---- báo cáo an ninh ----
        var types = [['1', 'danhnhau', 4], ['3', 'vukhi', 6], ['4', 'nga', 5], ['5', 'khoichay', 1], ['6', 'camche', 7]];
        for (const t of types) {
            await test('an ninh loại ' + t[0] + ' (' + t[1] + '): chỉ đúng loại, không lẫn dòng đã xóa', async function () {
                var r = await request('POST', '/anninh', { cookie: cookie, form: { datefrom: '2026-03-04', timefrom: '00:00:00', dateto: '2026-03-04', timeto: '23:59:59', sldiemgiamsat: '-1', slloaibaocao: t[0] } });
                assert.strictEqual(r.status, 200);
                var expected = 5;
                assert.ok(r.body.includes(expected + ' sự kiện'), 'tổng ' + expected + ' sự kiện');
                assert.ok(r.body.includes('data-tenbangsql="' + t[1] + '"'), 'mã loại trả về cho trình duyệt là ' + t[1] + ', không phải tên bảng');
                assert.ok(!/tbl_events|event_type/.test(r.body), 'không lộ tên bảng');
                assert.ok(!r.body.includes('del.jpg'));
                assert.ok(r.body.includes('04/03/2026 05:06:05'), 'giờ hiển thị đúng, không lệch múi giờ');
            });
        }
        await test('an ninh qua 2 tháng + id bigint lớn', async function () {
            var r = await request('POST', '/anninh', { cookie: cookie, form: { datefrom: '2026-03-04', timefrom: '00:00:00', dateto: '2026-04-30', timeto: '23:59:59', sldiemgiamsat: '-1', slloaibaocao: '5' } });
            assert.ok(r.body.includes('7 sự kiện'), 'khói cháy: 5 + 1 (id lớn) + 1 (tháng 4) = 7');
            assert.ok(r.body.includes('data-idevent="5000000001"'), 'id bigint không bị làm tròn/đổi kiểu');
        });
        await test('an ninh lọc camera', async function () {
            var r = await request('POST', '/anninh', { cookie: cookie, form: { datefrom: '2026-03-04', timefrom: '00:00:00', dateto: '2026-03-04', timeto: '23:59:59', sldiemgiamsat: '3', slloaibaocao: '5' } });
            assert.ok(r.body.includes('1 sự kiện'));
        });
        await test('features.json: ô loại chỉ có loại đang bật, loại tắt gửi lên thì dùng loại mặc định', async function () {
            var r = await request('GET', '/anninh', { cookie: cookie });
            for (const v of ['1', '3', '4', '5', '6']) assert.ok(r.body.includes('<option value="' + v + '"'), 'có loại ' + v);
            assert.ok(!r.body.includes('<option value="0"') && !r.body.includes('<option value="2"'), 'không có vùng cấm / đám đông');
            var r2 = await request('POST', '/anninh', { cookie: cookie, form: { datefrom: '2026-03-04', timefrom: '00:00:00', dateto: '2026-03-04', timeto: '23:59:59', sldiemgiamsat: '-1', slloaibaocao: '0' } });
            assert.ok(r2.body.includes('data-tenbangsql="khoichay"'), 'vùng cấm đang tắt: hiện khói cháy');
            assert.ok(r2.body.includes('<option value="5" selected'), 'ô chọn khớp dữ liệu');
        });
        await test('ô camera lấy từ tbl_cameras', async function () {
            var r = await request('GET', '/anninh', { cookie: cookie });
            assert.ok(r.body.includes('<option value="4">4 - Cổng chính</option>'), 'camera 4');
            assert.ok(r.body.includes('5 - Kho (tắt)'), 'camera tắt có ghi chú');
        });
        await test('an ninh GET mặc định (hôm nay, không có dữ liệu) vẫn hiển thị trang', async function () {
            var r = await request('GET', '/anninh', { cookie: cookie }); assert.strictEqual(r.status, 200);
        });
        await test('an ninh: chuỗi tấn công trong tham số không lỗi, bảng vẫn còn', async function () {
            for (const bad of ["1; drop table tbl_events;--", "' or 1=1 --", "-1 or 1=1", "9999999999999999999"]) {
                var r = await request('POST', '/anninh', { cookie: cookie, form: { datefrom: '2026-03-04', timefrom: '00:00:00', dateto: '2026-03-04', timeto: '23:59:59', sldiemgiamsat: bad, slloaibaocao: bad } });
                assert.strictEqual(r.status, 200, bad);
            }
            var n = (await db.query('select count(*)::int as n from tbl_events')).rows[0].n;
            assert.ok(n > 40, 'tbl_events còn nguyên');
            var r2 = await request('POST', '/anninh', { cookie: cookie, form: { datefrom: 'không phải ngày', timefrom: 'x', dateto: '2026-03-04', timeto: '23:59:59', slloaibaocao: '5' } });
            assert.ok(r2.status === 200 || r2.status === 500, 'ngày sai không làm sập tiến trình');
            var alive = await request('GET', '/login'); assert.strictEqual(alive.status, 200, 'web vẫn sống');
        });

        // ---- khuôn mặt ----
        async function face(form) {
            var f = Object.assign({ datefrom: '2026-03-04', timefrom: '00:00:00', dateto: '2026-03-04', timeto: '23:59:59', sldiemgiamsat: '-1', slhienthi: '', txtIDDoiTuongKM: '', txtDacTinhKM: '', fileAnhKMTimKiem: '', rangenguongfacesearch: '5' }, form);
            return request('POST', '/khuonmat', { cookie: cookie, form: f });
        }
        var cases = [
            ['tất cả trong ngày (bỏ dòng xóa tạm)', {}, 6],
            ['cảnh báo (đối chiếu thành công)', { slhienthi: 'Cảnh báo' }, 3],
            ['không cảnh báo', { slhienthi: 'Không cảnh báo' }, 3],
            ['camera 2', { sldiemgiamsat: '2' }, 2],
            ['nam', { txtDacTinhKM: 'Nam' }, 3],
            ['nữ, tuổi 30-39', { txtDacTinhKM: 'Nữ tuổi: 30-39' }, 1],
            ['tuổi 70-', { txtDacTinhKM: 'tuổi: 70-' }, 1],
            ['tuổi 0-2 (không có)', { txtDacTinhKM: 'tuổi: 0-2' }, 0],
            ['vui', { txtDacTinhKM: 'Vui' }, 2],
            ['có khẩu trang', { txtDacTinhKM: 'Có khẩu trang' }, 2],
            ['không khẩu trang', { txtDacTinhKM: 'Không khẩu trang' }, 4],
            ['có kính', { txtDacTinhKM: 'Có kính' }, 3],
            ['kính râm', { txtDacTinhKM: 'Kính râm' }, 1],
            ['có râu ria', { txtDacTinhKM: 'Có râu ria' }, 2],
            ['đối tượng ID-1', { txtIDDoiTuongKM: 'ID-1' }, 2],
            ['hai tháng', { dateto: '2026-04-30' }, 7],
            ['kết hợp: nam + vui + cảnh báo', { txtDacTinhKM: 'Nam Vui', slhienthi: 'Cảnh báo' }, 1]
        ];
        for (const c of cases) {
            await test('khuôn mặt: ' + c[0], async function () {
                var r = await face(c[1]);
                assert.strictEqual(r.status, 200);
                var got = countMatches(r.body, /data-idevent="\d+"/g);
                if (c[2] === 0) assert.ok(!/ sự kiện;/.test(r.body) || r.body.includes('0 sự kiện') || got === 0, 'phải trống');
                else assert.ok(r.body.includes(c[2] + ' sự kiện'), 'tổng ' + c[2] + ' sự kiện');
                assert.ok(!r.body.includes('kmg_5.jpg') && !r.body.includes('km_5.jpg'), 'không hiện dòng xóa tạm');
            });
        }
        await test('khuôn mặt: danh sách đối tượng có trong trang, chuỗi tấn công vô hại', async function () {
            var r = await face({});
            assert.ok(r.body.includes('Nguyễn Văn A') && r.body.includes('Trần B'));
            var r2 = await face({ txtIDDoiTuongKM: "ID-1; drop table tbl_face_events;--", txtDacTinhKM: "' or 1=1 --", sldiemgiamsat: "1 or 1=1" });
            assert.strictEqual(r2.status, 200);
            assert.strictEqual((await db.query('select count(*)::int as n from tbl_face_events')).rows[0].n, 8);
        });
        await test('khuôn mặt GET mặc định', async function () {
            var r = await request('GET', '/khuonmat', { cookie: cookie }); assert.strictEqual(r.status, 200);
        });
        await test('trang di động (user-agent điện thoại) dùng view mobile', async function () {
            var opts = { method: 'POST', host: '127.0.0.1', port: PORT, path: '/anninh', rejectUnauthorized: false, headers: { 'Content-Type': 'application/x-www-form-urlencoded', Cookie: cookie, 'User-Agent': 'Mozilla/5.0 (iPhone; CPU iPhone OS 15_0 like Mac OS X) AppleWebKit/605.1.15 Mobile/15E148' } };
            var body = new URLSearchParams({ datefrom: '2026-03-04', timefrom: '00:00:00', dateto: '2026-03-04', timeto: '23:59:59', sldiemgiamsat: '-1', slloaibaocao: '5' }).toString();
            var res = await new Promise(function (resolve, reject) { var rq = https.request(opts, function (rs) { var b = ''; rs.on('data', function (d) { b += d; }); rs.on('end', function () { resolve({ status: rs.statusCode, body: b }); }); }); rq.on('error', reject); rq.write(body); rq.end(); });
            assert.strictEqual(res.status, 200); assert.ok(res.body.includes('5 sự kiện'));
        });

        await test('mọi trang báo cáo mở được trên máy tính và điện thoại, đều có menu người dùng chứa Đăng xuất', async function () {
            var phone = 'Mozilla/5.0 (iPhone; CPU iPhone OS 15_0 like Mac OS X) Mobile/15E148';
            for (const p of ['/anninh', '/khuonmat', '/bienso']) {
                for (const ua of ['', phone]) {
                    var r = await request('GET', p, { cookie: cookie, userAgent: ua });
                    assert.strictEqual(r.status, 200, p + (ua ? ' (di động)' : ''));
                    assert.ok(/data-toggle="dropdown"[\s\S]{0,400}ten-nguoi-dung">Quản trị<[\s\S]{0,400}class="dropdown-menu"[\s\S]{0,200}href="\/logout"/.test(r.body), p + (ua ? ' (di động)' : '') + ': thiếu menu người dùng');
                }
            }
        });

        // ---- chi tiết khuôn mặt (truy vấn của /veTrenAnhKhuonMat) ----
        const events = require('../db/events');
        await test('chi tiết khuôn mặt theo id (đối chiếu) và theo tên ảnh', async function () {
            var id = (await db.query("select id from tbl_face_events where image_file like '%km_0.jpg'")).rows[0].id;
            var d = await events.faceDetail({ id: id }, true);
            assert.strictEqual(d.TenNhanVien, 'Nguyễn Văn A'); assert.strictEqual(d.GioiTinh, 'M'); assert.strictEqual(d.Tuoi, 25);
            assert.strictEqual(d.DiemDoiChieuHienThi, 87.456); assert.strictEqual(d.NguongChonTrackbarDoiChieu, 70); assert.strictEqual(d.FileAnhTrungKhop, 'match.jpg');
            var d2 = await events.faceDetail({ imageFile: 'D:\\DuLieuAnhKM\\2026\\km_0.jpg' }, false);
            assert.strictEqual(d2.GioiTinh, 'M'); assert.strictEqual(d2.TenNhanVien, undefined);
            assert.strictEqual(await events.faceDetail({ id: "1; drop table x" }, false), null);
            assert.strictEqual(await events.faceDetail({ imageFile: "' or 1=1 --" }, false), null);
        });
        await test('loại sự kiện chỉ nhận mã trong danh sách', async function () {
            assert.throws(function () { events.aiType('tbl_events; drop table x'); });
            assert.throws(function () { events.aiType('__proto__'); });
            await assert.rejects(events.searchAi('constructor', '2026-01-01', '2026-12-31', {}, 1, 10));
        });

        // ---- ngắt PG giữa chừng: lỗi gọn, tự nối lại ----
        await test('ngắt kết nối PG giữa chừng: web không sập, tự nối lại', async function () {
            var killer = admin(); await killer.connect();
            await killer.query("select pg_terminate_backend(pid) from pg_stat_activity where datname = $1 and application_name = 'webanninh'", [DBNAME]);
            await killer.end();
            await new Promise(function (r) { setTimeout(r, 500); });
            var r1 = await request('POST', '/anninh', { cookie: cookie, form: { datefrom: '2026-03-04', timefrom: '00:00:00', dateto: '2026-03-04', timeto: '23:59:59', sldiemgiamsat: '-1', slloaibaocao: '2' } });
            var r2 = await request('POST', '/anninh', { cookie: cookie, form: { datefrom: '2026-03-04', timefrom: '00:00:00', dateto: '2026-03-04', timeto: '23:59:59', sldiemgiamsat: '-1', slloaibaocao: '2' } });
            assert.ok(r2.status === 200 && r2.body.includes('5 sự kiện'), 'lần sau đã nối lại: ' + r2.status);
        });

        // ---- tắt chức năng trong features.json: ẩn khỏi menu và chặn đường dẫn ----
        await test('features.json tắt khuôn mặt và mọi cảnh báo AI: ẩn menu, chặn /khuonmat /anninh', async function () {
            app.child.kill();
            await new Promise(function (r) { app.child.on('exit', r); if (app.child.exitCode !== null) r(); });
            app = await startApp({ FEATURES_FILE: writeFeatures('off', { FaceRecognition: false, LicensePlate: true, FireSmoke: false }) });
            var c = (await login('admin', 'P@ss w0rd')).cookie;
            var home = await request('GET', '/index', { cookie: c });
            assert.ok(home.body.includes('href="/bienso"'), 'biển số vẫn hiện');
            assert.ok(!home.body.includes('href="/khuonmat"') && !home.body.includes('href="/anninh"'), 'khuôn mặt / an ninh bị ẩn');
            for (const p of ['/khuonmat', '/anninh']) {
                var r = await request('GET', p, { cookie: c });
                assert.strictEqual(r.status, 403, p);
                assert.ok(r.body.includes('chưa được bật'), p + ' báo chức năng chưa bật');
            }
            var st = await request('GET', '/statistics', { cookie: c });
            assert.strictEqual(st.status, 200);
            assert.ok(!st.body.includes('section-ai') && !st.body.includes('section-face'), 'thống kê không có an ninh / khuôn mặt');
        });
    } catch (e) {
        failed++;
        console.log('LỖI HẠ TẦNG TEST: ' + (e && e.stack ? e.stack : e));
    } finally {
        if (app && app.child) app.child.kill();
        faceMock.close();
        try { await db.end(); } catch (e) {}
        var a2 = admin(); await a2.connect();
        await a2.query('drop database if exists "' + DBNAME + '" with (force)');
        await a2.end();
        console.log('\n' + passed + ' đạt, ' + failed + ' lỗi');
        process.exit(failed ? 1 : 0);
    }
})();
