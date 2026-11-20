var express     = require("express"),
    fs          = require('fs'),
    moment      = require('moment'),
    diemGS      = require("../models/diemgs"),
    db          = require("../db"),
    events      = require("../db/events")

var router      = express.Router();
const middleware = require("../middleware");
const { isLoggedIn } = middleware;
const axios = require('axios').default;
const uid = require('uid2');
var MobileDetect = require('mobile-detect');


//doc thong tin tu config file
var configFile = JSON.parse(fs.readFileSync('config.json', 'utf8'));
//quy đổi đội chính xác điểm số
const a = (0.9*100 - 0.45*100) / (99 - 1);
const b = 0.45 * 100 - 1 * a;

//bao cao khuon mat khi go tren trinh duyet http://baocao/khuonmat
router.get("/khuonmat", isLoggedIn, async function (req, res) {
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
    try
    {
        var dateFrom = moment({hour: 0}).format("YYYY-MM-DD HH:mm:ss");
        var dateTo = moment({hour: 23, minute: 59, seconds: 59}).format("YYYY-MM-DD HH:mm:ss");
        await baocaokhuonmatTimKiem(req, res, dateFrom, dateTo, {}, 1, reqbody);
    }
    catch (err) {
        console.log(err);
        renderEmptyKhuonMat(req, res, reqbody, []);
    }
});

function CheckIpNoiMang(remoteIPAddress){
  try {
    var isNoiMang = true;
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

function viewName(req)
{
    var md = new MobileDetect(req.headers['user-agent']);
    return (md.mobile() == null) ? "khuonmat" : "khuonmatmobile";
}

function viewData(req, extra)
{
    var base = {
        diemGSs: diemGS.GetListDiemGS_all(),
        isIPNoiMang: CheckIpNoiMang(req.socket.remoteAddress),
        ipKhuonMat: configFile.ipKhuonMat,
        ipAnNinh: configFile.ipAnNinh,
        ipDenDo: configFile.ipDenDo,
        ipBienSo: configFile.ipBienSo
    };
    for (var k in extra) base[k] = extra[k];
    return base;
}

function renderEmptyKhuonMat(req, res, reqbody, dsdoituongs)
{
    try {
        if (res.headersSent) return;
        res.render(viewName(req), viewData(req, {
            khuonmats: null,
            pageSize: 0,
            totalViPhams: 0,
            pageCount: 0,
            currentPage: 0,
            reqbody: reqbody,
            dsdoituongs: dsdoituongs
        }));
    } catch (e) {
        console.log(e);
        try { if (!res.headersSent) res.status(500).send("Lỗi tải dữ liệu"); } catch (e2) {}
    }
}

// from/to: 'YYYY-MM-DD HH:mm:ss'; opts: { cameraId, match, traits, employeeRef }
async function baocaokhuonmatTimKiem(req, res, from, to, opts, page, reqbody)
{
    var isMobile = new MobileDetect(req.headers['user-agent']).mobile() != null;
    const isIPNoiMang = CheckIpNoiMang(req.socket.remoteAddress);
    var pageSize = configFile.pageSizeKM;

    var dsdoituongs = await diemGS.GetListDoiTuongs();
    var result = await events.searchFace(from, to, opts, page, pageSize);
    var totalViPhams = result.total;
    var pageCount = Math.ceil(totalViPhams / pageSize);
    var currentPage = (+page > 0) ? +page : 1;

    if (result.rows.length == 0) {
        renderEmptyKhuonMat(req, res, reqbody, dsdoituongs);
        return;
    }

    var viphamHienThis = [];
    for (var i = 0; i < result.rows.length; i++) {
        var r = result.rows[i];
        var ipMayXuLy = r.IPMayXuLy;
        var tencam = r.TenCam == null ? "" : r.TenCam;
        if (!isMobile) {
            if (tencam.length < 14) {
                while (tencam.length < 14) {
                    tencam = tencam + '_'
                }
            }
            else if (tencam.length > 22)
            {
                tencam = tencam.substr(0, 22)
            }
        }
        viphamHienThis.push({
            ID: r.ID,
            EventDateTime: db.formatTime(r.EventDateTime, 'DD/MM/YYYY HH:mm:ss'),
            EventDateTimeRec: db.formatTime(r.EventDateTime, 'YYYY-MM-DD HH:mm:ss'),
            PlateNumber: r.TenNhanVien,
            IsDoiChieuThanhCong: r.IsDoiChieuThanhCong === true,
            IsFaceSearch: 0,
            VehicleImagePath: GetLinkAnh(r.FileAnhGoc, ipMayXuLy, isIPNoiMang),
            PanoramaImagePath: GetLinkAnh(r.FileAnh, ipMayXuLy, isIPNoiMang),
            KhuonMatPath: GetLinkAnh(r.FileAnh + "KM.jpg", ipMayXuLy, isIPNoiMang),
            RecordingPath: '',
            TenCam: tencam,
            LaneLocation: r.LaneLocation,
            DiemGiamSat: diemGS.GetThongTinDiemGS_all(1, 1),
            // giá trị này trình duyệt gửi lại: mã loại (khuonmat), không phải tên bảng
            Tenbangsql: "khuonmat",
            DiemDoiChieu: ""
        });
    }
    reqbody.lblThongTin = totalViPhams.toLocaleString("en-US") + " sự kiện; " + reqbody.lblThongTin;
    res.render(viewName(req), viewData(req, {
        khuonmats: viphamHienThis,
        pageSize: pageSize,
        totalViPhams: totalViPhams,
        pageCount: pageCount,
        currentPage: currentPage,
        currentUser: req.user,
        reqbody: reqbody,
        dsdoituongs: dsdoituongs
    }));
}

function GetLinkAnh(path, ipMayXuLy, isIPNoiMang)
{
  try {
    var path1 = path.substring(13);
    var path2 = path.substring(15);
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

// (giữ nguyên như bản cũ: POST không yêu cầu đăng nhập; xem mục rủi ro trong kế hoạch)
router.post("/khuonmat", async function(req, res){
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
    try{
        var datefrom = moment(req.body.datefrom + " " + req.body.timefrom).format("YYYY-MM-DD HH:mm:ss");
        var dateto = moment(req.body.dateto + " " + req.body.timeto).format("YYYY-MM-DD HH:mm:ss");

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
        var cam = events.toInt(sldiemgiamsat, null);
        if (cam !== null && cam !== -1) {
            lblThongTin += "; " + cam;
        }
        if (slhienthi === 'Cảnh báo') {
            lblThongTin += "; KM cảnh báo";
        }
        else if (slhienthi === 'Không cảnh báo') {
            lblThongTin += "; KM không cảnh báo";
        }
        reqbody.lblThongTin = lblThongTin;

        if(req.body.fileAnhKMTimKiem == undefined || req.body.fileAnhKMTimKiem == ""){
          var page = (typeof req.body.page !== 'undefined') ? +req.body.page : 1;
          await baocaokhuonmatTimKiem(req, res, datefrom, dateto, {
              cameraId: cam,
              match: slhienthi,
              traits: req.body.txtDacTinhKM,
              employeeRef: req.body.txtIDDoiTuongKM
          }, page, reqbody);
        }
        else {
          //chuc nang facesearch (dịch vụ ngoài, tìm theo vector trong Elasticsearch)
          var listDateTimeTimKiems = getListDateTimeTimKiems(datefrom, dateto);
          doiChieuKhuonMat(req, res, listDateTimeTimKiems, reqbody);
        }
    }
    catch (err) {
        console.log(err);
        renderEmptyKhuonMat(req, res, reqbody, []);
    }
})

router.post("/veTrenAnhKhuonMat", async function(req, res){
    try{
     const isIPNoiMang = CheckIpNoiMang(req.socket.remoteAddress);

     var isDoiChieuThanhCong = req.body.isDoiChieuThanhCong;
     var isFaceSearch = req.body.isFaceSearch;
     var ngaygio = req.body.ngaygio;

      var vehicleImagePath = req.body.vehicleImagePath;
      if (!isIPNoiMang) {
        vehicleImagePath = vehicleImagePath.replace(configFile.ipKhuonMat.internet, configFile.ipKhuonMat.lan);
      }

      vehicleImagePath = vehicleImagePath.replace("http://10.82.160.131:85/", "D:\\DuLieuAnhKM\\");

      // tên bảng không còn lấy từ trình duyệt: luôn là tbl_face_events; id/tên file là tham số
      // (isDoiChieuThanhCong từ form là chuỗi 'true'/'false': chỉ 'true' mới là đối chiếu thành công)
      var isMatch = (isDoiChieuThanhCong === true || isDoiChieuThanhCong === 'true' || isDoiChieuThanhCong === '1' || isDoiChieuThanhCong === 1);
      var r;
      if (isFaceSearch == 1) {
        var fileAnhSQL = req.body.fileAnhSQL;
        if (!isIPNoiMang) {
          fileAnhSQL = fileAnhSQL.replace(configFile.ipKhuonMat.internet, configFile.ipKhuonMat.lan);
        }
        fileAnhSQL = fileAnhSQL.replace("http://10.82.160.131:85/", "D:\\DuLieuAnhKM\\");
        r = await events.faceDetail({ imageFile: fileAnhSQL }, false);
      } else {
        r = await events.faceDetail({ id: req.body.idevent }, isMatch);
      }
      if (r == null) {
        res.send('');
        return;
      }

      var ipMayXuLy = "10.82.160.131";
      var chiTietJson = r.ChiTietJson;
      var datapost = {
         vehicleImagePath : vehicleImagePath,
         chiTietJson : chiTietJson
      }
      var gioiTinh = r.GioiTinh;
      if (gioiTinh == 'M') {
        gioiTinh = "Nam"
      }
      else if(gioiTinh == "F"){
        gioiTinh = "Nữ";
      }

      var tuoiInt = r.Tuoi;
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

      var camXuc = r.CamXuc;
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

      var khauTrang = r.KhauTrang;
      var deoKinh = r.DeoKinh;
      var rauRia = r.RauRia;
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
      var diemDoiChieuHienThi = 0;
      var diemDoiChieuGH = 0;

      if(isMatch){
        tenNhanVien = r.TenNhanVien;
        namSinh = r.NamSinh;
        bietDanh = r.BietDanh;
        vuViec = r.VuViec;
        donViCanCanhBao = r.DonViCanCanhBao;
        fileAnhTrungKhop = r.FileAnhTrungKhop;
        diemDoiChieuHienThi = (r.DiemDoiChieuHienThi == null ? 0 : r.DiemDoiChieuHienThi).toFixed(2);
        diemDoiChieuGH = r.NguongChonTrackbarDoiChieu;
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
         fileAnhTrungKhop : GetLinkAnh(fileAnhTrungKhop || "", ipMayXuLy, isIPNoiMang),
         diemDoiChieuHienThi : diemDoiChieuHienThi + "/" + diemDoiChieuGH,
         fileRec: "",
         deltaTime : 0
      }
      var indexView100 = vehicleImagePath.indexOf('_View100ID_')
      var indexBBAI = vehicleImagePath.indexOf("_BBAI");
      var cameraID = vehicleImagePath.substring(indexView100 + 11, indexBBAI)
      var datapostView100 = {
         cameraID : cameraID,
         dateStart : ngaygio,
         dateStop: ngaygio
      }

      axios.post('http://10.82.160.131:8080/veTrenAnhKhuonMat0', datapost)
      .then(function (response) {
      })
      .catch(function (error) {
        console.log(error);
      });

      axios.post('http://10.82.160.112:10243/view100/playback', datapostView100)
      .then(function (response) {
        if (response.data != '') {

          var dataRec = response.data.videoFiles[0];
          var timestart = dataRec.creationTime;
          var ipserver = dataRec.recordingServer.IPAddress;
          var httpport = dataRec.recordingServer.HttpPort + 8;
          var fileRec = "http://" + ipserver + ":" + httpport + "/record/" + dataRec.fileName;
          if (!isIPNoiMang) {
            for (var n = 1; n <= 7; n++) {
              var vms = configFile["ipVMS" + n];
              if (vms && fileRec.includes(vms.lan)) {
                fileRec = fileRec.replace(vms.lan, vms.internet);
                break;
              }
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
      });
    }
    catch (err) {
        console.log(err);
        if (!res.headersSent) res.send('');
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
               key : process.env.FACE_API_KEY
            }

            axios.post('http://10.82.160.131:8080/faceSearch0', datapost)
            .then(async function (response) {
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
                 dsdoituongs: await diemGS.GetListDoiTuongs(),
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
           key : process.env.FACE_API_KEY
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
