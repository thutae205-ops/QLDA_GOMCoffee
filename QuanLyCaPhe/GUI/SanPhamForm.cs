using QuanLyCaPhe.BUS;
using QuanLyCaPhe.GUI.Dialogs;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI
{
    public partial class SanPhamForm : Form
    {
        private readonly SanPhamBUS _bus = new SanPhamBUS();
        private readonly DanhMucBUS _danhMucBus = new DanhMucBUS();
        private bool _dangTai;

        public SanPhamForm()
        {
            InitializeComponent();
        }

        private void SanPhamForm_Load(object sender, EventArgs e)
        {
            Theme.DinhDangBang(dgvSanPham);
            Theme.ThemCot(dgvSanPham, "MaSP", "Mã", 40);
            Theme.ThemCot(dgvSanPham, "TenSanPham", "Tên sản phẩm", 150);
            Theme.ThemCot(dgvSanPham, "TenDanhMuc", "Danh mục", 100);
            Theme.ThemCot(dgvSanPham, "DonGia", "Đơn giá", 80, "#,##0 đ", true);
            Theme.ThemCot(dgvSanPham, "DonViTinh", "ĐVT", 50);
            Theme.ThemCot(dgvSanPham, "TrangThaiText", "Trạng thái", 80);

            cboDonViTinh.Items.AddRange(SanPham.DanhSachDonViTinh);
            try
            {
                _dangTai = true;
                List<DanhMuc> dsDanhMuc = _danhMucBus.LayTatCa();
                cboDanhMuc.DataSource = dsDanhMuc;
                cboDanhMuc.DisplayMember = "TenDanhMuc";
                cboDanhMuc.ValueMember = "MaDM";

                // Combo loc co them muc "Tat ca"
                var dsLoc = new List<DanhMuc> { new DanhMuc(0, "Tất cả danh mục") };
                dsLoc.AddRange(dsDanhMuc);
                cboLocDanhMuc.DataSource = dsLoc;
                cboLocDanhMuc.DisplayMember = "TenDanhMuc";
                cboLocDanhMuc.ValueMember = "MaDM";
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
            finally
            {
                _dangTai = false;
            }
            TaiDuLieu();
        }

        private void TaiDuLieu(int chonMa = 0)
        {
            try
            {
                int maDM = cboLocDanhMuc.SelectedValue is int v ? v : 0;
                List<SanPham> ds = _bus.TimKiem(txtTimKiem.TuKhoa, maDM == 0 ? (int?)null : maDM, chkChiDangBan.Checked);
                dgvSanPham.DataSource = ds;
                lblTongSo.Text = $"Tổng: {ds.Count} sản phẩm";
                ChonDong(chonMa);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void ChonDong(int ma)
        {
            dgvSanPham.ClearSelection();
            foreach (DataGridViewRow r in dgvSanPham.Rows)
            {
                if (((SanPham)r.DataBoundItem).MaSP == ma)
                {
                    r.Selected = true;
                    dgvSanPham.CurrentCell = r.Cells[0];
                    return;
                }
            }
            XoaO();
        }

        private void BoLoc_Changed(object sender, EventArgs e)
        {
            if (!_dangTai) TaiDuLieu();
        }

        private SanPham DongDangChon()
        {
            return dgvSanPham.SelectedRows.Count > 0 ? dgvSanPham.SelectedRows[0].DataBoundItem as SanPham : null;
        }

        private void dgvSanPham_SelectionChanged(object sender, EventArgs e)
        {
            SanPham sp = DongDangChon();
            if (sp == null) return;
            txtTen.Text = sp.TenSanPham;
            cboDanhMuc.SelectedValue = sp.MaDM;
            numDonGia.Value = Math.Min(sp.DonGia, numDonGia.Maximum);
            cboDonViTinh.Text = sp.DonViTinh;
            txtMoTa.Text = sp.MoTa;
            chkDangBan.Checked = sp.DangBan;
        }

        // To mau xam cho mon ngung ban
        private void dgvSanPham_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvSanPham.Rows[e.RowIndex].DataBoundItem is SanPham sp && !sp.DangBan)
                e.CellStyle.ForeColor = Theme.ChuPhu;
        }

        private SanPham DocO()
        {
            if (cboDanhMuc.SelectedValue == null)
                throw new NghiepVuException("Vui lòng chọn danh mục.");
            return new SanPham
            {
                TenSanPham = txtTen.Text,
                MaDM = (int)cboDanhMuc.SelectedValue,
                DonGia = numDonGia.Value,
                DonViTinh = cboDonViTinh.Text.Trim(),
                MoTa = KiemTraDuLieu.ChuanHoa(txtMoTa.Text),
                DangBan = chkDangBan.Checked
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int ma = _bus.Them(DocO());
                ThongBao.ThanhCong("Đã thêm sản phẩm mới.");
                TaiDuLieu(ma);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            SanPham chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn sản phẩm cần sửa.");
                return;
            }
            try
            {
                SanPham sp = DocO();
                sp.MaSP = chon.MaSP;
                _bus.Sua(sp);
                ThongBao.ThanhCong("Đã cập nhật sản phẩm.");
                TaiDuLieu(sp.MaSP);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            SanPham chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn sản phẩm cần xóa.");
                return;
            }
            if (!ThongBao.XacNhan($"Xóa sản phẩm \"{chon.TenSanPham}\"?\nNếu món đã từng bán, hệ thống sẽ chuyển sang Ngừng bán để giữ lịch sử hóa đơn.")) return;
            try
            {
                bool daXoa = _bus.Xoa(chon.MaSP);
                ThongBao.ThanhCong(daXoa ? "Đã xóa sản phẩm." : "Sản phẩm đã có trong hóa đơn nên được chuyển sang trạng thái Ngừng bán.");
                TaiDuLieu(daXoa ? 0 : chon.MaSP);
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
            if (cboDanhMuc.Items.Count > 0) cboDanhMuc.SelectedIndex = 0;
            numDonGia.Value = 0;
            cboDonViTinh.Text = "Ly";
            txtMoTa.Clear();
            chkDangBan.Checked = true;
        }
    }
}
