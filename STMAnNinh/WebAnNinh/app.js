var express     = require("express"),
    app         = express(),
    moment      = require('moment'),
    bodyParser  = require("body-parser"),
    passport    = require("passport"),
    LocalStrategy = require("passport-local"),
    diemGS      = require("./models/diemgs"),
    User        = require("./models/user"),
    fs          = require('fs'),
    jwt         = require('jsonwebtoken'),
    sql         = require("mssql"),
    flash       = require("connect-flash"),
    mqtt        = require('mqtt'),
    cors        = require('cors'),
    https = require('https')


//requiring routes
var indexRoutes = require("./routes/index"),
    biensoRoutes = require("./routes/bienso"),
    anninhRoutes = require("./routes/anninh"),
    giaothongRoutes = require("./routes/giaothong"),
    dendoRoutes = require("./routes/dendo"),
    devachRoutes = require("./routes/devach"),
    retraiRoutes = require("./routes/retrai"),
    dungdoRoutes = require("./routes/dungdo"),
    mubaohiemRoutes = require("./routes/mubaohiem"),
    quasonguoiRoutes = require("./routes/quasonguoi"),
    khuonmatRoutes = require("./routes/khuonmat")

//doc thong tin tu config file
var configFile = JSON.parse(fs.readFileSync('config.json', 'utf8'));

// app.use(bodyParser.urlencoded({extended: true}));
app.use(bodyParser.json({limit: '50mb'}));
app.use(bodyParser.urlencoded({limit: '50mb', extended: true}));

app.set("view engine", "ejs");
//day file anh trong thu muc web len mang
app.use(express.static(__dirname + '/'));
app.use(express.static('C:/DuLieuAnh/'));
app.use(express.static('D:/DuLieuAnh/'));
app.use(express.static('D:/DuLieuAnhBS/'));
app.use(express.static('D:/DuLieuAnhKM/'));
app.use(express.static('E:/DuLieuAnh/'));
app.use(express.static('E:/DuLieuAnhBS/'));
app.use(express.static('E:/DuLieuAnhKM/'));

app.use(flash());
// app.use(express.json({limit: '25mb'}));
// app.use(express.urlencoded({limit: '25mb'}));

diemGS.LoadDiemGS(configFile);
diemGS.LoadBienSoDen(configFile);
User.LoadUsers(configFile);

app.use(cors())

// PASSPORT CONFIGURATION
app.use(require("express-session")({
    secret: "Once again Rusty wins cutest dog!",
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
        if (getUser != null)
        {
            done(null, getUser);
        }
    }
    catch (err) {
        console.log(err);
    }
});

passport.use('local', new LocalStrategy(
    function (username,password,done) {
        try{
            var getUser = User.GetUser(username, password);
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

app.use(function(req, res, next){
   res.locals.currentUser = req.user;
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

app.use("/", indexRoutes);
app.use("/", biensoRoutes);
app.use("/", anninhRoutes);
app.use("/", giaothongRoutes);
app.use("/", dendoRoutes);
app.use("/", devachRoutes);
app.use("/", retraiRoutes);
app.use("/", dungdoRoutes);
app.use("/", mubaohiemRoutes);
app.use("/", quasonguoiRoutes);
app.use("/", khuonmatRoutes);

const optionsSSL = {
     key: fs.readFileSync("ssl/private.key"),
     cert: fs.readFileSync("ssl/cert.crt")
     // ca: [
     //          fs.readFileSync("ssl/ca.crt")
     // ]
 }
// var httpServer = http.createServer(app);
// var httpsServer = https.createServer(options, app);

// httpServer.listen(8080);
// httpsServer.listen(8443);

https.createServer(optionsSSL, app)
   .listen(configFile.portweb, ()=>{
     console.log("Bao cao web HTTPS dang chay o cong: " + configFile.portweb)
   });
