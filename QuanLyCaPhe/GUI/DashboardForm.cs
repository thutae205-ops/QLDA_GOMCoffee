using QuanLyCaPhe.BUS;
using QuanLyCaPhe.GUI.Dialogs;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI
{
    public partial class DashboardForm : Form
    {
        private readonly ThongKeBUS _thongKeBus = new ThongKeBUS();
        private readonly HoaDonBUS _hoaDonBus = new HoaDonBUS();
        private readonly MainForm _main;

        // Constructor rong de Designer cua Visual Studio mo duoc form
        public DashboardForm()
        {
            InitializeComponent();
        }

        public DashboardForm(MainForm main) : this()
        {
            _main = main;
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            Theme.DinhDangBang(dgvHoaDon);
            Theme.ThemCot(dgvHoaDon, "MaHD", "Mã HĐ", 50);
            Theme.ThemCot(dgvHoaDon, "TenBan", "Bàn", 55);
            Theme.ThemCot(dgvHoaDon, "ThoiGianThanhToan", "Giờ", 55, "HH:mm dd/MM");
            Theme.ThemCot(dgvHoaDon, "ThanhTien", "Thành tiền", 80, "#,##0 đ", true);
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                TongQuanDashboard tq = _thongKeBus.LayTongQuan();
                theDoanhThu.GiaTri = DinhDang.Tien(tq.DoanhThuHomNay);
                theHoaDon.GiaTri = tq.SoHoaDonHomNay.ToString();
                theBan.GiaTri = $"{tq.SoBanDangDung} / {tq.TongSoBan}";
                theSanPham.GiaTri = tq.SoSanPhamDangBan.ToString();

                // Chi Admin moi quan ly kho nen chi Admin thay canh bao
                lblCanhBao.Visible = PhienDangNhap.LaAdmin && tq.SoNguyenLieuSapHet > 0;
                lblCanhBao.Text = $"Có {tq.SoNguyenLieuSapHet} nguyên liệu sắp hết hoặc đã hết, vui lòng kiểm tra kho và lập phiếu nhập.";

                bieuDo.HienThi(_thongKeBus.DoanhThu7Ngay());
                dgvHoaDon.DataSource = _hoaDonBus.LayGanDay(12);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void btnBanHang_Click(object sender, EventArgs e)
        {
            _main?.MoChucNang(ChucNang.BanHang);
        }
    }
}
