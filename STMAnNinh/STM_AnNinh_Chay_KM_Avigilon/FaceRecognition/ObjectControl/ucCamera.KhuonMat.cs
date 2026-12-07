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
using ClipperLib;
using Microsoft.VisualBasic.Devices;
using Nest;
using Newtonsoft.Json;
using RestSharp;
using SilverSea.Untilities;
using SilverSea.Video.Tools;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Rectangle = System.Drawing.Rectangle;

namespace STM_AnNinh
{
    public partial class ucCamera
    {
        #region Task nhan dang khuon mat
        private int numOfFaceTask = 0;
        private async Task NhanDangKhuonMat(AnhChupNhanDang anhChupYeuCauNDKM)
        {
            try
            {
                Action myaction = () =>
                {
                    if (!StaticPool.prepareToRestartOrShutdown && File.Exists(anhChupYeuCauNDKM.pathAnhChup))
                    {
                        Interlocked.Increment(ref numOfFaceTask);
                        //LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " start NDKM, " + anhChupYeuCauNDKM.ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));

                        List<KetQuaObjectAI> listKQKhuonMats = new List<KetQuaObjectAI>();

                        #region Send request to FaceServer
                        string diaChiAPI = "http://" + MainForm.configs.apiFaceIP + ":" + MainForm.configs.apiFacePort.ToString();
                        if(hieuUngAIs.isChayAiKM2)
                            diaChiAPI = "http://" + MainForm.configs.apiFaceIP + ":" + (MainForm.configs.apiFacePort + 1).ToString();

                        var client = new RestSharp.RestClient(diaChiAPI);
                        client.Timeout = 5000;

                        var request = new RestSharp.RestRequest
                        {
                            Resource = "/NhanDangKhuonMatAI" + apiIndex.ToString(),
                            Method = RestSharp.Method.POST
                        };
                        //request.AddHeader("Content-Type", "application/json; charset=utf-8");
                        //request.RequestFormat = DataFormat.Json;
                        string fileAnh = anhChupYeuCauNDKM.pathAnhChup;
                        string tencam = tenCameras;
                        string diaDiem = currentCamera.LaneLocation;
                        double scorelimit = MainForm.configs.diemDoiChieuGH;
                        int nguongChonTrackbarDoiChieu = MainForm.configs.nguongChonTrackbarDoiChieu;
                        //Nếu có giới hạn theo camera thì tính điểm theo giới hạn thì tính toán lại socrelimit
                        if (hieuUngAIs.nguongChonTrackbarDoiChieu > 0)
                        {
                            nguongChonTrackbarDoiChieu = hieuUngAIs.nguongChonTrackbarDoiChieu;
                            scorelimit = (nguongChonTrackbarDoiChieu * MainForm.configs.ptdt_a + MainForm.configs.ptdt_b) * 0.01;
                        }

                        //LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " scorelimit = " + scorelimit.ToString());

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

                        request.AddJsonBody(ttRequet);
                        if (File.Exists(fileAnh))
                        {
                            // Gửi Request tới server nhận dạng khuôn mặt
                            var response = client.Execute(request);

                            #endregion

                            #region Xử lý Response
                            if (response.StatusCode == HttpStatusCode.OK)
                            {
                                if (response.Content != "" && response.Content.Length > 3)
                                {
                                    //LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", response.Content = " + response.Content);

                                    // List đối tượng trong kết quả trả về từ server AI Face
                                    // Cắt ảnh khuôn mặt và vector đặc trưng khuôn mặt được thực hiện luôn bởi Server AI Face
                                    List<ObjectResponseAIFace> objResponseAIFace = JsonConvert.DeserializeObject<List<ObjectResponseAIFace>>(response.Content);

                                    if (objResponseAIFace.Count > 0)
                                    {
                                        listFileCoDuLieu_KMs.TryAdd(fileAnh, fileAnh);

                                        #region Get face result để tạo ra chuổi JSON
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

                                                //bieuhieu = "";
                                                //chungtoc = "";
                                                //khautrang = "";
                                                //deokinh = "";
                                                //giamao = false;
                                            }

                                            Rectangle rec = new Rectangle(objResponseAIFace[i].x, objResponseAIFace[i].y, objResponseAIFace[i].w, objResponseAIFace[i].h);
                                            listRecs.Add(rec);
                                            listChiTietJson.Add(objectChiTietJson);
                                        }

                                        // Convert các list ra chuỗi Json
                                        string listRecSQL = "";
                                        string ChiTietJsonLuuSQL = "";

                                        if (listRecs.Count > 0)
                                        {
                                            listRecSQL = JsonConvert.SerializeObject(listRecs, Formatting.Indented);
                                        }
                                        if (listChiTietJson.Count > 0)
                                        {
                                            ChiTietJsonLuuSQL = JsonConvert.SerializeObject(listChiTietJson, Formatting.Indented);
                                        }

                                        #endregion

                                        string pathAnhGoc = fileAnh;
                                        string pathAnhVeHinh = pathAnhGoc + string.Format(".VeHinhKM.jpg");

                                        if (!StaticPool.prepareToRestartOrShutdown)
                                        {
                                            #region Đối chiếu với danh sách đối tượng và lưu vào CSDL
                                            for (int i = 0; i < objResponseAIFace.Count; i++)
                                            {
                                                #region Lấy các thông tin để lưu vào CSDL & đồng thời đối chiếu với danh sách đối tượng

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
                                                bool isTiepTuc = true;

                                                //lưu vào SQL 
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
                                                string maKhongMoCua = "";
                                                bool isGiaMao = false;

                                                string namSinh = "";
                                                string bietDanh = "";
                                                string vuViec = "";
                                                string dienThoai = "";

                                                string tenNhom_NhanVien = "";
                                                string ghiChuSQL = "";

                                                if (objResponseAIFace[i].identificationResults.Count > 0)
                                                {
                                                    // Kết quả đối chiếu
                                                    IdentificationResult identificationResult = objResponseAIFace[i].identificationResults[0];
                                                    Int64.TryParse(identificationResult.face_id, out idNhanVien);

                                                    if (idNhanVien > -1)
                                                    {
                                                        NhanVien nhanVien = MainForm.configs.nhanViens.GetNhanVienByID(idNhanVien);
                                                        // Trường hợp khuôn mặt có trong danh sách đối tượng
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
                                                        // Trường hợp khuôn mặt có trong danh sách đối tượng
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
                                                    diemSoHienThi = (double)((scoreNhanDang * 100 - MainForm.configs.ptdt_b) / MainForm.configs.ptdt_a);
                                                    if (diemSoHienThi > 99)
                                                        diemSoHienThi = 99;
                                                }

                                                int gateID = currentCamera.GateID;
                                                int cameraID = currentCamera.ID;
                                                //string kinhDo = hieuUngAIs.kinhDo;
                                                //string viDo = hieuUngAIs.viDo;
                                                string kinhDo = currentDiemGS.KinhDo.ToString();
                                                string viDo = currentDiemGS.ViDo.ToString();
                                                //string ipMayXuLy = currentDiemGS.IPMayXuLy.ToString();
                                                string ipMayXuLy = MainForm.configs.ipMayTinh;

                                                #endregion

                                                #region Kết quả đối chiếu thành công => ghi hình hoặc mở cửa
                                                if (isDoiChieuThanhCong)
                                                {
                                                    isMoCua = true;
                                                    //ghi hình
                                                    Task.Run(() => MainForm.configs.ghiHinhFileMp4(hieuUngAIs.linkGhiHinh, anhChupYeuCauNDKM.pathAnhChup + ".mp4"));

                                                    //kiểm tra đối tượng không có trong danh sách cảnh báo theo nhóm
                                                    if (hieuUngAIs.tenNhom != "" && hieuUngAIs.tenNhom != "TẤT CẢ")
                                                    {
                                                        if (tenNhom_NhanVien != hieuUngAIs.tenNhom)
                                                        {
                                                            isMoCua = false;
                                                            //maKhongMoCua = "Đối tượng không có trong nhóm cảnh báo của camera";
                                                            maKhongMoCua = "101";
                                                        }
                                                    }
                                                }

                                                if (isMoCua)
                                                {
                                                    //Task.Run(() => MoCua(index));
                                                }
                                                #endregion

                                                #region lưu vào CSDL SQLServer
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
                                                    { "min_score_setting", MainForm.configs.nguongScoreThapNhat },
                                                    { "max_score_setting", MainForm.configs.nguongScoreCaoNhat },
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

                                                object ob = MainForm.configs.Try(() => (object)MainForm.configs.Repo.Events.Insert(tableInsert_commandString, cols_commandString), (object)null);
                                                if (ob != null)
                                                {
                                                    Int64 idEvent = Int64.Parse(ob.ToString());

                                                    #region kiểm tra xem có cần nhận dạng thêm cảm xúc, khẩu trang, kính, râu ria

                                                    int modeXuLy = -1;//0-ca hai, 1-emotion, 2-khautrang, kinh, rauria

                                                    if (MainForm.configs.isFaceEmotion && MainForm.configs.isFaceKhauTrangKinhRau)
                                                    {
                                                        modeXuLy = 0;
                                                    }
                                                    else if (MainForm.configs.isFaceEmotion)
                                                    {
                                                        modeXuLy = 1;
                                                    }
                                                    else if (MainForm.configs.isFaceKhauTrangKinhRau)
                                                    {
                                                        modeXuLy = 2;
                                                    }

                                                    
                                                    #endregion

                                                    #region Thêm khuôn mặt nhận dạng được vào List kết quả
                                                    KetQuaObjectAI kqKhuonMat = new KetQuaObjectAI();
                                                    kqKhuonMat.IndexCam = currentCamera.ID;
                                                    kqKhuonMat.TenCam = tenCameras;//MainForm.configs.cameras[kmtd.index-1].TextOverlay;// Trừ 1 vì bắt đầu từ cam[0] nhưng textOverlay bắt đầu từ Cam1
                                                    kqKhuonMat.MaSoDiemGS = currentDiemGS.MaSoDiemGS;


                                                    kqKhuonMat.EventDateTime = anhChupYeuCauNDKM.ngayGio;
                                                    //kqKhuonMat.FaceImage = new Bitmap(kmtd.listAnhKM[i]);
                                                    kqKhuonMat.IsDoiChieuOK = isDoiChieuThanhCong;
                                                    kqKhuonMat.IdEvent = idEvent;
                                                    kqKhuonMat.LoaiBaoCao = "khuon_mat";
                                                    kqKhuonMat.TenDoiTuong = tenNhanVien;

                                                    kqKhuonMat.PhongBan = phongBan;
                                                    kqKhuonMat.ChucVu = chucVu;

                                                    kqKhuonMat.NamSinh = namSinh;
                                                    //kqKhuonMat.Email = vuViec;
                                                    //kqKhuonMat.MaDinhDanh = bietDanh;
                                                    //kqKhuonMat.DienThoai = dienThoai;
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
                                                    //kqKhuonMat.dacdiemKM = kmtd.listDacDiemKM[i];

                                                    kqKhuonMat.FaceRecX = x_;
                                                    kqKhuonMat.FaceRecY = y_;
                                                    kqKhuonMat.FaceRecWidth = w_;
                                                    kqKhuonMat.FaceRecHeight = h_;
                                                    kqKhuonMat.ListFaceRecs = listRecSQL;

                                                    kqKhuonMat.IsMoCua = isMoCua;// kiểm tra đối tượng không có trong danh sách cảnh báo theo nhóm

                                                    kqKhuonMat.DiemDoiChieuHienThi = diemSoHienThi;
                                                    kqKhuonMat.NguongChonTrackbarDoiChieu = nguongChonTrackbarDoiChieu;

                                                    kqKhuonMat.RecBienSo = new Rectangle(x_, y_, w_, h_);

                                                    kqKhuonMat.KinhDo = currentDiemGS.KinhDo.ToString();
                                                    kqKhuonMat.ViDo = currentDiemGS.ViDo.ToString();
                                                    kqKhuonMat.IpMayXuLy = MainForm.configs.ipMayTinh.ToString();

                                                    listKQKhuonMats.Add(kqKhuonMat);

                                                    if (modeXuLy >= 0)
                                                    {
                                                        Task.Run(() => NhanDangEmotionKT_Kinh(tenBangEvent, idEvent, modeXuLy, fileAnhKM, kqKhuonMat));
                                                    }
                                                    #endregion
                                                }
                                                #endregion


                                            }
                                            #endregion

                                            /**/
                                            Bitmap bmp = MainForm.configs.NapAnhBanSao(pathAnhGoc);
                                            LuuAnhTCVeHinhKM(bmp, pathAnhVeHinh, listKQKhuonMats);
                                            //Configuration.logger.Information(listKQKhuonMats.Count.ToString());
                                        }
                                    }
                                }

                                //Console.WriteLine(response.Content);
                            }
                            #endregion
#region Nếu list kết quả khuôn mặt có giá trị thì tạo Event để đẩy ra MainForm
                            if (listKQKhuonMats.Count > 0 && NhanDangKMCompleteEvent != null)
                            {
                                //NhanDangKhuonMatComplete2(listKQKhuonMats);
                                NhanDangKMCompleteEvent(this, listKQKhuonMats);
                            }
                            #endregion

                            //LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " end NDKM, " + anhChupYeuCauNDKM.ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));
                        }

                        Interlocked.Decrement(ref numOfFaceTask);
                    }
                };
                Task task = new Task(myaction);
                task.Start();

                await task;

                //// Làm gì đó sau khi chạy Task ở đây
                //Console.WriteLine("Async2: Làm gì đó sau khi task kết thúc");

                // Không cần trả về vì gốc đồng bộ trả về void, đồng bộ sẽ trả về Task
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", NDKM error: " + ex.ToString());
            }
        }

        private void LuuAnhTCVeHinhKM(Bitmap bmp, string pathAnhVeHinh, List<KetQuaObjectAI> listKQKhuonMats)
        {
            try
            {
                if (!File.Exists(pathAnhVeHinh))
                {
                    Font arialFont = new Font("Arial", 20);
                    Pen penRed = new Pen(Color.Red, 2);
                    Pen penYellor = new Pen(Color.Yellow, 2);


                    List<Rectangle> listRecVe = new List<Rectangle>();
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        if (listKQKhuonMats.Count > 0)
                        {
                            for (int i = 0; i < listKQKhuonMats.Count; i++)
                            {
                                Rectangle rec = new Rectangle(listKQKhuonMats[i].RecBienSo.X, listKQKhuonMats[i].RecBienSo.Y, listKQKhuonMats[i].RecBienSo.Width, listKQKhuonMats[i].RecBienSo.Height);
                                //g.DrawRectangle(penYellor, rec);

                                listRecVe.Add(rec);
                                //string doituong_ = "KM" + listKQKhuonMats[i].TenDoiTuong;
                                string doituong_ = listKQKhuonMats[i].TenDoiTuong;


                                if (doituong_ != "")
                                    g.DrawString(doituong_, arialFont, Brushes.Yellow, rec.X, rec.Y - 30);


                            }

                            if (listRecVe.Count > 0)
                            {
                                Rectangle[] recs = listRecVe.ToArray();
                                g.DrawRectangles(penYellor, recs);
                            }

                        }
                    }
                    MainForm.configs.SaveImage(bmp, pathAnhVeHinh);

                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", VeKhuonMatLenAnh" + ex.ToString());
            }
        }

        private void NhanDangEmotionKT_Kinh(string tenBang, Int64 idEvent, int modeXuLy, string fileAnhKM, KetQuaObjectAI kqKhuonMat)
        {
            try
            {
                string CamXuc = "";
                string KhauTrang = "";
                string DeoKinh = "";
                string RauRia = "";
                
                if (File.Exists(fileAnhKM))
                {
                    string diaChiAPI = "http://" + MainForm.configs.apiFaceEmotionIP + ":" + MainForm.configs.apiFaceEmotionPort.ToString();
                    var client = new RestSharp.RestClient(diaChiAPI);
                    client.Timeout = 5000;

                    var request = new RestSharp.RestRequest
                    {
                        Resource = "/FaceEmotionAI" + apiIndex.ToString(),
                        Method = RestSharp.Method.POST
                    };

                    ThongTinRequestFaceEmotion ttRequet = new ThongTinRequestFaceEmotion();
                    ttRequet.fileanh = fileAnhKM;
                    ttRequet.modexuly = modeXuLy;
                    request.AddJsonBody(ttRequet);

                    var responseEmotion = client.Execute(request);

                    if (responseEmotion.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        if (responseEmotion.Content != "" && responseEmotion.Content.Length > 3)
                        {
                            TraLoiFull_AI_FaceEmotion traLoiFull_AI = JsonConvert.DeserializeObject<TraLoiFull_AI_FaceEmotion>(responseEmotion.Content);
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
                                    //NhanDangKhuonMatComplete2(listKQKhuonMats);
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
                    MainForm.configs.Try(() => { MainForm.configs.Repo.Events.Update(tenBang, idEvent, colsUpdate); return true; });
                    LogInfo_Debug("update " + tenBang + " id=" + idEvent + " " + ketqua);
                }
            }
            catch (Exception ex)
            {
                LogError("CAM :" + currentCamera.ID + "-" + currentCamera.Name + ", NhanDangEmotionKT_Kinh error: " + ex.ToString());
            }
        }
        #endregion
    }
}
