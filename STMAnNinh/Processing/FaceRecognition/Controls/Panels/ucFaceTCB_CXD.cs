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
using STM_AnNinh.Models.Results;
using STM_AnNinh.Core;
using STM_AnNinh.Controls.Common;
using STM_AnNinh.Forms.Records.Details;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Ui;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Controls.Panels
{
    public partial class ucFaceTCB_CXD : UserControl
    {
        public ucFaceTCB_CXD()
        {
            InitializeComponent();
            ClickableCursor.Attach(this, () => picAnhHienTai.Image != null);
        }
        public string MaUID = Ulid.NewUlid().ToString();

        Bitmap napSanHienTai;

        /// <summary>Gán dữ liệu với ảnh đã đọc sẵn trên luồng nền (ImageService.DocAnhThuNho). Chỉ gọi trên luồng giao diện.</summary>
        public void GanDuLieu(KetQuaObjectAI ketQua, Bitmap anhHienTai)
        {
            napSanHienTai = anhHienTai;
            try { ObjectKM = ketQua; }
            finally { napSanHienTai = null; }
        }
        public Int64 countLapLai = 0;
        public bool isDaLuuUIDLanDau = false;
        private KetQuaObjectAI objectKM = null;
        public KetQuaObjectAI ObjectKM
        {
            get { return objectKM; }
            set
            {
                objectKM = value;

                UiHelper.SetControlPropertyValue(lblDatetime, "Text",  objectKM.EventDateTime.ToString("HH:mm:ss dd/MM/yyyy"));

                #region setAnh
                if (napSanHienTai != null)
                {
                    ImageService.ThayAnh(picAnhHienTai, napSanHienTai);
                }
                else if (!string.IsNullOrEmpty(value.PathImageAIObj))
                {
                    ImageService.LoadAnh(value.PathImageAIObj, picAnhHienTai);
                }
                #endregion
            }
        }

        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (picAnhHienTai.Image != null)
            {
                AppState.configs.isKichHienThongTinBS = true;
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
