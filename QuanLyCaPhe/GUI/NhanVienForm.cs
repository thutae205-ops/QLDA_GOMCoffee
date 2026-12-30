using QuanLyCaPhe.BUS;
using QuanLyCaPhe.GUI.Dialogs;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI
{
    public partial class NhanVienForm : Form
    {
        private readonly NhanVienBUS _bus = new NhanVienBUS();
        private bool _dangTai = true;

        public NhanVienForm()
        {
            InitializeComponent();
        }

        private void NhanVienForm_Load(object sender, EventArgs e)
        {
            Theme.DinhDangBang(dgvNhanVien);
            Theme.ThemCot(dgvNhanVien, "MaNV", "Mã", 35);
            Theme.ThemCot(dgvNhanVien, "HoTen", "Họ tên", 120);
            Theme.ThemCot(dgvNhanVien, "GioiTinh", "Giới tính", 50);
            Theme.ThemCot(dgvNhanVien, "SoDienThoai", "Số điện thoại", 80);
            Theme.ThemCot(dgvNhanVien, "ChucVu", "Chức vụ", 65);
            Theme.ThemCot(dgvNhanVien, "Luong", "Lương", 75, "#,##0", true);
            Theme.ThemCot(dgvNhanVien, "NgayVaoLam", "Ngày vào làm", 75, "dd/MM/yyyy");
            Theme.ThemCot(dgvNhanVien, "TrangThaiText", "Trạng thái", 60);

            cboGioiTinh.Items.AddRange(NhanVien.DanhSachGioiTinh);
            cboChucVu.Items.AddRange(NhanVien.DanhSachChucVu);
            dtpNgaySinh.MaxDate = DateTime.Today;
            dtpNgayVaoLam.MaxDate = DateTime.Today;
            cboLocTrangThai.SelectedIndex = 0;
            _dangTai = false;
            TaiDuLieu();
        }

        private void BoLoc_Changed(object sender, EventArgs e)
        {
            if (!_dangTai) TaiDuLieu();
        }

        private void TaiDuLieu(int chonMa = 0)
        {
            try
            {
                bool? dangLam = null;
                if (cboLocTrangThai.SelectedIndex == 1) dangLam = true;
                if (cboLocTrangThai.SelectedIndex == 2) dangLam = false;
                List<NhanVien> ds = _bus.TimKiem(txtTimKiem.TuKhoa, dangLam);
                dgvNhanVien.DataSource = ds;
                lblTongSo.Text = $"Tổng: {ds.Count} nhân viên  •  Đang làm: {ds.Count(n => n.DangLam)}";
                dgvNhanVien.ClearSelection();
                foreach (DataGridViewRow r in dgvNhanVien.Rows)
                {
                    if (((NhanVien)r.DataBoundItem).MaNV == chonMa)
                    {
                        r.Selected = true;
                        dgvNhanVien.CurrentCell = r.Cells[0];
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

        private NhanVien DongDangChon()
        {
            return dgvNhanVien.SelectedRows.Count > 0 ? dgvNhanVien.SelectedRows[0].DataBoundItem as NhanVien : null;
        }

        private void dgvNhanVien_SelectionChanged(object sender, EventArgs e)
        {
            NhanVien nv = DongDangChon();
            if (nv == null) return;
            txtTen.Text = nv.HoTen;
            cboGioiTinh.Text = nv.GioiTinh;
            if (nv.NgaySinh.HasValue)
            {
                dtpNgaySinh.Value = nv.NgaySinh.Value;
                dtpNgaySinh.Checked = true;
            }
            else
            {
                dtpNgaySinh.Checked = false;
            }
            txtSdt.Text = nv.SoDienThoai;
            txtEmail.Text = nv.Email;
            txtDiaChi.Text = nv.DiaChi;
            cboChucVu.Text = nv.ChucVu;
            numLuong.Value = Math.Min(nv.Luong, numLuong.Maximum);
            dtpNgayVaoLam.Value = nv.NgayVaoLam > dtpNgayVaoLam.MaxDate ? dtpNgayVaoLam.MaxDate : nv.NgayVaoLam;
            chkDangLam.Checked = nv.DangLam;
        }

        private void dgvNhanVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvNhanVien.Rows[e.RowIndex].DataBoundItem is NhanVien nv && !nv.DangLam)
                e.CellStyle.ForeColor = Theme.ChuPhu;
        }

        private NhanVien DocO()
        {
            var nv = new NhanVien(txtTen.Text, txtSdt.Text, cboChucVu.Text);
            nv.GioiTinh = cboGioiTinh.Text;
            nv.NgaySinh = dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date : (DateTime?)null;
            nv.Email = txtEmail.Text;
            nv.DiaChi = KiemTraDuLieu.ChuanHoa(txtDiaChi.Text);
            nv.Luong = numLuong.Value;
            nv.NgayVaoLam = dtpNgayVaoLam.Value.Date;
            nv.DangLam = chkDangLam.Checked;
            return nv;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int ma = _bus.Them(DocO());
                ThongBao.ThanhCong("Đã thêm nhân viên mới.");
                TaiDuLieu(ma);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            NhanVien chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn nhân viên cần sửa.");
                return;
            }
            try
            {
                NhanVien nv = DocO();
                nv.MaNV = chon.MaNV;
                _bus.Sua(nv);
                ThongBao.ThanhCong("Đã cập nhật thông tin nhân viên.");
                TaiDuLieu(nv.MaNV);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            NhanVien chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn nhân viên cần xóa.");
                return;
            }
            if (!ThongBao.XacNhan($"Xóa nhân viên \"{chon.HoTen}\"?\nNếu nhân viên đã có hóa đơn, phiếu nhập hoặc tài khoản thì sẽ chuyển sang trạng thái Đã nghỉ.")) return;
            try
            {
                bool daXoa = _bus.Xoa(chon.MaNV);
                ThongBao.ThanhCong(daXoa ? "Đã xóa nhân viên." : "Nhân viên đã có dữ liệu liên quan nên được chuyển sang trạng thái Đã nghỉ.");
                TaiDuLieu(daXoa ? 0 : chon.MaNV);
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

        private void XoaO()
        {
            txtTen.Clear();
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Value = DateTime.Today.AddYears(-20);
            dtpNgaySinh.Checked = false;
            txtSdt.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            cboChucVu.SelectedIndex = 3;
            numLuong.Value = 6000000;
            dtpNgayVaoLam.Value = DateTime.Today;
            chkDangLam.Checked = true;
        }
    }
}
