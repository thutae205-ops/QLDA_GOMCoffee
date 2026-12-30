using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace QuanLyCaPhe.GUI.Controls
{
    // The (card) hien thi 1 con so thong ke tren Dashboard
    public class TheThongKe : Control
    {
        private string _tieuDe = "Tiêu đề";
        private string _giaTri = "0";
        private string _moTa = "";
        private string _icon = "";
        private Color _mauNhan = Theme.Cafe;

        public TheThongKe()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(240, 110);
            BackColor = Theme.NenSang;
        }

        [Category("GOM Coffee"), DefaultValue("Tiêu đề")]
        public string TieuDe { get => _tieuDe; set { _tieuDe = value; Invalidate(); } }

        [Category("GOM Coffee"), DefaultValue("0")]
        public string GiaTri { get => _giaTri; set { _giaTri = value; Invalidate(); } }

        [Category("GOM Coffee"), DefaultValue("")]
        public string MoTa { get => _moTa; set { _moTa = value; Invalidate(); } }

        [Category("GOM Coffee"), DefaultValue("")]
        public string Icon { get => _icon; set { _icon = value; Invalidate(); } }

        [Category("GOM Coffee"), DefaultValue(typeof(Color), "111, 78, 55")]
        public Color MauNhan { get => _mauNhan; set { _mauNhan = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Theme.BoGoc(r, 12))
            using (SolidBrush nen = new SolidBrush(Theme.Trang))
            using (Pen vien = new Pen(Theme.Vien))
            {
                g.FillPath(nen, path);
                g.DrawPath(vien, path);
            }

            // o tron chua icon ben phai
            Rectangle oIcon = new Rectangle(Width - 62, 18, 44, 44);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(30, _mauNhan)))
                g.FillEllipse(b, oIcon);
            using (Font f = new Font(Theme.FontIcon, 15F))
                TextRenderer.DrawText(g, _icon, f, oIcon, _mauNhan, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            using (Font fTieuDe = new Font("Segoe UI", 9.5F))
            using (Font fGiaTri = new Font("Segoe UI Semibold", 17F))
            using (Font fMoTa = new Font("Segoe UI", 8.5F))
            {
                TextRenderer.DrawText(g, _tieuDe, fTieuDe, new Rectangle(18, 16, Width - 85, 22), Theme.ChuPhu, TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, _giaTri, fGiaTri, new Rectangle(16, 38, Width - 80, 38), Theme.ChuDam, TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, _moTa, fMoTa, new Rectangle(18, 78, Width - 30, 20), _mauNhan, TextFormatFlags.EndEllipsis);
            }
        }
    }
}
