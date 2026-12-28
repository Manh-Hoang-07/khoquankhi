require('./utils/errorLog');   // trước hết, để lỗi lúc khởi động cũng được ghi
try { require('./config').validate(); }   // thiếu biến môi trường bí mật: dừng ngay với thông báo rõ (không in giá trị)
catch (err) { console.error(err.message); process.exit(1); }
var express     = require("express"),
    app         = express(),
    bodyParser  = require("body-parser"),
    passport    = require("passport"),
    LocalStrategy = require("passport-local"),
    diemGS      = require("./models/diemgs"),
    User        = require("./models/user"),
    db          = require("./db"),
    fs          = require('fs'),
    path        = require('path'),
    secrets     = require('./utils/secrets'),
    flash       = require("./middleware/flash"),
    quyen       = require("./middleware/quyen"),
    catalog     = require("./db/catalog"),
    cors        = require('cors'),
    https = require('https')


//requiring routes (chỉ phần an ninh/khuôn mặt/biển số; phần giao thông không thuộc hệ thống này)
var indexRoutes = require("./routes/index"),
    biensoRoutes = require("./routes/bienso"),
    anninhRoutes = require("./routes/anninh"),
    nguoiRoutes = require("./routes/nguoi"),
    khuonmatRoutes = require("./routes/khuonmat"),
    statisticsRoutes = require("./routes/statistics")

var configWeb = require('./config').web;

// app.use(bodyParser.urlencoded({extended: true}));
app.use(bodyParser.json({limit: '50mb'}));
app.use(bodyParser.urlencoded({limit: '50mb', extended: true}));

app.set("views", path.join(__dirname, "views"));
app.set("view engine", "ejs");
app.locals.imageLink = require("./utils/media").imageLink;
app.locals.mapEnabled = !!require("./utils/map").tileTemplate(process.env.MAP_URL);
const alertVideoLog = require('./utils/alertVideoLog');
// chỉ công khai thư mục public/ và đúng các thư mục thư viện giao diện đang dùng (không công khai mã nguồn, cấu hình, chứng chỉ)
app.use(express.static(path.join(__dirname, 'public')));
[
    'bootstrap/dist', 'leaflet/dist', 'font-awesome/css', 'font-awesome/fonts', 'magnificent/src', 'toastr/build', 'sweetalert2/dist',
    'datatables.net/js', 'datatables.net-bs/js', 'datatables.net-dt/css', 'datatables.net-dt/images'
].forEach(function (dir) {
    app.use('/node_modules/' + dir, express.static(path.join(__dirname, 'node_modules', dir)));
});
app.use(function (req, res, next) {
    if ((req.method === 'GET' || req.method === 'HEAD') && /\.mp4$/i.test(req.path) &&
        !/^\/(?:remote-media|vms-video)\//i.test(req.path)) {
        var startedAt = Date.now();
        res.on('finish', function () {
            alertVideoLog.info('local.response_completed', {
                method: req.method,
                file: req.path,
                statusCode: res.statusCode,
                contentLength: res.getHeader('content-length') || '',
                durationMs: Date.now() - startedAt
            });
        });
    }
    next();
});
//day file anh su kien len mang
app.use(express.static('C:/DuLieuAnh/'));
app.use(express.static('D:/DuLieuAnh/'));
app.use(express.static('D:/DuLieuAnhBS/'));
app.use(express.static('D:/DuLieuAnhKM/'));
app.use(express.static('E:/DuLieuAnh/'));
app.use(express.static('E:/DuLieuAnhBS/'));
app.use(express.static('E:/DuLieuAnhKM/'));
// thư mục lưu khác do người dùng chọn ở phần mềm
app.use(require('./utils/media').serveStored);

app.use(flash());

app.use(cors())

// PASSPORT CONFIGURATION
app.use(require("express-session")({
    secret: process.env.SESSION_SECRET,
    resave: false,
    saveUninitialized: false
}));
app.use(passport.initialize());
app.use(passport.session());

passport.serializeUser(function(user, done) {
    done(null, user.ID);
});

passport.deserializeUser(function(id, done) {
    try{
        var getUser = User.GetUserByID(id);
        // phiên của tài khoản đã bị xóa/đổi: coi như chưa đăng nhập (không để request treo)
        done(null, getUser != null ? getUser : false);
    }
    catch (err) {
        done(err);
    }
});

passport.use('local', new LocalStrategy(
    async function (username,password,done) {
        try{
            var getUser = await User.Authenticate(username, password);
            if (getUser != null)
            {
               return done(null, getUser);
            }
            else
            {
                return done(null, false, { message: 'Incorrect username and password' });
            }
        }
        catch (err) {
            return done(err);
        }
    }
))

// tiêu đề tab theo trang và tên đơn vị (dùng trong views)
const TEN_TRANG = { '/': 'Trang chủ', '/index': 'Trang chủ', '/login': 'Đăng nhập', '/bienso': 'Báo cáo biển số', '/anninh': 'Báo cáo an ninh', '/khuonmat': 'Báo cáo khuôn mặt', '/statistics': 'Thống kê' };
app.use(function(req, res, next){
   res.locals.tenTrang = TEN_TRANG[req.path.toLowerCase().replace(/(.)\/+$/, '$1')] || 'Báo cáo';
   res.locals.tenDonVi = configWeb.tenDonVi;
   res.locals.currentUser = req.user;
   res.locals.quyen = quyen.bangQuyen(req.user);
   res.locals.error = req.flash("error");
   next();
});

// chuc nang Remember Me
app.use( function (req, res, next) {
  if ( req.method == 'POST' && req.url == '/login' ) {
    if ( req.body.rememberme ) {
      req.session.cookie.maxAge = 2592000000; // 30*24*60*60*1000 Rememeber 'me' for 30 days
    } else {
      req.session.cookie.expires = false;
    }
  }
  next();
});

app.use(require("./routes/account"));
app.use(require("./routes/media"));
app.use(require("./routes/map"));
app.use(require("./middleware/reportQuery"));
app.use("/", indexRoutes);
app.use("/", biensoRoutes);
app.use("/", anninhRoutes);
app.use("/", nguoiRoutes);
app.use("/", khuonmatRoutes);
app.use("/", statisticsRoutes);
app.use(require("./routes/apidocs"));

async function start()
{
    // kết nối PostgreSQL trước: sai cấu hình thì thoát với thông báo rõ, không chạy web "nửa vời"
    try {
        await db.ping();
    } catch (err) {
        console.error(err.message);
        process.exit(1);
    }
    // phân quyền cần đọc được các bảng vai trò/quyền: thiếu quyền CSDL thì dừng với hướng dẫn rõ
    try {
        await catalog.listUserPermissions(null);
    } catch (err) {
        console.error('Không đọc được bảng phân quyền: ' + err.message + '. Chạy lại phần GRANT trong db/tao_role_web.sql cho tài khoản PostgreSQL của web.');
        process.exit(1);
    }
    await User.LoadUsers();
    setInterval(function () { User.LoadUsers(true); }, configWeb.napLaiQuyenGiay * 1000).unref();
    await diemGS.LoadBienSoDen();
    await diemGS.LoadCamera();

    var optionsSSL;
    try {
        optionsSSL = {
            key: secrets.readPrivateKey(path.join(secrets.baseDir, "ssl", "private.key")),
            cert: fs.readFileSync(path.join(secrets.baseDir, "ssl", "cert.crt"))
        };
    } catch (err) {
        console.error(err.message);
        process.exit(1);
    }

    var port = configWeb.port;
    https.createServer(optionsSSL, app)
       .listen(port, ()=>{
         console.log("Bao cao web HTTPS dang chay o cong: " + port)
       });
}

start();
