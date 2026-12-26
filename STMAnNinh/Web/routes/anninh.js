var express     = require("express"),
    fs          = require('fs'),
    moment      = require('moment'),
    diemGS      = require("../models/diemgs"),
    db          = require("../db"),
    events      = require("../db/events")

var router      = express.Router();
const middleware = require("../middleware");
const { vmsVideoLink } = require("../utils/vms");
const { formatGps, imageLink: GetLinkAnh, processingMediaLink } = require("../utils/media");
const alertVideoLog = require("../utils/alertVideoLog");
const { isLoggedIn } = middleware;
const { yeuCau } = require("../middleware/quyen");
var MobileDetect = require('mobile-detect');

// thông số vận hành (xem config.js)
var configFile = require("../config").web;

// Loại mở mặc định: loại bật đầu tiên trong features.json (yeuCau("anNinh") bảo đảm có ít nhất một loại)
function defaultType() { return events.ENABLED_AI_TYPES[0]; }

// Báo cáo an ninh: xâm nhập vùng cấm, đánh nhau, đám đông, vũ khí, ngã, khói cháy, camera bị che (tất cả trong tbl_events, lọc theo loại).
// Chỉ các loại đang bật trong features.json được chọn.
router.get("/anninh", isLoggedIn, yeuCau("anNinh"), async function (req, res) {
    var t = defaultType();
    var reqbody = {
        datefrom: moment().format("YYYY-MM-DD"),
        dateto: moment().format("YYYY-MM-DD"),
        timefrom: "00:00:00",
        timeto: "23:59:59",
        lblThongTin: "Dữ liệu " + t.name.toLowerCase() + " ngày " + moment().format("DD/MM/YYYY"),
        sldiemgiamsat: "0",
        slhienthi: "0",
        slloaibaocao: t.reportIndex,
        loaitimkiem: 0
    }
    try
    {
        var dateFrom = moment({hour: 0}).format("YYYY-MM-DD HH:mm:ss");
        var dateTo = moment({hour: 23, minute: 59, seconds: 59}).format("YYYY-MM-DD HH:mm:ss");
        await baocaoanninhTimKiem(req, res, t.key, dateFrom, dateTo, null, 1, reqbody, t.name);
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
      slloaibaocao: defaultType().reportIndex,
      loaitimkiem: 0
    }
    try{
        var datefrom = moment(req.body.datefrom + " " + req.body.timefrom).format("YYYY-MM-DD HH:mm:ss");
        var dateto = moment(req.body.dateto + " " + req.body.timeto).format("YYYY-MM-DD HH:mm:ss");

        var sldiemgiamsat = req.body.sldiemgiamsat;
        // loại báo cáo: chỉ nhận chỉ số 0..6 trong danh sách cố định và loại đó phải đang bật;
        // không thì dùng loại mặc định để ô chọn và dữ liệu khớp nhau
        var typeKey = events.typeKeyOfReportIndex(req.body.slloaibaocao);
        if (typeKey === undefined || !events.aiTypeEnabled(typeKey)) typeKey = defaultType().key;
        var slloaibaocao = events.ENABLED_AI_TYPES.filter(function (x) { return x.key === typeKey; })[0].reportIndex;

        reqbody.datefrom = req.body.datefrom;
        reqbody.dateto = req.body.dateto;
        reqbody.sldiemgiamsat = sldiemgiamsat;
        reqbody.timefrom = req.body.timefrom;
        reqbody.timeto = req.body.timeto;
        reqbody.slloaibaocao = slloaibaocao;
        reqbody.loaitimkiem = 1;

        var lblThongTin = "TG: " + datefrom + "->" + dateto;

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
        alertTypes: events.ENABLED_AI_TYPES,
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
        var alertVideoPath = r.FileAnh ? processingMediaLink(r.FileAnh, ipMayXuLy) + '.mp4' : '';
        var alertVideoRoute = alertVideoPath.indexOf('/remote-media/') === 0 ? 'remote_proxy'
            : (/^[A-Za-z]:[\\/]/.test(alertVideoPath) ? 'unmapped_source_path' : (alertVideoPath ? 'local_static' : 'none'));
        alertVideoLog[r.FileAnh ? 'info' : 'warn'](
            r.FileAnh ? 'event.video_link_created' : 'event.video_source_missing',
            {
                eventId: r.ID,
                eventAt: db.formatTime(r.EventDateTime, 'YYYY-MM-DD HH:mm:ss'),
                processingHost: ipMayXuLy || '',
                sourceImage: r.FileAnh || '',
                route: alertVideoRoute
            }
        );
        viphamHienThis.push({
            ID: r.ID,
            LoaiBaoCao: loaiBaoCao,
            EventDateTime: db.formatTime(r.EventDateTime, 'DD/MM/YYYY HH:mm:ss'),
            PlateNumber: "",
            VehicleImagePath: GetLinkAnh(r.FileAnh, ipMayXuLy, isIPNoiMang),
            PanoramaImagePath: GetLinkAnh(r.FileAnhGoc, ipMayXuLy, isIPNoiMang),
            // Danh sách ưu tiên ảnh cắt đối tượng; chỉ dùng ảnh toàn cảnh nếu sự kiện cũ thiếu ảnh cắt.
            anninhPath: GetLinkAnh(r.FileAnh || r.FileAnhGoc, ipMayXuLy, isIPNoiMang),
            Gps: formatGps(r.ViDo, r.KinhDo),
            AlertVideoPath: alertVideoPath,
            RecordingPath: await vmsVideoLink({ point: r.PointCode, camera: r.indexCamera, name: r.ViTri, ip: r.IPMayXuLy, at: db.formatTime(r.EventDateTime, 'YYYY-MM-DD HH:mm:ss') }),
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
function isCharNumber(c) {
  return c >= '0' && c <= '9';
}

module.exports = router;
