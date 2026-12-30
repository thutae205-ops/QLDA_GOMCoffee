using System.ComponentModel;
using System.Drawing.Drawing2D;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI.Controls
{
    // Bieu do cot don gian tu ve bang GDI+ (khong can thu vien ngoai)
    public class BieuDoCot : Control
    {
        private List<DoanhThuTheoMoc> _duLieu = new List<DoanhThuTheoMoc>();
        private string _tieuDe = "Doanh thu";
        private int _cotDangTro = -1;
        private readonly ToolTip _toolTip = new ToolTip();

        public BieuDoCot()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(500, 280);
            BackColor = Theme.NenSang;
        }

        [Category("GOM Coffee"), DefaultValue("Doanh thu")]
        public string TieuDe { get => _tieuDe; set { _tieuDe = value; Invalidate(); } }

        public void HienThi(List<DoanhThuTheoMoc> duLieu)
        {
            _duLieu = duLieu ?? new List<DoanhThuTheoMoc>();
            _cotDangTro = -1;
            Invalidate();
        }

        private Rectangle VungVe => new Rectangle(70, 50, Math.Max(Width - 95, 10), Math.Max(Height - 95, 10));

        private Rectangle LayCot(int i, decimal max)
        {
            Rectangle v = VungVe;
            float rongMoi = (float)v.Width / _duLieu.Count;
            float rongCot = Math.Min(rongMoi * 0.6f, 48);
            float cao = max <= 0 ? 0 : (float)(_duLieu[i].DoanhThu / max) * v.Height;
            float x = v.X + rongMoi * i + (rongMoi - rongCot) / 2;
            return new Rectangle((int)x, (int)(v.Bottom - cao), (int)rongCot, (int)cao);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_duLieu.Count == 0) return;
            decimal max = LamTronTren(_duLieu.Max(x => x.DoanhThu));
            int tro = -1;
            for (int i = 0; i < _duLieu.Count; i++)
            {
                Rectangle c = LayCot(i, max);
                if (e.X >= c.X && e.X <= c.Right && e.Y >= VungVe.Y && e.Y <= VungVe.Bottom) tro = i;
            }
            if (tro != _cotDangTro)
            {
                _cotDangTro = tro;
                Invalidate();
                if (tro >= 0)
                    _toolTip.SetToolTip(this, $"{_duLieu[tro].Nhan}: {DinhDang.Tien(_duLieu[tro].DoanhThu)} ({_duLieu[tro].SoHoaDon} hóa đơn)");
                else
                    _toolTip.SetToolTip(this, "");
            }
        }

        // Lam tron gia tri lon nhat de truc doc dep hon
        private static decimal LamTronTren(decimal v)
        {
            if (v <= 0) return 1;
            double mu = Math.Pow(10, Math.Floor(Math.Log10((double)v)));
            double kq = Math.Ceiling((double)v / mu) * mu;
            return (decimal)kq;
        }

        private static string RutGon(decimal v)
        {
            if (v >= 1000000) return (v / 1000000m).ToString("0.#") + "tr";
            if (v >= 1000) return (v / 1000m).ToString("0") + "k";
            return v.ToString("0");
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            Rectangle khung = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Theme.BoGoc(khung, 12))
            using (SolidBrush nen = new SolidBrush(Theme.Trang))
            using (Pen vien = new Pen(Theme.Vien))
            {
                g.FillPath(nen, path);
                g.DrawPath(vien, path);
            }
            using (Font f = new Font("Segoe UI Semibold", 11F))
                TextRenderer.DrawText(g, _tieuDe, f, new Point(18, 14), Theme.ChuDam);

            Rectangle v = VungVe;
            if (_duLieu.Count == 0)
            {
                TextRenderer.DrawText(g, "Chưa có dữ liệu", Font, v, Theme.ChuPhu,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            decimal max = LamTronTren(_duLieu.Max(x => x.DoanhThu));
            using (Font fNho = new Font("Segoe UI", 8.5F))
            using (Pen luoi = new Pen(Color.FromArgb(240, 233, 226)))
            {
                // 4 duong luoi ngang
                for (int i = 0; i <= 4; i++)
                {
                    int y = v.Bottom - v.Height * i / 4;
                    g.DrawLine(luoi, v.X, y, v.Right, y);
                    TextRenderer.DrawText(g, RutGon(max * i / 4), fNho, new Rectangle(0, y - 9, v.X - 8, 18), Theme.ChuPhu,
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }

                int buocNhan = Math.Max(1, (int)Math.Ceiling(_duLieu.Count / (v.Width / 45.0)));
                for (int i = 0; i < _duLieu.Count; i++)
                {
                    Rectangle c = LayCot(i, max);
                    Color mau = i == _cotDangTro ? Theme.CafeDam : Theme.Cafe;
                    if (c.Height > 0)
                    {
                        using (GraphicsPath p = Theme.BoGoc(c, Math.Min(4, c.Width / 3)))
                        using (SolidBrush b = new SolidBrush(mau))
                            g.FillPath(b, p);
                    }
                    if (i % buocNhan == 0)
                    {
                        float rongMoi = (float)v.Width / _duLieu.Count;
                        var oNhan = new Rectangle((int)(v.X + rongMoi * i - 10), v.Bottom + 6, (int)rongMoi + 20, 18);
                        TextRenderer.DrawText(g, _duLieu[i].Nhan, fNho, oNhan, Theme.ChuPhu, TextFormatFlags.HorizontalCenter);
                    }
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _toolTip.Dispose();
            base.Dispose(disposing);
        }
    }
}
