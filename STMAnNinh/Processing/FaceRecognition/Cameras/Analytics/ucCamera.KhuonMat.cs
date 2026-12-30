using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using AForge.Vision.Motion;
using CefSharp.DevTools.SystemInfo;
using VexTile.ClipperLib;
using Microsoft.VisualBasic.Devices;
using Nest;
using SilverSea.Untilities;
using SilverSea.Video.Tools;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Rectangle = System.Drawing.Rectangle;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Cameras
{
    public partial class ucCamera
    {
        #region Task nhan dang khuon mat
        private int numOfFaceTask = 0;
        private async Task NhanDangKhuonMat(AnhChupNhanDang anhChupYeuCauNDKM)
        {
            try
            {
                Func<Task> myaction = async () =>
                {
                    if (!StaticPool.prepareToRestartOrShutdown && File.Exists(anhChupYeuCauNDKM.pathAnhChup))
                    {

                        List<KetQuaObjectAI> listKQKhuonMats = new List<KetQuaObjectAI>();

                        #region Send request to FaceServer
                        string diaChiAPI = "http://" + AppState.configs.apiFaceIP + ":" + AppState.configs.apiFacePort.ToString();
                        if(hieuUngAIs.isChayAiKM2)
                            diaChiAPI = "http://" + AppState.configs.apiFaceIP + ":" + (AppState.configs.apiFacePort + 1).ToString();


                        string fileAnh = anhChupYeuCauNDKM.pathAnhChup;
                        string tencam = tenCameras;
                        string diaDiem = currentCamera.LaneLocation;
                        double scorelimit = AppState.configs.diemDoiChieuGH;
                        int nguongChonTrackbarDoiChieu = AppState.configs.nguongChonTrackbarDoiChieu;
                        //Náº¿u cÃ³ giá»›i háº¡n theo camera thÃ¬ tÃ­nh Ä‘iá»ƒm theo giá»›i háº¡n thÃ¬ tÃ­nh toÃ¡n láº¡i socrelimit
                        if (hieuUngAIs.nguongChonTrackbarDoiChieu > 0)
                        {
                            nguongChonTrackbarDoiChieu = hieuUngAIs.nguongChonTrackbarDoiChieu;
                            scorelimit = (nguongChonTrackbarDoiChieu * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;
                        }

                        ObjectRequestAIFace ttRequet = new ObjectRequestAIFace();
                        ttRequet.input_img_path = fileAnh;
                        ttRequet.output_img_path = fileAnh;
                        ttRequet.cam_name = tencam;
                        ttRequet.cam_location = diaDiem;
                        ttRequet.cam_group_name = "";
                        ttRequet.max_result = 1;
                        ttRequet.min_score = scorelimit;
                        ttRequet.face_w_min = currentCamera.MinFaceWidth;
                        ttRequet.face_w_max = currentCamera.MaxFaceWidth;
                        ttRequet.face_h_min = currentCamera.MinFaceHeight;
                        ttRequet.face_h_max = currentCamera.MaxFaceHeight;
                        ttRequet.faceAI_mode = 1;
                        ttRequet.save_database = 1; // Luu du lieu nhan dang vao luon Elastis Search


                        if (File.Exists(fileAnh))
                        {
                            // Gá»­i Request tá»›i server nháº­n dáº¡ng khuÃ´n máº·t
                            var response = await STM_AnNinh.Integration.Api.AiHttp.PostJsonAsync(diaChiAPI, "/NhanDangKhuonMatAI" + apiIndex.ToString(), ttRequet, 5000).ConfigureAwait(false);

                            #endregion

                            #region Xá»­ lÃ½ Response
                            if (response.StatusCode == HttpStatusCode.OK)
                            {
                                if (response.Content != "" && response.Content.Length > 3)
                                {
                                    // List Ä‘á»‘i tÆ°á»£ng trong káº¿t quáº£ tráº£ vá» tá»« server AI Face
                                    // Cáº¯t áº£nh khuÃ´n máº·t vÃ  vector Ä‘áº·c trÆ°ng khuÃ´n máº·t Ä‘Æ°á»£c thá»±c hiá»‡n luÃ´n bá»Ÿi Server AI Face
                                    List<ObjectResponseAIFace> objResponseAIFace = Json.Deserialize<List<ObjectResponseAIFace>>(response.Content);

                                    if (objResponseAIFace.Count > 0)
                                    {
                                        listFileCoDuLieu_KMs.TryAdd(fileAnh, fileAnh);

                                        #region Get face result Ä‘á»ƒ táº¡o ra chuá»•i JSON
                                        List<Rectangle> listRecs = new List<Rectangle>();
                                        List<ObjectChiTietJson> listChiTietJson = new List<ObjectChiTietJson>();

                                        for (int i = 0; i < objResponseAIFace.Count; i++)
                                        {
                                            if (StaticPool.prepareToRestartOrShutdown)
                                                break;

                                            ObjectChiTietJson objectChiTietJson = new ObjectChiTietJson();
                                            objectChiTietJson.facex = objResponseAIFace[i].x;
                                            objectChiTietJson.facey = objResponseAIFace[i].y;
                                            objectChiTietJson.facew = objResponseAIFace[i].w;
                                            objectChiTietJson.faceh = objResponseAIFace[i].h;
                                            objectChiTietJson.scoreDetect = objResponseAIFace[i].detection_score;
                                            objectChiTietJson.gioitinh = objResponseAIFace[i].sex;
                                            objectChiTietJson.tuoi = objResponseAIFace[i].age;

                                            if (objResponseAIFace[i].identificationResults.Count > 0)
                                            {
                                                IdentificationResult identificationResult = objResponseAIFace[i].identificationResults[0];
                                                Int64 face_id = -1;
                                                Int64.TryParse(identificationResult.face_id, out face_id);

                                                objectChiTietJson.idNhanVien = face_id;
                                                objectChiTietJson.tenNhanvien = identificationResult.face_name;
                                                objectChiTietJson.scoreDoiChieu = identificationResult.recognition_score;
                                            }

                                            Rectangle rec = new Rectangle(objResponseAIFace[i].x, objResponseAIFace[i].y, objResponseAIFace[i].w, objResponseAIFace[i].h);
                                            listRecs.Add(rec);
                                            listChiTietJson.Add(objectChiTietJson);
                                        }

                                        // Convert cÃ¡c list ra chuá»—i Json
                                        string listRecSQL = "";
                                        string ChiTietJsonLuuSQL = "";

                                        if (listRecs.Count > 0)
                                        {
                                            listRecSQL = Json.SerializeIndented(listRecs);
                                        }
                                        if (listChiTietJson.Count > 0)
                                        {
                                            ChiTietJsonLuuSQL = Json.SerializeIndented(listChiTietJson);
                                        }

                                        #endregion

                                        string pathAnhGoc = fileAnh;
                                        string pathAnhVeHinh = pathAnhGoc + string.Format(".VeHinhKM.jpg");

                                        if (!StaticPool.prepareToRestartOrShutdown)
                                        {
                                            // váº½ trÆ°á»›c khi lÆ°u sá»± kiá»‡n: luá»“ng gá»­i thÃ´ng bÃ¡o Ä‘á»c sá»± kiá»‡n ngay vÃ  cáº§n áº£nh nÃ y Ä‘á»ƒ Ä‘Ã­nh kÃ¨m
                                            LuuAnhTCVeHinhKM(pathAnhGoc, pathAnhVeHinh, objResponseAIFace);

                                            #region Äá»‘i chiáº¿u vá»›i danh sÃ¡ch Ä‘á»‘i tÆ°á»£ng vÃ  lÆ°u vÃ o CSDL
                                            for (int i = 0; i < objResponseAIFace.Count; i++)
                                            {
                                                #region Láº¥y cÃ¡c thÃ´ng tin Ä‘á»ƒ lÆ°u vÃ o CSDL & Ä‘á»“ng thá»i Ä‘á»‘i chiáº¿u vá»›i danh sÃ¡ch Ä‘á»‘i tÆ°á»£ng

                                                int x_ = (objResponseAIFace[i].x);
                                                int y_ = (objResponseAIFace[i].y);
                                                int w_ = (objResponseAIFace[i].w);
                                                int h_ = (objResponseAIFace[i].h);
                                                string fileAnhKM = objResponseAIFace[i].face_img_path + "KM.jpg";
                                                double scoreDetectFace = objResponseAIFace[i].detection_score;
                                                double scoreNhanDang = 0;
                                                string gioitinh = objResponseAIFace[i].sex;
                                                int tuoi = objResponseAIFace[i].age;
                                                bool isMatTrucDien = false;

                                                //lÆ°u vÃ o SQL 
                                                bool isDoiChieuThanhCong = false;
                                                double diemDoiChieu = 0;

                                                Int64 idNhanVien = -1;
                                                string tenNhanVien = "";
                                                string diaChi = "";
                                                string masoNhanVien = "";
                                                string phongBan = "";
                                                string chucVu = "";
                                                string fileAnhKhuonMatChinh = "";
                                                string fileAnhTrungKhop = "";

                                                bool isSuKienLienKet = false;
                                                bool isNhanVienBiKhoa = false;
                                                bool isMoCua = false;

                                                string namSinh = "";
                                                string bietDanh = "";
                                                string vuViec = "";
                                                string dienThoai = "";

                                                string tenNhom_NhanVien = "";
                                                string ghiChuSQL = "";

                                                if (objResponseAIFace[i].identificationResults.Count > 0)
                                                {
                                                    // Káº¿t quáº£ Ä‘á»‘i chiáº¿u
                                                    IdentificationResult identificationResult = objResponseAIFace[i].identificationResults[0];
                                                    Int64.TryParse(identificationResult.face_id, out idNhanVien);

                                                    if (idNhanVien > -1)
                                                    {
                                                        NhanVien nhanVien = EmployeeService.nhanViens.GetNhanVienByID(idNhanVien);
                                                        // TrÆ°á»ng há»£p khuÃ´n máº·t cÃ³ trong danh sÃ¡ch Ä‘á»‘i tÆ°á»£ng
                                                        if (nhanVien != null)
                                                        {
                                                            isDoiChieuThanhCong = true;
                                                            diemDoiChieu = identificationResult.recognition_score;
                                                            scoreNhanDang = identificationResult.recognition_score;
                                                            fileAnhTrungKhop = identificationResult.reg_img_path;
                                                            tenNhom_NhanVien = nhanVien.Nhom;
                                                            isNhanVienBiKhoa = nhanVien.IsKhoaNhanVien;
                                                            tenNhanVien = nhanVien.HoTen;
                                                            diaChi = nhanVien.DiaChi;
                                                            masoNhanVien = nhanVien.MaSoNhanVien;
                                                            phongBan = nhanVien.PhongBan;
                                                            chucVu = nhanVien.ChucVu;
                                                            fileAnhKhuonMatChinh = nhanVien.FileAnhKhuonMatChinh;
                                                            namSinh = nhanVien.NamSinh;
                                                            bietDanh = nhanVien.BietDanh + "";
                                                            vuViec = nhanVien.VuViec + "";
                                                            dienThoai = nhanVien.DienThoai + "";
                                                            ghiChuSQL = nhanVien.GhiChu + "";
                                                        }
                                                        // TrÆ°á»ng há»£p khuÃ´n máº·t cÃ³ trong danh sÃ¡ch Ä‘á»‘i tÆ°á»£ng
                                                        else
                                                        {
                                                            idNhanVien = -1;
                                                            isDoiChieuThanhCong = false;
                                                        }
                                                    }
                                                }

                                                double diemSoHienThi = 0;
                                                if (scoreNhanDang > 0)
                                                {
                                                    diemSoHienThi = (double)((scoreNhanDang * 100 - AppState.configs.ptdt_b) / AppState.configs.ptdt_a);
                                                    if (diemSoHienThi > 99)
                                                        diemSoHienThi = 99;
                                                }

                                                int gateID = currentCamera.GateID;
                                                int cameraID = currentCamera.ID;
                                                string kinhDo = currentDiemGS.KinhDo.ToString();
                                                string viDo = currentDiemGS.ViDo.ToString();
                                                string ipMayXuLy = AppState.configs.ipMayTinh;

                                                #endregion

                                                #region Káº¿t quáº£ Ä‘á»‘i chiáº¿u thÃ nh cÃ´ng => ghi hÃ¬nh hoáº·c má»Ÿ cá»­a
                                                if (isDoiChieuThanhCong)
                                                {
                                                    isMoCua = true;
                                                    //ghi hÃ¬nh
                                                    _ = Task.Run(() => GhiVideoCanhBao(anhChupYeuCauNDKM.pathAnhChup + ".mp4", anhChupYeuCauNDKM.ngayGio));

                                                    //kiá»ƒm tra Ä‘á»‘i tÆ°á»£ng khÃ´ng cÃ³ trong danh sÃ¡ch cáº£nh bÃ¡o theo nhÃ³m
                                                    if (hieuUngAIs.tenNhom != "" && hieuUngAIs.tenNhom != "Táº¤T Cáº¢")
                                                    {
                                                        if (tenNhom_NhanVien != hieuUngAIs.tenNhom)
                                                        {
                                                            isMoCua = false;
                                                        }
                                                    }
                                                }

                                                if (isMoCua)
                                                {
                                                }
                                                #endregion

                                                #region lÆ°u vÃ o CSDL PostgreSQL
                                                string tenBangEvent = "tbl_face_events";
                                                string tableInsert_commandString = tenBangEvent;
                                                var cols_commandString = new Dictionary<string, object>
                                                {
                                                    { "event_time", anhChupYeuCauNDKM.ngayGio },
                                                    { "camera_index", currentCamera.ID },
                                                    { "original_image_file", anhChupYeuCauNDKM.pathAnhChup },
                                                    { "image_file", fileAnhKM },
                                                    { "face_rec_x", x_ },
                                                    { "face_rec_y", y_ },
                                                    { "face_rec_width", w_ },
                                                    { "face_rec_height", h_ },
                                                    { "gender", gioitinh },
                                                    { "age", tuoi },
                                                    { "rec_list_json", listRecSQL },
                                                    { "is_match_success", isDoiChieuThanhCong },
                                                    { "employee_id", idNhanVien },
                                                    { "employee_name", tenNhanVien },
                                                    { "address", diaChi },
                                                    { "employee_code", masoNhanVien },
                                                    { "department", phongBan },
                                                    { "position", chucVu },
                                                    { "main_face_image_file", fileAnhKhuonMatChinh },
                                                    { "matched_image_file", fileAnhTrungKhop },
                                                    { "note", ghiChuSQL },
                                                    { "match_score", scoreNhanDang },
                                                    { "display_match_score", diemSoHienThi },
                                                    { "match_score_limit", scorelimit },
                                                    { "match_trackbar_threshold", nguongChonTrackbarDoiChieu },
                                                    { "min_score_setting", AppState.configs.nguongScoreThapNhat },
                                                    { "max_score_setting", AppState.configs.nguongScoreCaoNhat },
                                                    { "is_linked_event", isSuKienLienKet },
                                                    { "is_locked", isNhanVienBiKhoa },
                                                    { "is_door_opened", isMoCua },
                                                    { "door_not_open_code", tenNhom_NhanVien },
                                                    { "detect_confidence", scoreDetectFace },
                                                    { "detail_json", ChiTietJsonLuuSQL },
                                                    { "camera_name", tencam },
                                                    { "birth_year", namSinh },
                                                    { "alias", bietDanh },
                                                    { "case_name", vuViec },
                                                    { "alert_unit", dienThoai },
                                                    { "is_frontal_face", isMatTrucDien },
                                                    { "gate_id", gateID },
                                                    { "lane_location", diaDiem },
                                                    { "camera_id", cameraID },
                                                    { "processing_ip", ipMayXuLy },
                                                    { "longitude", kinhDo },
                                                    { "latitude", viDo },
                                                };

                                                object ob = AppState.Database.Try(() => (object)AppState.configs.Repo.Events.Insert(tableInsert_commandString, cols_commandString), (object)null);
                                                if (ob != null)
                                                {
                                                    Int64 idEvent = Int64.Parse(ob.ToString());

                                                    #region kiá»ƒm tra xem cÃ³ cáº§n nháº­n dáº¡ng thÃªm cáº£m xÃºc, kháº©u trang, kÃ­nh, rÃ¢u ria

                                                    int modeXuLy = -1;//0-ca hai, 1-emotion, 2-khautrang, kinh, rauria

                                                    if (AppState.configs.isFaceEmotion && AppState.configs.isFaceKhauTrangKinhRau)
                                                    {
                                                        modeXuLy = 0;
                                                    }
                                                    else if (AppState.configs.isFaceEmotion)
                                                    {
                                                        modeXuLy = 1;
                                                    }
                                                    else if (AppState.configs.isFaceKhauTrangKinhRau)
                                                    {
                                                        modeXuLy = 2;
                                                    }

                                                    #endregion

                                                    #region ThÃªm khuÃ´n máº·t nháº­n dáº¡ng Ä‘Æ°á»£c vÃ o List káº¿t quáº£
                                                    KetQuaObjectAI kqKhuonMat = new KetQuaObjectAI();
                                                    kqKhuonMat.IndexCam = currentCamera.ID;
                                                    kqKhuonMat.TenCam = tenCameras;//AppState.configs.cameras[kmtd.index-1].TextOverlay;// Trá»« 1 vÃ¬ báº¯t Ä‘áº§u tá»« cam[0] nhÆ°ng textOverlay báº¯t Ä‘áº§u tá»« Cam1
                                                    kqKhuonMat.MaSoDiemGS = currentDiemGS.MaSoDiemGS;

                                                    kqKhuonMat.EventDateTime = anhChupYeuCauNDKM.ngayGio;
                                                    kqKhuonMat.IsDoiChieuOK = isDoiChieuThanhCong;
                                                    kqKhuonMat.IdEvent = idEvent;
                                                    kqKhuonMat.LoaiBaoCao = "khuon_mat";
                                                    kqKhuonMat.TenDoiTuong = tenNhanVien;

                                                    kqKhuonMat.PhongBan = phongBan;
                                                    kqKhuonMat.ChucVu = chucVu;

                                                    kqKhuonMat.NamSinh = namSinh;
                                                    kqKhuonMat.DiaChi = diaChi;
                                                    kqKhuonMat.Nhom = tenNhom_NhanVien;
                                                    kqKhuonMat.GhiChu = ghiChuSQL;

                                                    kqKhuonMat.FileAnhTrungKhop = fileAnhTrungKhop;
                                                    kqKhuonMat.FileAnh = fileAnhKM;

                                                    kqKhuonMat.PathImageAIObj = fileAnhKM;
                                                    if (File.Exists(fileAnhKM))
                                                    {
                                                        kqKhuonMat.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhKM);
                                                    }

                                                    kqKhuonMat.PathImageToanCanh = pathAnhGoc;
                                                    kqKhuonMat.PathImageToanCanhVeHinh = pathAnhVeHinh;
                                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg
                                                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg1.jpgDacDiemAI
                                                    kqKhuonMat.PathAIDacTinhKM = fileAnhKM.Replace("KM.jpg", "DacDiemAI");

                                                    kqKhuonMat.IdDoiTuong = idNhanVien;

                                                    kqKhuonMat.FaceRecX = x_;
                                                    kqKhuonMat.FaceRecY = y_;
                                                    kqKhuonMat.FaceRecWidth = w_;
                                                    kqKhuonMat.FaceRecHeight = h_;
                                                    kqKhuonMat.ListFaceRecs = listRecSQL;

                                                    kqKhuonMat.IsMoCua = isMoCua;// kiá»ƒm tra Ä‘á»‘i tÆ°á»£ng khÃ´ng cÃ³ trong danh sÃ¡ch cáº£nh bÃ¡o theo nhÃ³m

                                                    kqKhuonMat.DiemDoiChieuHienThi = diemSoHienThi;
                                                    kqKhuonMat.NguongChonTrackbarDoiChieu = nguongChonTrackbarDoiChieu;

                                                    kqKhuonMat.RecBienSo = new Rectangle(x_, y_, w_, h_);

                                                    kqKhuonMat.KinhDo = currentDiemGS.KinhDo.ToString();
                                                    kqKhuonMat.ViDo = currentDiemGS.ViDo.ToString();
                                                    kqKhuonMat.IpMayXuLy = AppState.configs.ipMayTinh.ToString();

                                                    listKQKhuonMats.Add(kqKhuonMat);

                                                    if (modeXuLy >= 0)
                                                    {
                                                        _ = Task.Run(() => NhanDangEmotionKT_Kinh(tenBangEvent, idEvent, modeXuLy, fileAnhKM, kqKhuonMat));
                                                    }
                                                    #endregion
                                                }
                                                #endregion
                                            }
                                            #endregion
                                        }
                                    }
                                }
                            }
                            #endregion
#region Náº¿u list káº¿t quáº£ khuÃ´n máº·t cÃ³ giÃ¡ trá»‹ thÃ¬ táº¡o Event Ä‘á»ƒ Ä‘áº©y ra MainForm
                            if (listKQKhuonMats.Count > 0 && NhanDangKMCompleteEvent != null)
                            {
                                NhanDangKMCompleteEvent(this, listKQKhuonMats);
                            }
                            #endregion
                        }

                    }
                };
                Interlocked.Increment(ref numOfFaceTask);
                try { await myaction().ConfigureAwait(false); }
                finally { Interlocked.Decrement(ref numOfFaceTask); }

                //// LÃ m gÃ¬ Ä‘Ã³ sau khi cháº¡y Task á»Ÿ Ä‘Ã¢y

                // KhÃ´ng cáº§n tráº£ vá» vÃ¬ gá»‘c Ä‘á»“ng bá»™ tráº£ vá» void, Ä‘á»“ng bá»™ sáº½ tráº£ vá» Task
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i NDKM", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }

        /// <summary>áº¢nh toÃ n cáº£nh khoanh má»i khuÃ´n máº·t AI tráº£ vá», ghi tÃªn ngÆ°á»i cÃ³ trong danh sÃ¡ch Ä‘á»‘i tÆ°á»£ng.</summary>
        private void LuuAnhTCVeHinhKM(string pathAnhGoc, string pathAnhVeHinh, List<ObjectResponseAIFace> khuonMats)
        {
            try
            {
                if (!File.Exists(pathAnhVeHinh))
                {
                    using (Bitmap bmp = ImageService.NapAnhBanSao(pathAnhGoc))
                    using (Font arialFont = new Font("Arial", 20))
                    using (Pen penYellow = new Pen(Color.Yellow, 2))
                    {
                        using (Graphics g = Graphics.FromImage(bmp))
                        {
                            foreach (ObjectResponseAIFace khuonMat in khuonMats)
                            {
                                Rectangle rec = new Rectangle(khuonMat.x, khuonMat.y, khuonMat.w, khuonMat.h);
                                g.DrawRectangle(penYellow, rec);

                                Int64 id;
                                if (khuonMat.identificationResults.Count > 0 && Int64.TryParse(khuonMat.identificationResults[0].face_id, out id) && id > -1)
                                {
                                    NhanVien nhanVien = EmployeeService.nhanViens.GetNhanVienByID(id);
                                    if (nhanVien != null)
                                        g.DrawString(nhanVien.HoTen, arialFont, Brushes.Yellow, rec.X, rec.Y - 30);
                                }
                            }
                        }
                        ImageService.SaveImage(bmp, pathAnhVeHinh);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i VeKhuonMatLenAnh", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }

        private async Task NhanDangEmotionKT_Kinh(string tenBang, Int64 idEvent, int modeXuLy, string fileAnhKM, KetQuaObjectAI kqKhuonMat)
        {
            try
            {
                string CamXuc = "";
                string KhauTrang = "";
                string DeoKinh = "";
                string RauRia = "";
                
                if (File.Exists(fileAnhKM))
                {
                    string diaChiAPI = "http://" + AppState.configs.apiFaceEmotionIP + ":" + AppState.configs.apiFaceEmotionPort.ToString();


                    ThongTinRequestFaceEmotion ttRequet = new ThongTinRequestFaceEmotion();
                    ttRequet.fileanh = STM_AnNinh.Integration.Api.AiImage.ForServer(AppState.configs.apiFaceEmotionIP, fileAnhKM);
                    ttRequet.modexuly = modeXuLy;
                    var responseEmotion = await STM_AnNinh.Integration.Api.AiHttp.PostJsonAsync(diaChiAPI, "/FaceEmotionAI" + apiIndex.ToString(), ttRequet, 5000).ConfigureAwait(false);

                    if (responseEmotion.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        if (responseEmotion.Content != "" && responseEmotion.Content.Length > 3)
                        {
                            TraLoiFull_AI_FaceEmotion traLoiFull_AI = Json.Deserialize<TraLoiFull_AI_FaceEmotion>(responseEmotion.Content);
                            List<FaceEmotionAI> listEmotions = traLoiFull_AI.listEmotions;
                            List<FaceEmotionAI> listKinhs = traLoiFull_AI.listKinhs;
                            if (listEmotions.Count > 0)
                            {
                                CamXuc = listEmotions[0].tennhan;
                            }
                            bool coKhauTrang = false;
                            bool coKinhRam = false;
                            if (listKinhs.Count > 0)
                            {
                                for (int i = 0; i < listKinhs.Count; i++)
                                {
                                    if (listKinhs[i].tennhan == "khau_trang")
                                    {
                                        KhauTrang = listKinhs[i].tennhan;
                                        coKhauTrang = true;
                                    }    
                                    else if (listKinhs[i].tennhan == "rau")
                                        RauRia = listKinhs[i].tennhan;
                                    else if (listKinhs[i].tennhan == "kinh")
                                    {
                                        DeoKinh = listKinhs[i].tennhan;
                                    }
                                    else if (listKinhs[i].tennhan == "kinh_ram")
                                    {
                                        coKinhRam = true;
                                        DeoKinh = listKinhs[i].tennhan;
                                    }
                                }
                            }

                            if (coKhauTrang && coKinhRam && DateTime.UtcNow.Subtract(lastTimeCanhBaoKhauTrangKinhRam).TotalSeconds >= 5)
                            {
                                if (kqKhuonMat != null && NhanDangKhauTrangKinhCompleteEvent != null)
                                {
                                    kqKhuonMat.LoaiBaoCao = "khautrang_kinhram";
                                    NhanDangKhauTrangKinhCompleteEvent(this, kqKhuonMat);
                                    lastTimeCanhBaoKhauTrangKinhRam = DateTime.UtcNow;
                                }
                            }
                        }
                    }
                }

                string ketqua = CamXuc + KhauTrang + DeoKinh + RauRia;
                if (ketqua != "")
                {
                    var colsUpdate = new Dictionary<string, object> { { "emotion_text", CamXuc }, { "mask", KhauTrang }, { "glasses", DeoKinh }, { "beard", RauRia } };
                    AppState.Database.Try(() => { AppState.configs.Repo.Events.Update(tenBang, idEvent, colsUpdate); return true; });
                    AppLog.Add(LogType.Debug, LogModule.AI, "update", data: new { tenBang = tenBang, idEvent = idEvent, ketqua = ketqua });
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i NhanDangEmotionKT_Kinh", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }
        #endregion
    }
}
