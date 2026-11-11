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
const { Client } = require('@elastic/elasticsearch');
const client = new Client({
  node: 'http://127.0.0.1:9200',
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
            lblThongTin: "Dữ liệu biển số tháng " + moment().format("MM/YYYY"),
            sldiemgiamsat: "",
            slxetinh: "0",
            slloaixe: "0",
            slhienthi: "4",
            bienso2: "",
            loaitimkiem: 1,
            slmauxe: "0",
            slmaubien: "0",
            biensocanhbao: ""
        }

//        var datefrom = moment(req.body.datefrom + " " + req.body.timefrom).format("YYYY-MM-DD HH:mm:ss");
//
//        var dateto = moment(req.body.dateto + " " + req.body.timeto).format("YYYY-MM-DD HH:mm:ss");
//        var datefrom_DateTime = moment(req.body.datefrom + " " + req.body.timefrom);
//        var dateto_DateTime = moment(req.body.dateto + " " + req.body.timeto);
        //kich vao dau tien
        if (req.query.biensomoi == undefined)
        {
            var musttimkiem = [];
            var mustNOTtimkiem = [];

//            musttimkiem.push({
//                  match: { isDungDinhDangBS: "true" }
//              });
//            musttimkiem.push({
//                range: { eventDateTime: {
//                  time_zone: "+07:00",
//                  gte: datefrom_DateTime,
//                  lte: dateto_DateTime
//                }}
//            });

//            musttimkiem.push({
//                match: { maSoHuongGS: 1 }
//            });
//            mustNOTtimkiem.push({
//                match: { maSoDiemGS: 47 }
//            });
//            mustNOTtimkiem.push({
//                match: { maSoDiemGS: 48 }
//            });
            // musttimkiem.push({
            //     bool: {
            //       should: [
            //         {term: {maSoDiemGS: 47}},
            //         {term: {maSoDiemGS: 48}}
            //       ]
            //     }
            // });

          // client.info().then(console.log, console.log)
            var bangdb = "tbleventbs_" + moment().format("YYYY_MM");  //tbleventbs_2022_08_13
            var dateFrom = moment({hour: 0});
            var dateTo = moment({hour: 23, minute: 59, seconds: 59});
            var caulenh = {
              index: bangdb,
              track_total_hits: true,
              _source: false,
              from: 0,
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
            var bangdbs = []
            var caulenhs = []
            bangdbs.push(bangdb)
            caulenhs.push(caulenh)
            baocaobiensoTimKiem(req, res, caulenhs, reqbody, bangdbs);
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
async function baocaobiensoTimKiem (req, res, caulenhs, reqbody, bangdbs) {
  try {
    md = new MobileDetect(req.headers['user-agent']);
    var tenGiaoDienHienThi = "bienso"
    if (md.mobile() == null)
      tenGiaoDienHienThi = "bienso"
    else {
      tenGiaoDienHienThi = "biensomobile"
    }

    const isIPNoiMang = await CheckIpNoiMang(req.socket.remoteAddress);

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
      for (var i = 0; i < caulenhs.length ; i++) {
        var caulenh = caulenhs[i];
        var bangdb = bangdbs[i];
        var result = null;
        try {
          result = await client.search(caulenh);
        } catch (esErr) {
          console.log("Elasticsearch search failed for index " + bangdb + ": " + (esErr && esErr.message ? esErr.message : esErr));
          result = null;
        }
        if(result != null && result.timed_out == false && result.hits.total.value > 0)
        {
          totalViPhams = totalViPhams + result.hits.total.value;
          var biensos = result.hits.hits;
//          console.log(biensos)
          for (var j = 0; j < biensos.length; j++) {
            viphams.push({
                ID: biensos[j]._id,
                bangdb: bangdb
            });
          }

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
            var caulenh = {
              index: bangdb,
              id: id
            }
            // console.log(caulenh);
            // Let's search!
            var document = null;
            try {
              document = await client.get(caulenh)
            } catch (esErr) {
              console.log("Elasticsearch get failed for index " + bangdb + " id " + id + ": " + (esErr && esErr.message ? esErr.message : esErr));
              continue;
            }
           var ipMayXuLy = document._source.iPMay;
           var tencam = document._source.viTri;
           // if (md.mobile() == null){
           //   if (tencam.length < 14) {
           //     while (tencam.length < 15) {
           //       tencam = tencam + '_'
           //     }
           //   }
           //   else if(tencam.length > 22)
           //  {
           //    tencam = tencam.substr(0, 22)
           //  }
           // }

          var vehicleImagePath = document._source.pathImageBienSo.slice(0, -4);
          var fileAnhGoc = vehicleImagePath;
          var indexBBAI = vehicleImagePath.indexOf("BBAI");
          if (indexBBAI > -1)
           {
               fileAnhGoc = fileAnhGoc.substring(0, indexBBAI) + "BBAI.jpg";
           }
            viphamHienThis.push({
                ID: document._id,
                EventDateTime: moment(document._source.eventDateTime).format('DD/MM/YYYY HH:mm:ss'),
                EventDateTimeRec: moment(document._source.eventDateTime).format('YYYY-MM-DD HH:mm:ss'),

                PlateNumber: document._source.plateNumber,

                IsDoiChieuThanhCong: document._source.isDoiChieuThanhCong,
                VehicleImagePath: GetLinkAnh(vehicleImagePath, ipMayXuLy, isIPNoiMang),
                FileAnhGoc: GetLinkAnh(fileAnhGoc, ipMayXuLy, isIPNoiMang),
                TenCam: tencam,
                DiemGiamSat: diemGS.GetThongTinDiemGS_all(1, 1),
                Tenbangsql: bangdb
            });
        }

        reqbody.lblThongTin = totalViPhams.toLocaleString("en-US") + " sự kiện; " + reqbody.lblThongTin;
        // console.log(viphamHienThis);
        res.render(tenGiaoDienHienThi, {
           biensos: viphamHienThis,
           pageSize: pageSize,
           totalViPhams: totalViPhams,
           pageCount: pageCount,
           currentPage: currentPage,
           // currentUser: User.GetUser,
           diemGSs: diemGS.GetListDiemGS_all(),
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
        res.render(tenGiaoDienHienThi, {
            biensos: null,
            pageSize: 0,
            totalViPhams: 0,
            pageCount: 0,
            currentPage: 0,
            diemGSs: diemGS.GetListDiemGS_all(),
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
    const isIPNoiMang = await CheckIpNoiMang(req.socket.remoteAddress);
    res.render(tenGiaoDienHienThi, {
        biensos: null,
        pageSize: 0,
        totalViPhams: 0,
        pageCount: 0,
        currentPage: 0,
        diemGSs: diemGS.GetListDiemGS_all(),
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
    // console.log(path2)
// path2 =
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
    //   else if (ipMayXuLy + ":85" == configFile.ip121.lan) {
    //     path2 = path2.replace(configFile.ip121.lan, configFile.ip121.internet);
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
function onlyNumbers(str) {// true or false
  return /^[0-9]+$/.test(str);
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
            lblThongTin: "Dữ liệu biển số ngày " + moment().format("DD/MM/YYYY"),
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
        var ngayDauTienCoDuLieu = moment("2022-08-23 00:00:00").format("YYYY-MM-DD HH:mm:ss");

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


        var musttimkiem = [];
        var mustNOTtimkiem = [];

        var lblThongTin = "TG: " + datefrom + "->" + dateto;

        var xacNhanXoa = "false";
        var chonLoaiXeTimKiem = "";
        var isDoiChieuThanhCong = "";
        var isDungDinhDangBS = "";

        var chonLoaiXeTimKiem_term = [];
        var chonMauBienTimKiem = "";
        var chonMauXeTimKiem = "";
        var tencamtimkiem = "";

        var cbxHienThi_BS = req.body.slhienthi;
        if (cbxHienThi_BS == '3')//bien so luu tam
         {
             xacNhanXoa = "true";
             isDoiChieuThanhCong = "";
             isDungDinhDangBS = "";
             lblThongTin += "; Lưu tạm"
         }
         else if (cbxHienThi_BS == '4') {
           xacNhanXoa = "false";
           isDoiChieuThanhCong = "";
           isDungDinhDangBS = "true";
           lblThongTin += "; Biển số đúng định dạng"
         }
         else if (cbxHienThi_BS == '5') {
           xacNhanXoa = "false";
           isDoiChieuThanhCong = "";
           isDungDinhDangBS = "false";
           lblThongTin += "; Biển số sai định dạng"
         }
         else
         {

             if(cbxHienThi_BS == '0'){//tat ca
                 xacNhanXoa = "false";
                 isDoiChieuThanhCong = "";
                 isDungDinhDangBS = ""
             }
             else if (cbxHienThi_BS == '1'){
                 xacNhanXoa = "false";
                 isDoiChieuThanhCong = "true";
                 isDungDinhDangBS = "true";
                 lblThongTin += "; BS cảnh báo"
             }
             else if (cbxHienThi_BS == '2'){
                 xacNhanXoa = "false";
               isDoiChieuThanhCong = "false";
               isDungDinhDangBS = "true";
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
             chonMauXeTimKiem = "grey_silver";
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
            //var bangdb = "tbleventbs_" + datefrom_DateTime.format("YYYY_MM_DD");  //tbleventbs_2022_08_13
            // console.log(bangdb);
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
            if(isDungDinhDangBS != "")
            {
              musttimkiem.push({
                  match: { isDungDinhDangBS: isDungDinhDangBS }
              });
            }

//            if (req.body.slxetinh == '1') {//bac giang
//              lblThongTin += "; xe tỉnh Quảng Nam"
//              musttimkiem.push({
//                  wildcard: { plateNumber:"92*"}
//              });
//            }
//            else if (req.body.slxetinh == '2') {//tinh khac
//              lblThongTin += "; xe tỉnh khác"
//              mustNOTtimkiem.push({
//                  wildcard: { plateNumber:"92*"}
//              });
//            }

            mustNOTtimkiem.push({
                match: { maSoDiemGS: 47 }
            });
            mustNOTtimkiem.push({
                match: { maSoDiemGS: 48 }
            });

            reqbody.lblThongTin = lblThongTin;

            var monthFrom = datefrom_DateTime.month();
            var monthTo = dateto_DateTime.month();
           var soThangTimKiem =  monthTo - monthFrom;
           if (soThangTimKiem < 0){
               soThangTimKiem += 12;
           }
        //    console.log(dateto_DateTime);
        //    console.log(datefrom_DateTime);
        //    console.log(soThangTimKiem);

            var bangdbs = []
            var caulenhs = []
           for (var i = soThangTimKiem; i >= 0; i--) {
             if (moment(datefrom).add(i, 'months') >= moment("2022-08-23 00:00:00")) {
                 // console.log(i);
              var bangdb = "tbleventbs_" + moment(datefrom).add(i, 'months').format("YYYY_MM");  //tbleventbs_2022_08_13
                 // console.log(bangdb);
              var caulenh = {
                index: bangdb,
                track_total_hits: true,
                _source: false,
                // from: datasourcestartIndex,
                // size: configFile.pageSizeBS,
                from: 0,
                size: 10000,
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

              bangdbs.push(bangdb)
              caulenhs.push(caulenh)
           }
         }

            // var bangdb = "tbleventbs_" + datefrom_DateTime.format("YYYY_MM_DD");  //tbleventbs_2022_08_13
            // var caulenh = {
            //   index: bangdb,
            //   track_total_hits: true,
            //   from: datasourcestartIndex,
            //   size: configFile.pageSizeBS,
            //   query: {
            //     bool: {
            //       must_not: mustNOTtimkiem,
            //       must: musttimkiem
            //     }
            //   },
            //   sort : [
            //     {eventDateTime : {order : "desc"}}
            //  ]
            // }

            baocaobiensoTimKiem(req, res, caulenhs, reqbody, bangdbs);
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

    // var vehicleImagePath = req.body.vehicleImagePath.replace("http://127.0.0.1:85/", "D:\\DuLieuAnhBS\\");
    // if (!isIPNoiMang) {
    //   vehicleImagePath = req.body.vehicleImagePath.replace("http://14.238.43.42:88/", "D:\\DuLieuAnhBS\\");
    // }
    var vehicleImagePath = req.body.vehicleImagePath.replace("", "D:\\DuLieuAnhBS\\");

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

        res.send(traloi);

        // var indexView100 = vehicleImagePath.indexOf('_View100ID_')
        // var trungGianPath = vehicleImagePath.substring(indexView100 + 11)
        // var index_ = trungGianPath.indexOf("_");
        // var cameraID = trungGianPath.substring(0, index_)
        // // console.log(cameraID);
        // // console.log('aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa');
        // var datapostView100 = {
        //    cameraID : cameraID,
        //    dateStart : ngaygio,
        //    dateStop: ngaygio
        // }
        //
        // var fileRec = "";
        // console.log(datapostView100);
        // axios.post('http://10.82.160.112:10243/view100/playback', datapostView100)
        // .then(function (response) {
        //   console.log(response.data);
        //   if (response.data != '') {
        //     var dataRec = response.data.videoFiles[0];
        //     var timestart = dataRec.creationTime;
        //     // console.log(ngaygio);
        //     // console.log(timestart);
        //     var ipserver = dataRec.recordingServer.IPAddress;
        //     var httpport = dataRec.recordingServer.HttpPort + 8;
        //     fileRec = "http://" + ipserver + ":" + httpport + "/record/" + dataRec.fileName;
        //     if (!isIPNoiMang) {
        //       if (fileRec.includes(configFile.ipVMS1.lan)) {
        //         fileRec = fileRec.replace(configFile.ipVMS1.lan, configFile.ipVMS1.internet);
        //       }
        //       else if (fileRec.includes(configFile.ipVMS2.lan)) {
        //         fileRec = fileRec.replace(configFile.ipVMS2.lan, configFile.ipVMS2.internet);
        //       }
        //       else if (fileRec.includes(configFile.ipVMS3.lan)) {
        //         fileRec = fileRec.replace(configFile.ipVMS3.lan, configFile.ipVMS3.internet);
        //       }
        //       else if (fileRec.includes(configFile.ipVMS4.lan)) {
        //         fileRec = fileRec.replace(configFile.ipVMS4.lan, configFile.ipVMS4.internet);
        //       }
        //       else if (fileRec.includes(configFile.ipVMS5.lan)) {
        //         fileRec = fileRec.replace(configFile.ipVMS5.lan, configFile.ipVMS5.internet);
        //       }
        //       else if (fileRec.includes(configFile.ipVMS6.lan)) {
        //         fileRec = fileRec.replace(configFile.ipVMS6.lan, configFile.ipVMS6.internet);
        //       }
        //       else if (fileRec.includes(configFile.ipVMS7.lan)) {
        //         fileRec = fileRec.replace(configFile.ipVMS7.lan, configFile.ipVMS7.internet);
        //       }
        //     }
        //     var tg1 = moment(ngaygio).utc();
        //     var tg2 = moment(timestart).utc();
        //
        //     var deltaTime = tg1.diff(tg2, 'seconds')
        //
        //     traloi.fileRec = fileRec;
        //     traloi.deltaTime = deltaTime - 20
        //     res.send(traloi);
        //   }
        //   else{
        //     res.send(traloi);
        //   }
        //     // console.log(response.data.length);
        // })
        // .catch(function (error) {
        //   console.log(error);
        //     res.send(traloi);
        //   // return viphamHienThis;
        // });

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
      if (!res.headersSent) res.status(500).send('error');
    }
  }

module.exports = router;
