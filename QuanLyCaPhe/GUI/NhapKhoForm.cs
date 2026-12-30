using QuanLyCaPhe.BUS;
using QuanLyCaPhe.GUI.Dialogs;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI
{
    public partial class NhapKhoForm : Form
    {
        private readonly KhoBUS _bus = new KhoBUS();
        private PhieuNhap _phieu = new PhieuNhap();

        public NhapKhoForm()
        {
            InitializeComponent();
        }

        private void NhapKhoForm_Load(object sender, EventArgs e)
        {
            Theme.DinhDangBang(dgvDongPhieu);
            Theme.ThemCot(dgvDongPhieu, "TenNguyenLieu", "Nguyên liệu", 130);
            Theme.ThemCot(dgvDongPhieu, "DonViTinh", "ĐVT", 45);
            Theme.ThemCot(dgvDongPhieu, "SoLuong", "Số lượng", 60, "#,##0.##", true);
            Theme.ThemCot(dgvDongPhieu, "DonGia", "Đơn giá", 70, "#,##0", true);
            Theme.ThemCot(dgvDongPhieu, "ThanhTien", "Thành tiền", 80, "#,##0", true);

            Theme.DinhDangBang(dgvPhieuNhap);
            Theme.ThemCot(dgvPhieuNhap, "MaPN", "Mã", 35);
            Theme.ThemCot(dgvPhieuNhap, "NgayNhap", "Ngày nhập", 85, "dd/MM/yy HH:mm");
            Theme.ThemCot(dgvPhieuNhap, "NhaCungCap", "Nhà cung cấp", 120);
            Theme.ThemCot(dgvPhieuNhap, "TongTien", "Tổng tiền", 75, "#,##0", true);

            Theme.DinhDangBang(dgvChiTietPhieu);
            Theme.ThemCot(dgvChiTietPhieu, "TenNguyenLieu", "Nguyên liệu", 120);
            Theme.ThemCot(dgvChiTietPhieu, "SoLuong", "SL", 50, "#,##0.##", true);
            Theme.ThemCot(dgvChiTietPhieu, "DonGia", "Đơn giá", 70, "#,##0", true);
            Theme.ThemCot(dgvChiTietPhieu, "ThanhTien", "Thành tiền", 75, "#,##0", true);

            dtpNgayNhap.MaxDate = DateTime.Now.AddMinutes(5);
            dtpNgayNhap.Value = DateTime.Now;
            dtpTu.Value = DateTime.Today.AddDays(-30);
            dtpDen.Value = DateTime.Today;
            try
            {
                cboNguyenLieu.DataSource = _bus.TimNguyenLieu("", false).OrderBy(n => n.TenNguyenLieu).ToList();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
            HienPhieu();
            TaiLichSu();
            dtpTu.ValueChanged += btnXem_Click;
            dtpDen.ValueChanged += btnXem_Click;
        }

        // Goi y don gia = gia nhap gan nhat cua nguyen lieu
        private void cboNguyenLieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboNguyenLieu.SelectedItem is NguyenLieu nl)
            {
                numDonGia.Value = Math.Min(nl.DonGiaNhap, numDonGia.Maximum);
                lblSoLuong.Text = "Số lượng (" + nl.DonViTinh + ")";
            }
        }

        private void btnThemDong_Click(object sender, EventArgs e)
        {
            try
            {
                _phieu.ThemNguyenLieu(cboNguyenLieu.SelectedItem as NguyenLieu, numSoLuong.Value, numDonGia.Value);
                HienPhieu();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvDongPhieu.SelectedRows.Count == 0)
            {
                ThongBao.CanhBao("Vui lòng chọn dòng cần xóa.");
                return;
            }
            _phieu.XoaNguyenLieu(((ChiTietPhieuNhap)dgvDongPhieu.SelectedRows[0].DataBoundItem).MaNL);
            HienPhieu();
        }

        private void HienPhieu()
        {
            dgvDongPhieu.DataSource = null;
            dgvDongPhieu.DataSource = _phieu.ChiTiet.ToList();
            lblTongPhieu.Text = "Tổng tiền phiếu: " + DinhDang.Tien(_phieu.TongTien);
            btnLuuPhieu.Enabled = _phieu.ChiTiet.Count > 0;
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                _phieu.NhaCungCap = txtNhaCungCap.Text;
                _phieu.NgayNhap = dtpNgayNhap.Value;
                _phieu.GhiChu = KiemTraDuLieu.ChuanHoa(txtGhiChu.Text);
                _phieu.KiemTraHopLe();
                if (!ThongBao.XacNhan($"Lưu phiếu nhập {_phieu.ChiTiet.Count} nguyên liệu, tổng {DinhDang.Tien(_phieu.TongTien)}?\nTồn kho sẽ được cộng ngay sau khi lưu.")) return;

                int ma = _bus.LapPhieuNhap(_phieu);
                ThongBao.ThanhCong($"Đã lưu phiếu nhập #{ma} và cập nhật tồn kho.");
                LamLaiPhieu();
                TaiLichSu();
                cboNguyenLieu.DataSource = _bus.TimNguyenLieu("", false).OrderBy(n => n.TenNguyenLieu).ToList();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnHuyPhieu_Click(object sender, EventArgs e)
        {
            if (_phieu.ChiTiet.Count > 0 && !ThongBao.XacNhan("Bỏ các dòng đang nhập và làm lại phiếu mới?")) return;
            LamLaiPhieu();
        }

        private void LamLaiPhieu()
        {
            _phieu = new PhieuNhap();
            txtNhaCungCap.Clear();
            txtGhiChu.Clear();
            dtpNgayNhap.MaxDate = DateTime.Now.AddMinutes(5);
            dtpNgayNhap.Value = DateTime.Now;
            numSoLuong.Value = 1;
            HienPhieu();
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            TaiLichSu();
        }

        private void TaiLichSu()
        {
            try
            {
                List<PhieuNhap> ds = _bus.LayPhieuNhap(dtpTu.Value, dtpDen.Value);
                dgvPhieuNhap.DataSource = ds;
                lblTongLichSu.Text = $"{ds.Count} phiếu  •  Tổng chi nhập kho: {DinhDang.Tien(ds.Sum(p => p.TongTien))}";
                if (ds.Count == 0) dgvChiTietPhieu.DataSource = null;
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void dgvPhieuNhap_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPhieuNhap.SelectedRows.Count == 0) return;
            var pn = (PhieuNhap)dgvPhieuNhap.SelectedRows[0].DataBoundItem;
            try
            {
                dgvChiTietPhieu.DataSource = _bus.LayChiTietPhieuNhap(pn.MaPN);
                lblChiTietPhieu.Text = $"Chi tiết phiếu #{pn.MaPN} • người lập: {pn.TenNhanVien ?? "-"}";
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }
    }
}
