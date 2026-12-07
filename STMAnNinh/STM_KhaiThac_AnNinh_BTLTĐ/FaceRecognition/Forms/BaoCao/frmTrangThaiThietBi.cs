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
                for (int i = 0; i < DungChung.configs.tuKyThuats.Count; i++)
                {
                    TuKyThuatControl_Client tukythuat = new TuKyThuatControl_Client();
                    tukythuat.TuKyThuatObject = DungChung.configs.tuKyThuats[i];
                    flpTrafficeBox.Controls.Add(tukythuat);
                }
                for (int i = 0; i < DungChung.configs.mayTinhs.Count; i++)
                {
                    MayTinhControl_Client maytinhGS = new MayTinhControl_Client();
                    maytinhGS.MayTinhGSObject = DungChung.configs.mayTinhs[i];
                    flpMayTinhBox.Controls.Add(maytinhGS);
                }

                //MQTT
                DungChung.configs.mqtt_Subscriber.NewAIEvent += Mqtt_Subscriber_NewStateEvent;
                DungChung.configs.mqtt_Subscriber.Start();
                for (int i = 0; i < DungChung.configs.tuKyThuats.Count; i++)
                {
                    DungChung.configs.mqtt_Subscriber_Device.Subscribe("TuKyThuat" + DungChung.configs.tuKyThuats[i].MaTu);
                }
                for (int i = 0; i < DungChung.configs.mayTinhs.Count; i++)
                {
                    DungChung.configs.mqtt_Subscriber_Device.Subscribe("MayTinh" + DungChung.configs.mayTinhs[i].MaSo);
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
                    for (int i = 0; i < DungChung.configs.tuKyThuats.Count; i++)
                    {
                        if (topic == "TuKyThuat" + DungChung.configs.tuKyThuats[i].MaTu)
                        {
                            DungChung.configs.tuKyThuats[i].listDataMQTT.Enqueue(eventString);
                        }
                    }
                }
                else if (topic.Contains("MayTinh"))
                {
                    for (int i = 0; i < DungChung.configs.mayTinhs.Count; i++)
                    {
                        if (topic == "MayTinh" + DungChung.configs.mayTinhs[i].MaSo)
                        {
                            DungChung.configs.mayTinhs[i].listDataMQTT.Enqueue(eventString);
                        }
                        DungChung.configs.mqtt_Subscriber.Subscribe("MayTinh" + DungChung.configs.mayTinhs[i].MaSo);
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
                DungChung.configs.mqtt_Subscriber_Device.Stop();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
    }
}
