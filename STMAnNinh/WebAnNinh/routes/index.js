var express     = require("express"),
    passport    = require("passport"),
    sql         = require("mssql"),
    fs          = require('fs'),
    moment      = require('moment'),
    diemGS      = require("../models/diemgs"),
    User        = require("../models/user"),
    cmd         = require('node-cmd')

var router      = express.Router();
const middleware = require("../middleware");
const { isLoggedIn, isLoggedInBegin } = middleware;
var MobileDetect = require('mobile-detect');

//doc thong tin tu config file
var configFile = JSON.parse(fs.readFileSync('config.json', 'utf8'));

// get trang chu
router.get("/", isLoggedInBegin, function(req, res){
  md = new MobileDetect(req.headers['user-agent']);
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
  md = new MobileDetect(req.headers['user-agent']);
  if (md.mobile() == null)
  {
   res.render("index");
 }
 else {
   res.render("indexmobile");
 }
});

router.post("/checkuser", function(req, res){
    try{
        var isUserOK = User.CheckUser(req.body.login, req.body.password);
        if (isUserOK)
        {
            var payload = {
              login: req.body.login,
              password: req.body.password,
            };
            var secret = 'toiyeubienbac';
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
   req.logout();
   res.redirect("/login");
});

router.post("/thongkedendonamnay", function(req, res){
    try{
      // console.log(req.body);
      //
      //    console.log(req.body.commandstringTrongNgay);
      //
      //      res.send("ok");

        var tenbang1 = "tblEventRL_" + moment().format("YYYY") + "_1";
        var tenbang2 = "tblEventRL_" + moment().format("YYYY") + "_2";
        var tenbang3 = "tblEventRL_" + moment().format("YYYY") + "_3";
        var tenbang4 = "tblEventRL_" + moment().format("YYYY") + "_4";
        var tenbang5 = "tblEventRL_" + moment().format("YYYY") + "_5";
        var tenbang6 = "tblEventRL_" + moment().format("YYYY") + "_6";
        var tenbang7 = "tblEventRL_" + moment().format("YYYY") + "_7";
        var tenbang8 = "tblEventRL_" + moment().format("YYYY") + "_8";
        var tenbang9 = "tblEventRL_" + moment().format("YYYY") + "_9";
        var tenbang10 = "tblEventRL_" + moment().format("YYYY") + "_10";
        var tenbang11 = "tblEventRL_" + moment().format("YYYY") + "_11";
        var tenbang12 = "tblEventRL_" + moment().format("YYYY") + "_12";

        // var commandstring1 = "select count(id) as soluong, CAST(sum(TienPhat) AS bigint) as tienphat from " + tenbang1 + " where XacNhanXoa = 0";
        // var commandstring2 = "select count(id) as soluong, CAST(sum(TienPhat) AS bigint) as tienphat from " + tenbang2 + " where XacNhanXoa = 0";
        // var commandstring3 = "select count(id) as soluong, CAST(sum(TienPhat) AS bigint) as tienphat from " + tenbang3 + " where XacNhanXoa = 0";
        // var commandstring4 = "select count(id) as soluong, CAST(sum(TienPhat) AS bigint) as tienphat from " + tenbang4 + " where XacNhanXoa = 0";
        // var commandstring5 = "select count(id) as soluong, CAST(sum(TienPhat) AS bigint) as tienphat from " + tenbang5 + " where XacNhanXoa = 0";
        // var commandstring6 = "select count(id) as soluong, CAST(sum(TienPhat) AS bigint) as tienphat from " + tenbang5 + " where XacNhanXoa = 0";
        // var commandstring7 = "select count(id) as soluong, CAST(sum(TienPhat) AS bigint) as tienphat from " + tenbang5 + " where XacNhanXoa = 0";
        // var commandstring8 = "select count(id) as soluong, CAST(sum(TienPhat) AS bigint) as tienphat from " + tenbang8 + " where XacNhanXoa = 0";
        // var commandstring9 = "select count(id) as soluong, CAST(sum(TienPhat) AS bigint) as tienphat from " + tenbang9 + " where XacNhanXoa = 0";
        // var commandstring10 = "select count(id) as soluong, CAST(sum(TienPhat) AS bigint) as tienphat from " + tenbang10 + " where XacNhanXoa = 0";
        // var commandstring11 = "select count(id) as soluong, CAST(sum(TienPhat) AS bigint) as tienphat from " + tenbang11 + " where XacNhanXoa = 0";
        // var commandstring12 = "select count(id) as soluong, CAST(sum(TienPhat) AS bigint) as tienphat from " + tenbang12 + " where XacNhanXoa = 0";
        var commandstring1 = "select count(id) as soluong from " + tenbang1 + " where XacNhanXoa = 0";
        var commandstring2 = "select count(id) as soluong from " + tenbang2 + " where XacNhanXoa = 0";
        var commandstring3 = "select count(id) as soluong from " + tenbang3 + " where XacNhanXoa = 0";
        var commandstring4 = "select count(id) as soluong from " + tenbang4 + " where XacNhanXoa = 0";
        var commandstring5 = "select count(id) as soluong from " + tenbang5 + " where XacNhanXoa = 0";
        var commandstring6 = "select count(id) as soluong from " + tenbang5 + " where XacNhanXoa = 0";
        var commandstring7 = "select count(id) as soluong from " + tenbang5 + " where XacNhanXoa = 0";
        var commandstring8 = "select count(id) as soluong from " + tenbang8 + " where XacNhanXoa = 0";
        var commandstring9 = "select count(id) as soluong from " + tenbang9 + " where XacNhanXoa = 0";
        var commandstring10 = "select count(id) as soluong from " + tenbang10 + " where XacNhanXoa = 0";
        var commandstring11 = "select count(id) as soluong from " + tenbang11 + " where XacNhanXoa = 0";
        var commandstring12 = "select count(id) as soluong from " + tenbang12 + " where XacNhanXoa = 0";

        var commandstringTrongNgay = req.body.commandstringTrongNgay;
        var commandstringTrongThang = req.body.commandstringTrongThang;
        var commandstring = commandstring1 + ";" + commandstring2 + ";" + commandstring3 + ";" + commandstring4 + ";" + commandstring5 + ";" + commandstring6 + ";" + commandstring7 + ";" + commandstring8 + ";" + commandstring9 + ";" + commandstring10 + ";" + commandstring11 + ";" + commandstring12 + ";" + commandstringTrongNgay + ";" + commandstringTrongThang;
        // console.log(commandstring);
        baocaothongke(req, res, commandstring);

    }
    catch (err) {
        console.log(err);
    }
})
router.post("/thongketocdonamnay", function(req, res){
    try{
        // // console.log(req.body);
        // var biensomoi = req.body.biensomoi;
        // var tenbangsql = req.body.tenbangsql;
        //
        // if (tenbangsql === '')
        // {
        //   if (tenbangsql.indexOf('tblEventSP_') > -1)
        //     tenbangsql = "tblEventSP_" + moment().format("YYYY_M");  //tblEventSP_2016_6
        //   else
        //     tenbangsql = "tblEventRL_" + moment().format("YYYY_M");  //tblEventSP_2016_6
        // }
        // var idevent = req.body.idevent;
        //
        // var commandstring = "update " + tenbangsql + " set PlateNumber = '" + biensomoi + "' where id = " + idevent + "";
        var tenbang1 = "tblEventSP_" + moment().format("YYYY") + "_1";
        var tenbang2 = "tblEventSP_" + moment().format("YYYY") + "_2";
        var tenbang3 = "tblEventSP_" + moment().format("YYYY") + "_3";
        var tenbang4 = "tblEventSP_" + moment().format("YYYY") + "_4";
        var tenbang5 = "tblEventSP_" + moment().format("YYYY") + "_5";
        var tenbang6 = "tblEventSP_" + moment().format("YYYY") + "_6";
        var tenbang7 = "tblEventSP_" + moment().format("YYYY") + "_7";
        var tenbang8 = "tblEventSP_" + moment().format("YYYY") + "_8";
        var tenbang9 = "tblEventSP_" + moment().format("YYYY") + "_9";
        var tenbang10 = "tblEventSP_" + moment().format("YYYY") + "_10";
        var tenbang11 = "tblEventSP_" + moment().format("YYYY") + "_11";
        var tenbang12 = "tblEventSP_" + moment().format("YYYY") + "_12";

        var commandstring1 = "select count(id) as soluong from " + tenbang1 + " where XacNhanXoa = 0";
        var commandstring2 = "select count(id) as soluong from " + tenbang2 + " where XacNhanXoa = 0";
        var commandstring3 = "select count(id) as soluong from " + tenbang3 + " where XacNhanXoa = 0";
        var commandstring4 = "select count(id) as soluong from " + tenbang4 + " where XacNhanXoa = 0";
        var commandstring5 = "select count(id) as soluong from " + tenbang5 + " where XacNhanXoa = 0";
        var commandstring6 = "select count(id) as soluong from " + tenbang5 + " where XacNhanXoa = 0";
        var commandstring7 = "select count(id) as soluong from " + tenbang5 + " where XacNhanXoa = 0";
        var commandstring8 = "select count(id) as soluong from " + tenbang8 + " where XacNhanXoa = 0";
        var commandstring9 = "select count(id) as soluong from " + tenbang9 + " where XacNhanXoa = 0";
        var commandstring10 = "select count(id) as soluong from " + tenbang10 + " where XacNhanXoa = 0";
        var commandstring11 = "select count(id) as soluong from " + tenbang11 + " where XacNhanXoa = 0";
        var commandstring12 = "select count(id) as soluong from " + tenbang12 + " where XacNhanXoa = 0";
        var commandstringTrongNgay = req.body.commandstringTrongNgay;
        var commandstringTrongThang = req.body.commandstringTrongThang;
        var commandstring = commandstring1 + ";" + commandstring2 + ";" + commandstring3 + ";" + commandstring4 + ";" + commandstring5 + ";" + commandstring6 + ";" + commandstring7 + ";" + commandstring8 + ";" + commandstring9 + ";" + commandstring10 + ";" + commandstring11 + ";" + commandstring12 + ";" + commandstringTrongNgay + ";" + commandstringTrongThang;
        // console.log(commandstring);
          baocaothongke(req, res, commandstring);

    }
    catch (err) {
        console.log(err);
    }
})

function baocaothongke(req, res, commandstring)
{
    try{
      const pool = new sql.ConnectionPool(configFile.configDB, err => {
          if (err) {
              console.log(err);
          } else {
              pool.request() // or: new sql.Request(pool1)
              .query(commandstring, (err, recordset) => {
                  if (err) {
                      console.log(err);
                  } else {
                      // // update thanh cong
                      // res.send('ok');
                      console.log(recordset.recordsets.length);
                      if (recordset != null && recordset.recordsets.length == 14)
                      {
                        // console.log(recordset.recordsets[16]);
                        // console.log(recordset.recordsets[17]);

                        var traloi ={
                          soluong1: recordset.recordsets[0][0].soluong,
                          tienphat1: recordset.recordsets[0][0].soluong,//recordset.recordsets[0][0].tienphat
                          soluong2: recordset.recordsets[1][0].soluong,
                          tienphat2: recordset.recordsets[1][0].soluong,
                          soluong3: recordset.recordsets[2][0].soluong,
                          tienphat3: recordset.recordsets[2][0].soluong,
                          soluong4: recordset.recordsets[3][0].soluong,
                          tienphat4: recordset.recordsets[3][0].soluong,
                          soluong5: recordset.recordsets[4][0].soluong,
                          tienphat5: recordset.recordsets[4][0].soluong,
                          soluong6: recordset.recordsets[5][0].soluong,
                          tienphat6: recordset.recordsets[5][0].soluong,
                          soluong7: recordset.recordsets[6][0].soluong,
                          tienphat7: recordset.recordsets[6][0].soluong,
                          soluong8: recordset.recordsets[7][0].soluong,
                          tienphat8: recordset.recordsets[7][0].soluong,
                          soluong9: recordset.recordsets[8][0].soluong,
                          tienphat9: recordset.recordsets[8][0].soluong,
                          soluong10: recordset.recordsets[9][0].soluong,
                          tienphat10: recordset.recordsets[9][0].soluong,
                          soluong11: recordset.recordsets[10][0].soluong,
                          tienphat11: recordset.recordsets[10][0].soluong,
                          soluong12: recordset.recordsets[11][0].soluong,
                          tienphat12: recordset.recordsets[11][0].soluong,
                          soluongtrongngay: recordset.recordsets[12][0].soluong,
                          soluongtrongThang: recordset.recordsets[13][0].soluong
                        }
                        console.log(traloi);
                        res.send(traloi);
                      }
                  }
              });
          }
      })
      sql.close();
    }
    catch (err) {
        console.log(err);
    }
}

router.post("/thongkehomnay", function(req, res){
    try{
        var commandstring = req.body.commandstringTrongNgay;
        // console.log(commandstring);
        const pool = new sql.ConnectionPool(configFile.configDB, err => {
            if (err) {
                console.log(err);
            } else {
                pool.request() // or: new sql.Request(pool1)
                .query(commandstring, (err, recordset) => {
                    if (err) {
                        console.log(err);
                    } else {
                        // // update thanh cong
                        // res.send('ok');
                        //console.log(recordset.recordsets.length);
                        if (recordset != null && recordset.recordsets.length == 1)
                        {
                          // console.log(recordset.recordsets[16]);
                          // console.log(recordset.recordsets[17]);

                          var traloi ={
                            soluongtrongngay: recordset.recordsets[0][0].soluong
                          }
                          //console.log(traloi);
                          res.send(traloi);
                        }
                    }
                });
            }
        })
        sql.close();

    }
    catch (err) {
        console.log(err);
    }
})

module.exports = router;
