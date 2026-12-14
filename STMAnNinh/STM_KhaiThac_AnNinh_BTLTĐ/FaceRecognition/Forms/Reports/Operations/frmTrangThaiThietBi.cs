using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Controls.Devices;
using STM_KhaiThac_AnNinh.Core.Live;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Forms.Reports.Operations
{
    // trạng thái thiết bị nhận qua MQTT phải xử lý liên tục, kể cả khi đang xem màn khác
    public partial class frmTrangThaiThietBi : Form, IKeepRunningWhenHidden
    {
        // topic MQTT -> hàng đợi của ô đang hiển thị (giữ đúng đối tượng của ô: tải lại cấu hình thay danh sách
        // tủ/máy trong Configuration bằng đối tượng mới, nếu tra theo danh sách đó thì ô đang hiện sẽ không nhận được tin)
        readonly Dictionary<string, BoundedQueue> hangDoiTheoTopic = new Dictionary<string, BoundedQueue>();

        public frmTrangThaiThietBi()
        {
            InitializeComponent();
            Lang.Apply(this);
        }

        private void frmTrangThaiThietBi_Load(object sender, EventArgs e)
        {
            try
            {
                foreach (var tu in AppState.configs.tuKyThuats.Cast<Models.Domain.TuKyThuatObject>())
                {
                    TuKyThuatControl_Client tukythuat = new TuKyThuatControl_Client();
                    tukythuat.TuKyThuatObject = tu;
                    flpTrafficeBox.Controls.Add(tukythuat);
                    hangDoiTheoTopic["TuKyThuat" + tu.MaTu] = tu.listDataMQTT;
                }
                foreach (var may in AppState.configs.mayTinhs.Cast<Models.Domain.MayTinhObject>())
                {
                    MayTinhControl_Client maytinhGS = new MayTinhControl_Client();
                    maytinhGS.MayTinhGSObject = may;
                    flpMayTinhBox.Controls.Add(maytinhGS);
                    hangDoiTheoTopic["MayTinh" + may.MaSo] = may.listDataMQTT;
                }

                // MQTT: kênh riêng cho thiết bị (trước đây gọi Start lần nữa trên kênh cảnh báo, tạo thêm client cùng
                // ClientId làm mất các topic cảnh báo, còn topic thiết bị lại đăng ký trên kênh chưa từng Start)
                var device = AppState.configs.mqtt_Subscriber_Device;
                device.NewAIEvent -= Mqtt_Subscriber_NewStateEvent;
                device.NewAIEvent += Mqtt_Subscriber_NewStateEvent;
                foreach (string topic in hangDoiTheoTopic.Keys)
                    device.Subscribe(topic);
                device.Start();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong frmTrangThaiThietBi_Load", ex);
            }
        }

        // luồng MQTT: chỉ đưa bản tin vào hàng đợi của ô tương ứng, ô tự lấy bản mới nhất theo timer
        private void Mqtt_Subscriber_NewStateEvent(object sender, string topic, string eventString)
        {
            BoundedQueue hangDoi;
            if (topic != null && hangDoiTheoTopic.TryGetValue(topic, out hangDoi))
                hangDoi.Enqueue(eventString);
        }

        private void frmTrangThaiThietBi_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                AppState.configs.mqtt_Subscriber_Device.NewAIEvent -= Mqtt_Subscriber_NewStateEvent;
                AppState.configs.mqtt_Subscriber_Device.Stop();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong frmTrangThaiThietBi_FormClosing", ex);
            }
        }
    }
}
