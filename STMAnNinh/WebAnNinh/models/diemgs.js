var express     = require("express"),
    app         = express(),
    bodyParser  = require("body-parser"),
    sql         = require("mssql")

var diemGiamSats;
var dsDoiTuongBSs;

var LoadDiemGS = function(configFile)
{
//	try{
//		const pool1 = new sql.ConnectionPool(configFile.configDB, err => {
//		    if (err) {
//		        console.log(err);
//		    } else {
//		        console.log("sql DiemGS ok");
//		        pool1.request() // or: new sql.Request(pool1)
//			    .query('select * from tblDiemGiamSatLog', (err, result) => {
//			        if (err) {
//		                console.log(err);
//		            } else {
//		                diemGiamSats = result.recordset;
//		                //console.log("DiemGS: " + diemGiamSats.length);
//		            }
//		        });
//		    }
//		})
//		sql.close();
//	}
//	catch (err) {
//		console.log(err);
//	}
}

var LoadBienSoDen = function(configFile)
{
	try{
		const pool1 = new sql.ConnectionPool(configFile.configDB, err => {
		    if (err) {
		        console.log(err);
		    } else {
		        console.log("sql BienSoDen ok");
		        pool1.request() // or: new sql.Request(pool1)
			    .query('select * from tblVehicle where Status = 0 order by PlateNumber', (err, result) => {
			        if (err) {
		                console.log(err);
		            } else {
		                dsDoiTuongBSs = result.recordset;
		                //console.log("DiemGS: " + diemGiamSats.length);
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

var GetThongTinDiemGS = function (loaiGS, masoDiemGS, masoHuongGS){
	try{
	    for (var i = diemGiamSats.length - 1; i >= 0; i--) {
	        diemGS = diemGiamSats[i];
	        if (diemGS.LoaiGiamSat == loaiGS && diemGS.MaSoDiemGS == masoDiemGS && diemGS.MaSoHuongGS == masoHuongGS) {
	            return diemGS.MoTaDiemGS;
	        }
	    }
	}
	catch (err) {}
}
var GetThongTinDiemGS_all = function (masoDiemGS, masoHuongGS){
	try{

	    for (var i = diemGiamSats.length - 1; i >= 0; i--) {
	        diemGS = diemGiamSats[i];
          // console.log(diemGS.MaSoDiemGS + "   " + masoDiemGS)
	        if (diemGS.MaSoDiemGS == masoDiemGS) {
            // console.log(diemGS)
	            return diemGS;
	        }
	    }
	}
	catch (err) {}
}
var GetListDiemGS = function (loaiGS){
	try{
		var ketqua = [];
		for (var i = diemGiamSats.length - 1; i >= 0; i--) {
	        diemGS = diemGiamSats[i];
	        if (diemGS.LoaiGiamSat == loaiGS) {
	            ketqua.push(diemGS);
	        }
	    }
		return ketqua;
	}
	catch (err) {}
}
var GetListDiemGS_all = function (){
	try{
		var ketqua = [];
		for (var i = diemGiamSats.length - 1; i >= 0; i--) {
	        diemGS = diemGiamSats[i];
	        ketqua.push(diemGS);
	    }
		return ketqua;
	}
	catch (err) {}
}
var GetListDoiTuongs = function (configFile){
		var ketqua = [];
    try{
  		const pool1 = new sql.ConnectionPool(configFile.configDBAN, err => {
  		    if (err) {
  		        console.log(err);
  		    } else {
  		        pool1.request() // or: new sql.Request(pool1)
  			    .query('select * from tblNhanVien order by HoTen', (err, result) => {
  			        if (err) {
  		                console.log(err);
  		            } else {
  		                var data_DoiTuongs = result.recordset;
                      for (var i = data_DoiTuongs.length - 1; i >= 0; i--) {
                  	        ketqua.push({
                                stt: i+1,
                                id: data_DoiTuongs[i].ID,
                                HoTen: data_DoiTuongs[i].HoTen,
                                FileAnhKhuonMatChinh: data_DoiTuongs[i].FileAnhKhuonMatChinh,
                                NamSinh: data_DoiTuongs[i].NamSinh,
                                BietDanh: data_DoiTuongs[i].BietDanh,
                                VuViec: data_DoiTuongs[i].VuViec,
                                DonViCanhCanhBao: data_DoiTuongs[i].DonViCanhCanhBao
                            });
                  	    }
                  		return ketqua;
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
var GetListDoiTuongBSs = function (){
		// var ketqua = [];
    // try{
  	// 	const pool1 = new sql.ConnectionPool(configFile.configDB, err => {
  	// 	    if (err) {
  	// 	        console.log(err);
  	// 	    } else {
  	// 	        pool1.request() // or: new sql.Request(pool1)
  	// 		    .query('select * from tblVehicle where Status = 0 order by PlateNumber', (err, result) => {
  	// 		        if (err) {
  	// 	                console.log(err);
  	// 	            } else {
  	// 	                var data_DoiTuongs = result.recordset;
    //                   for (var i = data_DoiTuongs.length - 1; i >= 0; i--) {
    //               	        ketqua.push({
    //                             stt: i+1,
    //                             id: data_DoiTuongs[i].ID,
    //                             BienSo: data_DoiTuongs[i].PlateNumber,
    //                             HoTen: data_DoiTuongs[i].OwnerName,
    //                             DonVi: data_DoiTuongs[i].DonViTruyTim,
    //                             GhiChu: data_DoiTuongs[i].Description,
    //                             DiaChi: data_DoiTuongs[i].OwnerAddress
    //                         });
    //               	    }
    //               		return ketqua;
  	// 	            }
  	// 	        });
  	// 	    }
  	// 	})
  	// 	sql.close();
  	// }
  	// catch (err) {
  	// 	console.log(err);
  	// }
    try{
  		var ketqua = [];
  		for (var i = 0; i < dsDoiTuongBSs.length; i++) {
        ketqua.push({
            stt: i+1,
            id: dsDoiTuongBSs[i].ID,
            BienSo: dsDoiTuongBSs[i].PlateNumber,
            HoTen: dsDoiTuongBSs[i].OwnerName,
            DonVi: dsDoiTuongBSs[i].DonViTruyTim,
            GhiChu: dsDoiTuongBSs[i].Description,
            DiaChi: dsDoiTuongBSs[i].OwnerAddress
        });
  	    }
      // console.log(ketqua);
  		return ketqua;
  	}
  	catch (err) {}
	}

module.exports = {
  LoadDiemGS,
  LoadBienSoDen,
  GetThongTinDiemGS,
  GetThongTinDiemGS_all,
  GetListDiemGS,
  GetListDiemGS_all,
  GetListDoiTuongs,
  GetListDoiTuongBSs
};
