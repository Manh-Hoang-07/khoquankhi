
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
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.AI;
using RestSharp;

namespace STM_KhaiThac_AnNinh.Core
{
    /// <summary>Mã hóa khóa API/Elasticsearch, video View100, MQTT.</summary>
    public partial class Configuration
    {
        #region mã hóa khóa API / Elasticsearch (AES-CBC, cùng khóa với phía Node)
        public string Encrypt(string toEncrypt)
        {
            try
            {
                string keyString = "toiyeubienbac0000000000000000000"; //replace with your key
                string ivString = "toiyeubienbac000"; //replace with your iv

                byte[] key = Encoding.ASCII.GetBytes(keyString);
                byte[] iv = Encoding.ASCII.GetBytes(ivString);



                using (var rijndaelManaged = new RijndaelManaged { Key = key, IV = iv, Mode = CipherMode.CBC })
                {
                    rijndaelManaged.BlockSize = 128;
                    rijndaelManaged.KeySize = 256;


                    var encryptor = rijndaelManaged.CreateEncryptor(key, iv);
                    var msEncrypt = new MemoryStream();
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    using (var swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(toEncrypt);
                    }

                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
            catch (Exception)
            {
                return "";
            }
        }

        public string Decrypt(string toDecrypt)
        {
            try
            {
                string keyString = "toiyeubienbac0000000000000000000"; //replace with your key
                string ivString = "toiyeubienbac000"; //replace with your iv

                byte[] key = Encoding.ASCII.GetBytes(keyString);
                byte[] iv = Encoding.ASCII.GetBytes(ivString);

                using (var rijndaelManaged = new RijndaelManaged { Key = key, IV = iv, Mode = CipherMode.CBC })
                {
                    rijndaelManaged.BlockSize = 128;
                    rijndaelManaged.KeySize = 256;
                    using (var memoryStream = new MemoryStream(Convert.FromBase64String(toDecrypt)))
                    {
                        using (var cryptoStream = new CryptoStream(
                            memoryStream,
                            rijndaelManaged.CreateDecryptor(key, iv),
                            CryptoStreamMode.Read))
                        {
                            return new StreamReader(cryptoStream).ReadToEnd();
                        }
                    }
                }
            }
            catch (Exception)
            {
                return "";
            }
        }
        #endregion

        public string GetSyncID()
        {
            string syncID = System.Guid.NewGuid().ToString();
            if (string.IsNullOrEmpty(syncID))
                syncID = DateTime.Now.Ticks.ToString();

            return syncID;
        }

        public List<string> LoadTenCamAnNinh()
        {
            List<string> listTen = new List<string>();
            try
            {
                foreach (MonitoringPointRecord p in Repo.Points.GetAll().OrderBy(x => x.Id))
                    listTen.Add(p.Description ?? "");
            }
            catch (Exception ex)
            {
                logger.Information(ex.ToString());
            }
            return listTen;
        }

        public void MoVideoTuView100(double deltatime, string fileVideo)
        {
            try
            {
                deltatime = deltatime - 7;
                if (deltatime < 0)
                    deltatime = 0;

                logger.Information(deltatime + " " + fileVideo);

                Process process = new Process();
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                startInfo.WorkingDirectory = Path.GetDirectoryName(vlcLink);
                startInfo.FileName = "cmd.exe";
                startInfo.Arguments = "/c vlc.exe --start-time=" + deltatime + " " + fileVideo;

                process.StartInfo = startInfo;
                process.Start();

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }

        }
        public static string View100Server_Cam = "192.168.10.2";
        public async void MoVideoTuView100(double deltatime, string fileVideo, int idGiamSat = -1)
        {
            try
            {
                string ipView100 = View100Server_Cam;
                if (idGiamSat >= 0)
                {
                    var diemGs = diemGSs.GetDiemGiamSatByID(idGiamSat);
                    if (diemGs != null)
                    {
                        ipView100 = diemGs.IPMayVMS;
                    }
                }

                fileVideo = "http://" + ipView100 + ":10248/record/" + fileVideo;

                fileVideo = fileVideo.Replace(@"\", "/");


                deltatime = deltatime - 7;
                if (deltatime < 0)
                    deltatime = 0;

                logger.Information(deltatime + " " + fileVideo);
                Process process = new Process();
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                startInfo.WorkingDirectory = Path.GetDirectoryName(vlcLink);
                startInfo.FileName = "cmd.exe";
                startInfo.Arguments = "/c vlc.exe --start-time=" + deltatime + " " + fileVideo;

                process.StartInfo = startInfo;
                process.Start();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        public async Task<bool> CheckFileExistsAsync(string url)
        {
            var client = new RestClient(url);
            var request = new RestRequest(Method.HEAD);

            try
            {
                var response = await client.ExecuteAsync(request);
                return response.IsSuccessful && response.StatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception)
            {
                // Handle exception (e.g., network error)
                return false;
            }
        }
        public bool SendCutFileRequest(int IDCamera, string view100Server)
        {
            bool ret = false;
            try
            {
                var client = new RestSharp.RestClient("http://" + view100Server + ":" + 10243 + "/view100/");
                var request = new RestSharp.RestRequest
                {
                    Resource = "/cutfile",
                    Method = RestSharp.Method.POST
                };
                string sData = IDCamera.ToString();

                request.AddParameter("text/xml", sData, ParameterType.RequestBody); ;
                var response = client.Execute(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    ret = true;
                }
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile("Send cut file request error:" + ex.ToString());
            }

            return ret;
        }

        #region MQTT_Subcriber
        public void StartMQTT_Subcriber()
        {
            try
            {
                StopMQTT_Subcriber();
                Configuration.logger.Information("start MQTT " + AppState.configs.thongTinMQTTServer.serverIP.ToString());
                AppState.configs.mqtt_Subscriber.ServerIP = AppState.configs.thongTinMQTTServer.serverIP;

                AppState.configs.mqtt_Subscriber.serverPort = AppState.configs.thongTinMQTTServer.serverPort;//1883;
                AppState.configs.mqtt_Subscriber.NewAIEvent += Mqtt_Subscriber_NewAIEvent;
                AppState.configs.mqtt_Subscriber.Start();

                AppState.configs.mqtt_Subscriber.Subscribe("STM_AnNinh/BienSo");
                AppState.configs.mqtt_Subscriber.Subscribe("STM_AnNinh/AnNinh");
                AppState.configs.mqtt_Subscriber.Subscribe("STM_AnNinh/KhuonMat");
                AppState.configs.mqtt_Subscriber.Subscribe("STM_AnNinh/Cam");

                AppState.configs.mqtt_Subscriber_Device.ServerIP = AppState.configs.thongTinMQTTServer.serverIP;
                AppState.configs.mqtt_Subscriber_Device.serverPort = AppState.configs.thongTinMQTTServer.serverPort;//1883;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }

        }
        public void StopMQTT_Subcriber()
        {
            AppState.configs.mqtt_Subscriber.NewAIEvent -= Mqtt_Subscriber_NewAIEvent;
            AppState.configs.mqtt_Subscriber.Stop();
        }

        // luồng MQTT ghi, luồng giao diện đọc → hàng đợi an toàn đa luồng, có giới hạn
        public BoundedQueue listBienSosBCCapNhat = new BoundedQueue(500);
        public BoundedQueue listKhuonMatsBCCapNhat = new BoundedQueue(500);
        public BoundedQueue listAnNinhsBCCapNhat = new BoundedQueue(500);
        public BoundedQueue listImage = new BoundedQueue(2);   // chỉ cần khung hình mới nhất

        public bool isKhuonMatBCCapNhat = true;
        public bool isBienSoBCCapNhat = true;
        public bool isAnNinhBCCapNhat = true;
        public BoundedQueue listBienSosBCCapNhatBanDoSo = new BoundedQueue(500);
        public BoundedQueue listKhuonMatsBCCapNhatBanDoSo = new BoundedQueue(500);
        public BoundedQueue listAnNinhsBCCapNhatBanDoSo = new BoundedQueue(500);
        public bool isKhuonMatBCCapNhatBanDoSo = true;
        public bool isBienSoBCCapNhatBanDoSo = true;
        public bool isAnNinhBCCapNhatBanDoSo = true;

        public Int64 CountBienSoTucThoi = 0;
        public List<ObjectResponseLuuLuongSearch> listLuuLuongTucThois = new List<ObjectResponseLuuLuongSearch>();
        private void Mqtt_Subscriber_NewAIEvent(object sender, string topic, string data)
        {
            try
            {
                if (isDangChayBaoCaoCapNhat)
                {
                    if (topic == "STM_AnNinh/KhuonMat")
                    {
                        if (isKhuonMatBCCapNhat)
                            listKhuonMatsBCCapNhat.Enqueue(data);
                    }
                    else if (topic == "STM_AnNinh/BienSo")
                    {
                        if (isBienSoBCCapNhat)
                        {
                            listBienSosBCCapNhat.Enqueue(data);
                        }
                    }
                    else if (topic == "STM_AnNinh/AnNinh")
                    {
                        if (isAnNinhBCCapNhat)
                            listAnNinhsBCCapNhat.Enqueue(data);
                    }

                    else if (topic == "STM_AnNinh/Cam")
                    {
                        listImage.Enqueue(data);
                    }
                }


            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        #endregion
    }
}
