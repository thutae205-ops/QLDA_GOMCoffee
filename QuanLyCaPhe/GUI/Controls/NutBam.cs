using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace QuanLyCaPhe.GUI.Controls
{
    public enum KieuNut
    {
        Chinh,
        Phu,
        Nguy,
        ThanhCong
    }

    // Nut bo goc tu ve, co trang thai hover / nhan / vo hieu hoa
    public class NutBam : Button
    {
        private bool _dangHover;
        private bool _dangNhan;
        private KieuNut _kieu = KieuNut.Chinh;
        private string _icon = "";

        public NutBam()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = new Font("Segoe UI Semibold", 10F);
            Cursor = Cursors.Hand;
            Size = new Size(120, 38);
        }

        [Category("GOM Coffee"), DefaultValue(KieuNut.Chinh)]
        public KieuNut Kieu
        {
            get => _kieu;
            set { _kieu = value; Invalidate(); }
        }

        [Category("GOM Coffee"), DefaultValue("")]
        public string Icon
        {
            get => _icon;
            set { _icon = value ?? ""; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _dangHover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _dangHover = false; _dangNhan = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _dangNhan = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _dangNhan = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        private void LayMau(out Color nen, out Color chu, out Color vien)
        {
            switch (_kieu)
            {
                case KieuNut.Phu:
                    nen = Theme.Trang; chu = Theme.Cafe; vien = Theme.Vien; break;
                case KieuNut.Nguy:
                    nen = Theme.Do; chu = Color.White; vien = Theme.Do; break;
                case KieuNut.ThanhCong:
                    nen = Theme.XanhLa; chu = Color.White; vien = Theme.XanhLa; break;
                default:
                    nen = Theme.Cafe; chu = Color.White; vien = Theme.Cafe; break;
            }
            if (!Enabled)
            {
                nen = Color.FromArgb(225, 220, 215); chu = Color.FromArgb(160, 150, 145); vien = nen;
            }
            else if (_dangNhan)
            {
                nen = ControlPaint.Dark(nen, 0.1f);
            }
            else if (_dangHover)
            {
                nen = _kieu == KieuNut.Phu ? Theme.Kem : ControlPaint.Light(nen, 0.25f);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? Theme.NenSang);
            LayMau(out Color nen, out Color chu, out Color vien);

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Theme.BoGoc(r, 8))
            using (SolidBrush b = new SolidBrush(nen))
            using (Pen p = new Pen(vien))
            {
                g.FillPath(b, path);
                g.DrawPath(p, path);
            }

            // ve icon va chu nam giua nut
            Size kichThuocChu = TextRenderer.MeasureText(Text, Font);
            int rongIcon = string.IsNullOrEmpty(_icon) ? 0 : 22;
            int x = (Width - kichThuocChu.Width - rongIcon) / 2;
            if (rongIcon > 0)
            {
                using (Font f = new Font(Theme.FontIcon, 10F))
                {
                    TextRenderer.DrawText(g, _icon, f, new Rectangle(x, 0, rongIcon, Height), chu,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                }
            }
            TextRenderer.DrawText(g, Text, Font, new Rectangle(x + rongIcon, 0, kichThuocChu.Width + 2, Height), chu,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }
    }
}
