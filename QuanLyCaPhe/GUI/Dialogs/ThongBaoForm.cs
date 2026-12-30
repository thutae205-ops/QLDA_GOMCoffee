using QuanLyCaPhe.GUI.Controls;

namespace QuanLyCaPhe.GUI.Dialogs
{
    public enum LoaiThongBao
    {
        ThongTin,
        ThanhCong,
        CanhBao,
        Loi,
        XacNhan
    }

    // Hop thoai thong bao thay cho MessageBox mac dinh
    public partial class ThongBaoForm : Form
    {
        public ThongBaoForm()
        {
            InitializeComponent();
        }

        public ThongBaoForm(string noiDung, string tieuDe, LoaiThongBao loai) : this()
        {
            lblNoiDung.Text = noiDung;
            lblTieuDe.Text = tieuDe;
            btnHuy.Visible = loai == LoaiThongBao.XacNhan;
            btnDongY.Text = loai == LoaiThongBao.XacNhan ? "Đồng ý" : "Đóng";

            switch (loai)
            {
                case LoaiThongBao.ThanhCong:
                    lblIcon.Text = "\uE73E"; lblIcon.ForeColor = Theme.XanhLa; break;
                case LoaiThongBao.CanhBao:
                    lblIcon.Text = Theme.Icon.CanhBao; lblIcon.ForeColor = Theme.Cam; break;
                case LoaiThongBao.Loi:
                    lblIcon.Text = "\uEA39"; lblIcon.ForeColor = Theme.Do; btnDongY.Kieu = KieuNut.Nguy; break;
                case LoaiThongBao.XacNhan:
                    lblIcon.Text = "\uE9CE"; lblIcon.ForeColor = Theme.Cafe; break;
                default:
                    lblIcon.Text = Theme.Icon.ThongTin; lblIcon.ForeColor = Theme.XanhDuong; break;
            }

            // noi dung dai thi tu tang chieu cao
            Size can = TextRenderer.MeasureText(noiDung, lblNoiDung.Font, new Size(lblNoiDung.Width, 1000), TextFormatFlags.WordBreak);
            if (can.Height > lblNoiDung.Height)
                Height += can.Height - lblNoiDung.Height + 6;
            lblNoiDung.Height = Math.Max(lblNoiDung.Height, can.Height + 6);
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void ThongBaoForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnDongY.PerformClick();
            if (e.KeyCode == Keys.Escape) DialogResult = btnHuy.Visible ? DialogResult.Cancel : DialogResult.OK;
        }
    }

    // Ham goi nhanh hop thoai thong bao
    public static class ThongBao
    {
        private static DialogResult Hien(string noiDung, string tieuDe, LoaiThongBao loai)
        {
            using (var f = new ThongBaoForm(noiDung, tieuDe, loai))
            {
                Form chu = Form.ActiveForm;
                if (chu == null || chu.IsDisposed || !chu.Visible)
                {
                    f.StartPosition = FormStartPosition.CenterScreen;
                    return f.ShowDialog();
                }
                return f.ShowDialog(chu);
            }
        }

        public static void ThongTin(string noiDung) => Hien(noiDung, "Thông báo", LoaiThongBao.ThongTin);
        public static void ThanhCong(string noiDung) => Hien(noiDung, "Thành công", LoaiThongBao.ThanhCong);
        public static void CanhBao(string noiDung) => Hien(noiDung, "Cảnh báo", LoaiThongBao.CanhBao);
        public static void Loi(string noiDung) => Hien(noiDung, "Có lỗi xảy ra", LoaiThongBao.Loi);

        public static bool XacNhan(string noiDung, string tieuDe = "Xác nhận")
        {
            return Hien(noiDung, tieuDe, LoaiThongBao.XacNhan) == DialogResult.OK;
        }

        // Loi nghiep vu hien canh bao, loi khac hien loi
        public static void BaoLoi(Exception ex)
        {
            if (ex is Helpers.NghiepVuException)
                CanhBao(ex.Message);
            else
                Loi(ex.Message);
        }
    }
}
