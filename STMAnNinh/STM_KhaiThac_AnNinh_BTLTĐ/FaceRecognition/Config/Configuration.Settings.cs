
using Newtonsoft.Json;
using Pg;
using System.ServiceProcess;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using SilverSea.AccessControl;
using System.Drawing.Drawing2D;
using System.Security.Cryptography;
using Serilog;
using Nest;
using System.Collections;
using Renci.SshNet;
using System.Security.Policy;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using RestSharp;
using STM_KhaiThac_AnNinh.ObjectClass;

namespace STM_KhaiThac_AnNinh
{
    /// <summary>Cấu hình camera và file cài đặt ứng dụng (setting.config).</summary>
    public partial class Configuration
    {
        #region Camera config
        // Load lane config file
        public void LoadCameraConfigFile()
        {
            // check file existance
            if (File.Exists(laneConfigFile))
            {
                FileStream fs = null;
                XmlTextReader xmlIn = null;

                try
                {
                    // open file
                    fs = new FileStream(laneConfigFile, FileMode.Open);
                    // create XML reader
                    xmlIn = new XmlTextReader(fs);

                    xmlIn.WhitespaceHandling = WhitespaceHandling.None;
                    xmlIn.MoveToContent();

                    // check for main node
                    if (xmlIn.Name != "configuration")
                    {
                        logger.Error("Can not find configuration node");
                        throw new ApplicationException("Can not find configuration node");
                    }

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();

                    // check for LaneSetting node
                    if (xmlIn.Name != "CameraSetting")
                        throw new ApplicationException("can't find CameraSetting node in config file.");

                    // read lane display
                    idMayTinh = Convert.ToInt32(xmlIn.GetAttribute("idMayTinh"));

                    // move to next node
                    xmlIn.Read();
                    if (xmlIn.NodeType == XmlNodeType.EndElement)
                        xmlIn.Read();


                    // 8 camera có cùng cấu trúc node camera1..camera8
                    for (int i = 0; i < cameras.Length; i++)
                    {
                        if (xmlIn.Name != "camera" + (i + 1))
                            throw new ApplicationException("can't find camera" + (i + 1) + " node in config file.");

                        cameras[i].ID = Convert.ToInt32(xmlIn.GetAttribute("id"));
                        cameras[i].Name = xmlIn.GetAttribute("name");
                        cameras[i].VideoSource = xmlIn.GetAttribute("videoSource");
                        cameras[i].Chanel = Convert.ToInt32(xmlIn.GetAttribute("chanel"));
                        cameras[i].StreamIndex = Convert.ToInt32(xmlIn.GetAttribute("streamIndex"));
                        cameras[i].Login = xmlIn.GetAttribute("login");
                        cameras[i].Password = xmlIn.GetAttribute("password");
                        cameras[i].CameraType = CameraTypes.GetType(xmlIn.GetAttribute("cameraType"));
                        cameras[i].StreamType = StreamTypes.GetType(xmlIn.GetAttribute("streamType"));
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("protocolType")))
                            cameras[i].ProtocolType = ProtocolTypes.GetType(xmlIn.GetAttribute("protocolType"));
                        cameras[i].Resolution = xmlIn.GetAttribute("resolution");
                        cameras[i].Quality = xmlIn.GetAttribute("quality");
                        cameras[i].FrameRate = Convert.ToInt32(xmlIn.GetAttribute("frameRate"));

                        cameras[i].EnableDualStream = Convert.ToBoolean(xmlIn.GetAttribute("enableDualStream"));
                        cameras[i].StreamType2 = StreamTypes.GetType(xmlIn.GetAttribute("streamType2"));

                        cameras[i].FlipX = Convert.ToBoolean(xmlIn.GetAttribute("flipX"));
                        cameras[i].FlipY = Convert.ToBoolean(xmlIn.GetAttribute("flipY"));
                        cameras[i].Rotare90 = Convert.ToBoolean(xmlIn.GetAttribute("rotare90"));
                        cameras[i].TextOverlay = xmlIn.GetAttribute("textOverlay");
                        cameras[i].TextOverlayColor = System.Drawing.Color.FromName(xmlIn.GetAttribute("textOverlayColor"));
                        cameras[i].TextOverlayLocation = (TextOverlayLocation)int.Parse(xmlIn.GetAttribute("textOverlayLocation"));
                        cameras[i].TextOverlaySize = int.Parse(xmlIn.GetAttribute("textOverlaySize"));

                        cameras[i].DisplayRate = Convert.ToInt32(xmlIn.GetAttribute("displayRate"));

                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("motionRegions")))
                            cameras[i].MotionRegions = xmlIn.GetAttribute("motionRegions");
                        if (!string.IsNullOrEmpty(xmlIn.GetAttribute("displayMotionRegion")))
                            cameras[i].DisplayMotionRegion = Convert.ToBoolean(xmlIn.GetAttribute("displayMotionRegion"));

                        cameras[i].UsingDeinterlaceFilter = Convert.ToBoolean(xmlIn.GetAttribute("usingDeinterlaceFilter"));
                        cameras[i].DeinterlaceFilterName = xmlIn.GetAttribute("deinterlaceFilterName");
                        cameras[i].UsingPlugins = Convert.ToInt32(xmlIn.GetAttribute("usingPlugins"));
                        cameras[i].Description = xmlIn.GetAttribute("description");

                        // move to next node
                        xmlIn.Read();
                        if (xmlIn.NodeType == XmlNodeType.EndElement)
                            xmlIn.Read();
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex.ToString());
                    Application.Restart();
                }
                finally
                {
                    if (xmlIn != null)
                        xmlIn.Close();
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy file cấu hình hệ thống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error("The config file can not found.");
                //Creat Lane Config
                SaveCameraConfigFile();
            }
        }

        // save lane config file
        public void SaveCameraConfigFile()
        {









































































        }
        #endregion

        #region app setting
        // Load app setting file
        public void LoadAppSettingFile()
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
                    timerNDKM = Convert.ToInt32(xmlIn.GetAttribute("timerNDKM"));
                    if (timerNDKM == 0)
                        timerNDKM = 300;
                    string jsonString = xmlIn.GetAttribute("jsonLuaChonCamera");

                    if (jsonString != "")
                        jsonLuaChonCamera = JsonConvert.DeserializeObject<JsonLuaChonCamera>(jsonString);
                    else
                        jsonLuaChonCamera = new JsonLuaChonCamera();

                    jsonString = xmlIn.GetAttribute("jsonLuaChonIODevice");
                    if (jsonString != "")
                        jsonLuaChonIODevice = JsonConvert.DeserializeObject<JsonLuaChonIODevice>(jsonString);
                    else
                        jsonLuaChonIODevice = new JsonLuaChonIODevice();

                    isIO = Convert.ToBoolean(xmlIn.GetAttribute("isIO"));
                    isSMS = Convert.ToBoolean(xmlIn.GetAttribute("isSMS"));
                    isEmail = Convert.ToBoolean(xmlIn.GetAttribute("isEmail"));

                    CheDoXoaDuLieu = Convert.ToInt16(xmlIn.GetAttribute("CheDoXoaDuLieu"));
                    soNgayTuDongXoaDuLieu = Convert.ToInt16(xmlIn.GetAttribute("soNgayTuDongXoaDuLieu"));
                    if (soNgayTuDongXoaDuLieu < 6)
                        soNgayTuDongXoaDuLieu = 6;
                    dungLuongXoaTran = Convert.ToInt16(xmlIn.GetAttribute("dungLuongXoaTran"));
                    isNhanDangNhieuKM = Convert.ToBoolean(xmlIn.GetAttribute("isNhanDangNhieuKM"));
                    thoiGianGiuMoCua = Convert.ToInt32(xmlIn.GetAttribute("thoiGianGiuMoCua"));
                    apiFaceIP = xmlIn.GetAttribute("apiFaceIP");
                    apiFacePort = Convert.ToInt32(xmlIn.GetAttribute("apiFacePort"));
                    apiFaceKey = xmlIn.GetAttribute("apiFaceKey");
                    vlcLink = xmlIn.GetAttribute("vlcLink");
                    isMayNoiBoCATP = Convert.ToBoolean(xmlIn.GetAttribute("isMayNoiBoCATP"));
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

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while reading config file: " + ex.ToString());
                    logger.Error(ex.ToString());
                }
                finally
                {
                    if (xmlIn != null)
                        xmlIn.Close();
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy file cấu hình hệ thống!!!.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                logger.Error("The config file can not found.");
                SaveAppSettingFile();
            }
        }

        // save app setting file
        public void SaveAppSettingFile()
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

                xmlOut.WriteAttributeString("isIO", isIO.ToString());
                xmlOut.WriteAttributeString("isSMS", isSMS.ToString());
                xmlOut.WriteAttributeString("isEmail", isEmail.ToString());

                xmlOut.WriteAttributeString("isLockMaxMinProgram", isLockMaxMinProgram.ToString());
                xmlOut.WriteAttributeString("isKhoiDongLaiPMLuc0Gio", isKhoiDongLaiPMLuc0Gio.ToString());
                xmlOut.WriteAttributeString("timerNDKM", timerNDKM.ToString());
                xmlOut.WriteAttributeString("jsonLuaChonCamera", JsonConvert.SerializeObject(jsonLuaChonCamera, Newtonsoft.Json.Formatting.Indented));
                xmlOut.WriteAttributeString("jsonLuaChonIODevice", JsonConvert.SerializeObject(jsonLuaChonIODevice, Newtonsoft.Json.Formatting.Indented));
                xmlOut.WriteAttributeString("CheDoXoaDuLieu", CheDoXoaDuLieu.ToString());
                xmlOut.WriteAttributeString("soNgayTuDongXoaDuLieu", soNgayTuDongXoaDuLieu.ToString());
                xmlOut.WriteAttributeString("dungLuongXoaTran", dungLuongXoaTran.ToString());
                xmlOut.WriteAttributeString("isNhanDangNhieuKM", isNhanDangNhieuKM.ToString());
                xmlOut.WriteAttributeString("thoiGianGiuMoCua", thoiGianGiuMoCua.ToString());
                xmlOut.WriteAttributeString("apiFaceIP", apiFaceIP);
                xmlOut.WriteAttributeString("apiFacePort", apiFacePort.ToString());
                xmlOut.WriteAttributeString("apiFaceKey", apiFaceKey);
                xmlOut.WriteAttributeString("vlcLink", vlcLink);
                xmlOut.WriteAttributeString("isMayNoiBoCATP", isMayNoiBoCATP.ToString());
                xmlOut.WriteEndElement();

                // remember login node
                xmlOut.WriteStartElement("RememberLogin");
                xmlOut.WriteAttributeString("rememberLogin", rememberLogin.ToString());
                xmlOut.WriteAttributeString("login", login);
                xmlOut.WriteAttributeString("passwordProtected", rememberLogin ? LocalSecret.Protect(password) : "");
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
