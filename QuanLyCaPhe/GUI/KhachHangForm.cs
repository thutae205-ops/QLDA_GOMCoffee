using QuanLyCaPhe.BUS;
using QuanLyCaPhe.GUI.Dialogs;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI
{
    public partial class KhachHangForm : Form
    {
        private readonly KhachHangBUS _bus = new KhachHangBUS();

        public KhachHangForm()
        {
            InitializeComponent();
        }

        private void KhachHangForm_Load(object sender, EventArgs e)
        {
            Theme.DinhDangBang(dgvKhachHang);
            Theme.ThemCot(dgvKhachHang, "MaKH", "Mã", 35);
            Theme.ThemCot(dgvKhachHang, "HoTen", "Họ tên", 120);
            Theme.ThemCot(dgvKhachHang, "SoDienThoai", "Số điện thoại", 85);
            Theme.ThemCot(dgvKhachHang, "DiemTichLuy", "Điểm", 45, null, true);
            Theme.ThemCot(dgvKhachHang, "HangThanhVien", "Hạng", 45);
            Theme.ThemCot(dgvKhachHang, "SoLanMua", "Lần mua", 50, null, true);
            Theme.ThemCot(dgvKhachHang, "TongChiTieu", "Tổng chi tiêu", 85, "#,##0 đ", true);

            Theme.DinhDangBang(dgvLichSu);
            Theme.ThemCot(dgvLichSu, "MaHD", "Mã HĐ", 45);
            Theme.ThemCot(dgvLichSu, "ThoiGianThanhToan", "Ngày", 90, "dd/MM/yyyy HH:mm");
            Theme.ThemCot(dgvLichSu, "ThanhTien", "Thành tiền", 75, "#,##0", true);

            // Nhan vien duoc them/sua, chi Admin duoc xoa khach hang
            btnXoa.Enabled = PhienDangNhap.LaAdmin;
            TaiDuLieu();
        }

        private void TaiDuLieu(int chonMa = 0)
        {
            try
            {
                List<KhachHang> ds = _bus.TimKiem(txtTimKiem.TuKhoa);
                dgvKhachHang.DataSource = ds;
                lblTongSo.Text = $"Tổng: {ds.Count} khách hàng  •  Tổng chi tiêu: {DinhDang.Tien(ds.Sum(k => k.TongChiTieu))}";
                dgvKhachHang.ClearSelection();
                foreach (DataGridViewRow r in dgvKhachHang.Rows)
                {
                    if (((KhachHang)r.DataBoundItem).MaKH == chonMa)
                    {
                        r.Selected = true;
                        dgvKhachHang.CurrentCell = r.Cells[0];
                        return;
                    }
                }
                XoaO();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void txtTimKiem_TimKiem(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private KhachHang DongDangChon()
        {
            return dgvKhachHang.SelectedRows.Count > 0 ? dgvKhachHang.SelectedRows[0].DataBoundItem as KhachHang : null;
        }

        private void dgvKhachHang_SelectionChanged(object sender, EventArgs e)
        {
            KhachHang kh = DongDangChon();
            if (kh == null) return;
            txtTen.Text = kh.HoTen;
            txtSdt.Text = kh.SoDienThoai;
            txtEmail.Text = kh.Email;
            txtGhiChu.Text = kh.GhiChu;
            lblLichSu.Text = $"Lịch sử mua hàng ({kh.SoLanMua} lần • {DinhDang.Tien(kh.TongChiTieu)})";
            try
            {
                dgvLichSu.DataSource = _bus.LichSuMuaHang(kh.MaKH);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private KhachHang DocO()
        {
            var kh = new KhachHang(txtTen.Text, txtSdt.Text);
            kh.Email = txtEmail.Text;
            kh.GhiChu = KiemTraDuLieu.ChuanHoa(txtGhiChu.Text);
            return kh;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int ma = _bus.Them(DocO());
                ThongBao.ThanhCong("Đã thêm khách hàng.");
                TaiDuLieu(ma);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            KhachHang chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn khách hàng cần sửa.");
                return;
            }
            try
            {
                KhachHang kh = DocO();
                kh.MaKH = chon.MaKH;
                _bus.Sua(kh);
                ThongBao.ThanhCong("Đã cập nhật khách hàng.");
                TaiDuLieu(kh.MaKH);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            KhachHang chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn khách hàng cần xóa.");
                return;
            }
            if (!ThongBao.XacNhan($"Xóa khách hàng \"{chon.HoTen}\"?\nCác hóa đơn cũ vẫn được giữ lại nhưng không còn gắn với khách này.")) return;
            try
            {
                _bus.Xoa(chon.MaKH);
                ThongBao.ThanhCong("Đã xóa khách hàng.");
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.TuKhoa = "";
            TaiDuLieu();
        }

        private void XoaO()
        {
            txtTen.Clear();
            txtSdt.Clear();
            txtEmail.Clear();
            txtGhiChu.Clear();
            dgvLichSu.DataSource = null;
            lblLichSu.Text = "Lịch sử mua hàng";
        }
    }
}
