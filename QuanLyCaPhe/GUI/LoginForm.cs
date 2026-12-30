using System.Runtime.InteropServices;
using QuanLyCaPhe.BUS;
using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.GUI
{
    public partial class LoginForm : Form
    {
        private readonly TaiKhoanBUS _taiKhoanBus = new TaiKhoanBUS();
        private int _soLanSai;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            picLogo.Image = TaiNguyen.LayLogo(TaiNguyen.LogoDayDuNenToi);
            Icon = TaiNguyen.LayIcon();
            txtTenDangNhap.Focus();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            lblLoi.Text = "";
            try
            {
                Cursor = Cursors.WaitCursor;
                _taiKhoanBus.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
                DialogResult = DialogResult.OK;
            }
            catch (NghiepVuException ex)
            {
                _soLanSai++;
                lblLoi.Text = ex.Message;
                txtMatKhau.Clear();
                txtMatKhau.Focus();
                // sai nhieu lan thi tam khoa nut 3 giay
                if (_soLanSai >= 5)
                {
                    btnDangNhap.Enabled = false;
                    lblLoi.Text = "Bạn đã nhập sai nhiều lần, vui lòng thử lại sau 3 giây.";
                    var t = new System.Windows.Forms.Timer { Interval = 3000 };
                    t.Tick += (s, a) => { btnDangNhap.Enabled = true; _soLanSai = 0; lblLoi.Text = ""; t.Dispose(); };
                    t.Start();
                }
            }
            catch (Exception ex)
            {
                lblLoi.Text = "Không thể đăng nhập: " + ex.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void txt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) btnThoat_Click(sender, e);
        }

        // Cho phep keo form khong vien bang chuot
        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private void KeoForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(Handle, 0xA1, 0x2, 0);
        }
    }
}
