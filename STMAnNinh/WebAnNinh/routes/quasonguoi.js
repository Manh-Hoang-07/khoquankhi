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

//bao cao tốc độ khi gõ trên trinh duyệt http://baocao/quasonguoi
router.get("/quasonguoi", isLoggedIn, function (req, res) {
    try
    {
        // console.log(req.query);
        var reqbody = {
            bienso1: "",
            datefrom: moment().format("YYYY-MM-DD"),
            dateto: moment().format("YYYY-MM-DD"),
            sldiemgiamsat: "",
            slxetinh: "",
            slloaixe: "",
            bienso2: "",
            loaitimkiem: 0
        }
        //kich vao dau tien
        if (req.query.biensomoi == undefined)
        {
            var bangdb = "tblEventSoNguoi_" + moment().format("YYYY_M");  //tblEventSP_2016_6
            var dateFrom = moment({hour: 0}).format("YYYY-MM-DD HH:mm:ss");
            var dateTo = moment({hour: 23, minute: 59, seconds: 59}).format("YYYY-MM-DD HH:mm:ss");
            var commandstring = "select * from " + bangdb + " where XacNhanXoa = '0' and EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";
            // if (req.user != undefined && req.user.LoginWeb == 'catpbg'){
            //   commandstring = "select * from " + bangdb + " where (XacNhanXoa = 0 or (XacNhanXoa = 1 and LyDoXoaTam not like N'%Trùng với biển số 1 chu kỳ%')) and EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";
            //
            // }
            baocaoquasonguoiTimKiem(req, res, commandstring, reqbody);

        }
    }
    catch (err) {
        console.log(err);
    }
});
function CheckIpNoiMang(remoteIPAddress){
  try {
    var isNoiMang = true;
     //var kiemtraIPstring = req.connection.remoteAddress;
     // một số trương hợp có firewall nên remoteIpAddress không phải là public ip mà địa chỉ của router: 192.168.1.1
     if (remoteIPAddress != '::1' && remoteIPAddress.length > 14)
     {
      var kiemtraIPstring = remoteIPAddress.substring(0, 14)
      var kiemtraIPstring2 = kiemtraIPstring.substring(0, 10)

      if ((kiemtraIPstring != "::ffff:192.168" &&
      kiemtraIPstring2 != "::ffff:172" &&
      kiemtraIPstring2 != "::ffff:127" &&
      kiemtraIPstring2 != "::ffff:10.") || remoteIPAddress.endsWith(".1.1"))
      {
        isNoiMang = false;
      }
     }
     return isNoiMang;
  } catch (e) {
    return false;
  }
}
function baocaoquasonguoiTimKiem(req, res, commandString, reqbody)
{
    try{
      md = new MobileDetect(req.headers['user-agent']);
        // console.log(commandString);
        const pool = new sql.ConnectionPool(configFile.configDB, err => {
          const isIPNoiMang = CheckIpNoiMang(req.socket.remoteAddress);
            if (err) {
                console.log(err);
            } else {
                pool.request() // or: new sql.Request(pool1)
                .query(commandString, (err, recordset) => {
                    if (err) {
                        console.log(err);
                    } else {
                        if (recordset != null && recordset.recordsets.length > 0)
                        {
                          try {
                              var totalViPhams = 0,
                                      pageSize = 12,
                                      pageCount = 0,
                                      currentPage = 1,
                                      viphams = [],
                                      viphamsArrays = [],
                                      viphamsList = [];

                              for (var j = 0; j < recordset.recordsets.length; j++) {
                                    //set default variables
                                    var quasonguois = recordset.recordsets[j];

                                    totalViPhams += quasonguois.length;
                                    //genreate list of viphams
                                    for (var i = 0; i < quasonguois.length; i++) {
                                      var ipMayXuLy = quasonguois[i].IPMayXuLy;
                                      var tencam = 'vị trí camera'
                                      try {
                                        tencam = diemGS.GetThongTinDiemGS_all(quasonguois[i].MaSoDiemGS, quasonguois[i].MaSoHuongGS).MoTaDiemGS;
                                      }
                                      catch (err) {
                                          console.log(err);
                                      }
                                     //  if (tencam.length < 60) {
                                     //    while (tencam.length < 60) {
                                     //      tencam = tencam + '_'
                                     //    }
                                     //  }
                                     //  else if(tencam.length > 60)
                                     // {
                                     //   tencam = tencam.substr(0, 60)
                                     // }
                                        viphams.push({
                                            ID: quasonguois[i].ID,
                                            EventDateTime: moment(quasonguois[i].EventDateTime).utc().format('DD/MM/YYYY HH:mm:ss'),
                                            //EventDateTime: quasonguois[i].EventDateTime,
                                            PlateNumber: quasonguois[i].PlateNumber,
                                            // Speed: quasonguois[i].Speed,
                                            // SpeedLimit: quasonguois[i].SpeedLimit,
                                            // SpeedOver: quasonguois[i].SpeedOver,
                                            VehicleImagePath: GetLinkAnh(quasonguois[i].VehicleImagePath, ipMayXuLy, isIPNoiMang),
                                            PanoramaImagePath: GetLinkAnh(quasonguois[i].PanoramaImagePath, ipMayXuLy, isIPNoiMang),
                                            RecordingPath: GetLinkAnh(quasonguois[i].VehicleImagePath + ".mp4", ipMayXuLy, isIPNoiMang),
                                            // VehicleImagePath: "http://14.238.43.42:89" + quasonguois[i].VehicleImagePath.substring(12),
                                            // PanoramaImagePath: "http://14.238.43.42:89" + quasonguois[i].PanoramaImagePath.substring(12),
                                            // RecordingPath: "http://14.238.43.42:89" + quasonguois[i].VehicleImagePath.substring(12) + ".mp4",
                                            TenCam: tencam,
                                            DiemGiamSat: tencam,
                                            Tenbangsql: "tblEventSoNguoi_" + moment(quasonguois[i].EventDateTime).utc().format("YYYY_M")
                                        });
                                    }
                                }

                              pageCount = parseInt(totalViPhams/pageSize);
                              if (pageCount*pageSize < totalViPhams) {
                                      pageCount = pageCount+1;
                                  }

                              //split list into groups
                              while (viphams.length > 0) {
                                  viphamsArrays.push(viphams.splice(0, pageSize));
                              }


                              if (typeof req.body.page !== 'undefined') {
                                  currentPage = +req.body.page;
                              }

                              //show list of viphams from group
                              viphamsList = viphamsArrays[+currentPage - 1];
                              if (md.mobile() == null)
                              {
                                res.render("quasonguoi", {
                                   quasonguois: viphamsList,
                                   pageSize: pageSize,
                                   totalViPhams: totalViPhams,
                                   pageCount: pageCount,
                                   currentPage: currentPage,
                                   currentUser: req.user,
                                   diemGSs: diemGS.GetListDiemGS_all(),
                                   reqbody: reqbody
                                });
                              }
                              else {
                                res.render("quasonguoimobile", {
                                   quasonguois: viphamsList,
                                   pageSize: pageSize,
                                   totalViPhams: totalViPhams,
                                   pageCount: pageCount,
                                   currentPage: currentPage,
                                   currentUser: req.user,
                                   diemGSs: diemGS.GetListDiemGS_all(),
                                   reqbody: reqbody
                                });
                              }
                            } catch (err) {
                                console.log(err);
                            }
                        }
                        else
                        {
                          if (md.mobile() == null)
                          {
                            res.render("quasonguoi", {
                                quasonguois: null,
                                pageSize: 0,
                                totalViPhams: 0,
                                pageCount: 0,
                                currentPage: 0,
                                diemGSs: diemGS.GetListDiemGS_all(),
                                reqbody: reqbody
                                });
                          }
                          else {
                            res.render("quasonguoimobile", {
                                quasonguois: null,
                                pageSize: 0,
                                totalViPhams: 0,
                                pageCount: 0,
                                currentPage: 0,
                                diemGSs: diemGS.GetListDiemGS_all(),
                                reqbody: reqbody
                                });
                          }
                        }
                    }

                }
                );
            }
        })

        sql.close();


    }
    catch (err) {
        console.log(err);
    }
}
function GetLinkAnh(path, ipMayXuLy, isIPNoiMang)
{
  try {
    var path1 = path.substring(13);
    var path2 = path.substring(15);
    // console.log(isCharNumber(path1[0]));
    if (isCharNumber(path1[0]))
        path2 = path1;

    // path2 = "http://" + ipMayXuLy + ":85/" + path2;
    // if (isIPNoiMang == false) {
    //   if (ipMayXuLy + ":85" == configFile.ipBienSo.lan) {
    //     path2 = path2.replace(configFile.ipBienSo.lan, configFile.ipBienSo.internet);
    //   }
    //   else if (ipMayXuLy + ":85" == configFile.ipKhuonMat.lan) {
    //     path2 = path2.replace(configFile.ipKhuonMat.lan, configFile.ipKhuonMat.internet);
    //   }
    //   else if (ipMayXuLy + ":85" == configFile.ipAnNinh.lan) {
    //     path2 = path2.replace(configFile.ipAnNinh.lan, configFile.ipAnNinh.internet);
    //   }
    //   else if (ipMayXuLy + ":85" == configFile.ipquasonguoi.lan) {
    //     path2 = path2.replace(configFile.ipquasonguoi.lan, configFile.ipquasonguoi.internet);
    //   }
    //   else if (ipMayXuLy + ":85" == configFile.ip181.lan) {
    //     path2 = path2.replace(configFile.ip181.lan, configFile.ip181.internet);
    //   }
    //   else if (ipMayXuLy + ":85" == configFile.ip182.lan) {
    //     path2 = path2.replace(configFile.ip182.lan, configFile.ip182.internet);
    //   }
    //   else if (ipMayXuLy + ":85" == configFile.ip183.lan) {
    //     path2 = path2.replace(configFile.ip183.lan, configFile.ip183.internet);
    //   }
    //   else if (ipMayXuLy + ":85" == configFile.ip184.lan) {
    //     path2 = path2.replace(configFile.ip184.lan, configFile.ip184.internet);
    //   }
    // }
    return path2
  } catch (err) {
      console.log(err);
      return path
  }
}
function isCharNumber(c) {
  return c >= '0' && c <= '9';
}
function baocaoquasonguoicapnhat(req, res, commandstring, maxID_input, reqbody)
{
    try{
      md = new MobileDetect(req.headers['user-agent']);
        const pool = new sql.ConnectionPool(configFile.configDB, err => {
          const isIPNoiMang = CheckIpNoiMang(req.socket.remoteAddress);
            if (err) {
                console.log(err);
            } else {
                pool.request() // or: new sql.Request(pool1)
                .query(commandstring, (err, recordset) => {
                    if (err) {
                        console.log(err);
                    } else {
                        if (recordset != null && recordset.recordset.length > 0)
                        {
                            var maxID = recordset.recordset[0].ID;

                            if (maxID > maxID_input)
                            {
                                var viphams = [];
                                var viphamSQL = recordset.recordset;

                                //genreate list of viphams
                                for (var i = 0; i < viphamSQL.length; i++) {
                                   var ipMayXuLy = viphamSQL[i].IPMayXuLy;

                                   var tencam = 'vị trí camera'
                                   try {
                                     tencam = diemGS.GetThongTinDiemGS_all(viphamSQL[i].MaSoDiemGS, viphamSQL[i].MaSoHuongGS).MoTaDiemGS;
                                   }
                                   catch (err) {
                                       console.log(err);
                                   }

                                    viphams.push({
                                        id: viphamSQL[i].ID,
                                        stt: i + 1,
                                        bienso: viphamSQL[i].PlateNumber,
                                        // tocdo: viphamSQL[i].Speed + '/' + viphamSQL[i].SpeedLimit,
                                        ngaygio: moment(viphamSQL[i].EventDateTime).utc().format('HH:mm:ss DD/MM/yyyy'),
                                        diemgs: tencam,
                                        anhbienso: GetLinkAnh(viphamSQL[i].VehicleImagePath, ipMayXuLy, isIPNoiMang),
                                        anhtoancanh: GetLinkAnh(viphamSQL[i].PanoramaImagePath, ipMayXuLy, isIPNoiMang),
                                        video: GetLinkAnh(viphamSQL[i].VehicleImagePath + ".mp4", ipMayXuLy, isIPNoiMang),

                                        // anhbienso: "http://14.238.43.42:89" + viphamSQL[i].VehicleImagePath.substring(12),
                                        // anhtoancanh: "http://14.238.43.42:89" + viphamSQL[i].PanoramaImagePath.substring(12),
                                        // video: "http://14.238.43.42:89" + viphamSQL[i].VehicleImagePath.substring(12) + ".mp4",
                                    });
                                }
                                if (maxID_input == -1)
                                {
                                  if (md.mobile() == null)
                                  {
                                    res.render("quasonguoicapnhat", {
                                       quasonguois: viphams,
                                       currentUser: req.user,
                                       // diemGSs: diemGS.GetListDiemGS(1),
                                       diemGSs: diemGS.GetListDiemGS_all(),
                                       maxID: maxID,
                                       reqbody: reqbody
                                    });
                                  }
                                  else {
                                    res.render("quasonguoicapnhatmobile", {
                                       quasonguois: viphams,
                                       currentUser: req.user,
                                       // diemGSs: diemGS.GetListDiemGS(1),
                                       diemGSs: diemGS.GetListDiemGS_all(),
                                       maxID: maxID,
                                       reqbody: reqbody
                                    });
                                  }
                                }
                                else
                                {
                                    var send = {
                                        table: viphams,
                                        maxID: maxID,
                                        reqbody: reqbody
                                    }
                                    res.send(send);
                                }
                            }
                            else
                            {
                                res.send('no');
                            }
                        }
                        else {
                          if (maxID_input == -1)
                          {
                            if (md.mobile() == null)
                            {
                              res.render("quasonguoicapnhat", {
                                 quasonguois: [],
                                 currentUser: req.user,
                                 // diemGSs: diemGS.GetListDiemGS(1),
                                 diemGSs: diemGS.GetListDiemGS_all(),
                                 maxID: maxID,
                                 reqbody: reqbody
                              });
                            }
                            else {
                              res.render("quasonguoicapnhatmobile", {
                                 quasonguois: [],
                                 currentUser: req.user,
                                 // diemGSs: diemGS.GetListDiemGS(1),
                                 diemGSs: diemGS.GetListDiemGS_all(),
                                 maxID: maxID,
                                 reqbody: reqbody
                              });
                            }
                          }
                          else
                          {
                              res.send('no');
                          }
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

router.post("/quasonguoi", function(req, res){
    try{
        /*console.log(req.body);*/
        var reqbody = {
            bienso1: "",
            datefrom: moment().format("YYYY-MM-DD"),
            dateto: moment().format("YYYY-MM-DD"),
            sldiemgiamsat: "",
            // tocdoxe: "",
            slxetinh: "",
            slloaixe: "",
            bienso2: "",
            loaitimkiem: 0
        }
        var ngayDauTienCoDuLieu = moment("2020-06-01 00:00:00").format("YYYY-MM-DD HH:mm:ss");
        if (req.body.datefrom == undefined) //su kien search ngay o ngoai
        {
            var bienso = req.body.bienso1;
            reqbody.bienso1 = bienso;

            var bangdb = "tblEventSoNguoi_" + moment().format("YYYY_M");  //tblEventSP_2016_6
            var dateFrom = moment({hour: 0}).format("YYYY-MM-DD HH:mm:ss");
            var dateTo = moment({hour: 23, minute: 59, seconds: 59}).format("YYYY-MM-DD HH:mm:ss");
            if (dateFrom >= ngayDauTienCoDuLieu) {
              //console.log(bangdb);
              var commandstring = "select * from " + bangdb + " where XacNhanXoa = 0 and PlateNumber like '%" + bienso + "%' and EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";
              // if (req.user != undefined && req.user.LoginWeb == 'catpbg'){
              //   commandstring = "select * from " + bangdb + " where (XacNhanXoa = 0 or (XacNhanXoa = 1 and LyDoXoaTam not like N'%Trùng với biển số 1 chu kỳ%')) and PlateNumber like '%" + bienso + "%' and EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";
              //
              // }
              baocaoquasonguoiTimKiem(req, res, commandstring, reqbody);
            }

        }
        else //su kien search voi dieu kien
        {
            //console.log(req.body);
            var datefrom = req.body.datefrom;
            var dateto = moment(req.body.dateto).add(1, 'd').add(-1, 's');
            var sldiemgiamsat = req.body.sldiemgiamsat;
            // var tocdoxe = req.body.tocdoxe;
            var slxetinh = req.body.slxetinh;
            var slloaixe = req.body.slloaixe;
            var bienso = req.body.bienso2;

            reqbody.bienso1 = "";
            reqbody.datefrom = req.body.datefrom;
            reqbody.dateto = req.body.dateto;
            reqbody.sldiemgiamsat = sldiemgiamsat;
            // reqbody.tocdoxe = tocdoxe;
            reqbody.slxetinh = slxetinh;
            reqbody.slloaixe = slloaixe;
            reqbody.bienso2 = bienso;
            reqbody.loaitimkiem = 1;

            //console.log(moment(datefrom).format("YYYY-MM-DD HH:mm:ss") +"   "+moment(dateto).format("YYYY-MM-DD HH:mm:ss"));
            var listDateTimeTimKiems = getListDateTimeTimKiems(datefrom, dateto);//so thang tim kiem bat dau tu 0
            var commandTimKiem = "";
            var conditionString2 = "";
            if (sldiemgiamsat != -1)
                conditionString2 += " and MaSoDiemGS = " + sldiemgiamsat + "";
            // if (tocdoxe !== '')
            //     conditionString2 += " and Speed >= " + tocdoxe + "";
            if (slxetinh === 'Quảng Nam')
                conditionString2 += " and (PlateNumber like '92%')";
            else if (slxetinh === 'Tỉnh khác')
                conditionString2 += " and (PlateNumber not like '92%')";
            if (slloaixe === 'Xe máy')
                conditionString2 += " and VehicleType < 2";
            else if (slloaixe === 'Xe ôtô')
              conditionString2 += " and VehicleType = 2";

            for (var i = listDateTimeTimKiems.length - 1; i >= 0; i--)
            {
                var dateFromTimKiem = moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY-MM-DD HH:mm:ss");
                var dateToTimKiem = moment(listDateTimeTimKiems[i].dateTimeTo).format("YYYY-MM-DD HH:mm:ss")
                if(dateFromTimKiem >= ngayDauTienCoDuLieu){
                  var conditionString = "XacNhanXoa = 0 and PlateNumber like '%" + bienso + "%' and EventDateTime >= '" + dateFromTimKiem + "' and EventDateTime <= '" + dateToTimKiem + "'";
                  // if (req.user != undefined && req.user.LoginWeb == 'catpbg'){
                  //   conditionString = "(XacNhanXoa = 0 or (XacNhanXoa = 1 and LyDoXoaTam not like N'%Trùng với biển số 1 chu kỳ%')) and PlateNumber like '%" + bienso + "%' and EventDateTime >= '" + dateFromTimKiem + "' and EventDateTime <= '" + dateToTimKiem + "'";
                  // }
                  var bangDatabase = "tblEventSoNguoi_" + moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY_M");
                  if(commandTimKiem == "")
                      commandTimKiem = "Select * from " + bangDatabase + " where " + conditionString + conditionString2 + " order by id desc";
                  else
                      commandTimKiem += "; Select * from " + bangDatabase + " where " + conditionString + conditionString2 + " order by id desc";
                }
            }

            baocaoquasonguoiTimKiem(req, res, commandTimKiem, reqbody);
        }

    }
    catch (err) {
        console.log(err);
    }
})

//bao cao toc do cap nhat
router.get("/quasonguoicapnhat", isLoggedIn, function (req, res) {
   try
    {
        var reqbody = {
            sldiemgiamsat: ""
        }
        var bangdb = "tblEventSoNguoi_" + moment().format("YYYY_M");  //tblEventSP_2016_6
        var dateFrom = moment({hour: 0}).format("YYYY-MM-DD HH:mm:ss");
        var dateTo = moment({hour: 23, minute: 59, seconds: 59}).format("YYYY-MM-DD HH:mm:ss");

        var commandstring = "select top(20) * from " + bangdb + " where XacNhanXoa = 0 and EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";

        // if (req.user != undefined && req.user.LoginWeb == 'catpbg') {
        //   commandstring = "select top(20) * from " + bangdb + " where (XacNhanXoa = 0 or (XacNhanXoa = 1 and LyDoXoaTam not like N'%Trùng với biển số 1 chu kỳ%')) and EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";
        // }
        //baocaotocdoTimKiem(req, res, commandstring, reqbody);
        baocaoquasonguoicapnhat(req, res, commandstring, -1, reqbody);
         // res.render("tocdocapnhat");
    }
    catch (err) {
        console.log(err);
    }
});
//update toc do cap nhat theo timer
router.post("/quasonguoicapnhat", function(req, res){
    try{
        //console.log(req.body);
        var reqbody = {
            sldiemgiamsat: req.body.sldiemgiamsat
        }

        if (req.body.maxID != undefined) //su kien search ngay o ngoai
        {
            var maxID = req.body.maxID;

            var bangdb = "tblEventSoNguoi_" + moment().format("YYYY_M");  //tblEventSP_2016_6
            var dateFrom = moment({hour: 0}).format("YYYY-MM-DD HH:mm:ss");
            var dateTo = moment({hour: 23, minute: 59, seconds: 59}).format("YYYY-MM-DD HH:mm:ss");

            var commandstring = "select top(20) * from " + bangdb + " where XacNhanXoa = 0 and EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";
            // console.log(req.user);
            //
            // // console.log(req.body)
            // if (req.user != undefined && req.user.LoginWeb == 'catpbg') {
            //   commandstring = "select top(20) * from " + bangdb + " where (XacNhanXoa = 0 or (XacNhanXoa = 1 and LyDoXoaTam not like N'%Trùng với biển số 1 chu kỳ%')) and EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";
            // }
            if (req.body.sldiemgiamsat != -1){

              commandstring = "select top(20) * from " + bangdb + " where XacNhanXoa = 0 and EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' and MaSoDiemGS = " + req.body.sldiemgiamsat + " order by id desc";

              // if (req.user != undefined && req.user.LoginWeb == 'catpbg') {
              //   commandstring = "select top(20) * from " + bangdb + " where (XacNhanXoa = 0 or (XacNhanXoa = 1 and LyDoXoaTam not like N'%Trùng với biển số 1 chu kỳ%')) and EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' and MaSoDiemGS = " + req.body.sldiemgiamsat + " order by id desc";
              // }
            }


            //baocaotocdoTimKiem(req, res, commandstring, reqbody);
            baocaoquasonguoicapnhat(req, res, commandstring, maxID, reqbody);
        }


    }
    catch (err) {
        console.log(err);
    }
})

function getListDateTimeTimKiems(dateFrom, dateTo)
{
    var soThangTimKiem = 0;

    if (moment(dateFrom) <= moment(dateTo))
    {
        var dateTimeString = moment(dateFrom).format("YYYY-MM") + "-01-00-00-00";
        var dateFrom1 = moment(dateTimeString, "YYYY-MM-DD-HH-mm-ss");
        dateTimeString = moment(dateTo).format("YYYY-MM") + "-01-23-59-59";
        var dateTo1 = moment(dateTimeString, "YYYY-MM-DD-HH-mm-ss");
        //console.log(dateFrom1);
        //console.log(dateTo1);

        while (dateTo1 > dateFrom1)
        {
            dateFrom1 = moment(dateFrom1).add(1, 'M');
            if (dateTo1 > dateFrom1)
                soThangTimKiem++;
        }
    }

    //return soThangTimKiem;
    var listDateTimeTimKiems = [];
    if (soThangTimKiem == 0)
    {
        //tim trong cung 1 thang
        listDateTimeTimKiems.push({
                dateTimeFrom: dateFrom,
                dateTimeTo: dateTo,
                commandString: "",
                isSearch: false
            });
    }
    else if (soThangTimKiem == 1)
    {
        //tim trong 2 thang
        var dateTimeString = moment(dateFrom).format("YYYY-MM") + "-01-23-59-59";
        var dateTimeTo = moment(dateTimeString, "YYYY-MM-DD-HH-mm-ss").add(1, 'M').add(-1, 'd');
        listDateTimeTimKiems.push({
                dateTimeFrom: dateFrom,
                dateTimeTo: dateTimeTo,
                commandString: "",
                isSearch: false
            });


        dateTimeString = moment(dateTo).format("YYYY-MM") + "-01-00-00-00";
        var dateTimeFrom = moment(dateTimeString, "YYYY-MM-DD-HH-mm-ss");
        listDateTimeTimKiems.push({
                dateTimeFrom: dateTimeFrom,
                dateTimeTo: dateTo,
                commandString: "",
                isSearch: false
            });

    }
    else if (soThangTimKiem > 1)
    {
        //tim trong thang đầu
        var dateTimeString = moment(dateFrom).format("YYYY-MM") + "-01-23-59-59";
        var dateTimeTo = moment(dateTimeString, "YYYY-MM-DD-HH-mm-ss").add(1, 'M').add(-1, 'd');
        listDateTimeTimKiems.push({
                dateTimeFrom: dateFrom,
                dateTimeTo: dateTimeTo,
                commandString: "",
                isSearch: false
            });

        //các tháng tiếp theo
        for (var i = 1; i < soThangTimKiem; i++)
        {
            var dateTimeString = moment(dateFrom).format("YYYY-MM") + "-01-00-00-00";
            var dateTimeFrom = moment(dateTimeString, "YYYY-MM-DD-HH-mm-ss").add(i, 'M');

            dateTimeString = moment(dateTimeFrom).format("YYYY-MM") + "-01-23-59-59";
            var dateTimeTo = moment(dateTimeString, "YYYY-MM-DD-HH-mm-ss").add(1, 'M').add(-1, 'd');

            listDateTimeTimKiems.push({
                    dateTimeFrom: dateTimeFrom,
                    dateTimeTo: dateTimeTo,
                    commandString: "",
                    isSearch: false
                });
        }
        //add them thang cuoi cung
        var dateTimeString = moment(dateTo).format("YYYY-MM") + "-01-00-00-00";
        listDateTimeTimKiems.push({
                    dateTimeFrom: moment(dateTimeString, "YYYY-MM-DD-HH-mm-ss"),
                    dateTimeTo: dateTo,
                    commandString: "",
                    isSearch: false
                });
    }
    return listDateTimeTimKiems;
}

module.exports = router;
