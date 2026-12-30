using QuanLyCaPhe.BUS;
using QuanLyCaPhe.GUI.Dialogs;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI
{
    public partial class TaiKhoanForm : Form
    {
        private readonly TaiKhoanBUS _bus = new TaiKhoanBUS();

        // Muc "khong gan nhan vien" cho combo nhan vien
        private class MucNhanVien
        {
            public int? MaNV { get; set; }
            public string Ten { get; set; }
            public override string ToString() => Ten;
        }

        public TaiKhoanForm()
        {
            InitializeComponent();
        }

        private void TaiKhoanForm_Load(object sender, EventArgs e)
        {
            Theme.DinhDangBang(dgvTaiKhoan);
            Theme.ThemCot(dgvTaiKhoan, "MaTK", "Mã", 35);
            Theme.ThemCot(dgvTaiKhoan, "TenDangNhap", "Tên đăng nhập", 90);
            Theme.ThemCot(dgvTaiKhoan, "TenNhanVien", "Nhân viên", 120);
            Theme.ThemCot(dgvTaiKhoan, "TenVaiTro", "Vai trò", 80);
            Theme.ThemCot(dgvTaiKhoan, "TrangThaiText", "Trạng thái", 65);
            Theme.ThemCot(dgvTaiKhoan, "NgayTao", "Ngày tạo", 80, "dd/MM/yyyy");
            TaiDuLieu();
        }

        private void TaiDuLieu(int chonMa = 0)
        {
            try
            {
                List<TaiKhoan> ds = _bus.LayTatCa();
                dgvTaiKhoan.DataSource = ds;
                lblTongSo.Text = $"Tổng: {ds.Count} tài khoản  •  Admin: {ds.Count(t => t.LaAdmin)}  •  Đang khóa: {ds.Count(t => !t.DangHoatDong)}";
                dgvTaiKhoan.ClearSelection();
                foreach (DataGridViewRow r in dgvTaiKhoan.Rows)
                {
                    if (((TaiKhoan)r.DataBoundItem).MaTK == chonMa)
                    {
                        r.Selected = true;
                        dgvTaiKhoan.CurrentCell = r.Cells[0];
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

        // Nap danh sach nhan vien chua co tai khoan (giu lai nhan vien dang gan)
        private void NapNhanVien(int? giuLaiMaNV)
        {
            var ds = new List<MucNhanVien> { new MucNhanVien { MaNV = null, Ten = "(Không gắn nhân viên)" } };
            foreach (NhanVien nv in _bus.LayNhanVienChuaCoTaiKhoan(giuLaiMaNV))
                ds.Add(new MucNhanVien { MaNV = nv.MaNV, Ten = nv.ThongTinNgan() });
            cboNhanVien.DataSource = ds;
            cboNhanVien.SelectedItem = ds.FirstOrDefault(m => m.MaNV == giuLaiMaNV) ?? ds[0];
        }

        private TaiKhoan DongDangChon()
        {
            return dgvTaiKhoan.SelectedRows.Count > 0 ? dgvTaiKhoan.SelectedRows[0].DataBoundItem as TaiKhoan : null;
        }

        private void dgvTaiKhoan_SelectionChanged(object sender, EventArgs e)
        {
            TaiKhoan tk = DongDangChon();
            if (tk == null) return;
            try
            {
                NapNhanVien(tk.MaNV);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
            txtTenDangNhap.Text = tk.TenDangNhap;
            txtTenDangNhap.ReadOnly = true;
            txtMatKhau.Clear();
            txtMatKhau.Enabled = false;
            cboVaiTro.SelectedIndex = tk.LaAdmin ? 0 : 1;
            chkHoatDong.Checked = tk.DangHoatDong;
        }

        private void dgvTaiKhoan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvTaiKhoan.Rows[e.RowIndex].DataBoundItem is TaiKhoan tk && !tk.DangHoatDong)
                e.CellStyle.ForeColor = Theme.Do;
        }

        private TaiKhoan DocO()
        {
            return new TaiKhoan
            {
                TenDangNhap = txtTenDangNhap.Text.Trim(),
                VaiTro = cboVaiTro.SelectedIndex == 0 ? VaiTro.Admin : VaiTro.NhanVien,
                MaNV = (cboNhanVien.SelectedItem as MucNhanVien)?.MaNV,
                DangHoatDong = chkHoatDong.Checked
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenDangNhap.ReadOnly)
            {
                ThongBao.CanhBao("Bấm \"Làm mới\" để nhập tài khoản mới.");
                return;
            }
            try
            {
                int ma = _bus.Them(DocO(), txtMatKhau.Text);
                ThongBao.ThanhCong("Đã tạo tài khoản.");
                TaiDuLieu(ma);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            TaiKhoan chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn tài khoản cần cập nhật.");
                return;
            }
            try
            {
                TaiKhoan tk = DocO();
                tk.MaTK = chon.MaTK;
                _bus.CapNhat(tk);
                ThongBao.ThanhCong("Đã cập nhật tài khoản.");
                TaiDuLieu(tk.MaTK);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            TaiKhoan chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn tài khoản cần xóa.");
                return;
            }
            if (!ThongBao.XacNhan($"Xóa tài khoản \"{chon.TenDangNhap}\"?")) return;
            try
            {
                _bus.Xoa(chon.MaTK);
                ThongBao.ThanhCong("Đã xóa tài khoản.");
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnDatLaiMatKhau_Click(object sender, EventArgs e)
        {
            TaiKhoan chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn tài khoản cần đặt lại mật khẩu.");
                return;
            }
            string mk = NhapLieuForm.NhapChuoi("Đặt lại mật khẩu", $"Nhập mật khẩu mới cho \"{chon.TenDangNhap}\"\n(ít nhất 6 ký tự, có chữ và số):", "");
            if (mk == null) return;
            try
            {
                _bus.DatLaiMatKhau(chon.MaTK, mk);
                ThongBao.ThanhCong("Đã đặt lại mật khẩu.");
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dgvTaiKhoan.ClearSelection();
            XoaO();
        }

        private void XoaO()
        {
            txtTenDangNhap.Clear();
            txtTenDangNhap.ReadOnly = false;
            txtMatKhau.Clear();
            txtMatKhau.Enabled = true;
            cboVaiTro.SelectedIndex = 1;
            chkHoatDong.Checked = true;
            try
            {
                NapNhanVien(null);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
            txtTenDangNhap.Focus();
        }
    }
}
