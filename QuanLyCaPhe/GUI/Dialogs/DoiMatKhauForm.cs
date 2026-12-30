using QuanLyCaPhe.BUS;

namespace QuanLyCaPhe.GUI.Dialogs
{
    public partial class DoiMatKhauForm : Form
    {
        private readonly TaiKhoanBUS _bus = new TaiKhoanBUS();

        public DoiMatKhauForm()
        {
            InitializeComponent();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                _bus.DoiMatKhau(txtMatKhauCu.Text, txtMatKhauMoi.Text, txtXacNhan.Text);
                ThongBao.ThanhCong("Đổi mật khẩu thành công.");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }
    }
}
