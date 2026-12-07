using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_AnNinh.Models.KetQua;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.DuLieu;

namespace STM_AnNinh.Controls
{
    public partial class ucFaceTCB_CXD : UserControl
    {
        public ucFaceTCB_CXD()
        {
            InitializeComponent();
        }
        public string MaUID = Ulid.NewUlid().ToString();
        public Int64 countLapLai = 0;
        public bool isDaLuuUIDLanDau = false;
        private KetQuaObjectAI objectKM = null;
        public KetQuaObjectAI ObjectKM
        {
            get { return objectKM; }
            set
            {
                objectKM = value;

                DungChung.configs.SetControlPropertyValue(lblDatetime, "Text",  objectKM.EventDateTime.ToString("HH:mm:ss dd/MM/yyyy"));

                #region setAnh
                if (File.Exists(value.PathImageAIObj))
                {
                    DungChung.configs.LoadAnh(value.PathImageAIObj, picAnhHienTai);
                }
                #endregion
            }
        }

        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (picAnhHienTai.Image != null)
            {
                DungChung.configs.isKichHienThongTinBS = true;
                if (objectKM.IsDoiChieuOK)
                {
                    ThongTinKhuonMatGiong frm = new ThongTinKhuonMatGiong();
                    frm.MaUID = this.MaUID;
                    frm.countLapLai = this.countLapLai;
                    frm.ObjectKM = this.objectKM;

                    frm.ShowDialog();
                }
                else
                {
                    ThongTinKhuonMatKhac frm = new ThongTinKhuonMatKhac();
                    frm.MaUID = this.MaUID;
                    frm.countLapLai = this.countLapLai;
                    frm.ObjectKM = this.objectKM;

                    frm.ShowDialog();
                }
            }
        }
    }
}
