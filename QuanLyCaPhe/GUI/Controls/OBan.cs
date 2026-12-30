using System.ComponentModel;
using System.Drawing.Drawing2D;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI.Controls
{
    // O hien thi 1 ban tren so do ban, mau theo trang thai
    public class OBan : Control
    {
        private Ban _ban;
        private bool _dangChon;
        private bool _dangHover;

        public OBan()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Size = new Size(104, 84);
            Margin = new Padding(6);
            Cursor = Cursors.Hand;
            BackColor = Theme.NenSang;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Ban Ban
        {
            get => _ban;
            set { _ban = value; Invalidate(); }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool DangChon
        {
            get => _dangChon;
            set { _dangChon = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _dangHover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _dangHover = false; Invalidate(); base.OnMouseLeave(e); }

        public static Color MauTrangThai(TrangThaiBan tt)
        {
            switch (tt)
            {
                case TrangThaiBan.DangPhucVu: return Theme.Cafe;
                case TrangThaiBan.DaDat: return Theme.Cam;
                default: return Theme.XanhLa;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            if (_ban == null) return;

            Color mau = MauTrangThai(_ban.TrangThai);
            bool dangDung = _ban.TrangThai == TrangThaiBan.DangPhucVu;
            Color nen = dangDung ? mau : Color.FromArgb(_dangHover ? 40 : 22, mau);
            Color chu = dangDung ? Color.White : Theme.ChuDam;

            Rectangle r = new Rectangle(1, 1, Width - 3, Height - 3);
            using (GraphicsPath p = Theme.BoGoc(r, 10))
            {
                using (SolidBrush b = new SolidBrush(Theme.Trang)) g.FillPath(b, p);
                using (SolidBrush b = new SolidBrush(nen)) g.FillPath(b, p);
                using (Pen vien = new Pen(_dangChon ? Theme.CafeDam : Color.FromArgb(120, mau), _dangChon ? 3 : 1))
                    g.DrawPath(vien, p);
            }

            using (Font fTen = new Font("Segoe UI Semibold", 11F))
            using (Font fNho = new Font("Segoe UI", 8.5F))
            {
                TextRenderer.DrawText(g, _ban.TenBan, fTen, new Rectangle(0, 12, Width, 24), chu, TextFormatFlags.HorizontalCenter);
                TextRenderer.DrawText(g, _ban.TrangThaiText, fNho, new Rectangle(0, 38, Width, 18),
                    dangDung ? Theme.Kem : mau, TextFormatFlags.HorizontalCenter);
                TextRenderer.DrawText(g, _ban.SoGhe + " ghế", fNho, new Rectangle(0, 56, Width, 18),
                    dangDung ? Theme.Kem : Theme.ChuPhu, TextFormatFlags.HorizontalCenter);
            }
        }
    }
}
