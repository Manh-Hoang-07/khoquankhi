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


//doc thong tin tu config file
var configFile = JSON.parse(fs.readFileSync('config.json', 'utf8'));

//bao cao tốc độ khi gõ trên trinh duyệt http://baocao/dendo
router.get("/khuonmat", isLoggedIn, function (req, res) {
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
            var bangdb = "tblEvent_" + moment().format("YYYY_MM");  //tblEvent_2016_06
            var dateFrom = moment({hour: 0}).format("YYYY-MM-DD HH:mm:ss");
            var dateTo = moment({hour: 23, minute: 59, seconds: 59}).format("YYYY-MM-DD HH:mm:ss");
            var commandstring_MaxID = "select Max(ID) as MaxID from " + bangdb + " where EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "'";
            var maxidEvent = GetMaxIDEvent(commandstring_MaxID);
            console.log(maxidEvent);
            var commandstring = "select top(50) * from " + bangdb + " where EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' and ID <= " + maxidEvent + " order by id desc";

            baocaokhuonmatTimKiem(req, res, commandstring, reqbody);
        }
    }
    catch (err) {
        console.log(err);
    }
});
function GetMaxIDEvent(commandString)
{
    try{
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
                          var datas = recordset.recordsets[0];
                          console.log(datas);

                          if(datas != null && datas.length > 0)
                          {
                            return datas[0].MaxID;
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
        return -1;
    }


}
function baocaokhuonmatTimKiem(req, res, commandString, reqbody)
{
    try{
        // console.log(commandString);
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
                                    pageSize = 12*3,
                                    pageCount = 0,
                                    currentPage = 1,
                                    lastIDEvent = -1,
                                    viphams = [],
                                    viphamsArrays = [],
                                    viphamsList = [];

                            for (var j = 0; j < recordset.recordsets.length; j++) {
                                  //set default variables
                                  var datas = recordset.recordsets[j];

                                  totalViPhams += datas.length;
                                  //genreate list of viphams
                                  for (var i = 0; i < datas.length; i++) {
                                     var ipMayXuLy = datas[i].IPMayXuLy
                                     var tencam = datas[i].TenCam
                                     if (tencam.length < 14) {
                                       while (tencam.length < 14) {
                                         tencam = tencam + '_'
                                       }
                                     }
                                     else if(tencam.length > 22)
                                    {
                                      tencam = tencam.substr(0, 22)
                                    }

                                      viphams.push({
                                          ID: datas[i].ID,
                                          EventDateTime: moment(datas[i].EventDateTime).utc().format('DD/MM/YYYY HH:mm:ss'),
                                          //EventDateTime: dendos[i].EventDateTime,
                                          PlateNumber: datas[i].TenNhanVien,
                                          // Speed: dendos[i].Speed,
                                          // SpeedLimit: dendos[i].SpeedLimit,
                                          // SpeedOver: dendos[i].SpeedOver,
                                          // VehicleImagePath: datas[i].VehicleImagePath.substring(12),
                                          // PanoramaImagePath: datas[i].PanoramaImagePath.substring(12),
                                          // RecordingPath: datas[i].RecodingPath.substring(12),
                                          VehicleImagePath: GetLinkAnh(datas[i].FileAnhGoc, ipMayXuLy),
                                          PanoramaImagePath: GetLinkAnh(datas[i].FileAnh, ipMayXuLy),
                                          KhuonMatPath: GetLinkAnh(datas[i].FileAnh + "KM.jpg", ipMayXuLy),
                                          RecordingPath: '',
                                          TenCam: tencam,
                                          LaneLocation: datas[i].LaneLocation,
                                          DiemGiamSat: diemGS.GetThongTinDiemGS_all(1, 1),
                                          Tenbangsql: "tblEvent_" + moment(datas[i].EventDateTime).utc().format("YYYY_MM")
                                      });
                                  }

                                  lastIDEvent = datas[datas.length - 1].ID;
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

                            res.render("khuonmat", {
                               khuonmats: viphamsList,
                               pageSize: pageSize,
                               totalViPhams: totalViPhams,
                               pageCount: pageCount,
                               currentPage: currentPage,
                               lastIDEvent: lastIDEvent,
                               currentUser: req.user,
                               diemGSs: diemGS.GetListDiemGS_all(),
                               reqbody: reqbody
                            });
                        }
                        else
                        {
                            res.render("khuonmat", {
                                khuonmats: null,
                                pageSize: 0,
                                totalViPhams: 0,
                                pageCount: 0,
                                currentPage: 0,
                                lastIDEvent: -1,
                                diemGSs: diemGS.GetListDiemGS_all(),
                                reqbody: reqbody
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
function GetLinkAnh(path, ipMayXuLy)
{
  try {
    var path1 = path.substring(13);
    var path2 = path.substring(15);
    // console.log(isCharNumber(path1[0]));
    if (isCharNumber(path1[0]))
        path2 = path1;

    path2 = "http://" + ipMayXuLy + ":85/" + path2;
    return path2
  } catch (err) {
      console.log(err);
      return path
  }
}
function isCharNumber(c) {
  return c >= '0' && c <= '9';
}
function baocaodendocapnhat(req, res, commandstring, maxID_input, reqbody)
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
                        if (recordset != null && recordset.recordset.length > 0)
                        {
                            var maxID = recordset.recordset[0].ID;

                            if (maxID > maxID_input)
                            {
                                var viphams = [];
                                var viphamSQL = recordset.recordset;

                                //genreate list of viphams
                                for (var i = 0; i < viphamSQL.length; i++) {

                                    viphams.push({
                                        id: viphamSQL[i].ID,
                                        stt: i + 1,
                                        bienso: viphamSQL[i].PlateNumber,
                                        // tocdo: viphamSQL[i].Speed + '/' + viphamSQL[i].SpeedLimit,
                                        ngaygio: moment(viphamSQL[i].EventDateTime).utc().format('HH:mm:ss'),
                                        diemgs: diemGS.GetThongTinDiemGS(1, viphamSQL[i].MaSoDiemGS, viphamSQL[i].MaSoHuongGS),
                                        anhbienso: viphamSQL[i].VehicleImagePath.substring(12),
                                        anhtoancanh: viphamSQL[i].PanoramaImagePath.substring(12),
                                        video: viphamSQL[i].RecodingPath.substring(12),
                                    });
                                }

                                if (maxID_input == -1)
                                {
                                    res.render("dendocapnhat", {
                                       dendos: viphams,
                                       currentUser: req.user,
                                       diemGSs: diemGS.GetListDiemGS(1),
                                       maxID: maxID,
                                       reqbody: reqbody
                                    });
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
                              res.render("dendocapnhat", {
                                 dendos: [],
                                 currentUser: req.user,
                                 diemGSs: diemGS.GetListDiemGS(1),
                                 maxID: maxID,
                                 reqbody: reqbody
                              });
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

router.post("/dendo", function(req, res){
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

            var bangdb = "tblEventRL_" + moment().format("YYYY_M");  //tblEventSP_2016_6
            var dateFrom = moment({hour: 0}).format("YYYY-MM-DD HH:mm:ss");
            var dateTo = moment({hour: 23, minute: 59, seconds: 59}).format("YYYY-MM-DD HH:mm:ss");
            if (dateFrom >= ngayDauTienCoDuLieu) {
              //console.log(bangdb);
              var commandstring = "select * from " + bangdb + " where XacNhanXoa = 0 and PlateNumber like '%" + bienso + "%' and EventDateTime >= '" + dateFrom + "' and EventDateTime <= '" + dateTo + "' order by id desc";

              baocaodendoTimKiem(req, res, commandstring, reqbody);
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
            if (slxetinh === 'Cà Mau')
                conditionString2 += " and (PlateNumber like '69%')";
            else if (slxetinh === 'Tỉnh khác')
                conditionString2 += " and (PlateNumber not like '69%')";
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

                  var bangDatabase = "tblEventRL_" + moment(listDateTimeTimKiems[i].dateTimeFrom).format("YYYY_M");
                  if(commandTimKiem == "")
                      commandTimKiem = "Select * from " + bangDatabase + " where " + conditionString + conditionString2 + " order by id desc";
                  else
                      commandTimKiem += "; Select * from " + bangDatabase + " where " + conditionString + conditionString2 + " order by id desc";
                }
            }

            baocaodendoTimKiem(req, res, commandTimKiem, reqbody);
        }

    }
    catch (err) {
        console.log(err);
    }
})

//bao cao toc do cap nhat
router.get("/dendocapnhat", isLoggedIn, function (req, res) {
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
        baocaodendocapnhat(req, res, commandstring, -1, reqbody);
         // res.render("tocdocapnhat");
    }
    catch (err) {
        console.log(err);
    }
});
//update toc do cap nhat theo timer
router.post("/dendocapnhat", function(req, res){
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
            baocaodendocapnhat(req, res, commandstring, maxID, reqbody);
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
