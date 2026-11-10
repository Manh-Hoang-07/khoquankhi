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
router.get("/giaothong", isLoggedIn, function (req, res) {
    try
    {
        var reqbody = {
            datefrom: moment().format("YYYY-MM-DD"),
            dateto: moment().format("YYYY-MM-DD"),
            timefrom: "00:00:00",
            timeto: "23:59:59",
            lblThongTin: "Dữ liệu vi phạm đèn tín hiệu giao thông ngày " + moment().format("DD/MM/YYYY"),
            slloivipham: "0",
            sldiemgiamsat: "",
            slkiemduyet: "0",
            slloaixe: "0",
            slxetinh: "0",
            slhienthi: "",
            loaitimkiem: 0
        }
        // //kich vao dau tien
        // if (req.query.biensomoi == undefined)
        // {
            var bangdb = "tblEventRL_" + moment().format("YYYY_M");  //tblEvent_2016_06
            var dateFrom = moment({hour: 0}).format("YYYY-MM-DD HH:mm:ss");
            var dateTo = moment({hour: 23, minute: 59, seconds: 59}).format("YYYY-MM-DD HH:mm:ss");
            // var commandstring_MaxID = "select Max(ID) as MaxID from " + bangdb + " where EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "'";
            // var maxidEvent = GetMaxIDEvent(commandstring_MaxID);
            // console.log(maxidEvent);
            //var commandstring = "select top(" + configFile.pageSizeBS + ") * from " + bangdb + " where EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";
            var commandstring = "select ID from " + bangdb + " where XacNhanXoa = '0' and EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";
            var bangdbs = [];
            bangdbs.push({
                bangdb: bangdb
            });

            baocaogiaothongTimKiem(req, res, commandstring, reqbody, bangdbs, "Đèn xanh đỏ");
        // }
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

function baocaogiaothongTimKiem(req, res, commandString, reqbody, bangdbs, loaiBaoCao)
{
    try{
      md = new MobileDetect(req.headers['user-agent']);
      var tenGiaoDienHienThi = "giaothong"
      if (md.mobile() == null)
        tenGiaoDienHienThi = "giaothong"
      else {
        tenGiaoDienHienThi = "giaothongmobile"
      }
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

                            var totalViPhams = 0,
                                pageSize = configFile.pageSizeBS,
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

                              const pool = new sql.ConnectionPool(configFile.configDB, err => {
                                  if (err) {
                                      console.log(err);
                                  } else {
                                      pool.request() // or: new sql.Request(pool1)
                                      .query(commandTimKiem, (err, recordset) => {
                                          if (err) {
                                              console.log(err);
                                          } else {
                                              if (recordset != null && recordset.recordsets.length > 0)
                                              {
                                                for (var j = 0; j < recordset.recordsets.length; j++) {
                                                      //set default variables
                                                      // var datas = recordset.recordsets[j];
                                                      var datas2 = recordset.recordsets[j];
                                                       var ipMayXuLy = datas2[0].IPMayXuLy;
                                                       var masoDiemGS = datas2[0].MaSoDiemGS;
                                                       var masoHuongGS = datas2[0].MaSoHuongGS;
                                                       var diemGS_SQL = diemGS.GetThongTinDiemGS_all(masoDiemGS, masoHuongGS);
                                                       var tencam = datas2[0].ViTri

                                                       // var tencam = diemGS_SQL.MoTaDiemGS;
                                                       if (tencam == null)
                                                       {
                                                         //console.log(diemGS_SQL.MoTaDiemGS);
                                                          tencam = diemGS_SQL.MoTaDiemGS;
                                                       }
                                                         if (md.mobile() == null){
                                                           if (tencam.length < 14) {
                                                             while (tencam.length < 14) {
                                                               tencam = tencam + '_'
                                                             }
                                                           }
                                                           else if(tencam.length >55)
                                                          {
                                                            tencam = tencam.substr(0, 55)
                                                          }
                                                         }


                                                      viphamHienThis.push({
                                                          ID: datas2[0].ID,
                                                          EventDateTime: moment(datas2[0].EventDateTime).utc().format('DD/MM/YYYY HH:mm:ss'),
                                                          LoaiBaoCao: loaiBaoCao,
                                                          //EventDateTime: dendos[i].EventDateTime,
                                                          PlateNumber: datas2[0].PlateNumber,
                                                          VehicleImagePath: GetLinkAnh(datas2[0].VehicleImagePath, ipMayXuLy, isIPNoiMang),
                                                          PanoramaImagePath: GetLinkAnh(datas2[0].VehicleImagePath, ipMayXuLy, isIPNoiMang),
                                                          giaothongPath: GetLinkAnh(datas2[0].VehicleImagePath, ipMayXuLy, isIPNoiMang),
                                                          RecordingPath: GetLinkAnh(datas2[0].VehicleImagePath + ".mp4", ipMayXuLy, isIPNoiMang),
                                                          TenCam: tencam,
                                                          LaneLocation: tencam,
                                                          DiemGiamSat: diemGS_SQL,
                                                          Tenbangsql: bangdb
                                                      });

                                                  }
                                                  reqbody.lblThongTin = totalViPhams.toLocaleString("en-US") + " sự kiện; " + reqbody.lblThongTin;
                                                  res.render(tenGiaoDienHienThi, {
                                                     giaothongs: viphamHienThis,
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
                                          }

                                      }
                                      );
                                  }
                              })
                            }
                            else {
                              res.render(tenGiaoDienHienThi, {
                                  giaothongs: null,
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
                                giaothongs: null,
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
    //   else if (ipMayXuLy + ":85" == configFile.ipDenDo.lan) {
    //     path2 = path2.replace(configFile.ipDenDo.lan, configFile.ipDenDo.internet);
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

router.post("/giaothong", function(req, res){
    try{
     console.log(req.body);
        var reqbody = {
            datefrom: moment().format("YYYY-MM-DD"),
            dateto: moment().format("YYYY-MM-DD"),
            timefrom: "00:00:00",
            timeto: "23:59:59",
            lblThongTin: "Dữ liệu vi phạm ngày " + moment().format("DD\MM\YYYY"),
            slloivipham: req.body.slloivipham,
            sldiemgiamsat: req.body.sldiemgiamsat,
            slkiemduyet: req.body.slkiemduyet,
            slloaixe: req.body.slloaixe,
            slxetinh: req.body.slxetinh,
        }
        var ngayDauTienCoDuLieu = moment("2022-08-01 00:00:00").format("YYYY-MM-DD HH:mm:ss");

            //console.log(req.body);
            var datefrom = moment(req.body.datefrom + " " + req.body.timefrom).format("YYYY-MM-DD HH:mm:ss");
            var dateto = moment(req.body.dateto + " " + req.body.timeto).format("YYYY-MM-DD HH:mm:ss");
            var datefrom_DateTime = moment(req.body.datefrom + " " + req.body.timefrom);
            var dateto_DateTime = moment(req.body.dateto + " " + req.body.timeto);


            var sldiemgiamsat = req.body.sldiemgiamsat;

            reqbody.datefrom = req.body.datefrom;
            reqbody.dateto = req.body.dateto;

            reqbody.lblThongTin = req.body.lblThongTin;
            var lblThongTin = "TG: " + datefrom + "->" + dateto;
            //console.log(moment(datefrom).format("YYYY-MM-DD HH:mm:ss") +"   "+moment(dateto).format("YYYY-MM-DD HH:mm:ss"));
            var listDateTimeTimKiems = getListDateTimeTimKiems(datefrom, dateto);//so thang tim kiem bat dau tu 0
            var commandTimKiem = "";
            var conditionString2 = "";

            var slloivipham = req.body.slloivipham;
            var tenBangSQL_tiento = "tblEventRL_";
            var loaiBaoCao = 'Đèn xanh đỏ';
            if (slloivipham != -1)
            {
              if (slloivipham == 0) {
                tenBangSQL_tiento = "tblEventRL_";
                loaiBaoCao = 'Đèn xanh đỏ';
              } else if (slloivipham == 1) {
                tenBangSQL_tiento = "tblEventVC_";
                loaiBaoCao = 'Vi phạm đường cấm';
              } else if (slloivipham == 2) {
                tenBangSQL_tiento = "tblEventDV_";
                loaiBaoCao = 'Sai làn';
              } else if (slloivipham == 3) {
                tenBangSQL_tiento = "tblEventNC_";
                loaiBaoCao = 'Ngược chiều';
              } else if (slloivipham == 4) {
                tenBangSQL_tiento = "tblEventDD_";
                loaiBaoCao = 'Dừng đỗ';
              } else if (slloivipham == 5) {
                tenBangSQL_tiento = "tblEventMBH_";
                loaiBaoCao = 'Không mũ bảo hiểm';
              } else if (slloivipham == 6) {
                tenBangSQL_tiento = "tblEventSoNguoi_";
                loaiBaoCao = 'Chở quá số người';
              } else if (slloivipham == 7) {
                tenBangSQL_tiento = "tblEventDV_";
                loaiBaoCao = 'Đè vạch';
              }
            }
            var sldiemgiamsat = req.body.sldiemgiamsat;
            if (sldiemgiamsat != -1)
            {
                conditionString2 += " and MaSoDiemGS = " + sldiemgiamsat + "";
                // lblThongTin += "; " + sldiemgiamsat;
            }
            var slkiemduyet = req.body.slkiemduyet;
            if (slkiemduyet != 0)
            {
                conditionString2 += " and TrangThaiKiemDuyet = " + (slkiemduyet - 1) + "";
            }
            var slloaixe = req.body.slloaixe;
            if (slloaixe == '1')
                conditionString2 += " and VehicleType < 2"; //xe may
            else if (slloaixe == '2')
              conditionString2 += " and VehicleType = 2"; //oto
            else if (slloaixe == '3')
              conditionString2 += " and VehicleType = 2 and TrangThaiBienSo = 0";//oto bien trang
            else if (slloaixe == '4')
              conditionString2 += " and VehicleType = 2 and TrangThaiBienSo = 1";//oto bien xanh
            else if (slloaixe == '5')
              conditionString2 += " and VehicleType = 2 and TrangThaiBienSo = 2";//oto bien xanh
            else if (slloaixe == '6')
              conditionString2 += " and VehicleType = 2 and TrangThaiBienSo = 3";//oto bien vang

            var slxetinh = req.body.slxetinh;
            if (slxetinh == 1)
                conditionString2 += " and (PlateNumber like '98%')";
            else if (slxetinh == 2)
                conditionString2 += " and (PlateNumber not like '98%')";

            reqbody.lblThongTin = lblThongTin;

            var bangdbs = [];

            for (var i = listDateTimeTimKiems.length - 1; i >= 0; i--)
            {
                var dateFromTimKiem = moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY-MM-DD HH:mm:ss");
                var dateToTimKiem = moment(listDateTimeTimKiems[i].dateTimeTo).format("YYYY-MM-DD HH:mm:ss")
                if(dateFromTimKiem >= ngayDauTienCoDuLieu){
                  var conditionString = "XacNhanXoa = 0 and EventDateTime >= '" + dateFromTimKiem + "' and EventDateTime <= '" + dateToTimKiem + "'";

                  var bangDatabase = tenBangSQL_tiento + moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY_M");
                  bangdbs.push({
                      bangdb: bangDatabase
                  });
                  if(commandTimKiem == "")
                      commandTimKiem = "Select * from " + bangDatabase + " where " + conditionString + conditionString2 + " order by id desc";
                  else
                      commandTimKiem += "; Select * from " + bangDatabase + " where " + conditionString + conditionString2 + " order by id desc";
                }
            }

            baocaogiaothongTimKiem(req, res, commandTimKiem, reqbody, bangdbs, loaiBaoCao);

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

router.post("/taoFileBangChungRL", function(req, res){
    try{
      console.log(req.body);
        // var video = configFile.duongdanweb + req.body.video;
        // var videomp4 = configFile.duongdanweb + req.body.videomp4;
        // //check and convert video
        // fs.exists(videomp4, function(exists) {
        //     // console.log(exists);
        //     if(exists == false)
        //     {
        //         //var command = "ffmpeg -i " + video + " -c:v libx264 -preset veryfast " + videomp4;
        //         var command = "ffmpeg -i " + video + " -c:a copy -s 800x600 " + videomp4;
        //         //console.log(command);
        //         cmd.run(command);
        //     }
        // });

         /*var video = req.body.video;
        var videomp4 = req.body.videomp4;
        var comand = "ffmpeg -i " + video + " -c:v libx264 -preset veryfast " + videomp4;
        cmd.run(comand);*/


        //insert vào bảng SQL chờ tạo file bằng chứng
        var tenbangsql = req.body.tenbangsql;
        // if (tenbangsql === '')
        // {
        //   tenbangsql = "tblEventRL_" + moment().format("YYYY_M");  //tblEventSP_2016_6
        // }
        var idevent = req.body.idevent;
        var canbokhaithac = req.body.canbokhaithac;

        var commandstring = "insert into tblTaoFileBangChungRL (idEvent, tenBangSQL, canBoKhaiThac) values (" + idevent + ", N'" + tenbangsql + "', N'" + canbokhaithac + "')";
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
                        // insert thanh cong
                    }
                });
            }
        })
        sql.close();

        res.send('ok');

    }
    catch (err) {
        console.log(err);
    }
})

router.post("/taoFileBangChungGT", function(req, res){
    try{
        //insert vào bảng SQL chờ tạo file bằng chứng
        var tenbangsql = req.body.tenbangsql;
        var idevent = req.body.idevent;
        var canbokhaithac = req.body.canbokhaithac;
        var loivipham = req.body.loivipham;

        var commandstring = "insert into tblTaoFileBangChungGT (idEvent, tenBangSQL, canBoKhaiThac) values (" + idevent + ", N'" + tenbangsql + "', N'" + canbokhaithac + "')";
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
                        // insert thanh cong
                    }
                });
            }
        })
        sql.close();

        res.send('ok');

    }
    catch (err) {
        console.log(err);
    }
})

router.post("/xacnhanphatnong", function(req, res){
    try{
        // console.log(req.body);
        // var biensomoi = req.body.biensomoi;
        var tenbangsql = req.body.tenbangsql;
        var idevent = req.body.idevent;
        var canbokhaithac = req.body.canbokhaithac;

        var commandstring = "update " + tenbangsql + " set HinhThucPhat = 1, XacNhanXuPhat = 1, TrangThaiKiemDuyet = 1, NguoiKhaiThac = N'" + canbokhaithac + "', NguoiXacNhan = N'" + canbokhaithac + "' where id = " + idevent + "";
        console.log(commandstring);
        const pool = new sql.ConnectionPool(configFile.configDB, err => {
            if (err) {
                console.log(err);
            } else {
                pool.request() // or: new sql.Request(pool1)
                .query(commandstring, (err, recordset) => {
                    if (err) {
                        console.log(err);
                    } else {
                        // update thanh cong
                        res.send('ok');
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

router.post("/kiemDuyetViPham", function(req, res){
    try{
        // console.log(req.body);
        // var biensomoi = req.body.biensomoi;
        var tenbangsql = req.body.tenbangsql;
        var idevent = req.body.idevent;
        var canbokhaithac = req.body.canbokhaithac;
        var kiemduyetvipham = req.body.kiemduyetvipham;

        var commandstring = "update " + tenbangsql + " set TrangThaiKiemDuyet = " + kiemduyetvipham + ", NguoiKhaiThac = N'" + canbokhaithac + "' where id = " + idevent + "";
        console.log(commandstring);
        const pool = new sql.ConnectionPool(configFile.configDB, err => {
            if (err) {
                console.log(err);
            } else {
                pool.request() // or: new sql.Request(pool1)
                .query(commandstring, (err, recordset) => {
                    if (err) {
                        console.log(err);
                    } else {
                        // update thanh cong
                        res.send('ok');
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
