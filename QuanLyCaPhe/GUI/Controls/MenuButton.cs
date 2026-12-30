using System.ComponentModel;

namespace QuanLyCaPhe.GUI.Controls
{
    // Nut menu o sidebar ben trai
    public class MenuButton : Control
    {
        private bool _dangChon;
        private bool _dangHover;
        private string _icon = "";

        public MenuButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Size = new Size(220, 44);
            Font = new Font("Segoe UI", 10.5F);
            ForeColor = Theme.Kem;
            BackColor = Theme.CafeDam;
            Cursor = Cursors.Hand;
        }

        [Category("GOM Coffee"), DefaultValue("")]
        public string Icon
        {
            get => _icon;
            set { _icon = value ?? ""; Invalidate(); }
        }

        [Category("GOM Coffee"), DefaultValue(false)]
        public bool DangChon
        {
            get => _dangChon;
            set { _dangChon = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _dangHover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _dangHover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color nen = BackColor;
            Color chu = ForeColor;
            if (_dangChon)
            {
                nen = Theme.Cafe;
                chu = Color.White;
            }
            else if (_dangHover)
            {
                nen = Color.FromArgb(85, 58, 50);
            }
            g.Clear(nen);
            if (_dangChon)
            {
                using (SolidBrush b = new SolidBrush(Theme.Kem))
                    g.FillRectangle(b, 0, 0, 4, Height);
            }
            using (Font f = new Font(Theme.FontIcon, 12F))
            {
                TextRenderer.DrawText(g, _icon, f, new Rectangle(20, 0, 30, Height), chu,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            }
            TextRenderer.DrawText(g, Text, Font, new Rectangle(56, 0, Width - 60, Height), chu,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }
    }
}
