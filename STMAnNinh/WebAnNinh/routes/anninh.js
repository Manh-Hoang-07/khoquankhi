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

//bao cao tốc độ khi gõ trên trinh duyệt http://baocao/dendo
router.get("/anninh", isLoggedIn, function (req, res) {
    try
    {
        // console.log(req.query);
        var reqbody = {
            datefrom: moment().format("YYYY-MM-DD"),
            dateto: moment().format("YYYY-MM-DD"),
            timefrom: "00:00:00",
            timeto: "23:59:59",
            lblThongTin: "Dữ liệu xâm nhập vùng cấm ngày " + moment().format("DD/MM/YYYY"),
            sldiemgiamsat: "0",
            slhienthi: "0",
            slloaibaocao: "0",
            loaitimkiem: 0
        }
        //kich vao dau tien
        //if (req.query.biensomoi == undefined)
        {
            var bangdb = "tblEventVungCam_" + moment().format("YYYY_MM");  //tblEvent_2016_06
            var dateFrom = moment({hour: 0}).format("YYYY-MM-DD HH:mm:ss");
            var dateTo = moment({hour: 23, minute: 59, seconds: 59}).format("YYYY-MM-DD HH:mm:ss");
            // var commandstring_MaxID = "select Max(ID) as MaxID from " + bangdb + " where EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "'";
            // var maxidEvent = GetMaxIDEvent(commandstring_MaxID);
            // console.log(maxidEvent);
            //var commandstring = "select top(" + configFile.pageSizeKM + ") * from " + bangdb + " where EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";
            var commandstring = "select ID from " + bangdb + " where XacNhanXoa = '0' and EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";
            var bangdbs = [];
            bangdbs.push({
                bangdb: bangdb
            });

            baocaoanninhTimKiem(req, res, commandstring, reqbody, bangdbs, configFile.configDBAN, "Xâm nhập vùng cấm");
        }
    }
    catch (err) {
        console.log(err);
        renderEmptyAnninh(req, res, {
            datefrom: moment().format("YYYY-MM-DD"),
            dateto: moment().format("YYYY-MM-DD"),
            timefrom: "00:00:00",
            timeto: "23:59:59",
            lblThongTin: "Dữ liệu xâm nhập vùng cấm",
            sldiemgiamsat: "0",
            slhienthi: "0",
            slloaibaocao: "0",
            loaitimkiem: 0
        });
    }
});

router.post("/anninh", function(req, res){
    try{
     //  console.log("req.query");
     // console.log(req.query);
     // console.log("req.body");
     // console.log(req.body);
        var reqbody = {
          datefrom: moment().format("YYYY-MM-DD"),
          dateto: moment().format("YYYY-MM-DD"),
          timefrom: "00:00:00",
          timeto: "23:59:59",
          lblThongTin: "Dữ liệu ngày " + moment().format("DD\MM\YYYY"),
          sldiemgiamsat: "0",
          slhienthi: "0",
          slloaibaocao: "0",
          loaitimkiem: 0
        }
        //console.log(req.body);
        var datefrom = moment(req.body.datefrom + " " + req.body.timefrom).format("YYYY-MM-DD HH:mm:ss");
        var dateto = moment(req.body.dateto + " " + req.body.timeto).format("YYYY-MM-DD HH:mm:ss");
        var datefrom_DateTime = moment(req.body.datefrom + " " + req.body.timefrom);
        var dateto_DateTime = moment(req.body.dateto + " " + req.body.timeto);

        var sldiemgiamsat = req.body.sldiemgiamsat;
        var slloaibaocao = req.body.slloaibaocao;

        reqbody.datefrom = req.body.datefrom;
        reqbody.dateto = req.body.dateto;
        reqbody.sldiemgiamsat = sldiemgiamsat;
        reqbody.timefrom = req.body.timefrom;
        reqbody.timeto = req.body.timeto;
        reqbody.slloaibaocao = req.body.slloaibaocao;
        reqbody.loaitimkiem = 1;

        var lblThongTin = "TG: " + datefrom + "->" + dateto;

        //console.log(moment(datefrom).format("YYYY-MM-DD HH:mm:ss") +"   "+moment(dateto).format("YYYY-MM-DD HH:mm:ss"));
        var listDateTimeTimKiems = getListDateTimeTimKiems(datefrom, dateto);//so thang tim kiem bat dau tu 0
        var commandTimKiem = "";
        var conditionString2 = "";
        if (sldiemgiamsat != -1){
            conditionString2 += " and (LaneLocation = " + sldiemgiamsat + ")";
            lblThongTin += "; " + sldiemgiamsat;
        }

        var bangdbs = [];
        var loaiBaoCao = "";
        var ngayDauTienCoDuLieu = moment("2022-08-01 00:00:00").format("YYYY-MM-DD HH:mm:ss");

        for (var i = listDateTimeTimKiems.length - 1; i >= 0; i--)
        {
            var dateFromTimKiem = moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY-MM-DD HH:mm:ss");
            var dateToTimKiem = moment(listDateTimeTimKiems[i].dateTimeTo).format("YYYY-MM-DD HH:mm:ss")
            if(dateFromTimKiem >= ngayDauTienCoDuLieu){
              var bangDatabase = "";
              var conditionString = "XacNhanXoa = 0 and EventDateTime >= '" + dateFromTimKiem + "' and EventDateTime <= '" + dateToTimKiem + "'";

              if (slloaibaocao == "0") {//Nguoi xam nhap vung cam
                  loaiBaoCao = "Xâm nhập vùng cấm";
                  bangDatabase = "tblEventVungCam_" + moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY_MM");
                  bangdbs.push({
                      bangdb: bangDatabase
                  });
              }
              else if (slloaibaocao == "1") {//danh nhau
                  loaiBaoCao = "Đánh nhau";
                  bangDatabase = "tblEventDanhNhau_" + moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY_MM");
                  bangdbs.push({
                      bangdb: bangDatabase
                  });
              }
              else if (slloaibaocao == "2") {//dam dong
                  loaiBaoCao = "Đám đông";
                  bangDatabase = "tblEventDamDong_" + moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY_MM");
                  bangdbs.push({
                      bangdb: bangDatabase
                  });
              }
              else if (slloaibaocao == "3") {//vu khi
                  loaiBaoCao = "Vũ khí";
                  bangDatabase = "tblEventVuKhi_" + moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY_MM");
                  bangdbs.push({
                      bangdb: bangDatabase
                  });
              }
              else if (slloaibaocao == "4") {//Nga
                  loaiBaoCao = "Ngã";
                  bangDatabase = "tblEventNga_" + moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY_MM");
                  bangdbs.push({
                      bangdb: bangDatabase
                  });
              }
              else if (slloaibaocao == "5") {//khoi chay
                  loaiBaoCao = "Khói cháy";
                  bangDatabase = "tblEventKhoiChay_" + moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY_MM");
                  bangdbs.push({
                      bangdb: bangDatabase
                  });
              }
              else if (slloaibaocao == "6") {//Cam che
                  loaiBaoCao = "Camera bị che";
                  bangDatabase = "tblEventCamChe_" + moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY_MM");
                  bangdbs.push({
                      bangdb: bangDatabase
                  });
              }
              else if (slloaibaocao == "7") {//Tai nan
                  loaiBaoCao = "Tai nạn";
                  bangDatabase = "tblEventTN_" + moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY_M");
                  bangdbs.push({
                      bangdb: bangDatabase
                  });
              }

              if(commandTimKiem == "")
                  commandTimKiem = "Select * from " + bangDatabase + " where " + conditionString + conditionString2 + " order by id desc";
              else
                  commandTimKiem += "; Select * from " + bangDatabase + " where " + conditionString + conditionString2 + " order by id desc";
            }
        }
        var configFileDB = configFile.configDBAN;
        if (slloaibaocao == "7") {
          configFileDB = configFile.configDB;
        }
        if(loaiBaoCao != ""){
          lblThongTin += "; " + loaiBaoCao;
        }
        reqbody.lblThongTin = lblThongTin;
        baocaoanninhTimKiem(req, res, commandTimKiem, reqbody, bangdbs, configFileDB, loaiBaoCao);
    }
    catch (err) {
        console.log(err);
        renderEmptyAnninh(req, res, reqbody);
    }
})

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

function renderEmptyAnninh(req, res, reqbody)
{
    try {
        if (res.headersSent) return;
        var md = new MobileDetect(req.headers['user-agent']);
        var view = (md.mobile() == null) ? "anninh" : "anninhmobile";
        var isIPNoiMang = CheckIpNoiMang(req.socket.remoteAddress);
        res.render(view, {
            anninhs: null,
            pageSize: 0,
            totalViPhams: 0,
            pageCount: 0,
            currentPage: 0,
            diemGSs: diemGS.GetListDiemGS_all(),
            reqbody: reqbody,
            isIPNoiMang: isIPNoiMang,
            ipKhuonMat: configFile.ipKhuonMat,
            ipAnNinh: configFile.ipAnNinh,
            ipDenDo: configFile.ipDenDo,
            ipBienSo: configFile.ipBienSo
        });
    } catch (e) {
        console.log(e);
        try { if (!res.headersSent) res.status(500).send("Lỗi tải dữ liệu"); } catch (e2) {}
    }
}

function baocaoanninhTimKiem(req, res, commandString, reqbody, bangdbs, configFileDB, loaiBaoCao)
{
    try{
      md = new MobileDetect(req.headers['user-agent']);
      var tenGiaoDienHienThi = "anninh"
      if (md.mobile() == null)
        tenGiaoDienHienThi = "anninh"
      else {
        tenGiaoDienHienThi = "anninhmobile"
      }
        const isIPNoiMang = CheckIpNoiMang(req.socket.remoteAddress);
        // console.log(commandString);
        const pool = new sql.ConnectionPool(configFileDB, err => {
            if (err) {
                console.log(err);
                renderEmptyAnninh(req, res, reqbody);
            } else {
                pool.request() // or: new sql.Request(pool1)
                .query(commandString, (err, recordset) => {
                    if (err) {
                        console.log(err);
                        renderEmptyAnninh(req, res, reqbody);
                    } else {
                        if (recordset != null && recordset.recordsets.length > 0)
                        {


                            var totalViPhams = 0,
                                pageSize = configFile.pageSizeKM,
                                pageCount = 0,
                                currentPage = 1,
                                lastIDEvent = -1,
                                totalViPhams = 0,
                                viphams = [],
                                viphamsArrays = [],
                                viphamsList = [],
                                viphamHienThis = []

                            for (var j = 0; j < recordset.recordsets.length; j++) {
                                  //set default variables
                                  var datas = recordset.recordsets[j];

                                  totalViPhams += datas.length;
                                  //genreate list of viphams
                                  for (var i = 0; i < datas.length; i++) {
                                      viphams.push({
                                          ID: datas[i].ID,
                                          bangdb: bangdbs[j].bangdb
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

                            var commandTimKiem = '';
                            if(viphamsList != undefined && viphamsList.length > 0)
                            {
                              for (var i = 0; i < viphamsList.length; i++) {
                                var id = viphamsList[i].ID;
                                var bangdb = viphamsList[i].bangdb;
                                var command_sql = "select * from " + bangdb + " where ID = " + id;
                                if(commandTimKiem == "")
                                    commandTimKiem = command_sql;
                                else
                                    commandTimKiem += command_sql;
                              }

                              const pool = new sql.ConnectionPool(configFileDB, err => {
                                  if (err) {
                                      console.log(err);
                                      renderEmptyAnninh(req, res, reqbody);
                                  } else {
                                      pool.request() // or: new sql.Request(pool1)
                                      .query(commandTimKiem, (err, recordset) => {
                                          if (err) {
                                              console.log(err);
                                              renderEmptyAnninh(req, res, reqbody);
                                          } else {
                                              if (recordset != null && recordset.recordsets.length > 0)
                                              {
                                                for (var j = 0; j < recordset.recordsets.length; j++) {
                                                      //set default variables
                                                      // var datas = recordset.recordsets[j];
                                                      var datas2 = recordset.recordsets[j];
                                                      // console.log(datas2);
                                                       var ipMayXuLy = datas2[0].IPMayXuLy
                                                       var tencam = datas2[0].ViTri
                                                       if (tencam == null) {
                                                         tencam = "Camera";
                                                       }
                                                       if (md.mobile() == null){
                                                         if (tencam.length < 14) {
                                                           while (tencam.length < 14) {
                                                             tencam = tencam + '_'
                                                           }
                                                         }
                                                         else if(tencam.length > 22)
                                                        {
                                                          tencam = tencam.substr(0, 22)
                                                        }
                                                       }

                                                      if (loaiBaoCao == "Tai nạn"){//tai nan
                                                        viphamHienThis.push({
                                                            ID: datas2[0].ID,
                                                            LoaiBaoCao: loaiBaoCao,
                                                            EventDateTime: moment(datas2[0].EventDateTime).utc().format('DD/MM/YYYY HH:mm:ss'),
                                                            //EventDateTime: dendos[i].EventDateTime,
                                                            PlateNumber: datas2[0].PlateNumber,
                                                            VehicleImagePath: GetLinkAnh(datas2[0].VehicleImagePath, ipMayXuLy, isIPNoiMang),
                                                            PanoramaImagePath: GetLinkAnh(datas2[0].VehicleImagePath, ipMayXuLy, isIPNoiMang),
                                                            anninhPath: GetLinkAnh(datas2[0].VehicleImagePath, ipMayXuLy, isIPNoiMang),
                                                            RecordingPath: '',
                                                            TenCam: tencam,
                                                            LaneLocation: datas2[0].ViTri,
                                                            DiemGiamSat: diemGS.GetThongTinDiemGS_all(),
                                                            Tenbangsql: bangdb
                                                        });
                                                      }
                                                      else {
                                                        viphamHienThis.push({
                                                            ID: datas2[0].ID,
                                                            LoaiBaoCao: loaiBaoCao,
                                                            EventDateTime: moment(datas2[0].EventDateTime).utc().format('DD/MM/YYYY HH:mm:ss'),
                                                            //EventDateTime: dendos[i].EventDateTime,
                                                            PlateNumber: "",
                                                            VehicleImagePath: GetLinkAnh(datas2[0].FileAnh, ipMayXuLy, isIPNoiMang),
                                                            PanoramaImagePath: GetLinkAnh(datas2[0].FileAnhGoc, ipMayXuLy, isIPNoiMang),
                                                            anninhPath: GetLinkAnh(datas2[0].FileAnh, ipMayXuLy, isIPNoiMang),
                                                            RecordingPath: '',
                                                            TenCam: tencam,
                                                            LaneLocation: datas2[0].ViTri,
                                                            DiemGiamSat: diemGS.GetThongTinDiemGS_all(),
                                                            Tenbangsql: bangdb
                                                        });
                                                      }

                                                  }
                                                  reqbody.lblThongTin = totalViPhams.toLocaleString("en-US") + " sự kiện; " + reqbody.lblThongTin;
                                                  res.render(tenGiaoDienHienThi, {
                                                     anninhs: viphamHienThis,
                                                     pageSize: pageSize,
                                                     totalViPhams: totalViPhams,
                                                     pageCount: pageCount,
                                                     currentPage: currentPage,
                                                     currentUser: req.user,
                                                     diemGSs: diemGS.GetListDiemGS_all(),
                                                     reqbody: reqbody,
                                                     isIPNoiMang: isIPNoiMang,
                                                     ipKhuonMat: configFile.ipKhuonMat,
                                                     ipAnNinh: configFile.ipAnNinh,
                                                     ipDenDo: configFile.ipDenDo,
                                                     ipBienSo: configFile.ipBienSo
                                                  });
                                              }
                                              else {
                                                  renderEmptyAnninh(req, res, reqbody);
                                              }
                                          }

                                      }
                                      );
                                  }
                              })
                            }
                            else {
                              res.render(tenGiaoDienHienThi, {
                                  anninhs: null,
                                  pageSize: 0,
                                  totalViPhams: 0,
                                  pageCount: 0,
                                  currentPage: 0,
                                  diemGSs: diemGS.GetListDiemGS_all(),
                                  reqbody: reqbody,
                                  isIPNoiMang: isIPNoiMang,
                                  ipKhuonMat: configFile.ipKhuonMat,
                                  ipAnNinh: configFile.ipAnNinh,
                                  ipDenDo: configFile.ipDenDo,
                                  ipBienSo: configFile.ipBienSo
                                  });
                            }
                        }
                        else
                        {
                            res.render(tenGiaoDienHienThi, {
                                anninhs: null,
                                pageSize: 0,
                                totalViPhams: 0,
                                pageCount: 0,
                                currentPage: 0,
                                diemGSs: diemGS.GetListDiemGS_all(),
                                reqbody: reqbody,
                                isIPNoiMang: isIPNoiMang,
                                ipKhuonMat: configFile.ipKhuonMat,
                                ipAnNinh: configFile.ipAnNinh,
                                ipDenDo: configFile.ipDenDo,
                                ipBienSo: configFile.ipBienSo
                                });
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
        renderEmptyAnninh(req, res, reqbody);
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

//    path2 = "http://" + ipMayXuLy + ":85/" + path2;
//    if (isIPNoiMang == false) {
//      if (ipMayXuLy + ":85" == configFile.ipBienSo.lan) {
//        path2 = path2.replace(configFile.ipBienSo.lan, configFile.ipBienSo.internet);
//      }
//      else if (ipMayXuLy + ":85" == configFile.ipKhuonMat.lan) {
//        path2 = path2.replace(configFile.ipKhuonMat.lan, configFile.ipKhuonMat.internet);
//      }
//      else if (ipMayXuLy + ":85" == configFile.ipAnNinh.lan) {
//        path2 = path2.replace(configFile.ipAnNinh.lan, configFile.ipAnNinh.internet);
//      }
//      else if (ipMayXuLy + ":85" == configFile.ipDenDo.lan) {
//        path2 = path2.replace(configFile.ipDenDo.lan, configFile.ipDenDo.internet);
//      }
//    }
    return path2
  } catch (err) {
      console.log(err);
      return path
  }
}
function isCharNumber(c) {
  return c >= '0' && c <= '9';
}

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
