using System.ComponentModel;
using System.Drawing.Drawing2D;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI.Controls
{
    // The mon an / thuc uong tren man hinh goi mon
    public class OMon : Control
    {
        private SanPham _sanPham;
        private bool _dangHover;

        public OMon()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Size = new Size(150, 92);
            Margin = new Padding(6);
            Cursor = Cursors.Hand;
            BackColor = Theme.NenSang;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SanPham SanPham
        {
            get => _sanPham;
            set { _sanPham = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _dangHover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _dangHover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            if (_sanPham == null) return;

            Rectangle r = new Rectangle(1, 1, Width - 3, Height - 3);
            using (GraphicsPath p = Theme.BoGoc(r, 10))
            using (SolidBrush b = new SolidBrush(_dangHover ? Color.FromArgb(250, 242, 233) : Theme.Trang))
            using (Pen vien = new Pen(_dangHover ? Theme.CafeNhat : Theme.Vien))
            {
                g.FillPath(b, p);
                g.DrawPath(vien, p);
            }
            using (SolidBrush b = new SolidBrush(Theme.Kem))
                g.FillEllipse(b, 10, 12, 30, 30);
            using (Font fi = new Font(Theme.FontIcon, 11F))
                TextRenderer.DrawText(g, Theme.Icon.SanPham, fi, new Rectangle(10, 12, 30, 30), Theme.Cafe,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            using (Font fTen = new Font("Segoe UI Semibold", 9.5F))
            using (Font fGia = new Font("Segoe UI Semibold", 10F))
            {
                TextRenderer.DrawText(g, _sanPham.TenSanPham, fTen, new Rectangle(46, 8, Width - 52, 40), Theme.ChuDam,
                    TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, DinhDang.Tien(_sanPham.DonGia), fGia, new Rectangle(10, Height - 32, Width - 20, 22),
                    Theme.Cafe, TextFormatFlags.Left);
            }
        }
    }
}
