using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace QuanLyCaPhe.GUI.Controls
{
    // O tim kiem co icon kinh lup va chu goi y, tu bao su kien sau khi ngung go
    public class OTimKiem : UserControl
    {
        private readonly TextBox _txt = new TextBox();
        private readonly System.Windows.Forms.Timer _hen = new System.Windows.Forms.Timer();

        public event EventHandler TimKiem;

        public OTimKiem()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(280, 38);
            BackColor = Theme.NenSang;
            _txt.BorderStyle = BorderStyle.None;
            _txt.Font = new Font("Segoe UI", 10.5F);
            _txt.BackColor = Theme.Trang;
            _txt.ForeColor = Theme.ChuDam;
            _txt.PlaceholderText = "Tìm kiếm...";
            Controls.Add(_txt);
            _hen.Interval = 350;
            _hen.Tick += (s, e) => { _hen.Stop(); TimKiem?.Invoke(this, EventArgs.Empty); };
            _txt.TextChanged += (s, e) => { _hen.Stop(); _hen.Start(); };
            _txt.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    _hen.Stop();
                    e.SuppressKeyPress = true;
                    TimKiem?.Invoke(this, EventArgs.Empty);
                }
            };
            CanChinh();
        }

        [Category("GOM Coffee"), DefaultValue("Tìm kiếm...")]
        public string GoiY
        {
            get => _txt.PlaceholderText;
            set => _txt.PlaceholderText = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TuKhoa
        {
            get => _txt.Text.Trim();
            set => _txt.Text = value;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CanChinh();
        }

        private void CanChinh()
        {
            _txt.Location = new Point(38, (Height - _txt.Height) / 2);
            _txt.Width = Math.Max(Width - 50, 20);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            using (GraphicsPath p = Theme.BoGoc(new Rectangle(0, 0, Width - 1, Height - 1), 8))
            using (SolidBrush b = new SolidBrush(Theme.Trang))
            using (Pen vien = new Pen(_txt.Focused ? Theme.CafeNhat : Theme.Vien))
            {
                g.FillPath(b, p);
                g.DrawPath(vien, p);
            }
            using (Font f = new Font(Theme.FontIcon, 10F))
                TextRenderer.DrawText(g, Theme.Icon.TimKiem, f, new Rectangle(10, 0, 24, Height), Theme.ChuPhu,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _hen.Dispose();
            base.Dispose(disposing);
        }
    }
}
