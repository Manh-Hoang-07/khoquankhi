using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Markup;
using STM_KhaiThac_AnNinh.Controls;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.Main;

namespace STM_KhaiThac_AnNinh.Forms.BaoCao
{
    public partial class frmTrangThaiThietBi : Form
    {
        public frmTrangThaiThietBi()
        {
            InitializeComponent();
        }

        private void frmTrangThaiThietBi_Load(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < MainForm.configs.tuKyThuats.Count; i++)
                {
                    TuKyThuatControl_Client tukythuat = new TuKyThuatControl_Client();
                    tukythuat.TuKyThuatObject = MainForm.configs.tuKyThuats[i];
                    flpTrafficeBox.Controls.Add(tukythuat);
                }
                for (int i = 0; i < MainForm.configs.mayTinhs.Count; i++)
                {
                    MayTinhControl_Client maytinhGS = new MayTinhControl_Client();
                    maytinhGS.MayTinhGSObject = MainForm.configs.mayTinhs[i];
                    flpMayTinhBox.Controls.Add(maytinhGS);
                }

                //MQTT
                MainForm.configs.mqtt_Subscriber.NewAIEvent += Mqtt_Subscriber_NewStateEvent;
                MainForm.configs.mqtt_Subscriber.Start();
                for (int i = 0; i < MainForm.configs.tuKyThuats.Count; i++)
                {
                    MainForm.configs.mqtt_Subscriber_Device.Subscribe("TuKyThuat" + MainForm.configs.tuKyThuats[i].MaTu);
                }
                for (int i = 0; i < MainForm.configs.mayTinhs.Count; i++)
                {
                    MainForm.configs.mqtt_Subscriber_Device.Subscribe("MayTinh" + MainForm.configs.mayTinhs[i].MaSo);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            
        }

        private void Mqtt_Subscriber_NewStateEvent(object sender, string topic, string eventString)
        {
            try
            {
                if (topic.Contains("TuKyThuat"))
                {
                    for (int i = 0; i < MainForm.configs.tuKyThuats.Count; i++)
                    {
                        if (topic == "TuKyThuat" + MainForm.configs.tuKyThuats[i].MaTu)
                        {
                            MainForm.configs.tuKyThuats[i].listDataMQTT.Enqueue(eventString);
                        }
                    }
                }
                else if (topic.Contains("MayTinh"))
                {
                    for (int i = 0; i < MainForm.configs.mayTinhs.Count; i++)
                    {
                        if (topic == "MayTinh" + MainForm.configs.mayTinhs[i].MaSo)
                        {
                            MainForm.configs.mayTinhs[i].listDataMQTT.Enqueue(eventString);
                        }
                        MainForm.configs.mqtt_Subscriber.Subscribe("MayTinh" + MainForm.configs.mayTinhs[i].MaSo);
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void frmTrangThaiThietBi_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                MainForm.configs.mqtt_Subscriber_Device.Stop();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
    }
}
