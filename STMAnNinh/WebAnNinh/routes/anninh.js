var express     = require("express"),
    fs          = require('fs'),
    moment      = require('moment'),
    diemGS      = require("../models/diemgs"),
    db          = require("../db"),
    events      = require("../db/events")

var router      = express.Router();
const middleware = require("../middleware");
const { isLoggedIn } = middleware;
const { yeuCau } = require("../middleware/quyen");
var MobileDetect = require('mobile-detect');

// thông số vận hành (xem config.js)
var configFile = require("../config").web;

// Báo cáo an ninh: xâm nhập vùng cấm, đánh nhau, đám đông, vũ khí, ngã, khói cháy, camera bị che (tất cả trong tbl_events, lọc theo loại)
router.get("/anninh", isLoggedIn, yeuCau("anNinh"), async function (req, res) {
    var reqbody = {
        datefrom: moment().format("YYYY-MM-DD"),
        dateto: moment().format("YYYY-MM-DD"),
        timefrom: "00:00:00",
        timeto: "23:59:59",
        lblThongTin: "Dữ liệu khói cháy ngày " + moment().format("DD/MM/YYYY"),
        sldiemgiamsat: "0",
        slhienthi: "0",
        slloaibaocao: "5",
        loaitimkiem: 0
    }
    try
    {
        var dateFrom = moment({hour: 0}).format("YYYY-MM-DD HH:mm:ss");
        var dateTo = moment({hour: 23, minute: 59, seconds: 59}).format("YYYY-MM-DD HH:mm:ss");
        await baocaoanninhTimKiem(req, res, "khoichay", dateFrom, dateTo, null, 1, reqbody, "Khói cháy");
    }
    catch (err) {
        console.log(err);
        renderEmptyAnninh(req, res, reqbody);
    }
});

router.post("/anninh", isLoggedIn, yeuCau("anNinh"), async function(req, res){
    var reqbody = {
      datefrom: moment().format("YYYY-MM-DD"),
      dateto: moment().format("YYYY-MM-DD"),
      timefrom: "00:00:00",
      timeto: "23:59:59",
      lblThongTin: "Dữ liệu ngày " + moment().format("DD/MM/YYYY"),
      sldiemgiamsat: "0",
      slhienthi: "0",
      slloaibaocao: "5",
      loaitimkiem: 0
    }
    try{
        var datefrom = moment(req.body.datefrom + " " + req.body.timefrom).format("YYYY-MM-DD HH:mm:ss");
        var dateto = moment(req.body.dateto + " " + req.body.timeto).format("YYYY-MM-DD HH:mm:ss");

        var sldiemgiamsat = req.body.sldiemgiamsat;
        var slloaibaocao = req.body.slloaibaocao;
        // vùng cấm (0) và đám đông (2) đang ẩn khỏi ô chọn: nếu trình duyệt còn gửi giá trị cũ thì coi như khói cháy để ô chọn và dữ liệu khớp nhau
        if (String(slloaibaocao) === "0" || String(slloaibaocao) === "2") slloaibaocao = "5";

        reqbody.datefrom = req.body.datefrom;
        reqbody.dateto = req.body.dateto;
        reqbody.sldiemgiamsat = sldiemgiamsat;
        reqbody.timefrom = req.body.timefrom;
        reqbody.timeto = req.body.timeto;
        reqbody.slloaibaocao = slloaibaocao;
        reqbody.loaitimkiem = 1;

        var lblThongTin = "TG: " + datefrom + "->" + dateto;

        // loại báo cáo: chỉ nhận chỉ số 0..6 trong danh sách cố định
        var typeKey = events.typeKeyOfReportIndex(slloaibaocao);
        if (typeKey === undefined) typeKey = "khoichay";
        var loaiBaoCao = events.aiType(typeKey).name;

        // camera: -1 hoặc rỗng = tất cả (cột LaneLocation của bảng cũ không còn ở bảng sự kiện AI)
        var cam = events.toInt(sldiemgiamsat, null);
        if (cam === -1) cam = null;
        if (cam !== null) lblThongTin += "; " + cam;
        lblThongTin += "; " + loaiBaoCao;
        reqbody.lblThongTin = lblThongTin;

        var page = (typeof req.body.page !== 'undefined') ? +req.body.page : 1;
        await baocaoanninhTimKiem(req, res, typeKey, datefrom, dateto, cam, page, reqbody, loaiBaoCao);
    }
    catch (err) {
        console.log(err);
        renderEmptyAnninh(req, res, reqbody);
    }
})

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

function viewName(req)
{
    var md = new MobileDetect(req.headers['user-agent']);
    return (md.mobile() == null) ? "anninh" : "anninhmobile";
}

function renderEmptyAnninh(req, res, reqbody)
{
    try {
        if (res.headersSent) return;
        res.render(viewName(req), viewData(req, {
            anninhs: null,
            pageSize: 0,
            totalViPhams: 0,
            pageCount: 0,
            currentPage: 0,
            reqbody: reqbody
        }));
    } catch (e) {
        console.log(e);
        try { if (!res.headersSent) res.status(500).send("Lỗi tải dữ liệu"); } catch (e2) {}
    }
}

async function baocaoanninhTimKiem(req, res, typeKey, dateFrom, dateTo, cameraIndex, page, reqbody, loaiBaoCao)
{
    var md = new MobileDetect(req.headers['user-agent']);
    var isMobile = md.mobile() != null;
    const isIPNoiMang = CheckIpNoiMang(req.socket.remoteAddress);
    var pageSize = configFile.pageSize;

    var result = await events.searchAi(typeKey, dateFrom, dateTo, { cameraIndex: cameraIndex }, page, pageSize);
    var totalViPhams = result.total;
    var pageCount = Math.ceil(totalViPhams / pageSize);
    var currentPage = (+page > 0) ? +page : 1;

    if (result.rows.length == 0) {
        res.render(viewName(req), viewData(req, {
            anninhs: null,
            pageSize: 0,
            totalViPhams: 0,
            pageCount: 0,
            currentPage: 0,
            reqbody: reqbody
        }));
        return;
    }

    var viphamHienThis = [];
    for (var i = 0; i < result.rows.length; i++) {
        var r = result.rows[i];
        var ipMayXuLy = r.IPMayXuLy;
        var tencam = r.ViTri;
        if (tencam == null) {
            tencam = "Camera";
        }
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
            LoaiBaoCao: loaiBaoCao,
            EventDateTime: db.formatTime(r.EventDateTime, 'DD/MM/YYYY HH:mm:ss'),
            PlateNumber: "",
            VehicleImagePath: GetLinkAnh(r.FileAnh, ipMayXuLy, isIPNoiMang),
            PanoramaImagePath: GetLinkAnh(r.FileAnhGoc, ipMayXuLy, isIPNoiMang),
            anninhPath: GetLinkAnh(r.FileAnh, ipMayXuLy, isIPNoiMang),
            Gps: FormatGps(r.ViDo, r.KinhDo),
            RecordingPath: '',
            TenCam: tencam,
            LaneLocation: r.ViTri,
            DiemGiamSat: diemGS.GetThongTinDiemGS_all(),
            // giá trị này trình duyệt gửi lại: là MÃ LOẠI (vungcam, nga...), không phải tên bảng
            Tenbangsql: typeKey
        });
    }
    reqbody.lblThongTin = totalViPhams.toLocaleString("en-US") + " sự kiện; " + reqbody.lblThongTin;
    res.render(viewName(req), viewData(req, {
        anninhs: viphamHienThis,
        pageSize: pageSize,
        totalViPhams: totalViPhams,
        pageCount: pageCount,
        currentPage: currentPage,
        currentUser: req.user,
        reqbody: reqbody
    }));
}

// "vĩ độ, kinh độ"; rỗng khi thiếu hoặc bằng 0 (camera chưa gắn tọa độ)
function FormatGps(lat, lon) {
  var a = parseFloat(String(lat == null ? "" : lat).replace(",", "."));
  var b = parseFloat(String(lon == null ? "" : lon).replace(",", "."));
  if (!isFinite(a) || !isFinite(b) || (a === 0 && b === 0)) return "";
  return +a.toFixed(6) + ", " + +b.toFixed(6);
}

function GetLinkAnh(path, ipMayXuLy, isIPNoiMang)
{
  try {
    var path1 = path.substring(13);
    var path2 = path.substring(15);
    if (isCharNumber(path1[0]))
        path2 = path1;
    return path2
  } catch (err) {
      return path
  }
}
function isCharNumber(c) {
  return c >= '0' && c <= '9';
}

module.exports = router;
