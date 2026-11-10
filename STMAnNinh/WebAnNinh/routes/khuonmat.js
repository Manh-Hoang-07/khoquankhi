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
const axios = require('axios').default;
const uid = require('uid2');
var MobileDetect = require('mobile-detect');


//doc thong tin tu config file
var configFile = JSON.parse(fs.readFileSync('config.json', 'utf8'));
//quy đổi đội chính xác điểm số
const a = (0.9*100 - 0.45*100) / (99 - 1);
const b = 0.45 * 100 - 1 * a;

//bao cao tốc độ khi gõ trên trinh duyệt http://baocao/dendo
router.get("/khuonmat", isLoggedIn, function (req, res) {
    try
    {
        // console.log(req.query);
        // console.log(req.body.chkTimKMTheoAnh);
        var reqbody = {
            datefrom: moment().format("YYYY-MM-DD"),
            dateto: moment().format("YYYY-MM-DD"),
            timefrom: "00:00:00",
            timeto: "23:59:59",
            lblThongTin: "Dữ liệu khuôn mặt ngày " + moment().format("DD/MM/YYYY"),
            sldiemgiamsat: "",
            slhienthi: "",
            txtIDDoiTuongKM: "",
            txtDacTinhKM: "",
            chkTimKMTheoAnh: "0",
            fileAnhKMTimKiem: "",
            rangenguongfacesearch: '5',
            loaitimkiem: 0
        }

        // //kich vao dau tien
        // if (req.query.biensomoi == undefined)
        // {
            var bangdb = "tblEvent_" + moment().format("YYYY_MM");  //tblEvent_2016_06
            var dateFrom = moment({hour: 0}).format("YYYY-MM-DD HH:mm:ss");
            var dateTo = moment({hour: 23, minute: 59, seconds: 59}).format("YYYY-MM-DD HH:mm:ss");
            // var commandstring_MaxID = "select Max(ID) as MaxID from " + bangdb + " where EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "'";
            // var maxidEvent = GetMaxIDEvent(commandstring_MaxID);
            // console.log(maxidEvent);
            //var commandstring = "select top(" + configFile.pageSizeKM + ") * from " + bangdb + " where EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";
            var commandstring = "select ID from " + bangdb + " where EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";
            var bangdbs = [];
            bangdbs.push({
                bangdb: bangdb
            });
            var commandstring_DSDoiTuong = "select * from tblNhanVien order by HoTen";
            baocaokhuonmatTimKiem(req, res, commandstring_DSDoiTuong + ";" + commandstring, reqbody, bangdbs);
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

function baocaokhuonmatTimKiem(req, res, commandString, reqbody, bangdbs)
{
    try{
      md = new MobileDetect(req.headers['user-agent']);
      var tenGiaoDienHienThi = "khuonmat"
      if (md.mobile() == null)
        tenGiaoDienHienThi = "khuonmat"
      else {
        tenGiaoDienHienThi = "khuonmatmobile"
      }
      const isIPNoiMang = CheckIpNoiMang(req.socket.remoteAddress);
        console.log(commandString);
        const pool = new sql.ConnectionPool(configFile.configDBAN, err => {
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
                                pageSize = configFile.pageSizeKM,
                                pageCount = 0,
                                currentPage = 1,
                                lastIDEvent = -1,
                                totalViPhams = 0,
                                viphams = [],
                                dsdoituongs = [],
                                viphamsArrays = [],
                                viphamsList = [],
                                viphamHienThis = []

                            for (var j = 1; j < recordset.recordsets.length; j++) {
                                  //set default variables
                                  var datas = recordset.recordsets[j];

                                  totalViPhams += datas.length;
                                  //genreate list of viphams
                                  for (var i = 0; i < datas.length; i++) {
                                      viphams.push({
                                          ID: datas[i].ID,
                                          bangdb: bangdbs[j-1].bangdb
                                      });
                                  }
                              }

                            var data_DoiTuongs = recordset.recordsets[0];
                            for (var i = 0; i < data_DoiTuongs.length; i++) {
                                dsdoituongs.push({
                                    stt: i+1,
                                    id: data_DoiTuongs[i].ID,
                                    HoTen: data_DoiTuongs[i].HoTen,
                                    FileAnhKhuonMatChinh: data_DoiTuongs[i].FileAnhKhuonMatChinh,
                                    NamSinh: data_DoiTuongs[i].NamSinh,
                                    BietDanh: data_DoiTuongs[i].BietDanh,
                                    VuViec: data_DoiTuongs[i].VuViec,
                                    DonViCanCanhBao: data_DoiTuongs[i].DonViCanCanhBao
                                });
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

                              const pool = new sql.ConnectionPool(configFile.configDBAN, err => {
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
                                                       var ipMayXuLy = datas2[0].IPMayXuLy
                                                       var tencam = datas2[0].TenCam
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

                                                      viphamHienThis.push({
                                                          ID: datas2[0].ID,
                                                          EventDateTime: moment(datas2[0].EventDateTime).utc().format('DD/MM/YYYY HH:mm:ss'),
                                                          EventDateTimeRec: moment(datas2[0].EventDateTime).utc().format('YYYY-MM-DD HH:mm:ss'),
                                                          //EventDateTime: dendos[i].EventDateTime,
                                                          PlateNumber: datas2[0].TenNhanVien,
                                                          IsDoiChieuThanhCong: datas2[0].IsDoiChieuThanhCong,
                                                          IsFaceSearch: 0,
                                                          // Speed: dendos[i].Speed,
                                                          // SpeedLimit: dendos[i].SpeedLimit,
                                                          // SpeedOver: dendos[i].SpeedOver,
                                                          // VehicleImagePath: datas[i].VehicleImagePath.substring(12),
                                                          // PanoramaImagePath: datas[i].PanoramaImagePath.substring(12),
                                                          // RecordingPath: datas[i].RecodingPath.substring(12),
                                                          VehicleImagePath: GetLinkAnh(datas2[0].FileAnhGoc, ipMayXuLy, isIPNoiMang),
                                                          PanoramaImagePath: GetLinkAnh(datas2[0].FileAnh, ipMayXuLy, isIPNoiMang),
                                                          KhuonMatPath: GetLinkAnh(datas2[0].FileAnh + "KM.jpg", ipMayXuLy, isIPNoiMang),
                                                          RecordingPath: '',
                                                          TenCam: tencam,
                                                          LaneLocation: datas2[0].LaneLocation,
                                                          DiemGiamSat: diemGS.GetThongTinDiemGS_all(1, 1),
                                                          Tenbangsql: bangdb,
                                                          DiemDoiChieu: ""
                                                      });

                                                  }
                                                  reqbody.lblThongTin = totalViPhams.toLocaleString("en-US") + " sự kiện; " + reqbody.lblThongTin;
                                                  res.render(tenGiaoDienHienThi, {
                                                     khuonmats: viphamHienThis,
                                                     pageSize: pageSize,
                                                     totalViPhams: totalViPhams,
                                                     pageCount: pageCount,
                                                     currentPage: currentPage,
                                                     currentUser: req.user,
                                                     diemGSs: diemGS.GetListDiemGS_all(),
                                                     reqbody: reqbody,
                                                     dsdoituongs: dsdoituongs,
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
                                  khuonmats: null,
                                  pageSize: 0,
                                  totalViPhams: 0,
                                  pageCount: 0,
                                  currentPage: 0,
                                  diemGSs: diemGS.GetListDiemGS_all(),
                                  reqbody: reqbody,
                                  dsdoituongs: dsdoituongs,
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
                                khuonmats: null,
                                pageSize: 0,
                                totalViPhams: 0,
                                pageCount: 0,
                                currentPage: 0,
                                diemGSs: diemGS.GetListDiemGS_all(),
                                reqbody: reqbody,
                                dsdoituongs: dsdoituongs,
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

router.post("/khuonmat", function(req, res){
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
            lblThongTin: "Dữ liệu khuôn mặt ngày " + moment().format("DD\MM\YYYY"),
            sldiemgiamsat: "",
            slhienthi: "",
            txtIDDoiTuongKM: "",
            txtDacTinhKM: "",
            chkTimKMTheoAnh: "0",
            fileAnhKMTimKiem: "",
            rangenguongfacesearch: '5',
            loaitimkiem: 0
        }
        var ngayDauTienCoDuLieu = moment("2020-08-01 00:00:00").format("YYYY-MM-DD HH:mm:ss");

            //console.log(req.body);
            var datefrom = moment(req.body.datefrom + " " + req.body.timefrom).format("YYYY-MM-DD HH:mm:ss");
            var dateto = moment(req.body.dateto + " " + req.body.timeto).format("YYYY-MM-DD HH:mm:ss");
            var datefrom_DateTime = moment(req.body.datefrom + " " + req.body.timefrom);
            var dateto_DateTime = moment(req.body.dateto + " " + req.body.timeto);


            var sldiemgiamsat = req.body.sldiemgiamsat;
            var slhienthi = req.body.slhienthi;

            reqbody.datefrom = req.body.datefrom;
            reqbody.dateto = req.body.dateto;
            reqbody.sldiemgiamsat = sldiemgiamsat;
            reqbody.slhienthi = slhienthi;
            reqbody.loaitimkiem = 1;
            reqbody.lblThongTin = req.body.lblThongTin;
            reqbody.txtIDDoiTuongKM = req.body.txtIDDoiTuongKM;
            reqbody.txtDacTinhKM = req.body.txtDacTinhKM;
            reqbody.fileAnhKMTimKiem = req.body.fileAnhKMTimKiem;
            reqbody.rangenguongfacesearch = req.body.rangenguongfacesearch;
            if (req.body.chkTimKMTheoAnh != undefined ) {
              reqbody.chkTimKMTheoAnh = req.body.chkTimKMTheoAnh;
            }

            var lblThongTin = "TG: " + datefrom + "->" + dateto;
            //console.log(moment(datefrom).format("YYYY-MM-DD HH:mm:ss") +"   "+moment(dateto).format("YYYY-MM-DD HH:mm:ss"));
            var listDateTimeTimKiems = getListDateTimeTimKiems(datefrom, dateto);//so thang tim kiem bat dau tu 0
            var commandTimKiem = "";
            var conditionString2 = "";
            if (sldiemgiamsat != -1)
            {
                conditionString2 += " and (CameraID = " + sldiemgiamsat + ")";
                lblThongTin += "; " + sldiemgiamsat;
              }
            // // if (tocdoxe !== '')
            // //     conditionString2 += " and Speed >= " + tocdoxe + "";
            if (slhienthi === 'Cảnh báo')
            {
                conditionString2 += " and (IsDoiChieuThanhCong = '1')";
                lblThongTin += "; KM cảnh báo";
            }
            else if (slhienthi === 'Không cảnh báo')
            {
                conditionString2 += " and (IsDoiChieuThanhCong = '0')";
                lblThongTin += "; KM không cảnh báo";
            }

            var txtDacTinhKM = req.body.txtDacTinhKM;
            var slGioiTinh = 0;
            var slTuoi = 0;
            var slBieuCam = 0;
            var slKhauTrang = 0;
            var slRauRia = 0;
            var slKinh = 0;


            if(txtDacTinhKM.includes("Nam")){
              slGioiTinh = 1;
              conditionString2 += " and GioiTinh = 'M'";
            }else if(txtDacTinhKM.includes("Nữ")){
              slGioiTinh = 2;
              conditionString2 += " and GioiTinh = 'F'";
            }

            if(txtDacTinhKM.includes("tuổi: 0-2")){
              slTuoi = 1;
              conditionString2 += " and Tuoi <= 2";
            }else if(txtDacTinhKM.includes("tuổi: 3-9")){
              slTuoi = 2;
              conditionString2 += " and Tuoi >= 3 and Tuoi <= 9";
            }else if(txtDacTinhKM.includes("tuổi: 10-19")){
              slTuoi = 3;
              conditionString2 += " and Tuoi >= 10 and Tuoi <= 19";
            }else if(txtDacTinhKM.includes("tuổi: 20-29")){
              slTuoi = 4;
              conditionString2 += " and Tuoi >= 20 and Tuoi <= 29";
            }else if(txtDacTinhKM.includes("tuổi: 30-39")){
              slTuoi = 5;
              conditionString2 += " and Tuoi >= 30 and Tuoi <= 39";
            }else if(txtDacTinhKM.includes("tuổi: 40-49")){
              slTuoi = 6;
              conditionString2 += " and Tuoi >= 40 and Tuoi <= 49";
            }else if(txtDacTinhKM.includes("tuổi: 50-59")){
              slTuoi = 7;
              conditionString2 += " and Tuoi >= 50 and Tuoi <= 59";
            }else if(txtDacTinhKM.includes("tuổi: 60-69")){
              slTuoi = 8;
              conditionString2 += " and Tuoi >= 60 and Tuoi <= 69";
            }else if(txtDacTinhKM.includes("tuổi: 70-")){
              slTuoi = 9;
              conditionString2 += " and Tuoi >= 70";
            }

            if(txtDacTinhKM.includes("Vui")){
              slBieuCam = 1;
              conditionString2 += " and CamXuc = 'vui'";
            }else if(txtDacTinhKM.includes("Buồn")){
              slBieuCam = 2;
              conditionString2 += " and CamXuc = 'buon'";
            }else if(txtDacTinhKM.includes("Tức giận")){
              slBieuCam = 3;
              conditionString2 += " and CamXuc = 'tuc_gian'";
            }else if(txtDacTinhKM.includes("Ngạc nhiên")){
              slBieuCam = 4;
              conditionString2 += " and CamXuc = 'ngac_nhien'";
            }

            if(txtDacTinhKM.includes("Có khẩu trang")){
              slKhauTrang = 1;
              conditionString2 += " and KhauTrang = 'khau_trang'";
            }else if(txtDacTinhKM.includes("Không khẩu trang")){
              slKhauTrang = 2;
              conditionString2 += " and KhauTrang = ''";
            }

            if(txtDacTinhKM.includes("Có râu ria")){
              slRauRia = 1;
              conditionString2 += " and RauRia = 'rau'";
            }else if(txtDacTinhKM.includes("Không râu ria")){
              slRauRia = 2;
              conditionString2 += " and RauRia = ''";
            }

            if(txtDacTinhKM.includes("Kính trắng")){
              slKinh = 1;
              conditionString2 += " and DeoKinh = 'kinh'";
            }else if(txtDacTinhKM.includes("Kính râm")){
              slKinh = 2;
              conditionString2 += " and DeoKinh = 'kinh_ram'";
            }else if(txtDacTinhKM.includes("Có kính")){
              slKinh = 3;
              conditionString2 += " and (DeoKinh = 'kinh' or DeoKinh = 'kinh_ram')";
            }else if(txtDacTinhKM.includes("Không kính")){
              slKinh = 4;
              conditionString2 += " and DeoKinh = ''";
            }

            var txtIDDoiTuongKM = req.body.txtIDDoiTuongKM;
            if(txtIDDoiTuongKM != ""){
              var indexIDKM = txtIDDoiTuongKM.indexOf("ID-");
              if(indexIDKM > -1){
                var idDoiTuongKM = txtIDDoiTuongKM.substring(indexIDKM + 3)
                conditionString2 += " and IsDoiChieuThanhCong = '1' and IDNhanVien = " + idDoiTuongKM;
              }
            }
            reqbody.lblThongTin = lblThongTin;

            if(req.body.fileAnhKMTimKiem == undefined || req.body.fileAnhKMTimKiem == ""){
              var bangdbs = [];
              for (var i = listDateTimeTimKiems.length - 1; i >= 0; i--)
              {
                  var dateFromTimKiem = moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY-MM-DD HH:mm:ss");
                  var dateToTimKiem = moment(listDateTimeTimKiems[i].dateTimeTo).format("YYYY-MM-DD HH:mm:ss")
                  if(dateFromTimKiem >= ngayDauTienCoDuLieu){
                    var conditionString = "isXoaTam = 0 and EventDateTime >= '" + dateFromTimKiem + "' and EventDateTime <= '" + dateToTimKiem + "'";

                    var bangDatabase = "tblEvent_" + moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY_MM");
                    bangdbs.push({
                        bangdb: bangDatabase
                    });
                    if(commandTimKiem == "")
                        commandTimKiem = "Select ID from " + bangDatabase + " where " + conditionString + conditionString2 + " order by id desc";
                    else
                        commandTimKiem += "; Select ID from " + bangDatabase + " where " + conditionString + conditionString2 + " order by id desc";
                  }
              }
              var commandstring_DSDoiTuong = "select * from tblNhanVien order by HoTen";
              baocaokhuonmatTimKiem(req, res, commandstring_DSDoiTuong + ";" + commandTimKiem, reqbody, bangdbs);
            }
            else {
              //chuc nang facesearch
              doiChieuKhuonMat(req, res, listDateTimeTimKiems, reqbody);
            }

    }
    catch (err) {
        console.log(err);
    }
})

router.post("/veTrenAnhKhuonMat", function(req, res){
    try{
     //  console.log("req.query");
     // console.log(req.query);
     // console.log(req.body);
     const isIPNoiMang = CheckIpNoiMang(req.socket.remoteAddress);

     var isDoiChieuThanhCong = req.body.isDoiChieuThanhCong;
     var isFaceSearch = req.body.isFaceSearch;
     var ngaygio = req.body.ngaygio;
     // console.log(isDoiChieuThanhCong);

      var vehicleImagePath = req.body.vehicleImagePath;
      if (!isIPNoiMang) {
        vehicleImagePath = vehicleImagePath.replace(configFile.ipKhuonMat.internet, configFile.ipKhuonMat.lan);
      }

      vehicleImagePath = vehicleImagePath.replace("http://10.82.160.131:85/", "D:\\DuLieuAnhKM\\");


      var commandstring = "select ChiTietJson, GioiTinh, Tuoi, CamXuc, KhauTrang, DeoKinh, RauRia, DiemDoiChieuHienThi, NguongChonTrackbarDoiChieu from " + req.body.tenbangsql + " where ID = " + req.body.idevent;
      if (isDoiChieuThanhCong) {
        commandstring = "select ChiTietJson, GioiTinh, Tuoi, CamXuc, KhauTrang, DeoKinh, RauRia, TenNhanVien, NamSinh, BietDanh, VuViec, DonViCanCanhBao, FileAnhTrungKhop, DiemDoiChieuHienThi, NguongChonTrackbarDoiChieu from " + req.body.tenbangsql + " where ID = " + req.body.idevent;
      }

      if (isFaceSearch == 1) {
        var fileAnhSQL = req.body.fileAnhSQL;
        if (!isIPNoiMang) {
          fileAnhSQL = fileAnhSQL.replace(configFile.ipKhuonMat.internet, configFile.ipKhuonMat.lan);
        }
        fileAnhSQL = fileAnhSQL.replace("http://10.82.160.131:85/", "D:\\DuLieuAnhKM\\");
        commandstring = "select ChiTietJson, GioiTinh, Tuoi, CamXuc, KhauTrang, DeoKinh, RauRia, DiemDoiChieuHienThi, NguongChonTrackbarDoiChieu from " + req.body.tenbangsql + " where FileAnh = N'" + fileAnhSQL + "'";
      }

      const pool = new sql.ConnectionPool(configFile.configDBAN, err => {
        const isIPNoiMang = CheckIpNoiMang(req.socket.remoteAddress);
          if (err) {
              console.log(err);
          } else {
              pool.request() // or: new sql.Request(pool1)
              .query(commandstring, (err, recordset) => {
                  if (err) {
                      console.log(err);
                  } else {
                      // insert thanh cong
                      if (recordset != null && recordset.recordsets.length > 0)
                      {


                        var ipMayXuLy = "10.82.160.131";
                          //set default variables
                          // var datas = recordset.recordsets[j];
                          var chiTietJson = recordset.recordsets[0][0].ChiTietJson;
                          var datapost = {
                             vehicleImagePath : vehicleImagePath,
                             chiTietJson : chiTietJson
                          }
                          var gioiTinh = recordset.recordsets[0][0].GioiTinh;
                          if (gioiTinh == 'M') {
                            gioiTinh = "Nam"
                          }
                          else if(gioiTinh == "F"){
                            gioiTinh = "Nữ";
                          }

                          var tuoiInt = recordset.recordsets[0][0].Tuoi;
                          var tuoi = "0-2";
                          //"0–2", "3–9", "10–19", "20–29", "30–39", "40–49", "50–59", "60–69", "70–"
                          if (tuoiInt <= 2)
                              tuoi = "0-2";
                          else if (3 <= tuoiInt && tuoiInt <= 9)
                              tuoi = "3-9";
                          else if (10 <= tuoiInt && tuoiInt <= 19)
                              tuoi = "10-19";
                          else if (20 <= tuoiInt && tuoiInt <= 29)
                              tuoi = "20-29";
                          else if (30 <= tuoiInt && tuoiInt <= 39)
                              tuoi = "30-39";
                          else if (40 <= tuoiInt && tuoiInt <= 49)
                              tuoi = "40-49";
                          else if (50 <= tuoiInt && tuoiInt <= 59)
                              tuoi = "50-59";
                          else if (60 <= tuoiInt && tuoiInt <= 69)
                              tuoi = "60-69";
                          else if (70 <= tuoiInt)
                              tuoi = "70-";

                          var camXuc = recordset.recordsets[0][0].CamXuc;
                           if (camXuc == "vui")
                           {

                           }
                           else if (camXuc == "buon")
                               camXuc = "buồn";
                           else if (camXuc == "tuc_gian")
                               camXuc = "tức giận";
                           else if (camXuc == "ngac_nhien")
                               camXuc = "ngạc nhiên";
                           else
                               camXuc = "không";


                          var khauTrang = recordset.recordsets[0][0].KhauTrang;
                          var deoKinh = recordset.recordsets[0][0].DeoKinh;
                          var rauRia = recordset.recordsets[0][0].RauRia;
                          if (khauTrang == "khau_trang")
                            khauTrang = "có";
                          else
                            khauTrang = "không";

                          if (deoKinh == "kinh")
                            deoKinh = "kính trắng";
                          else if (deoKinh == "kinh_ram")
                            deoKinh = "kính râm";
                          else
                            deoKinh = "không";

                          if (rauRia == "rau")
                            rauRia = "có";
                          else
                            rauRia = "không";

                          var tenNhanVien = "";
                          var namSinh = "";
                          var bietDanh = "";
                          var vuViec = "";
                          var donViCanCanhBao = "";
                          var fileAnhTrungKhop = "";
                          var diemDoiChieuHienThi =0;
                          var diemDoiChieuGH = 0;

                          if(isDoiChieuThanhCong){
                            tenNhanVien = recordset.recordsets[0][0].TenNhanVien;
                            namSinh = recordset.recordsets[0][0].NamSinh;
                            bietDanh = recordset.recordsets[0][0].BietDanh;
                            vuViec = recordset.recordsets[0][0].VuViec;
                            donViCanCanhBao = recordset.recordsets[0][0].DonViCanCanhBao;
                            fileAnhTrungKhop = recordset.recordsets[0][0].FileAnhTrungKhop;
                            diemDoiChieuHienThi =recordset.recordsets[0][0].DiemDoiChieuHienThi.toFixed(2);
                            diemDoiChieuGH = recordset.recordsets[0][0].NguongChonTrackbarDoiChieu;
                          }

                          var traloi = {
                             gioiTinh : gioiTinh,
                             tuoi : tuoi,
                             camXuc: camXuc,
                             khauTrang: khauTrang,
                             deoKinh: deoKinh,
                             rauRia: rauRia,
                             tenNhanVien : tenNhanVien,
                             namSinh : namSinh,
                             bietDanh : bietDanh,
                             vuViec : vuViec,
                             donViCanCanhBao : donViCanCanhBao,
                             fileAnhTrungKhop : GetLinkAnh(fileAnhTrungKhop, ipMayXuLy, isIPNoiMang),
                             diemDoiChieuHienThi : diemDoiChieuHienThi + "/" + diemDoiChieuGH,
                             fileRec: "",
                             deltaTime : 0
                          }
                          // console.log(vehicleImagePath);
                          var indexView100 = vehicleImagePath.indexOf('_View100ID_')
                          var indexBBAI = vehicleImagePath.indexOf("_BBAI");
                          var cameraID = vehicleImagePath.substring(indexView100 + 11, indexBBAI)
                          // console.log(cameraID);
                          // console.log('aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa');
                          var datapostView100 = {
                             cameraID : cameraID,
                             dateStart : ngaygio,
                             dateStop: ngaygio
                          }

                          axios.post('http://10.82.160.131:8080/veTrenAnhKhuonMat0', datapost)
                          .then(function (response) {
                            // console.log(response.data);
                              // console.log(response.data.length);
                          })
                          .catch(function (error) {
                            console.log(error);
                            // res.send('Lỗi');
                            // return viphamHienThis;
                          });

                          axios.post('http://10.82.160.112:10243/view100/playback', datapostView100)
                          .then(function (response) {
                            // console.log(response.data);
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
                              traloi.deltaTime = deltaTime - 10
                              res.send(traloi);
                            }
                            else{
                              res.send(traloi);
                            }
                          })
                          .catch(function (error) {
                            console.log(error);
                              res.send(traloi);
                            // return viphamHienThis;
                          });


                          // console.log("aaaaaaaaaaaaaaaaa");
                          // console.log(fileRec);
                          // console.log("aaaaaaaaaaaaaaaaa");
                          // res.send(traloi);
                      }
                  }
              });
          }
      })
      sql.close();

      // res.send('ok');
    }
    catch (err) {
        console.log(err);
    }
})

function doiChieuKhuonMat(req, res, listDateTimeTimKiems, reqbody)
{
  md = new MobileDetect(req.headers['user-agent']);
  var tenGiaoDienHienThi = "khuonmat"
  if (md.mobile() == null)
    tenGiaoDienHienThi = "khuonmat"
  else {
    tenGiaoDienHienThi = "khuonmatmobile"
  }
  const isIPNoiMang = CheckIpNoiMang(req.socket.remoteAddress);
    //return soThangTimKiem;
    var viphamHienThis = [];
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

    try{
      //trackBar1.Value phan tram chinh xac
       var nguongChinhXac = (req.body.rangenguongfacesearch * a + b)*0.01;
        var currentFileAnh_vector = req.body.fileAnhKMTimKiem.replace("KM.jpg", "DacDiemAI");
        if (isIPNoiMang) {
          currentFileAnh_vector = currentFileAnh_vector.replace("http://10.82.160.131:85", "D:/DuLieuAnhKM");
        }
        else {
          currentFileAnh_vector = currentFileAnh_vector.replace("http://14.238.43.42:85", "D:/DuLieuAnhKM");
        }
        // currentFileAnh_vector = "D:/DuLieuAnhKM/AnhFaceSearch/130034_235_BCDoiChieu.jpg0.jpgDacDiemAI";
        for (var i = listDateTimeTimKiems.length - 1; i >= 0; i--)
        {
            var dateFromTimKiem = moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY-MM-DD HH:mm:ss");
            var dateToTimKiem = moment(listDateTimeTimKiems[i].dateTimeTo).format("YYYY-MM-DD HH:mm:ss")
            var tenBang = "tblevent_" + moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY_MM");

            var datapost = {
               //input_img_path = Convert.ToBase64String(ByteUntils.GetByteArray(bmp));
               face_vector : currentFileAnh_vector,
               date_from : dateFromTimKiem,
               date_to : dateToTimKiem,
               table_name : tenBang,
               sex : "",
               age : 0,
               cam_name : "",
               cam_location : "",
               cam_group_name : "",
               max_result : 50,
               min_score : nguongChinhXac,
               key : "grx6Zm/QkhDmf7Nyi6IEc6r8C1r9A/dzEew69tvbIW8="
            }

            axios.post('http://10.82.160.131:8080/faceSearch0', datapost)
            .then(function (response) {
              var ipMayXuLy = "10.82.160.131";
              console.log(response.data);
                // console.log(response.data.length);
              if(response.data.length > 0){
                totalViPhams += response.data.length;
                for (var j = 0; j < response.data.length; j++) {

                      var datas2 = response.data[j];
                       var ipMayXuLy = ipMayXuLy;
                       var tencam = datas2.cam_name;
                       if (tencam.length < 14) {
                         while (tencam.length < 14) {
                           tencam = tencam + '_'
                         }
                       }
                       else if(tencam.length > 22)
                      {
                        tencam = tencam.substr(0, 22)
                      }
                      //.substring(1, 4);
                      var fileAnhGoc = datas2.face_img_path.substring(0, datas2.face_img_path.indexOf(".jpg") + 4);
                      var diemSoHienThi = (datas2.score * 100 - b) / a;
                      if(diemSoHienThi > 99.99){
                        diemSoHienThi = 99.99;
                      }

                      viphams.push({
                          ID: datas2.event_id,
                          EventDateTime: moment(datas2.event_date_time).format('DD/MM/YYYY HH:mm:ss'),
                          EventDateTimeRec: moment(datas2.event_date_time).utc().format('YYYY-MM-DD HH:mm:ss'),
                          PlateNumber: "",
                          IsDoiChieuThanhCong: false,
                          IsFaceSearch: 1,
                          VehicleImagePath: GetLinkAnh(fileAnhGoc, ipMayXuLy, isIPNoiMang),
                          PanoramaImagePath: GetLinkAnh(fileAnhGoc, ipMayXuLy, isIPNoiMang),
                          KhuonMatPath: GetLinkAnh(datas2.face_img_path + "KM.jpg", ipMayXuLy, isIPNoiMang),
                          RecordingPath: '',
                          TenCam: tencam,
                          LaneLocation: datas2.cam_location,
                          DiemGiamSat: diemGS.GetThongTinDiemGS_all(1, 1),
                          Tenbangsql: tenBang,
                          DiemDoiChieu: diemSoHienThi.toFixed(2)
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
              reqbody.lblThongTin = totalViPhams.toLocaleString("en-US") + " sự kiện; " + reqbody.lblThongTin;
              res.render(tenGiaoDienHienThi, {
                 khuonmats: viphamsList,
                 pageSize: pageSize,
                 totalViPhams: totalViPhams,
                 pageCount: pageCount,
                 currentPage: currentPage,
                 currentUser: req.user,
                 diemGSs: diemGS.GetListDiemGS_all(),
                 reqbody: reqbody,
                 dsdoituongs: diemGS.GetListDoiTuongs(configFile),
                 isIPNoiMang: isIPNoiMang,
                 ipKhuonMat: configFile.ipKhuonMat,
                 ipAnNinh: configFile.ipAnNinh,
                 ipDenDo: configFile.ipDenDo,
                 ipBienSo: configFile.ipBienSo
              });

            })
            .catch(function (error) {
              console.log(error);
              // res.send('Lỗi');
              // return viphamHienThis;
            });
        }


    }
    catch (err) {
        console.log(err);
        // res.send('Lỗi');
        return viphamHienThis;
    }

    // return listDateTimeTimKiems;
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

router.post("/detectfacesearch", function(req, res){
  try{
        // console.log(req.body);
        const isIPNoiMang = CheckIpNoiMang(req.socket.remoteAddress);
        var datapost = {
           //input_img_path = Convert.ToBase64String(ByteUntils.GetByteArray(bmp));
           input_img_path : req.body.fileanhfacesearch,
           output_img_path : "D:/DuLieuAnhKM/AnhFaceSearch/" + uid(10) + "_" + moment().format("HHmmss") + "_BCDoiChieu.jpg",
           cam_name : "",
           cam_location : "",
           cam_group_name : "",
           max_result : 1,
           min_score : 0,
           rec_gh_x : 0,
           rec_gh_y : 0,
           rec_gh_w : 0,
           rec_gh_h : 0,
           face_w_min : 0,
           face_w_max : 0,
           face_h_min : 0,
           face_h_max : 0,
           faceAI_mode : 0,
           save_database : 0,
           key : "grx6Zm/QkhDmf7Nyi6IEc6r8C1r9A/dzEew69tvbIW8="
        }

        var ipMayXuLy = "10.82.160.131";
        axios.post('http://10.82.160.131:8080/NhanDangKhuonMatAI0', datapost)
        .then(function (response) {
          // console.log(response);
          // console.log(response.data);
          linkanhs = []
          if(response.data.length > 0){
              for (var i = 0; i < response.data.length; i++) {
                var face_img_path = GetLinkAnh(response.data[i].face_img_path, ipMayXuLy, isIPNoiMang)
                linkanhs.push(face_img_path)
              }
              var send = {
                  count: response.data.length,
                  linkanhs: linkanhs
              }
              // console.log(send);
              res.send(send);
          }
          else {
            res.send('Không tìm thấy khuôn mặt đủ chất lượng');
          }

        })
        .catch(function (error) {
          console.log(error);
          res.send('Lỗi');
        });

    }
    catch (err) {
        console.log(err);
        res.send('Lỗi');
    }
})

module.exports = router;
