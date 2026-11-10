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
const { Client } = require('@elastic/elasticsearch');
const client = new Client({
  node: 'http://10.82.160.126:9200',
  auth: {
    username: 'BienBac',
    password: 'BienBac@12345'
  }
})
const axios = require('axios').default;

//doc thong tin tu config file
var configFile = JSON.parse(fs.readFileSync('config.json', 'utf8'));

//bao cao tốc độ khi gõ trên trinh duyệt http://baocao/bienso
router.get("/bienso", isLoggedIn, function (req, res) {
    try
    {
        // console.log(req.query);
        var reqbody = {
            bienso1: "",
            datefrom: moment().format("YYYY-MM-DD"),
            dateto: moment().format("YYYY-MM-DD"),
            timefrom: "00:00:00",
            timeto: "23:59:59",
            lblThongTin: "Dữ liệu biển số ngày " + moment().format("DD/MM/YYYY"),
            sldiemgiamsat: "",
            slxetinh: "0",
            slloaixe: "0",
            bienso2: "",
            loaitimkiem: 0,
            slmauxe: "0",
            slmaubien: "0",
            biensocanhbao: ""
        }
        //kich vao dau tien
        if (req.query.biensomoi == undefined)
        {
          // client.info().then(console.log, console.log)
            var bangdb = "tbleventbs_" + moment().format("YYYY_MM_DD");  //tbleventbs_2022_08_13
            var dateFrom = moment({hour: 0});
            var dateTo = moment({hour: 23, minute: 59, seconds: 59});
            var caulenh = {
              index: bangdb,
              track_total_hits: true,
              from: 0,
              size: configFile.pageSizeBS,
              query: {
                range: {
                  eventDateTime: {
                    time_zone: "+07:00",
                    gte: dateFrom,
                    lte: dateTo
                  }
                }
              },
              sort : [
                {eventDateTime : {order : "desc"}}
             ]
            }

            baocaobiensoTimKiem(req, res, caulenh, reqbody, bangdb);
        }
    }
    catch (err) {
        console.log(err);
    }
});

async function CheckIpNoiMang(remoteIPAddress){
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
async function baocaobiensoTimKiem (req, res, caulenh, reqbody, bangdb) {
  try {
    // Let's search!
    const result = await client.search(caulenh);
    console.log(req.socket.remoteAddress);
    const isIPNoiMang = await CheckIpNoiMang(req.socket.remoteAddress);
    console.log(isIPNoiMang);
    if(result != null && result.timed_out == false && result.hits.total.value > 0)
    {
      var totalViPhams = result.hits.total.value,
              pageSize = configFile.pageSizeBS,
              pageCount = 0,
              currentPage = 1,
              viphams = [],
              viphamsArrays = [],
              viphamsList = [];


          //set default variables
          var biensos = result.hits.hits;
          // console.log(biensos);
          //genreate list of viphams
          for (var i = 0; i < biensos.length; i++) {
             var ipMayXuLy = biensos[i]._source.iPMay;
             var tencam = biensos[i]._source.viTri;
             if (tencam.length < 14) {
               while (tencam.length < 15) {
                 tencam = tencam + '_'
               }
             }
             else if(tencam.length > 22)
            {
              tencam = tencam.substr(0, 22)
            }
            var vehicleImagePath = biensos[i]._source.vehicleImagePath;
            var fileAnhGoc = vehicleImagePath;
            var indexBBAI = vehicleImagePath.indexOf("BBAI");
            if (indexBBAI > -1)
             {
                 fileAnhGoc = fileAnhGoc.substring(0, indexBBAI) + "BBAI.jpg";
             }

              viphams.push({
                  ID: biensos[i]._id,
                  EventDateTime: moment(biensos[i]._source.eventDateTime).format('DD/MM/YYYY HH:mm:ss'),
                  EventDateTimeRec: moment(biensos[i]._source.eventDateTime).format('YYYY-MM-DD HH:mm:ss'),

                  //EventDateTime: biensos[i].EventDateTime,
                  PlateNumber: biensos[i]._source.plateNumber,
                  // Speed: biensos[i].Speed,
                  // SpeedLimit: biensos[i].SpeedLimit,
                  IsDoiChieuThanhCong: biensos[i]._source.isDoiChieuThanhCong,
                  VehicleImagePath: GetLinkAnh(vehicleImagePath, ipMayXuLy, isIPNoiMang),
                  FileAnhGoc: GetLinkAnh(fileAnhGoc, ipMayXuLy, isIPNoiMang),
                  TenCam: tencam,
                  DiemGiamSat: diemGS.GetThongTinDiemGS_all(1, 1),
                  Tenbangsql: bangdb
              });
          }


      pageCount = parseInt(totalViPhams/pageSize);
      if (pageCount*pageSize < totalViPhams) {
              pageCount = pageCount+1;
          }


      if (typeof req.body.page !== 'undefined') {
          currentPage = +req.body.page;
      }
      reqbody.lblThongTin = totalViPhams.toLocaleString("en-US") + " sự kiện; " + reqbody.lblThongTin;

      res.render("bienso", {
         biensos: viphams,
         pageSize: pageSize,
         totalViPhams: totalViPhams,
         pageCount: pageCount,
         currentPage: currentPage,
         currentUser: req.user,
         diemGSs: diemGS.GetListDiemGS(1),
         dsdoituongs: diemGS.GetListDoiTuongBSs(),
         reqbody: reqbody,
         isIPNoiMang: isIPNoiMang,
         ipKhuonMat: configFile.ipKhuonMat,
         ipAnNinh: configFile.ipAnNinh,
         ipDenDo: configFile.ipDenDo,
         ipBienSo: configFile.ipBienSo
      });
    }
    else {
      res.render("bienso", {
          biensos: null,
          pageSize: 0,
          totalViPhams: 0,
          pageCount: 0,
          currentPage: 0,
          diemGSs: diemGS.GetListDiemGS_all(1),
          dsdoituongs: diemGS.GetListDoiTuongBSs(),
          reqbody: reqbody,
          isIPNoiMang: isIPNoiMang,
          ipKhuonMat: configFile.ipKhuonMat,
          ipAnNinh: configFile.ipAnNinh,
          ipDenDo: configFile.ipDenDo,
          ipBienSo: configFile.ipBienSo
          });
    }
  } catch (e) {
    console.log(e);
    res.render("bienso", {
        biensos: null,
        pageSize: 0,
        totalViPhams: 0,
        pageCount: 0,
        currentPage: 0,
        diemGSs: diemGS.GetListDiemGS_all(1),
        dsdoituongs: diemGS.GetListDoiTuongBSs(),
        reqbody: reqbody,
        isIPNoiMang: isIPNoiMang,
        ipKhuonMat: configFile.ipKhuonMat,
        ipAnNinh: configFile.ipAnNinh,
        ipDenDo: configFile.ipDenDo,
        ipBienSo: configFile.ipBienSo
        });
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

    path2 = "http://" + ipMayXuLy + ":85/" + path2;
    if (isIPNoiMang == false) {
      if (ipMayXuLy + ":85" == configFile.ipBienSo.lan) {
        path2 = path2.replace(configFile.ipBienSo.lan, configFile.ipBienSo.internet);
      }
      else if (ipMayXuLy + ":85" == configFile.ipKhuonMat.lan) {
        path2 = path2.replace(configFile.ipKhuonMat.lan, configFile.ipKhuonMat.internet);
      }
      else if (ipMayXuLy + ":85" == configFile.ipAnNinh.lan) {
        path2 = path2.replace(configFile.ipAnNinh.lan, configFile.ipAnNinh.internet);
      }
      else if (ipMayXuLy + ":85" == configFile.ipDenDo.lan) {
        path2 = path2.replace(configFile.ipDenDo.lan, configFile.ipDenDo.internet);
      }
    }
    return path2
  } catch (err) {
      console.log(err);
      return path
  }
}
function isCharNumber(c) {
  return c >= '0' && c <= '9';
}
function onlyNumbers(str) {// true or false
  return /^[0-9]+$/.test(str);
}
function baocaobiensoTimKiem2(req, res, commandString, reqbody)
{
    try{
        // console.log(commandString);
        const pool = new sql.ConnectionPool(configFile.configDB, err => {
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
                                    pageSize = 12,
                                    pageCount = 0,
                                    currentPage = 1,
                                    viphams = [],
                                    viphamsArrays = [],
                                    viphamsList = [];

                            for (var j = 0; j < recordset.recordsets.length; j++) {
                                  //set default variables
                                  var biensos = recordset.recordsets[j];

                                  totalViPhams += biensos.length;
                                  //genreate list of viphams
                                  for (var i = 0; i < biensos.length; i++) {

                                      viphams.push({
                                          ID: biensos[i].ID,
                                          EventDateTime: moment(biensos[i].EventDateTime).utc().format('DD/MM/YYYY HH:mm:ss'),
                                          EventDateTimeRec: moment(biensos[i].EventDateTime).utc().format('YYYY-MM-DD HH:mm:ss'),
                                          //EventDateTime: biensos[i].EventDateTime,
                                          PlateNumber: biensos[i].PlateNumber,
                                          // Speed: biensos[i].Speed,
                                          // SpeedLimit: biensos[i].SpeedLimit,
                                          // SpeedOver: biensos[i].SpeedOver,
                                          VehicleImagePath: biensos[i].VehicleImagePath.substring(12),
                                          PanoramaImagePath: biensos[i].PanoramaImagePath.substring(12),
                                          RecordingPath: biensos[i].RecodingPath.substring(12),
                                          DiemGiamSat: diemGS.GetThongTinDiemGS(1, biensos[i].MaSoDiemGS, biensos[i].MaSoHuongGS),
                                          Tenbangsql: "tblEventRL_" + moment(biensos[i].EventDateTime).utc().format("YYYY_M")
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

                            res.render("bienso", {
                               biensos: viphamsList,
                               pageSize: pageSize,
                               totalViPhams: totalViPhams,
                               pageCount: pageCount,
                               currentPage: currentPage,
                               currentUser: req.user,
                               diemGSs: diemGS.GetListDiemGS(1),
                               dsdoituongs: diemGS.GetListDoiTuongBSs(),
                               reqbody: reqbody,
                               isIPNoiMang: isIPNoiMang,
                               ipKhuonMat: configFile.ipKhuonMat,
                               ipAnNinh: configFile.ipAnNinh,
                               ipDenDo: configFile.ipDenDo,
                               ipBienSo: configFile.ipBienSo
                            });
                        }
                        else
                        {
                            res.render("bienso", {
                                biensos: null,
                                pageSize: 0,
                                totalViPhams: 0,
                                pageCount: 0,
                                currentPage: 0,
                                diemGSs: diemGS.GetListDiemGS(1),
                                dsdoituongs: diemGS.GetListDoiTuongBSs(),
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

router.post("/bienso", function(req, res){
    try{
        /*console.log(req.body);*/
        var reqbody = {
            bienso1: "",
            datefrom: moment().format("YYYY-MM-DD"),
            dateto: moment().format("YYYY-MM-DD"),
            timefrom: "00:00:00",
            timeto: "23:59:59",
            lblThongTin: "Dữ liệu biển số ngày " + moment().format("DD\MM\YYYY"),
            sldiemgiamsat: "",
            // tocdoxe: "",
            slxetinh: "0",
            slloaixe: "0",
            bienso2: "",
            loaitimkiem: 0,
            slmauxe: "0",
            slmaubien: "0",
            biensocanhbao: ""
        }
        var ngayDauTienCoDuLieu = moment("2022-07-01 00:00:00").format("YYYY-MM-DD HH:mm:ss");

        var datefrom = moment(req.body.datefrom + " " + req.body.timefrom).format("YYYY-MM-DD HH:mm:ss");
        var dateto = moment(req.body.dateto + " " + req.body.timeto).format("YYYY-MM-DD HH:mm:ss");
        var datefrom_DateTime = moment(req.body.datefrom + " " + req.body.timefrom);
        var dateto_DateTime = moment(req.body.dateto + " " + req.body.timeto);

        var sldiemgiamsat = req.body.sldiemgiamsat;
        // var tocdoxe = req.body.tocdoxe;
        var slxetinh = req.body.slxetinh;
        var slloaixe = req.body.slloaixe;
        var bienso = req.body.bienso2;

        reqbody.bienso1 = "";
        reqbody.datefrom = req.body.datefrom;
        reqbody.dateto = req.body.dateto;
        reqbody.timefrom = req.body.timefrom;
        reqbody.timeto = req.body.timeto;
        reqbody.slhienthi = req.body.slhienthi;

        reqbody.sldiemgiamsat = sldiemgiamsat;

        // reqbody.tocdoxe = tocdoxe;
        reqbody.slxetinh = slxetinh;
        reqbody.slloaixe = slloaixe;
        reqbody.bienso2 = bienso;
        reqbody.loaitimkiem = 1;
        reqbody.slmauxe = req.body.slmauxe;
        reqbody.slmaubien = req.body.slmaubien;
        reqbody.biensocanhbao = req.body.biensocanhbao;

        var lblThongTin = "TG: " + datefrom + "->" + dateto;

        var xacNhanXoa = "false";
        var chonLoaiXeTimKiem = "";
        var isDoiChieuThanhCong = "";

        var chonLoaiXeTimKiem_term = [];
        var chonMauBienTimKiem = "";
        var chonMauXeTimKiem = "";
        var tencamtimkiem = "";

        var cbxHienThi_BS = req.body.slhienthi;
        if (cbxHienThi_BS == '3')//bien so luu tam
         {
             xacNhanXoa = "true";
             isDoiChieuThanhCong = "";
             lblThongTin += "; Lưu tạm"
         }
         else
         {
             xacNhanXoa = "false";
             if(cbxHienThi_BS == '0')//tat ca
                 isDoiChieuThanhCong = "";
             else if (cbxHienThi_BS == '1'){
                 isDoiChieuThanhCong = "true";
                 lblThongTin += "; BS cảnh báo"
             }
             else if (cbxHienThi_BS == '2'){
               isDoiChieuThanhCong = "false";
               lblThongTin += "; BS không cảnh báo"
             }
         }

         var chonLoaiXe = req.body.slloaixe;
         //Tất cả //Xe máy //Ô tô//Xe con//Xe khách //Xe tải
         if (chonLoaiXe == '0')
         {
             chonLoaiXeTimKiem = "";
             chonLoaiXeTimKiem_term = [];
             chonMauBienTimKiem = "";
         }
         else if (chonLoaiXe == '1')//xe may
         {
             //chonLoaiXeTimKiem = "-1 0 1";
             chonLoaiXeTimKiem = "";
             chonLoaiXeTimKiem_term = [-1, 0, 1 ];
             chonMauBienTimKiem = "";
             lblThongTin += "; Xe máy"
         }
         else if (chonLoaiXe == '2')//oto
         {
             //chonLoaiXeTimKiem = "2 3 4";
             chonLoaiXeTimKiem = "";
             chonLoaiXeTimKiem_term = [ 2, 3, 4 ];
             lblThongTin += "; Ô tô"

             // chonMauBienTimKiem = "";
         }
         else if (chonLoaiXe == '3')//oto con
         {
             chonLoaiXeTimKiem = "2";
             // chonMauBienTimKiem = (chonLoaiXe - 3).ToString();
             chonLoaiXeTimKiem_term = [];
             lblThongTin += "; Ô tô con"
         }
         else if (chonLoaiXe == '4')//oto khach
         {
             chonLoaiXeTimKiem = "4";
             // chonMauBienTimKiem = (chonLoaiXe - 3).ToString();
             chonLoaiXeTimKiem_term = [];
             lblThongTin += "; Ô tô khách"
         }
         else if (chonLoaiXe == '5')//oto tai
         {
             chonLoaiXeTimKiem = "3";
             chonLoaiXeTimKiem_term = [];
             lblThongTin += "; Ô tô tải"
         }

         var cbxMauBien = req.body.slmaubien;
         if (cbxMauBien == '0')
         {
             chonMauBienTimKiem = "";
         }
         else if (cbxMauBien == '1')
         {
             chonMauBienTimKiem = "0";
             lblThongTin += "; Biển trắng"
         }
         else if (cbxMauBien == '2')
         {
             chonMauBienTimKiem = "1";
             lblThongTin += "; Biển xanh"
         }
         else if (cbxMauBien == '3')
         {
             chonMauBienTimKiem = "2";
             lblThongTin += "; Biển đỏ"
         }
         else if (cbxMauBien == '4')
         {
             chonMauBienTimKiem = "3";
             lblThongTin += "; Biển vàng"
         }
         //Tất cả
         //Đen
         //Trắng
         //Xám
         //Xanh nước biển
         //Đỏ
         //Xanh lá cây
         //Xanh lam
         //Nâu
         //Be
         //Đỏ booc-đô
         //Vàng
         //Cam
         //Tím
         //Hồng

         var chonMauXe = req.body.slmauxe;

         if (chonMauXe == '0')//tat ca
         {
             chonMauXeTimKiem = "";
         }
         else if (chonMauXe == '1')//Đen
         {
             chonMauXeTimKiem = "black";
             lblThongTin += "; Xe đen"
         }
         else if (chonMauXe == '2')//trang
         {
             chonMauXeTimKiem = "white";
             lblThongTin += "; Xe trắng"
         }
         else if (chonMauXe == '3')//xam
         {
             chonMauXeTimKiem = "gray";
             lblThongTin += "; Xe xám"
         }
         else if (chonMauXe == '4')//Xanh nước biển
         {
             chonMauXeTimKiem = "blue";
             lblThongTin += "; Xe xanh nước biển"
         }
         else if (chonMauXe == '5')//do
         {
             chonMauXeTimKiem = "red";
             lblThongTin += "; Xe đỏ"
         }
         else if (chonMauXe == '6')//Xanh lá cây
         {
             chonMauXeTimKiem = "green";
             lblThongTin += "; Xe xanh lá"
         }
         else if (chonMauXe == '7')//Xanh lam
         {
             chonMauXeTimKiem = "cyan";
             lblThongTin += "; Xe xanh lơ"
         }
         else if (chonMauXe == '8')//Nau
         {
             chonMauXeTimKiem = "brown";
             lblThongTin += "; Xe nâu"
         }
         else if (chonMauXe == '9')//Be
         {
             chonMauXeTimKiem = "beige";
             lblThongTin += "; Xe nâu nhạt"
         }
         else if (chonMauXe == '10')//Đỏ booc-đô
         {
             chonMauXeTimKiem = "bordeaux";
             lblThongTin += "; Xe đỏ rượu vang"
         }
         else if (chonMauXe == '11')//vang
         {
             chonMauXeTimKiem = "yellow";
             lblThongTin += "; Xe vàng"
         }
         else if (chonMauXe == '12')//cam
         {
             chonMauXeTimKiem = "orange";
             lblThongTin += "; Xe cam"
         }
         else if (chonMauXe == '13')//tim
         {
             chonMauXeTimKiem = "violet";
             lblThongTin += "; Xe tím"
         }
         else if (chonMauXe == '14')//hong
         {
             chonMauXeTimKiem = "pink";
             lblThongTin += "; Xe hồng"
         }

            var page_ = req.body.page;
            var datasourcestartIndex = (page_ - 1) * configFile.pageSizeBS;
            // console.log(page_);
            // console.log(datasourcestartIndex);

            // console.log(typeof datefrom_DateTime);
            var bangdb = "tbleventbs_" + datefrom_DateTime.format("YYYY_MM_DD");  //tbleventbs_2022_08_13
            // console.log(bangdb);
            var musttimkiem = [];
            var mustNOTtimkiem = [];

            var isTimBangWildCard = true;
            var biensotimkiem = "";
            var biensotimkiem_CoKyTuChu = "";

            if(bienso != ''){
              if (bienso.includes("-") || bienso.includes(".")){
                  isTimBangWildCard = false;
              }
              else {
                  if (onlyNumbers(bienso))
                      isTimBangWildCard = true;
                  else
                      isTimBangWildCard = false;
              }
              if (isTimBangWildCard){
                  biensotimkiem = bienso;
                  biensotimkiem_CoKyTuChu = "";

                  if (!biensotimkiem.includes("?") && !biensotimkiem.includes("*"))
                      biensotimkiem = "*" + biensotimkiem + "*";

                  musttimkiem.push({
                      wildcard: { plateNumber: biensotimkiem}
                  });
              }
              else
              {
                  biensotimkiem = "";
                  biensotimkiem_CoKyTuChu = bienso;

                  musttimkiem.push({
                      match_phrase_prefix: { plateNumber: biensotimkiem_CoKyTuChu}
                  });
              }
            }

            musttimkiem.push({
                match: { xacNhanXoa: xacNhanXoa }
            });
            var biensocanhbao = req.body.biensocanhbao;
            if(biensocanhbao != ""){
              var indexIDBS = biensocanhbao.indexOf("ID-");
              if(indexIDBS > -1){
                var idDoiTuongBS = biensocanhbao.substring(indexIDBS + 3)
                musttimkiem.push({
                    match: { isDoiChieuThanhCong: true }
                });
                musttimkiem.push({
                    match: { iDDoiTuong: idDoiTuongBS }
                });
              }
            }

            musttimkiem.push({
                range: { eventDateTime: {
                  time_zone: "+07:00",
                  gte: datefrom_DateTime,
                  lte: dateto_DateTime
                }}
            })

            if(chonLoaiXeTimKiem != "")
            {
              musttimkiem.push({
                  match: { vehicleType: chonLoaiXeTimKiem }
              });
            }
            else {
              if (chonLoaiXeTimKiem_term.length > 0) {
                musttimkiem.push({
                    terms: { vehicleType: chonLoaiXeTimKiem_term }
                });
              }
            }
            if(chonMauBienTimKiem != "")
            {
              musttimkiem.push({
                  match: { mauBien: chonMauBienTimKiem }
              });
            }

            if(chonMauXeTimKiem != "")
            {
              musttimkiem.push({
                  match: { mauXe: chonMauXeTimKiem }
              });
            }
            if(isDoiChieuThanhCong != "")
            {
              musttimkiem.push({
                  match: { isDoiChieuThanhCong: isDoiChieuThanhCong }
              });
            }

            if (req.body.slxetinh == '1') {//bac giang
              lblThongTin += "; xe tỉnh Bắc Giang"
              musttimkiem.push({
                  wildcard: { plateNumber:"98*"}
              });
            }
            else if (req.body.slxetinh == '2') {//tinh khac
              lblThongTin += "; xe tỉnh khác"
              mustNOTtimkiem.push({
                  wildcard: { plateNumber:"98*"}
              });
            }
            reqbody.lblThongTin = lblThongTin;

            var caulenh = {
              index: bangdb,
              track_total_hits: true,
              from: datasourcestartIndex,
              size: configFile.pageSizeBS,
              query: {
                bool: {
                  must_not: mustNOTtimkiem,
                  must: musttimkiem
                }
              },
              sort : [
                {eventDateTime : {order : "desc"}}
             ]
            }
            baocaobiensoTimKiem(req, res, caulenh, reqbody, bangdb);
    }
    catch (err) {
        console.log(err);
    }
})

router.post("/veTrenAnhBienSo", function(req, res){
try{
     //  console.log("req.query");
     // console.log(req.query);
     // console.log(req.body);
     var isDoiChieuThanhCong = req.body.isDoiChieuThanhCong;
     // console.log(isDoiChieuThanhCong);
     var caulenh = {
         index: req.body.tenbangsql,
         id: req.body.idevent
       }

    LayThongTinTuElasticSearch(req, res, caulenh)
    }
catch (err) {
        console.log(err);
    }
})
async function LayThongTinTuElasticSearch (req, res, caulenh) {
  try {
    var ngaygio = req.body.ngaygio;


    // Let's search!
    const result = await client.get(caulenh)
    const isIPNoiMang = await CheckIpNoiMang(req.socket.remoteAddress);

    var vehicleImagePath = req.body.vehicleImagePath.replace("http://10.82.160.128:85/", "D:\\DuLieuAnhBS\\");
    if (!isIPNoiMang) {
      vehicleImagePath = req.body.vehicleImagePath.replace("http://14.238.43.42:88/", "D:\\DuLieuAnhBS\\");
    }

    if(result != null)
    {
        //set default variables
        var biensos = result._source;
        //0-biển trắng 1-biển xanh 2-biển đỏ 3-biển vàng
         var maubien = "Biển trắng";
         if (biensos.mauBien == 0){
           maubien = "Biển trắng";
         }
         else if (biensos.mauBien == 1){
           maubien = "Biển xanh";
         }
         else if (biensos.mauBien == 2){
           maubien = "Biển đỏ";
         }
         else if (biensos.mauBien == 3){
           maubien = "Biển vàng";
         }

         var loaixe = "";
         //-1 xe may dien, 0-xe gan may, 1-xe moto, 2-xe oto con, 3-oto tai, 4-bus
         if (biensos.vehicleType == -1)
             loaixe = "Xe máy điện";
         else if (biensos.vehicleType == 0)
             loaixe = "Xe gắn máy";
         else if (biensos.vehicleType == 1)
             loaixe = "Xe mô tô";
         else if (biensos.vehicleType == 2)
             loaixe = "Ôtô con";
         else if (biensos.vehicleType == 3)
             loaixe = "Ôtô tải";
         else if (biensos.vehicleType == 4)
             loaixe = "Ôtô khách";

        var mauxe = "";
         if (loaixe.includes("Ôtô"))
         {
             if (biensos.mauXe.includes("black"))//Đen
             {
                 mauxe = "Đen";
             }
             else if (biensos.mauXe.includes("white"))//trang
             {
                 mauxe = "trắng";
             }
             else if (biensos.mauXe.includes("gray"))//xam
             {
                 mauxe = "xám";
             }
             else if (biensos.mauXe.includes("blue"))//Xanh nước biển
             {
                 mauxe = "xanh nước biển";
             }
             else if (biensos.mauXe.includes("red"))//do
             {
                 mauxe = "đỏ";
             }
             else if (biensos.mauXe.includes("green"))//Xanh lá cây
             {
                 mauxe = "xanh lá cây";
             }
             else if (biensos.mauXe.includes("cyan"))//Xanh lam
             {
                 mauxe = "xanh lam";
             }
             else if (biensos.mauXe.includes("brown"))//Nau
             {
                 mauxe = "nâu";
             }
             else if (biensos.mauXe.includes("beige"))//Be
             {
                 mauxe = "be";
             }
             else if (biensos.mauXe.includes("bordeaux"))//Đỏ booc-đô
             {
                 mauxe = "đỏ bordeaux";
             }
             else if (biensos.mauXe.includes("yellow"))//vang
             {
                 mauxe = "vàng";
             }
             else if (biensos.mauXe.includes("orange"))//cam
             {
                 mauxe = "cam";

             }
             else if (biensos.mauXe.includes("purple") || biensos.mauXe.includes("violet"))//tim
             {
                 mauxe = "tím";

             }
             else if (biensos.mauXe.includes("pink"))//hong
             {
                 mauxe = "hồng";
             }
         }
        var traloi = {
           mauBien : maubien,
           mauXe : mauxe,
           loaiXe: loaixe,
           hoTenDoiTuong: biensos.hoTenDoiTuong,
           diaChiDoiTuong: biensos.diaChiDoiTuong,
           ghiChuDoiTuong: biensos.ghiChuDoiTuong,
           donVi: biensos.donVi,
           fileRec: "",
           deltaTime : 0
        }

        var indexView100 = vehicleImagePath.indexOf('_View100ID_')
        var trungGianPath = vehicleImagePath.substring(indexView100 + 11)
        var index_ = trungGianPath.indexOf("_");
        var cameraID = trungGianPath.substring(0, index_)
        // console.log(cameraID);
        // console.log('aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa');
        var datapostView100 = {
           cameraID : cameraID,
           dateStart : ngaygio,
           dateStop: ngaygio
        }

        var fileRec = "";
        console.log(datapostView100);
        axios.post('http://10.82.160.112:10243/view100/playback', datapostView100)
        .then(function (response) {
          console.log(response.data);
          if (response.data != '') {
            var dataRec = response.data.videoFiles[0];
            var timestart = dataRec.creationTime;
            // console.log(ngaygio);
            // console.log(timestart);
            var ipserver = dataRec.recordingServer.IPAddress;
            var httpport = dataRec.recordingServer.HttpPort + 8;
            fileRec = "http://" + ipserver + ":" + httpport + "/record/" + dataRec.fileName;
            if (!isIPNoiMang) {
              if (fileRec.includes(configFile.ipVMS1.lan)) {
                fileRec = fileRec.replace(configFile.ipVMS1.lan, configFile.ipVMS1.internet);
              }
              else if (fileRec.includes(configFile.ipVMS2.lan)) {
                fileRec = fileRec.replace(configFile.ipVMS2.lan, configFile.ipVMS2.internet);
              }
              else if (fileRec.includes(configFile.ipVMS3.lan)) {
                fileRec = fileRec.replace(configFile.ipVMS3.lan, configFile.ipVMS3.internet);
              }
              else if (fileRec.includes(configFile.ipVMS4.lan)) {
                fileRec = fileRec.replace(configFile.ipVMS4.lan, configFile.ipVMS4.internet);
              }
              else if (fileRec.includes(configFile.ipVMS5.lan)) {
                fileRec = fileRec.replace(configFile.ipVMS5.lan, configFile.ipVMS5.internet);
              }
              else if (fileRec.includes(configFile.ipVMS6.lan)) {
                fileRec = fileRec.replace(configFile.ipVMS6.lan, configFile.ipVMS6.internet);
              }
              else if (fileRec.includes(configFile.ipVMS7.lan)) {
                fileRec = fileRec.replace(configFile.ipVMS7.lan, configFile.ipVMS7.internet);
              }
            }
            var tg1 = moment(ngaygio).utc();
            var tg2 = moment(timestart).utc();

            var deltaTime = tg1.diff(tg2, 'seconds')

            traloi.fileRec = fileRec;
            traloi.deltaTime = deltaTime - 20
            res.send(traloi);
          }
          else{
            res.send(traloi);
          }
            // console.log(response.data.length);
        })
        .catch(function (error) {
          console.log(error);
            res.send(traloi);
          // return viphamHienThis;
        });

    }
    else {
      var traloi = {
         mauBien : "",
         mauXe : "",
         loaiXe: "",
         hoTenDoiTuong: "",
         diaChiDoiTuong: "",
         ghiChuDoiTuong: "",
         donVi: '',
         fileRec: "",
         deltaTime : 0
      }
      res.send(traloi);
    }

  } catch (e) {
    console.log(e);
    var traloi = {
       mauBien : "",
       mauXe : "",
       loaiXe: "",
       hoTenDoiTuong: "",
       diaChiDoiTuong: "",
       ghiChuDoiTuong: "",
       donVi: '',
       fileRec: "",
       deltaTime : 0
    }
    res.send(traloi);
  }
}

//bao cao toc do cap nhat
router.get("/biensocapnhat", isLoggedIn, function (req, res) {
   try
    {
        var reqbody = {
            sldiemgiamsat: ""
        }
        var bangdb = "tblEventRL_" + moment().format("YYYY_M");  //tblEventSP_2016_6
        var dateFrom = moment({hour: 0}).format("YYYY-MM-DD HH:mm:ss");
        var dateTo = moment({hour: 23, minute: 59, seconds: 59}).format("YYYY-MM-DD HH:mm:ss");

        var commandstring = "select top(9) * from " + bangdb + " where EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";

        //baocaotocdoTimKiem(req, res, commandstring, reqbody);
        baocaobiensocapnhat(req, res, commandstring, -1, reqbody);
         // res.render("tocdocapnhat");
    }
    catch (err) {
        console.log(err);
    }
});
//update toc do cap nhat theo timer
router.post("/biensocapnhat", function(req, res){
    try{
        //console.log(req.body);
        var reqbody = {
            sldiemgiamsat: req.body.sldiemgiamsat
        }

        if (req.body.maxID != undefined) //su kien search ngay o ngoai
        {
            var maxID = req.body.maxID;

            var bangdb = "tblEventRL_" + moment().format("YYYY_M");  //tblEventSP_2016_6
            var dateFrom = moment({hour: 0}).format("YYYY-MM-DD HH:mm:ss");
            var dateTo = moment({hour: 23, minute: 59, seconds: 59}).format("YYYY-MM-DD HH:mm:ss");

            var commandstring = "select top(9) * from " + bangdb + " where EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";
            if (req.body.sldiemgiamsat != -1)
                commandstring = "select top(9) * from " + bangdb + " where EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' and MaSoDiemGS = " + req.body.sldiemgiamsat + " order by id desc";
            //baocaotocdoTimKiem(req, res, commandstring, reqbody);
            baocaobiensocapnhat(req, res, commandstring, maxID, reqbody);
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

router.post("/suabienso", function(req, res){
  try{
       //  console.log("req.query");
       // console.log(req.query);
       // console.log(req.body);

       // console.log(isDoiChieuThanhCong);
       // var caulenh = {
       //     index: req.body.tenbangsql,
       //     id: req.body.idevent
       //   }
       var caulenh = {
          index: req.body.tenbangsql,
          id: req.body.idevent,
          doc: {
            plateNumber: req.body.biensomoi
          }
        }

      UpdatBienSoElasticSearch(req, res, caulenh)
      }
  catch (err) {
          console.log(err);
      }
  })
  async function UpdatBienSoElasticSearch (req, res, caulenh) {
    try {
      // Let's search!
      const result = await client.update(caulenh)

      res.send('ok');
    } catch (e) {
      console.log(e);
    }
  }

module.exports = router;
