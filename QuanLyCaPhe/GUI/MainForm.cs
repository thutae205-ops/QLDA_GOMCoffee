using QuanLyCaPhe.BUS;
using QuanLyCaPhe.GUI.Controls;
using QuanLyCaPhe.GUI.Dialogs;
using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.GUI
{
    public partial class MainForm : Form
    {
        private Form _formHienTai;
        private MenuButton _menuDangChon;

        public MainForm()
        {
            InitializeComponent();
        }

        // Program dung co nay de biet nen mo lai man hinh dang nhap hay thoat
        public bool DaDangXuat { get; private set; }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Icon = TaiNguyen.LayIcon();
            picLogo.Image = TaiNguyen.LayLogo(TaiNguyen.LogoCocNenToi);

            var tk = PhienDangNhap.TaiKhoanHienTai;
            lblTenNguoiDung.Text = tk.TenHienThi;
            lblVaiTro.Text = tk.TenVaiTro + " • " + tk.TenDangNhap;
            lblAvatar.Text = tk.TenHienThi.Trim().Split(' ').Last().Substring(0, 1).ToUpper();
            BoTronAvatar();

            // An cac menu khong co quyen
            foreach (MenuButton m in flpMenu.Controls.OfType<MenuButton>())
                m.Visible = PhanQuyenBUS.CoQuyen(LayChucNang(m));

            tmrDongHo_Tick(null, EventArgs.Empty);
            tmrDongHo.Start();
            MoChucNang(ChucNang.TongQuan);
        }

        private void BoTronAvatar()
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, lblAvatar.Width, lblAvatar.Height);
            lblAvatar.Region = new Region(path);
        }

        private static ChucNang LayChucNang(MenuButton m)
        {
            return Enum.Parse<ChucNang>(m.Tag.ToString());
        }

        private void Menu_Click(object sender, EventArgs e)
        {
            MoChucNang(LayChucNang((MenuButton)sender));
        }

        // Mo 1 man hinh chuc nang vao vung noi dung ben phai
        public void MoChucNang(ChucNang cn)
        {
            if (!PhanQuyenBUS.CoQuyen(cn))
            {
                ThongBao.CanhBao("Bạn không có quyền sử dụng chức năng này.");
                return;
            }
            if (_formHienTai is IKiemTraDong kt && !kt.ChoPhepDong()) return;

            Form f;
            try
            {
                f = TaoForm(cn);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
                return;
            }

            if (_formHienTai != null)
            {
                _formHienTai.Close();
                _formHienTai.Dispose();
            }
            _formHienTai = f;
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(f);
            f.Show();

            MenuButton menu = flpMenu.Controls.OfType<MenuButton>().First(m => LayChucNang(m) == cn);
            if (_menuDangChon != null) _menuDangChon.DangChon = false;
            menu.DangChon = true;
            _menuDangChon = menu;
            lblTieuDeTrang.Text = menu.Text;
        }

        private Form TaoForm(ChucNang cn)
        {
            switch (cn)
            {
                case ChucNang.BanHang: return new OrderForm();
                case ChucNang.HoaDon: return new HoaDonForm();
                case ChucNang.KhachHang: return new KhachHangForm();
                case ChucNang.Ban: return new BanForm();
                case ChucNang.DanhMuc: return new DanhMucForm();
                case ChucNang.SanPham: return new SanPhamForm();
                case ChucNang.KhuyenMai: return new KhuyenMaiForm();
                case ChucNang.NguyenLieu: return new NguyenLieuForm();
                case ChucNang.NhapKho: return new NhapKhoForm();
                case ChucNang.NhanVien: return new NhanVienForm();
                case ChucNang.TaiKhoan: return new TaiKhoanForm();
                case ChucNang.ThongKe: return new ThongKeForm();
                default: return new DashboardForm(this);
            }
        }

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            using (var f = new DoiMatKhauForm())
                f.ShowDialog(this);
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (!ThongBao.XacNhan("Bạn có chắc muốn đăng xuất?", "Đăng xuất")) return;
            if (_formHienTai is IKiemTraDong kt && !kt.ChoPhepDong()) return;
            _formHienTai = null;
            new TaiKhoanBUS().DangXuat();
            DaDangXuat = true;
            Close();
        }

        // Nut menu luon rong bang vung chua, tranh hien thanh cuon ngang
        private void flpMenu_ClientSizeChanged(object sender, EventArgs e)
        {
            foreach (Control c in flpMenu.Controls)
                c.Width = flpMenu.ClientSize.Width;
        }

        private void tmrDongHo_Tick(object sender, EventArgs e)
        {
            lblThoiGian.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy  HH:mm:ss", DinhDang.VietNam);
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            using (Pen p = new Pen(Theme.Vien))
                e.Graphics.DrawLine(p, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Form con (vd: dang order chua luu) co the huy viec dong
            if (_formHienTai is IKiemTraDong kt && !kt.ChoPhepDong())
            {
                e.Cancel = true;
                DaDangXuat = false;
                return;
            }
            tmrDongHo.Stop();
            if (!DaDangXuat) PhienDangNhap.DangXuat();
        }
    }

    // Form nao can hoi truoc khi dong (vd: con du lieu chua luu) thi cai interface nay
    public interface IKiemTraDong
    {
        bool ChoPhepDong();
    }
}
