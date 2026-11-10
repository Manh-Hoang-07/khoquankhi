using Grapevine.Interfaces.Server;
using Grapevine.Server;
using Grapevine.Server.Attributes;
using Grapevine.Shared;
using Newtonsoft.Json;
using SilverSea.Registration;
using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM_AnNinh
{
    [RestResource]
    public class RESTServer
    {
        [RestRoute(PathInfo = "/api/layCauHinhCam")]
        public IHttpContext LayCauHinhCam(IHttpContext context)
        {
            try
            {
                Configuration.logger.Information("layCauHinhCam");
                string noidung = File.ReadAllText("configFile\\lane.config", Encoding.UTF8);
                //List <Camera> listCams = MainForm.configs.cameras.ToList();
                //string listCamera = JsonConvert.SerializeObject(listCams, Formatting.Indented);
                //MessageBox.Show(abc);
                context.Response.SendResponse(noidung, Encoding.UTF8);
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/luuCauHinhCam")]
        public IHttpContext LuuCauHinhCam(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {

                    //List<Camera> listCams = JsonConvert.DeserializeObject<List<Camera>>(context.Request.Payload);
                    //MessageBox.Show(listCams.Count.ToString());
                    //MainForm.configs.SaveCameraConfigFile(listCams.Count());
                    string noidung = context.Request.Payload;
                    File.WriteAllText("configFile\\lane.config", noidung);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }

        #region video0-20
        [RestRoute(PathInfo = "/api/video0")]
        public IHttpContext Video0(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/video1")]
        public IHttpContext Video1(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }

        [RestRoute(PathInfo = "/api/video2")]
        public IHttpContext Video2(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }

        [RestRoute(PathInfo = "/api/video3")]
        public IHttpContext Video3(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }

        [RestRoute(PathInfo = "/api/video4")]
        public IHttpContext Video4(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }

        [RestRoute(PathInfo = "/api/video5")]
        public IHttpContext Video5(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }

        [RestRoute(PathInfo = "/api/video6")]
        public IHttpContext Video6(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }

        [RestRoute(PathInfo = "/api/video7")]
        public IHttpContext Video7(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }

        [RestRoute(PathInfo = "/api/video8")]
        public IHttpContext Video8(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }

        [RestRoute(PathInfo = "/api/video9")]
        public IHttpContext Video9(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }

        [RestRoute(PathInfo = "/api/video10")]
        public IHttpContext Video10(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }

        [RestRoute(PathInfo = "/api/video11")]
        public IHttpContext Video11(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }

        [RestRoute(PathInfo = "/api/video12")]
        public IHttpContext Video12(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/video13")]
        public IHttpContext Video13(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/video14")]
        public IHttpContext Video14(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/video15")]
        public IHttpContext Video15(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/video16")]
        public IHttpContext Video16(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/video17")]
        public IHttpContext Video17(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/video18")]
        public IHttpContext Video18(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/video19")]
        public IHttpContext Video19(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/video20")]
        public IHttpContext Video20(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyVideoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        #endregion

        private void XuLyFileAnhGuiVe(DayDuLieuVeTrungTam request)
        {
            try
            {
                //luu file
                byte[] vehicleImagebytes = Convert.FromBase64String(request.vehicleImage);
                using (MemoryStream ms = new MemoryStream(vehicleImagebytes))
                {
                    Bitmap bmp = (Bitmap)Image.FromStream(ms);
                    //bmp.Save("c://a.jpg");
                    if (bmp != null)
                    {
                        // get vehicle & owner image
                        bmp.Save(request.vehicleImagePath, ImageFormat.Jpeg);
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        private void XuLyVideoGuiVe(DayDuLieuVeTrungTam request)
        {
            try
            {
                //Configuration.logger.Information(request.recordPath);
                //Stopwatch st = new Stopwatch();
                //st.Start();
                //luu file
                if (request.fileVideo != "")
                {
                    byte[] fileVideobytes = Convert.FromBase64String(request.fileVideo);
                    File.WriteAllBytes(request.recordPath, fileVideobytes);
                }
                //st.Stop();
                //Configuration.logger.Information(st.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void CapNhatDuLieuGuiVe(DayDuLieuVeTrungTam request)
        {
            try
            {
                string commandMaHoa = request.commandMaHoa;
                if (commandMaHoa != "")
                {
                    //giai ma

                    string commandSQL = CryptorEngine.Decrypt(request.commandMaHoa, true);                    
                    List<string> listCommd = JsonConvert.DeserializeObject<List<string>>(commandSQL);
                    for (int i = 0; i < listCommd.Count; i++)
                    {
                        Configuration.logger.Information(listCommd[i]);
                        string commandUpdate = listCommd[i];
                        if (commandUpdate.Contains("andPlateNumber"))
                            commandUpdate = commandUpdate.Replace("andPlateNumber", "and PlateNumber");
                        if (commandUpdate.Contains("  and"))
                            commandUpdate = commandUpdate.Replace("  and", " and");
                        MainForm.configs.ExecuteCommand(commandUpdate);
                    }

                }               
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        #region Biển số 1-16
        [RestRoute(PathInfo = "/api/bienSo1")]
        public IHttpContext BienSo1(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/bienSo2")]
        public IHttpContext BienSo2(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/bienSo3")]
        public IHttpContext BienSo3(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/bienSo4")]
        public IHttpContext BienSo4(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/bienSo5")]
        public IHttpContext BienSo5(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/bienSo6")]
        public IHttpContext BienSo6(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/bienSo7")]
        public IHttpContext BienSo7(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/bienSo8")]
        public IHttpContext BienSo8(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/bienSo9")]
        public IHttpContext BienSo9(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/bienSo10")]
        public IHttpContext BienSo10(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }

        [RestRoute(PathInfo = "/api/bienSo11")]
        public IHttpContext BienSo11(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/bienSo12")]
        public IHttpContext BienSo12(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/bienSo13")]
        public IHttpContext BienSo13(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/bienSo14")]
        public IHttpContext BienSo14(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/bienSo15")]
        public IHttpContext BienSo15(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        [RestRoute(PathInfo = "/api/bienSo16")]
        public IHttpContext BienSo16(IHttpContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    XuLyDuLieuBienSoGuiVe(request);
                }
                context.Response.SendResponse("ok");
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }
        #endregion

        private void XuLyDuLieuBienSoGuiVe(DayDuLieuVeTrungTam request)
        {
            try
            {     
                //Configuration.logger.Information("Path: " + request.vehicleImagePath);
                //luu file
                byte[] vehicleImagebytes = Convert.FromBase64String(request.vehicleImage);
                using (MemoryStream ms = new MemoryStream(vehicleImagebytes))
                {
                    Bitmap bmp = (Bitmap)Image.FromStream(ms);
                    //bmp.Save("c://a.jpg");
                    if (bmp != null)
                    {
                        // get vehicle & owner image
                        bmp.Save(request.vehicleImagePath, ImageFormat.Jpeg);
                    }
                }

                byte[] plateImagebytes = Convert.FromBase64String(request.plateImage);
                using (MemoryStream ms = new MemoryStream(plateImagebytes))
                {
                    Bitmap bmp = (Bitmap)Image.FromStream(ms);
                    //bmp.Save("c://a.jpg");
                    if (bmp != null)
                    {
                        // get vehicle & owner image
                        bmp.Save(request.vehicleImagePath + ".jpg", ImageFormat.Jpeg);
                    }
                }

                byte[] panoramaImagebytes = Convert.FromBase64String(request.panoramaImage);
                using (MemoryStream ms = new MemoryStream(panoramaImagebytes))
                {
                    Bitmap bmp = (Bitmap)Image.FromStream(ms);
                    //bmp.Save("c://a.jpg");
                    if (bmp != null)
                    {
                        // get vehicle & owner image
                        bmp.Save(request.vehicleImagePath + "TC.jpg", ImageFormat.Jpeg);
                    }
                }

                string commandMaHoa = request.commandMaHoa;
                if (commandMaHoa != "")
                {
                    //giai ma

                    string commandSQL = CryptorEngine.Decrypt(request.commandMaHoa, true).Replace("tblEvent", request.tenBangTrungTam);
                    //Configuration.logger.Information(commandSQL);
                    //luu vao sql
                    MainForm.configs.ExecuteCommand(commandSQL);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        [RestRoute(PathInfo = "/api/kTThoiGianUpdate")]
        public IHttpContext KTThoiGianUpdate(IHttpContext context)
        {
            try
            {
                string traloi = "";
                if (!string.IsNullOrEmpty(context.Request.Payload))
                {
                    //DayDuLieuVeTrungTam request = JsonConvert.DeserializeObject<DayDuLieuVeTrungTam>(context.Request.Payload);
                    //XuLyDuLieuBienSoGuiVe(request);
                    string commandSQL = "select ThoiGianCoUpdate from tblOption where ID = 0";
                    //luu vao sql
                    object ob = MainForm.configs.GetValue(commandSQL);
                    if(ob != null && ob.ToString() != "")
                    {
                        traloi = Convert.ToDateTime(ob.ToString()).ToString("dd/MM/yyyy HH:mm:ss");
                    }    
                }
                context.Response.SendResponse(traloi);
                return context;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                context.Response.SendResponse("co loi");
                return (context);
            }
        }


        //trả về kết quả trong các trường hợp không có câu lệnh
        [RestRoute]
        public IHttpContext HelloWorld(IHttpContext context)
        {
            //MessageBox.Show(context.Request.RemoteEndPoint.Address.ToString());
            context.Response.ContentType = ContentType.JSON;
            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.SendResponse("Xin chào, đây là RestServer Biển Bạc");
            return context;
        }
    }

    public class DayDuLieuVeTrungTam
    {
        // constructor
        public DayDuLieuVeTrungTam()
        {
            commandMaHoa = "";
            vehicleImagePath = "";
            //panoramaImagePath = "";
            recordPath = "";
            vehicleImage = "";
            panoramaImage = "";
            plateImage = "";
            thumbnail1 = "";
            thumbnail2 = "";
            thumbnail3 = "";
            idEvent = -1;
            fileVideo = "";
            tenBangTrungTam = "";

            vehicleImagePathGoc = "";           
            vehicleImageGoc = "";
        }
        public string commandMaHoa { get; set; }
        public string vehicleImagePath { get; set; }
        //public string panoramaImagePath { get; set; }
        public string recordPath { get; set; }
        public string vehicleImage { get; set; }
        public string panoramaImage { get; set; }
        public string plateImage { get; set; }
        public string thumbnail1 { get; set; }
        public string thumbnail2 { get; set; }
        public string thumbnail3 { get; set; }

        public Int64 idEvent { get; set; }
        public string fileVideo { get; set; }
        public string tenBangTrungTam { get; set; }

        public string vehicleImagePathGoc { get; set; }
        public string vehicleImageGoc { get; set; }
    }


}
