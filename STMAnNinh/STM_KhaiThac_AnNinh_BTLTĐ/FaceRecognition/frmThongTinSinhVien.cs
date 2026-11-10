using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SilverSea.AccessControl;

namespace SPM
{
    public partial class frmThongTinSinhVien : Form
    {
        public frmThongTinSinhVien()
        {
            InitializeComponent();
        }

        private int ticketID = 0;
        public int TicketID
        {
            set { ticketID = value; }
        }

        private void frmThongTinSinhVien_Load(object sender, EventArgs e)
        {
            try
            {
                Ticket tk = MainForm.configs.tickets.GetTicketByID(ticketID);
                if (tk != null)
                {
                    DataTable dt = MainForm.configs.GetTable("Select HoVaTen, NgaySinh, UniversityName, Lop, ApartmentName, RoomName, Picture from vwStudent where MaSoThe = N'" + tk.CardNumber + "'");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        DataRow dtr = dt.Rows[0];
                        lblHoTen.Text = dtr["HoVaTen"].ToString();
                        lblNgaySinh.Text = Convert.ToDateTime(dtr["NgaySinh"].ToString()).ToString("dd-MM-yyyy");
                        lblTruong.Text = dtr["UniversityName"].ToString();
                        lblLop.Text = dtr["Lop"].ToString();
                        lblKhuNha.Text = dtr["ApartmentName"].ToString();
                        lblPhong.Text = dtr["RoomName"].ToString();
                        picSinhVien.Image = ByteUntils.GetImage((byte[])dtr["Picture"]);
                    }
                    else
                    {
                        picSinhVien.Image = null;
                        lblHoTen.Text = "";
                        lblNgaySinh.Text = "";
                        lblTruong.Text = "";
                        lblLop.Text = "";
                        lblKhuNha.Text = "";
                        lblPhong.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading table Student: " + ex.ToString(), "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
