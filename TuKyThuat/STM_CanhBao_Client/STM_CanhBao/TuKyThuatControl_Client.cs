using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Advantech.Adam;
using System.Net.Sockets;
using log4net;
using log4net.Config;
using log4net.Core;
using System.Net.NetworkInformation;
using Newtonsoft.Json;

namespace STM_CanhBao
{
    public partial class TuKyThuatControl_Client : UserControl
    {
        private bool m_bStart;
        private AdamSocket adamModbus;
        private Adam6000Type m_Adam6000Type;
        private string m_szIP;
        private int m_iPort;
        private int m_iDoTotal, m_iDiTotal, m_iCount;

        // logger
        private ILog logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private TuKyThuatObject tuKyThuatObject = new TuKyThuatObject();
        public TuKyThuatObject TuKyThuatObject
        {
            //Trang thai cua: False la Đóng, True là Mở
            //Trang thai quat: False là tắt, True là Mở
            get { return tuKyThuatObject; }
            set
            {
                tuKyThuatObject = value;
                if(tuKyThuatObject.MaTu == 0)
                    lblTenTu.Text = "TỦ TRUNG TÂM";
                else
                    lblTenTu.Text = "TỦ KỸ THUẬT " + tuKyThuatObject.MaTu;
                //lblViTri.Text = tuKyThuatObject.ViTri;
                lblViTri.Text = tuKyThuatObject.ViTri;

                if (tuKyThuatObject.IPIOAdam == "127.0.0.1" || tuKyThuatObject.IPIOAdam == "")
                {
                    lblIODev.Text = "";
                    picIO.Image = null;
                    picIO.Visible = false;
                    lblBaoDong1.Text = "";
                    picBaoDong1.Image = null;
                    picBaoDong1.Visible = false;
                    lblBaoDong2.Text = "";
                    picBaoDong2.Image = null;
                    picBaoDong2.Visible = false;
                }
                else
                {
                    lblIODev.Text = "Thiết bị IO";
                    //picIO.Image = null;
                    lblBaoDong1.Text = tuKyThuatObject.TenBoBaoDong1;
                    //picBaoDong1.Image = null;
                    lblBaoDong2.Text = tuKyThuatObject.TenBoBaoDong2;
                    //picBaoDong2.Image = null;
                }

                //check IP CamTC1
                if (tuKyThuatObject.IPCam1 == "127.0.0.1" || tuKyThuatObject.IPCam1 == "")
                {
                    lblTenCam1.Visible = picCam1.Visible = false;
                }
                if (tuKyThuatObject.IPCam2 == "127.0.0.1" || tuKyThuatObject.IPCam2 == "")
                {
                    lblTenCam2.Visible = picCam2.Visible = false;
                }
                if (tuKyThuatObject.IPCam3 == "127.0.0.1" || tuKyThuatObject.IPCam3 == "")
                {
                    lblTenCam3.Visible = picCam3.Visible = false;
                }
                if (tuKyThuatObject.IPCam4 == "127.0.0.1" || tuKyThuatObject.IPCam4 == "")
                {
                    lblTenCam4.Visible = picCam4.Visible = false;
                }
                if (tuKyThuatObject.IPCam5 == "127.0.0.1" || tuKyThuatObject.IPCam5 == "")
                {
                    lblTenCam5.Visible = picCam5.Visible = false;
                }
                if (tuKyThuatObject.IPCam6 == "127.0.0.1" || tuKyThuatObject.IPCam6 == "")
                {
                    lblTenCam6.Visible = picCam6.Visible = false;
                }

            }
        }

        public TuKyThuatControl_Client()
        {
            InitializeComponent();
            
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
            lblUpdateTime.Text = DateTime.Now.ToString("HH:mm:ss");
            try
            {
                //if(countTimer >= 3)
                {
                    //countTimer = 0;
                    if (!LayThongTinTuMQTTWorker.IsBusy)
                    {
                        LayThongTinTuMQTTWorker.RunWorkerAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }
        }


        DateTime lastEventXuLy = DateTime.Now.AddMinutes(-2);

        private void LayThongTinTuMQTTWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    if (tuKyThuatObject.listDataMQTT.Count > 0 && tuKyThuatObject.listDataMQTT.TryDequeue(out string datastring))
                    {
                        lastEventXuLy = DateTime.Now;
                        //Configuration.logger.Information(datastring);
                        MQTT_TuKyThuat_Object tukythuat_Object = JsonConvert.DeserializeObject<MQTT_TuKyThuat_Object>(datastring);

                        if (picIO.Visible)
                        {
                            if (tukythuat_Object.trangThaiAdam == 2)//ok
                            {
                                MainForm.configs.SetControlPropertyValue(picIO, "Image", STM_CanhBao1.Properties.Resources.OK);                            
                               
                            }
                            else if (tukythuat_Object.trangThaiAdam == 1)//loi
                            {
                                MainForm.configs.SetControlPropertyValue(picIO, "Image", STM_CanhBao1.Properties.Resources.NG);
                           
                            }
                            else if (tukythuat_Object.trangThaiAdam == 0)//chua lam gi
                            {
                                MainForm.configs.SetControlPropertyValue(picIO, "Image", STM_CanhBao1.Properties.Resources.NA);
                                
                            }                            
                        }
                        if (picBaoDong1.Visible)
                        {
                            if (tukythuat_Object.trangThaiBaoDong1 == 2)//ok
                            {
                                MainForm.configs.SetControlPropertyValue(picBaoDong1, "Image", STM_CanhBao1.Properties.Resources.OK);
                                MainForm.configs.SetControlPropertyValue(lblBaoDong1, "Text", tuKyThuatObject.TenBoBaoDong1);
                                MainForm.configs.SetControlPropertyValue(lblBaoDong1, "ForeColor", Color.Black);
                            }
                            else if (tukythuat_Object.trangThaiBaoDong1 == 1)//loi
                            {
                                MainForm.configs.SetControlPropertyValue(picBaoDong1, "Image", STM_CanhBao1.Properties.Resources.NG);
                                MainForm.configs.SetControlPropertyValue(lblBaoDong1, "Text", tuKyThuatObject.TenBoBaoDong1 + " - Mất nguồn");
                                MainForm.configs.SetControlPropertyValue(lblBaoDong1, "ForeColor", Color.Red);
                            }
                            else if (tukythuat_Object.trangThaiBaoDong1 == 0)//chua lam gi
                            {
                                MainForm.configs.SetControlPropertyValue(picBaoDong1, "Image", STM_CanhBao1.Properties.Resources.NA);
                                MainForm.configs.SetControlPropertyValue(lblBaoDong1, "Text", tuKyThuatObject.TenBoBaoDong1);
                                MainForm.configs.SetControlPropertyValue(lblBaoDong1, "ForeColor", Color.Black);
                            }
                        }
                        if (picBaoDong2.Visible)
                        {
                            if (tukythuat_Object.trangThaiBaoDong2 == 2)//ok
                            {
                                MainForm.configs.SetControlPropertyValue(picBaoDong2, "Image", STM_CanhBao1.Properties.Resources.OK);
                                MainForm.configs.SetControlPropertyValue(lblBaoDong2, "Text", tuKyThuatObject.TenBoBaoDong2);
                                MainForm.configs.SetControlPropertyValue(lblBaoDong2, "ForeColor", Color.Black);
                            }
                            else if (tukythuat_Object.trangThaiBaoDong2 == 1)//loi
                            {
                                MainForm.configs.SetControlPropertyValue(picBaoDong2, "Image", STM_CanhBao1.Properties.Resources.NG);
                                MainForm.configs.SetControlPropertyValue(lblBaoDong2, "Text", tuKyThuatObject.TenBoBaoDong2 + " - Mất nguồn");
                                MainForm.configs.SetControlPropertyValue(lblBaoDong2, "ForeColor", Color.Red);
                            }
                            else if (tukythuat_Object.trangThaiBaoDong2 == 0)//chua lam gi
                            {
                                MainForm.configs.SetControlPropertyValue(picBaoDong2, "Image", STM_CanhBao1.Properties.Resources.NA);
                                MainForm.configs.SetControlPropertyValue(lblBaoDong2, "Text", tuKyThuatObject.TenBoBaoDong2);
                                MainForm.configs.SetControlPropertyValue(lblBaoDong2, "ForeColor", Color.Black);
                            }
                        }

                        #region ping Cam
                        if (picCam1.Visible)
                        {
                            if (tukythuat_Object.trangThaiCam1 == 2)//ok
                            {
                                MainForm.configs.SetControlPropertyValue(picCam1, "Image", STM_CanhBao1.Properties.Resources.OK);
                                MainForm.configs.SetControlPropertyValue(lblTenCam1, "Text", tuKyThuatObject.TenCam1);
                                MainForm.configs.SetControlPropertyValue(lblTenCam1, "ForeColor", Color.Black);
                            }
                            else if (tukythuat_Object.trangThaiCam1 == 1)//loi
                            {                  
                                MainForm.configs.SetControlPropertyValue(picCam1, "Image", STM_CanhBao1.Properties.Resources.NG);
                                MainForm.configs.SetControlPropertyValue(lblTenCam1, "Text", tuKyThuatObject.TenCam1 + " - Lỗi");
                                MainForm.configs.SetControlPropertyValue(lblTenCam1, "ForeColor", Color.Red);                    
                            }
                            else if (tukythuat_Object.trangThaiCam1 == 0)//chua lam gi
                            {
                                MainForm.configs.SetControlPropertyValue(picCam1, "Image", STM_CanhBao1.Properties.Resources.NA);
                                MainForm.configs.SetControlPropertyValue(lblTenCam1, "Text", tuKyThuatObject.TenCam1);
                                MainForm.configs.SetControlPropertyValue(lblTenCam1, "ForeColor", Color.Black);
                            }
                        }

                        if (picCam2.Visible)
                        {
                            if (tukythuat_Object.trangThaiCam2 == 2)//ok
                            {
                                MainForm.configs.SetControlPropertyValue(picCam2, "Image", STM_CanhBao1.Properties.Resources.OK);
                                MainForm.configs.SetControlPropertyValue(lblTenCam2, "Text", tuKyThuatObject.TenCam2);
                                MainForm.configs.SetControlPropertyValue(lblTenCam2, "ForeColor", Color.Black);
                            }
                            else if (tukythuat_Object.trangThaiCam2 == 1)//loi
                            {
                                MainForm.configs.SetControlPropertyValue(picCam2, "Image", STM_CanhBao1.Properties.Resources.NG);
                                MainForm.configs.SetControlPropertyValue(lblTenCam2, "Text", tuKyThuatObject.TenCam2 + " - Lỗi");
                                MainForm.configs.SetControlPropertyValue(lblTenCam2, "ForeColor", Color.Red);
                            }
                            else if (tukythuat_Object.trangThaiCam2 == 0)//chua lam gi
                            {
                                MainForm.configs.SetControlPropertyValue(picCam2, "Image", STM_CanhBao1.Properties.Resources.NA);
                                MainForm.configs.SetControlPropertyValue(lblTenCam2, "Text", tuKyThuatObject.TenCam2);
                                MainForm.configs.SetControlPropertyValue(lblTenCam2, "ForeColor", Color.Black);
                            }
                        }
                        if (picCam3.Visible)
                        {
                            if (tukythuat_Object.trangThaiCam3 == 2)//ok
                            {
                                MainForm.configs.SetControlPropertyValue(picCam3, "Image", STM_CanhBao1.Properties.Resources.OK);
                                MainForm.configs.SetControlPropertyValue(lblTenCam3, "Text", tuKyThuatObject.TenCam3);
                                MainForm.configs.SetControlPropertyValue(lblTenCam3, "ForeColor", Color.Black);
                            }
                            else if (tukythuat_Object.trangThaiCam3 == 1)//loi
                            {
                                MainForm.configs.SetControlPropertyValue(picCam3, "Image", STM_CanhBao1.Properties.Resources.NG);
                                MainForm.configs.SetControlPropertyValue(lblTenCam3, "Text", tuKyThuatObject.TenCam3 + " - Lỗi");
                                MainForm.configs.SetControlPropertyValue(lblTenCam3, "ForeColor", Color.Red);
                            }
                            else if (tukythuat_Object.trangThaiCam3 == 0)//chua lam gi
                            {
                                MainForm.configs.SetControlPropertyValue(picCam3, "Image", STM_CanhBao1.Properties.Resources.NA);
                                MainForm.configs.SetControlPropertyValue(lblTenCam3, "Text", tuKyThuatObject.TenCam3);
                                MainForm.configs.SetControlPropertyValue(lblTenCam3, "ForeColor", Color.Black);
                            }
                        }
                        if (picCam4.Visible)
                        {
                            if (tukythuat_Object.trangThaiCam4 == 2)//ok
                            {
                                MainForm.configs.SetControlPropertyValue(picCam4, "Image", STM_CanhBao1.Properties.Resources.OK);
                                MainForm.configs.SetControlPropertyValue(lblTenCam4, "Text", tuKyThuatObject.TenCam4);
                                MainForm.configs.SetControlPropertyValue(lblTenCam4, "ForeColor", Color.Black);
                            }
                            else if (tukythuat_Object.trangThaiCam4 == 1)//loi
                            {
                                MainForm.configs.SetControlPropertyValue(picCam4, "Image", STM_CanhBao1.Properties.Resources.NG);
                                MainForm.configs.SetControlPropertyValue(lblTenCam4, "Text", tuKyThuatObject.TenCam4 + " - Lỗi");
                                MainForm.configs.SetControlPropertyValue(lblTenCam4, "ForeColor", Color.Red);
                            }
                            else if (tukythuat_Object.trangThaiCam4 == 0)//chua lam gi
                            {
                                MainForm.configs.SetControlPropertyValue(picCam4, "Image", STM_CanhBao1.Properties.Resources.NA);
                                MainForm.configs.SetControlPropertyValue(lblTenCam4, "Text", tuKyThuatObject.TenCam4);
                                MainForm.configs.SetControlPropertyValue(lblTenCam4, "ForeColor", Color.Black);
                            }
                        }
                        if (picCam5.Visible)
                        {
                            if (tukythuat_Object.trangThaiCam5 == 2)//ok
                            {
                                MainForm.configs.SetControlPropertyValue(picCam5, "Image", STM_CanhBao1.Properties.Resources.OK);
                                MainForm.configs.SetControlPropertyValue(lblTenCam5, "Text", tuKyThuatObject.TenCam5);
                                MainForm.configs.SetControlPropertyValue(lblTenCam5, "ForeColor", Color.Black);
                            }
                            else if (tukythuat_Object.trangThaiCam5 == 1)//loi
                            {
                                MainForm.configs.SetControlPropertyValue(picCam5, "Image", STM_CanhBao1.Properties.Resources.NG);
                                MainForm.configs.SetControlPropertyValue(lblTenCam5, "Text", tuKyThuatObject.TenCam5 + " - Lỗi");
                                MainForm.configs.SetControlPropertyValue(lblTenCam5, "ForeColor", Color.Red);
                            }
                            else if (tukythuat_Object.trangThaiCam5 == 0)//chua lam gi
                            {
                                MainForm.configs.SetControlPropertyValue(picCam5, "Image", STM_CanhBao1.Properties.Resources.NA);
                                MainForm.configs.SetControlPropertyValue(lblTenCam5, "Text", tuKyThuatObject.TenCam5);
                                MainForm.configs.SetControlPropertyValue(lblTenCam5, "ForeColor", Color.Black);
                            }
                        }
                        if (picCam6.Visible)
                        {
                            if (tukythuat_Object.trangThaiCam6 == 2)//ok
                            {
                                MainForm.configs.SetControlPropertyValue(picCam6, "Image", STM_CanhBao1.Properties.Resources.OK);
                                MainForm.configs.SetControlPropertyValue(lblTenCam6, "Text", tuKyThuatObject.TenCam6);
                                MainForm.configs.SetControlPropertyValue(lblTenCam6, "ForeColor", Color.Black);
                            }
                            else if (tukythuat_Object.trangThaiCam6 == 1)//loi
                            {
                                MainForm.configs.SetControlPropertyValue(picCam6, "Image", STM_CanhBao1.Properties.Resources.NG);
                                MainForm.configs.SetControlPropertyValue(lblTenCam6, "Text", tuKyThuatObject.TenCam6 + " - Lỗi");
                                MainForm.configs.SetControlPropertyValue(lblTenCam6, "ForeColor", Color.Red);
                            }
                            else if (tukythuat_Object.trangThaiCam6 == 0)//chua lam gi
                            {
                                MainForm.configs.SetControlPropertyValue(picCam6, "Image", STM_CanhBao1.Properties.Resources.NA);
                                MainForm.configs.SetControlPropertyValue(lblTenCam6, "Text", tuKyThuatObject.TenCam6);
                                MainForm.configs.SetControlPropertyValue(lblTenCam6, "ForeColor", Color.Black);
                            }
                        }

                        #endregion
                    }

                    if (lastEventXuLy.AddMinutes(1) <= DateTime.Now)
                    {
                        #region ping Cam
                        if (picCam1.Visible)
                        {

                            MainForm.configs.SetControlPropertyValue(picCam1, "Image", STM_CanhBao1.Properties.Resources.NA);
                            MainForm.configs.SetControlPropertyValue(lblTenCam1, "Text", tuKyThuatObject.TenCam1);
                            MainForm.configs.SetControlPropertyValue(lblTenCam1, "ForeColor", Color.Black);

                        }

                        if (picCam2.Visible)
                        {

                            MainForm.configs.SetControlPropertyValue(picCam2, "Image", STM_CanhBao1.Properties.Resources.NA);
                            MainForm.configs.SetControlPropertyValue(lblTenCam2, "Text", tuKyThuatObject.TenCam2);
                            MainForm.configs.SetControlPropertyValue(lblTenCam2, "ForeColor", Color.Black);

                        }
                        if (picCam3.Visible)
                        {

                            MainForm.configs.SetControlPropertyValue(picCam3, "Image", STM_CanhBao1.Properties.Resources.NA);
                            MainForm.configs.SetControlPropertyValue(lblTenCam3, "Text", tuKyThuatObject.TenCam3);
                            MainForm.configs.SetControlPropertyValue(lblTenCam3, "ForeColor", Color.Black);

                        }
                        if (picCam4.Visible)
                        {

                            MainForm.configs.SetControlPropertyValue(picCam4, "Image", STM_CanhBao1.Properties.Resources.NA);
                            MainForm.configs.SetControlPropertyValue(lblTenCam4, "Text", tuKyThuatObject.TenCam4);
                            MainForm.configs.SetControlPropertyValue(lblTenCam4, "ForeColor", Color.Black);

                        }
                        if (picCam5.Visible)
                        {

                            MainForm.configs.SetControlPropertyValue(picCam5, "Image", STM_CanhBao1.Properties.Resources.NA);
                            MainForm.configs.SetControlPropertyValue(lblTenCam5, "Text", tuKyThuatObject.TenCam5);
                            MainForm.configs.SetControlPropertyValue(lblTenCam5, "ForeColor", Color.Black);

                        }
                        if (picCam6.Visible)
                        {

                            MainForm.configs.SetControlPropertyValue(picCam6, "Image", STM_CanhBao1.Properties.Resources.NA);
                            MainForm.configs.SetControlPropertyValue(lblTenCam6, "Text", tuKyThuatObject.TenCam6);
                            MainForm.configs.SetControlPropertyValue(lblTenCam6, "ForeColor", Color.Black);

                        }

                        #endregion
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex.ToString());
                }
            }
        }

    }
}
