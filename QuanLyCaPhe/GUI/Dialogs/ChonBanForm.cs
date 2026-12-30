using QuanLyCaPhe.GUI.Controls;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI.Dialogs
{
    // Hop thoai chon ban dich khi chuyen ban / gop ban
    public partial class ChonBanForm : Form
    {
        private OBan _oDangChon;

        public ChonBanForm()
        {
            InitializeComponent();
        }

        public ChonBanForm(List<Ban> dsBan, string tieuDe) : this()
        {
            lblTieuDe.Text = tieuDe;
            Text = tieuDe;
            foreach (Ban b in dsBan)
            {
                var o = new OBan { Ban = b, Size = new Size(100, 78) };
                o.Click += (s, e) => Chon((OBan)s);
                o.DoubleClick += (s, e) => { Chon((OBan)s); btnDongY_Click(s, e); };
                flpBan.Controls.Add(o);
            }
        }

        public Ban BanDaChon => _oDangChon?.Ban;

        private void Chon(OBan o)
        {
            if (_oDangChon != null) _oDangChon.DangChon = false;
            _oDangChon = o;
            o.DangChon = true;
            lblDaChon.Text = "Đã chọn: " + o.Ban.TenBan;
            btnDongY.Enabled = true;
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            if (_oDangChon != null) DialogResult = DialogResult.OK;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
