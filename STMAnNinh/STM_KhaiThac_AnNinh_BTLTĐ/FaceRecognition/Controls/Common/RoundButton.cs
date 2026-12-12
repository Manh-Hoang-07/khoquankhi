using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace STM_KhaiThac_AnNinh.Controls.Common
{
    /// <summary>Nút có icon, góc bo tròn. Đặt FlatStyle = Flat, FlatAppearance.BorderSize = 0; viền theo <see cref="BorderColor"/>.</summary>
    public class RoundButton : IconButton
    {
        Color borderColor = Color.FromArgb(214, 220, 228);

        [Category("Appearance"), DefaultValue(typeof(Color), "214, 220, 228")]
        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; Invalidate(); }
        }

        protected override bool ShowFocusCues { get { return false; } }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            RoundedPaint.Corners(e.Graphics, this, 8, borderColor);
        }
    }
}
