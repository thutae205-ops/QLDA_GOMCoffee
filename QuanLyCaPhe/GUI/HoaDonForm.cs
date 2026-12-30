using QuanLyCaPhe.BUS;
using QuanLyCaPhe.GUI.Dialogs;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI
{
    public partial class HoaDonForm : Form
    {
        private readonly HoaDonBUS _bus = new HoaDonBUS();
        private HoaDon _dangXem;
        private bool _dangTai = true;

        public HoaDonForm()
        {
            InitializeComponent();
        }

        private void HoaDonForm_Load(object sender, EventArgs e)
        {
            Theme.DinhDangBang(dgvHoaDon);
            Theme.ThemCot(dgvHoaDon, "MaHD", "Mã", 34);
            Theme.ThemCot(dgvHoaDon, "TenBan", "Bàn", 60);
            Theme.ThemCot(dgvHoaDon, "TenKhachHang", "Khách hàng", 82);
            Theme.ThemCot(dgvHoaDon, "TenNhanVien", "Nhân viên", 80);
            Theme.ThemCot(dgvHoaDon, "ThoiGianVao", "Giờ vào", 76, "dd/MM HH:mm");
            Theme.ThemCot(dgvHoaDon, "ThanhTien", "Tiền", 62, "#,##0", true);
            Theme.ThemCot(dgvHoaDon, "PhuongThucText", "Hình thức", 68);
            Theme.ThemCot(dgvHoaDon, "TrangThaiText", "Trạng thái", 102);

            Theme.DinhDangBang(dgvChiTiet);
            dgvChiTiet.Tag = "Chọn một hóa đơn để xem các món";
            Theme.ThemCot(dgvChiTiet, "TenSanPham", "Món", 130);
            Theme.ThemCot(dgvChiTiet, "SoLuong", "SL", 35, null, true);
            Theme.ThemCot(dgvChiTiet, "ThanhTien", "Thành tiền", 80, "#,##0", true);

            dtpTuNgay.Value = DateTime.Today.AddDays(-7);
            dtpDenNgay.Value = DateTime.Today;
            cboTrangThai.SelectedIndex = 0;
            // doi ngay la loc ngay, khong can bam nut Loc
            dtpTuNgay.ValueChanged += btnLoc_Click;
            dtpDenNgay.ValueChanged += btnLoc_Click;
            _dangTai = false;
            TaiDuLieu();
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (!_dangTai) TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                TrangThaiHoaDon? tt = null;
                if (cboTrangThai.SelectedIndex > 0) tt = (TrangThaiHoaDon)(cboTrangThai.SelectedIndex - 1);
                List<HoaDon> ds = _bus.TimKiem(dtpTuNgay.Value, dtpDenNgay.Value, tt, txtTimKiem.TuKhoa);
                dgvHoaDon.DataSource = ds;

                // Dung LINQ tinh nhanh so lieu tong ket tren danh sach dang loc
                var daThu = ds.Where(h => h.TrangThai == TrangThaiHoaDon.DaThanhToan).ToList();
                lblTongKet.Text = $"{ds.Count} hóa đơn  •  Đã thanh toán: {daThu.Count}  •  Tổng thu: {DinhDang.Tien(daThu.Sum(h => h.ThanhTien))}";
                if (ds.Count == 0) HienChiTiet(null);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void dgvHoaDon_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHoaDon.SelectedRows.Count == 0) return;
            var hd = (HoaDon)dgvHoaDon.SelectedRows[0].DataBoundItem;
            try
            {
                HienChiTiet(_bus.LayChiTiet(hd.MaHD));
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void HienChiTiet(HoaDon hd)
        {
            _dangXem = hd;
            if (hd == null)
            {
                lblMaHoaDon.Text = "Chi tiết hóa đơn";
                lblThongTin.Text = "Chọn một hóa đơn để xem chi tiết.";
                lblTien.Text = "";
                dgvChiTiet.DataSource = null;
                btnIn.Enabled = btnHuy.Enabled = false;
                return;
            }
            lblMaHoaDon.Text = "Hóa đơn #" + hd.MaHD;
            lblThongTin.Text =
                $"Bàn: {hd.TenBan ?? "-"}\n" +
                $"Nhân viên: {hd.TenNhanVien ?? "-"}\n" +
                $"Khách hàng: {hd.TenKhachHang ?? "Khách lẻ"}\n" +
                $"Giờ vào: {DinhDang.NgayGio(hd.ThoiGianVao)}\n" +
                $"Thanh toán: {(hd.ThoiGianThanhToan.HasValue ? DinhDang.NgayGio(hd.ThoiGianThanhToan) : "-")}\n" +
                $"Trạng thái: {hd.TrangThaiText}" + (string.IsNullOrEmpty(hd.GhiChu) ? "" : "\nGhi chú: " + hd.GhiChu);
            lblTien.Text =
                $"Tổng tiền hàng: {DinhDang.Tien(hd.TongTien)}\n" +
                $"Giảm giá: {DinhDang.Tien(hd.TienGiam)}{(hd.TenKhuyenMai != null ? " (" + hd.TenKhuyenMai + ")" : "")}\n" +
                $"Thành tiền: {DinhDang.Tien(hd.ThanhTien)}\n" +
                $"Phương thức: {(hd.PhuongThucText == "" ? "-" : hd.PhuongThucText)}" +
                (hd.TienKhachDua.HasValue && hd.PhuongThucTT == "TienMat" ? $"  •  Khách đưa: {DinhDang.Tien(hd.TienKhachDua.Value)}" : "");
            dgvChiTiet.DataSource = hd.ChiTiet.ToList();
            btnIn.Enabled = hd.TrangThai == TrangThaiHoaDon.DaThanhToan;
            btnHuy.Enabled = hd.TrangThai == TrangThaiHoaDon.ChuaThanhToan;
        }

        private void dgvHoaDon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (!(dgvHoaDon.Rows[e.RowIndex].DataBoundItem is HoaDon hd)) return;
            if (dgvHoaDon.Columns[e.ColumnIndex].Name != "colTrangThaiText") return;
            if (hd.TrangThai == TrangThaiHoaDon.DaHuy) e.CellStyle.ForeColor = Theme.Do;
            else if (hd.TrangThai == TrangThaiHoaDon.ChuaThanhToan) e.CellStyle.ForeColor = Theme.Cam;
            else e.CellStyle.ForeColor = Theme.XanhLa;
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (_dangXem != null) InHoaDon.XemTruoc(_dangXem, this);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (_dangXem == null) return;
            string lyDo = NhapLieuForm.NhapChuoi("Hủy hóa đơn", $"Nhập lý do hủy hóa đơn #{_dangXem.MaHD}:", "");
            if (lyDo == null) return;
            try
            {
                _bus.HuyHoaDon(_dangXem.MaHD, lyDo);
                ThongBao.ThanhCong("Đã hủy hóa đơn.");
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }
    }
}
