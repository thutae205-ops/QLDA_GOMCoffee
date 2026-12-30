using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.GUI.Dialogs
{
    // Hop thoai nho de nhap 1 gia tri (ly do huy, ten khach, so luong kiem ke...)
    public partial class NhapLieuForm : Form
    {
        private bool _laSo;

        public NhapLieuForm()
        {
            InitializeComponent();
        }

        public string GiaTri => txtGiaTri.Text.Trim();

        private void btnDongY_Click(object sender, EventArgs e)
        {
            if (GiaTri == "")
            {
                ThongBao.CanhBao("Vui lòng nhập thông tin.");
                return;
            }
            if (_laSo && !decimal.TryParse(GiaTri.Replace(",", "."), System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.InvariantCulture, out _))
            {
                ThongBao.CanhBao("Vui lòng nhập một số hợp lệ (dùng dấu chấm cho phần thập phân).");
                return;
            }
            DialogResult = DialogResult.OK;
        }

        // Tra ve null neu nguoi dung bam Huy
        public static string NhapChuoi(string tieuDe, string noiDung, string macDinh)
        {
            using (var f = new NhapLieuForm())
            {
                f.Text = tieuDe;
                f.lblNoiDung.Text = noiDung;
                f.txtGiaTri.Text = macDinh;
                return f.ShowDialog() == DialogResult.OK ? f.GiaTri : null;
            }
        }

        public static decimal? NhapSo(string tieuDe, string noiDung, decimal macDinh)
        {
            using (var f = new NhapLieuForm())
            {
                f._laSo = true;
                f.Text = tieuDe;
                f.lblNoiDung.Text = noiDung;
                f.txtGiaTri.Text = macDinh.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
                if (f.ShowDialog() != DialogResult.OK) return null;
                return decimal.Parse(f.GiaTri.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture);
            }
        }
    }
}
