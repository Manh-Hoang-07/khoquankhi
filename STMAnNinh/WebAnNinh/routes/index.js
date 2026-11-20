var express     = require("express"),
    passport    = require("passport"),
    jwt         = require('jsonwebtoken'),
    User        = require("../models/user")

var router      = express.Router();
const middleware = require("../middleware");
const { isLoggedIn, isLoggedInBegin } = middleware;
var MobileDetect = require('mobile-detect');

// get trang chu
router.get("/", isLoggedInBegin, function(req, res){
  var md = new MobileDetect(req.headers['user-agent']);
  if (md.mobile() == null)
  {
   res.render("index");
 }
 else {
   res.render("indexmobile");
 }
});

// get Landing page
router.get("/index", isLoggedIn, function(req, res){
  var md = new MobileDetect(req.headers['user-agent']);
  if (md.mobile() == null)
  {
   res.render("index");
 }
 else {
   res.render("indexmobile");
 }
});

router.post("/checkuser", async function(req, res){
    try{
        var user = await User.Authenticate(req.body.login, req.body.password);
        if (user != null)
        {
            var payload = {
              login: req.body.login,
              password: req.body.password,
            };
            var secret = process.env.JWT_SECRET;
            var thoigian = {expiresIn: 86400};//24 gio

            var token = jwt.sign(payload, secret, thoigian);

            // return the information including token as JSON
            res.json({
              success: true,
              message: 'Enjoy your token!',
              token: token
            });
        }
        else
        {
            res.json({
                      success: false,
                      message: 'Tài khoản không đúng',
                      token: ''
                    });
        }
    }
    catch (err) {
        console.log(err);
        if (!res.headersSent) res.status(500).json({ success: false, message: 'Lỗi hệ thống', token: '' });
    }
})

// show login form
router.get("/login", function(req, res){
   res.render("login");
});
// handling login logic
router.post("/login", passport.authenticate("local",
    {
        successRedirect: "/index",
        failureRedirect: "/login",
        failureFlash: "Thông tin đăng nhập không đúng."//req.flash("error", "Thông tin đăng nhập không đúng");
    }), function(req, res){
});

// logic route
router.get("/logout", function(req, res){
   req.logout();   // passport 0.4.x: đồng bộ, không nhận callback
   res.redirect("/login");
});

module.exports = router;
