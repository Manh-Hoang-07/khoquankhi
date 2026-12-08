using System;
using System.Threading;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using AForge.Vision.Motion;
using Nest;
using Newtonsoft.Json;
using Pg;
using Serilog;
using SilverSea.IODevice;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using STM_AnNinh.Data.Repository;

namespace STM_AnNinh.Core
{
    public partial class Configuration
    {
        #region app setting
        // Đọc setting.config (RememberLogin + bản dự phòng) rồi đọc cấu hình của máy xử lý từ CSDL (ưu tiên CSDL)
        public void LoadAppSettingFile()
        {
            DocFileCauHinh();
            NapCauHinhMay();
        }

        void DocFileCauHinh()
        {
            // check file existance
            if (File.Exists(appSettingFile))
            {
                FileStream fs = null;
                XmlTextReader xmlIn = null;

                try
                {
                    // open file
                    fs = new FileStream(appSettingFile, FileMode.Open);
                    // create XML reader
                    xmlIn = new XmlTextReader(fs);

                    xmlIn.WhitespaceHandling = WhitespaceHandling.None;
                    xmlIn.MoveToContent();

                    // check for main node
                    if (xmlIn.Name != "configuration")
                    {
                        logger.Error("Can not find configuration node");
                        throw new ApplicationException("");
                    }

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();


                    // check for view setting node
                    if (xmlIn.Name != "ViewSetting")
                        throw new ApplicationException("View setting node not found.");

                    #region ViewSetting

                    // read setting
                    isLockMaxMinProgram = Convert.ToBoolean(xmlIn.GetAttribute("isLockMaxMinProgram"));
                    isKhoiDongLaiPMLuc0Gio = Convert.ToBoolean(xmlIn.GetAttribute("isKhoiDongLaiPMLuc0Gio"));
                    isLockMaxMinProgram = true;
                    isKhoiDongLaiPMLuc0Gio = true;

                    timerNDKM = Convert.ToInt32(xmlIn.GetAttribute("timerNDKM"));
                    if (timerNDKM == 0)
                        timerNDKM = 500;



                    // Tuy chon canh bao
                    hienThiPopup = Convert.ToBoolean(xmlIn.GetAttribute("hienThiPopup"));
                    phatAmThanh = Convert.ToBoolean(xmlIn.GetAttribute("phatAmThanh"));
                    isCanhBaoFormat = Convert.ToBoolean(xmlIn.GetAttribute("isCanhBaoFormat"));

                    CheDoXoaDuLieu = Convert.ToInt16(xmlIn.GetAttribute("CheDoXoaDuLieu"));
                    soNgayTuDongXoaDuLieu = Convert.ToInt16(xmlIn.GetAttribute("soNgayTuDongXoaDuLieu"));
                    if (soNgayTuDongXoaDuLieu < 6)
                        soNgayTuDongXoaDuLieu = 6;
                    dungLuongXoaTran = Convert.ToInt16(xmlIn.GetAttribute("dungLuongXoaTran"));
                    isNhanDangNhieuKM = Convert.ToBoolean(xmlIn.GetAttribute("isNhanDangNhieuKM"));
                    thoiGianGiuMoCua = Convert.ToInt32(xmlIn.GetAttribute("thoiGianGiuMoCua"));
                    soKMXuLyHienThi = Convert.ToInt32(xmlIn.GetAttribute("soKMXuLyHienThi"));
                    soKMCanhBaoHienThi = Convert.ToInt32(xmlIn.GetAttribute("soKMCanhBaoHienThi"));
                    congServiceKhauTrang = Convert.ToInt32(xmlIn.GetAttribute("congServiceKhauTrang"));

                    apiFaceIP = xmlIn.GetAttribute("apiFaceIP");
                    apiFacePort = Convert.ToInt32(xmlIn.GetAttribute("apiFacePort"));
                    apiFaceKey = xmlIn.GetAttribute("apiFaceKey");
                    apiFacePath = xmlIn.GetAttribute("apiFacePath");

                    apiFaceEmotionIP = xmlIn.GetAttribute("apiFaceEmotionIP");
                    apiFaceEmotionPort = Convert.ToInt32(xmlIn.GetAttribute("apiFaceEmotionPort"));
                    apiFaceEmotionKey = xmlIn.GetAttribute("apiFaceEmotionKey");
                    apiFaceEmotionPath = xmlIn.GetAttribute("apiFaceEmotionPath");

                    apiHeadIP = xmlIn.GetAttribute("apiHeadIP");
                    apiHeadPort = Convert.ToInt32(xmlIn.GetAttribute("apiHeadPort"));
                    apiHeadKey = xmlIn.GetAttribute("apiHeadKey");
                    apiHeadPath = xmlIn.GetAttribute("apiHeadPath");

                    apiVuKhiIP = xmlIn.GetAttribute("apiVuKhiIP");
                    apiVuKhiPort = Convert.ToInt32(xmlIn.GetAttribute("apiVuKhiPort"));
                    apiVuKhiKey = xmlIn.GetAttribute("apiVuKhiKey");
                    apiVuKhiPath = xmlIn.GetAttribute("apiVuKhiPath");

                    apiDanhNhauIP = xmlIn.GetAttribute("apiDanhNhauIP");
                    apiDanhNhauPort = Convert.ToInt32(xmlIn.GetAttribute("apiDanhNhauPort"));
                    apiDanhNhauKey = xmlIn.GetAttribute("apiDanhNhauKey");
                    apiDanhNhauPath = xmlIn.GetAttribute("apiDanhNhauPath");

                    apiPoseIP = xmlIn.GetAttribute("apiPoseIP");
                    apiPosePort = Convert.ToInt32(xmlIn.GetAttribute("apiPosePort"));
                    apiPoseKey = xmlIn.GetAttribute("apiPoseKey");
                    apiPosePath = xmlIn.GetAttribute("apiPosePath");

                    apiBienSoIP = xmlIn.GetAttribute("apiBienSoIP");
                    apiBienSoPort = Convert.ToInt32(xmlIn.GetAttribute("apiBienSoPort"));
                    apiBienSoKey = xmlIn.GetAttribute("apiBienSoKey");
                    apiBienSoPath = xmlIn.GetAttribute("apiBienSoPath");

                    ipMayTinh = xmlIn.GetAttribute("ipMayTinh");
                    isSuDungTimerChinhXac = Convert.ToBoolean(xmlIn.GetAttribute("isSuDungTimerChinhXac"));
                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    #endregion

                    // check for remember login node
                    if (xmlIn.Name != "RememberLogin")
                        throw new ApplicationException("");

                    // read setting
                    rememberLogin = Convert.ToBoolean(xmlIn.GetAttribute("rememberLogin"));
                    login = xmlIn.GetAttribute("login");
                    password = LocalSecret.Unprotect(xmlIn.GetAttribute("passwordProtected"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for remember login node
                    if (xmlIn.Name != "LayoutHienThi")
                        throw new ApplicationException("");
                    // read setting
                    rongPanelCamera = Convert.ToDouble(xmlIn.GetAttribute("rongPanelCamera"));             
                    caoPanelDoiTuong = Convert.ToDouble(xmlIn.GetAttribute("caoPanelDoiTuong"));
                    rongPanelKhuonMat = Convert.ToDouble(xmlIn.GetAttribute("rongPanelKhuonMat"));
                    rongPanelBienSo = Convert.ToDouble(xmlIn.GetAttribute("rongPanelBienSo"));
                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                }
                // catch any exceptions
                catch (Exception ex)
                {
                    // trước đây khởi động lại phần mềm (lặp mãi nếu file hỏng); nay cấu hình máy lấy từ CSDL
                    logger.Error("Đọc " + appSettingFile + " lỗi: " + ex.Message);
                }
                finally
                {
                    if (xmlIn != null)
                        xmlIn.Close();
                    if (fs != null)
                        fs.Close();
                }
            }
            else
            {
                logger.Warning("Không có " + appSettingFile + ", tạo mới (cấu hình máy lấy từ CSDL).");
                GhiFileCauHinh();
            }
        }

        // Ghi setting.config và cấu hình / bố cục của máy xử lý lên CSDL
        public void SaveAppSettingFile()
        {
            GhiFileCauHinh();
            LuuCauHinhMay();
        }

        void GhiFileCauHinh()
        {
            try
            {
                // open file
                FileStream fs = new FileStream(appSettingFile, FileMode.Create);
                // create XML writer
                XmlTextWriter xmlOut = new XmlTextWriter(fs, Encoding.UTF8);

                // use indenting for readability
                xmlOut.Formatting = System.Xml.Formatting.Indented;

                // start document
                xmlOut.WriteStartDocument();

                // main node
                xmlOut.WriteStartElement("configuration");

                // view setting node
                xmlOut.WriteStartElement("ViewSetting");

                xmlOut.WriteAttributeString("isLockMaxMinProgram", isLockMaxMinProgram.ToString());
                xmlOut.WriteAttributeString("isKhoiDongLaiPMLuc0Gio", isKhoiDongLaiPMLuc0Gio.ToString());
                xmlOut.WriteAttributeString("timerNDKM", timerNDKM.ToString());

                // Tuy chon canh bao
                xmlOut.WriteAttributeString("hienThiPopup", hienThiPopup.ToString());
                xmlOut.WriteAttributeString("phatAmThanh", phatAmThanh.ToString());
                xmlOut.WriteAttributeString("isCanhBaoFormat", isCanhBaoFormat.ToString());

                xmlOut.WriteAttributeString("CheDoXoaDuLieu", CheDoXoaDuLieu.ToString());
                xmlOut.WriteAttributeString("soNgayTuDongXoaDuLieu", soNgayTuDongXoaDuLieu.ToString());
                xmlOut.WriteAttributeString("dungLuongXoaTran", dungLuongXoaTran.ToString());
                xmlOut.WriteAttributeString("isNhanDangNhieuKM", isNhanDangNhieuKM.ToString());
                xmlOut.WriteAttributeString("thoiGianGiuMoCua", thoiGianGiuMoCua.ToString());
                xmlOut.WriteAttributeString("soKMXuLyHienThi", soKMXuLyHienThi.ToString());
                xmlOut.WriteAttributeString("soKMCanhBaoHienThi", soKMCanhBaoHienThi.ToString());
                xmlOut.WriteAttributeString("congServiceKhauTrang", congServiceKhauTrang.ToString());

                xmlOut.WriteAttributeString("apiFaceIP", apiFaceIP);
                xmlOut.WriteAttributeString("apiFacePort", apiFacePort.ToString());
                xmlOut.WriteAttributeString("apiFaceKey", apiFaceKey);
                xmlOut.WriteAttributeString("apiFacePath", apiFacePath);

                xmlOut.WriteAttributeString("apiFaceEmotionIP", apiFaceEmotionIP);
                xmlOut.WriteAttributeString("apiFaceEmotionPort", apiFaceEmotionPort.ToString());
                xmlOut.WriteAttributeString("apiFaceEmotionKey", apiFaceEmotionKey);
                xmlOut.WriteAttributeString("apiFaceEmotionPath", apiFaceEmotionPath);

                xmlOut.WriteAttributeString("apiHeadIP", apiHeadIP);
                xmlOut.WriteAttributeString("apiHeadPort", apiHeadPort.ToString());
                xmlOut.WriteAttributeString("apiHeadKey", apiHeadKey);
                xmlOut.WriteAttributeString("apiHeadPath", apiHeadPath);

                xmlOut.WriteAttributeString("apiVuKhiIP", apiVuKhiIP);
                xmlOut.WriteAttributeString("apiVuKhiPort", apiVuKhiPort.ToString());
                xmlOut.WriteAttributeString("apiVuKhiKey", apiVuKhiKey);
                xmlOut.WriteAttributeString("apiVuKhiPath", apiVuKhiPath);

                xmlOut.WriteAttributeString("apiDanhNhauIP", apiDanhNhauIP);
                xmlOut.WriteAttributeString("apiDanhNhauPort", apiDanhNhauPort.ToString());
                xmlOut.WriteAttributeString("apiDanhNhauKey", apiDanhNhauKey);
                xmlOut.WriteAttributeString("apiDanhNhauPath", apiDanhNhauPath);

                xmlOut.WriteAttributeString("apiPoseIP", apiPoseIP);
                xmlOut.WriteAttributeString("apiPosePort", apiPosePort.ToString());
                xmlOut.WriteAttributeString("apiPoseKey", apiPoseKey);
                xmlOut.WriteAttributeString("apiPosePath", apiPosePath);

                xmlOut.WriteAttributeString("apiBienSoIP", apiBienSoIP);
                xmlOut.WriteAttributeString("apiBienSoPort", apiBienSoPort.ToString());
                xmlOut.WriteAttributeString("apiBienSoKey", apiBienSoKey);
                xmlOut.WriteAttributeString("apiBienSoPath", apiBienSoPath);

                xmlOut.WriteAttributeString("ipMayTinh", ipMayTinh);
                xmlOut.WriteAttributeString("isSuDungTimerChinhXac", isSuDungTimerChinhXac.ToString());

                xmlOut.WriteEndElement();

                // remember login node
                xmlOut.WriteStartElement("RememberLogin");
                xmlOut.WriteAttributeString("rememberLogin", rememberLogin.ToString());
                xmlOut.WriteAttributeString("login", login);
                xmlOut.WriteAttributeString("passwordProtected", rememberLogin ? LocalSecret.Protect(password) : "");
                xmlOut.WriteEndElement();

                xmlOut.WriteStartElement("LayoutHienThi");
                xmlOut.WriteAttributeString("rongPanelCamera", rongPanelCamera.ToString());                
                xmlOut.WriteAttributeString("caoPanelDoiTuong", caoPanelDoiTuong.ToString());
                xmlOut.WriteAttributeString("rongPanelKhuonMat", rongPanelKhuonMat.ToString());
                xmlOut.WriteAttributeString("rongPanelBienSo", rongPanelBienSo.ToString());

                xmlOut.WriteEndElement();

                xmlOut.WriteEndElement();

                // close file
                xmlOut.Close();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                logger.Error(ex.ToString());
            }
        }
        #endregion
    }
}
