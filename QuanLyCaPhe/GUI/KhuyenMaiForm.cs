using QuanLyCaPhe.BUS;
using QuanLyCaPhe.GUI.Dialogs;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI
{
    public partial class KhuyenMaiForm : Form
    {
        private readonly KhuyenMaiBUS _bus = new KhuyenMaiBUS();
        private bool _dangNap;

        public KhuyenMaiForm()
        {
            InitializeComponent();
        }

        private void KhuyenMaiForm_Load(object sender, EventArgs e)
        {
            Theme.DinhDangBang(dgvKhuyenMai);
            Theme.ThemCot(dgvKhuyenMai, "MaKM", "Mã", 30);
            Theme.ThemCot(dgvKhuyenMai, "TenKhuyenMai", "Tên chương trình", 150);
            Theme.ThemCot(dgvKhuyenMai, "TenLoai", "Loại", 60);
            Theme.ThemCot(dgvKhuyenMai, "GiaTri", "Giá trị", 55, "#,##0", true);
            Theme.ThemCot(dgvKhuyenMai, "DonToiThieu", "Đơn từ", 62, "#,##0", true);
            Theme.ThemCot(dgvKhuyenMai, "NgayBatDau", "Bắt đầu", 62, "dd/MM/yy");
            Theme.ThemCot(dgvKhuyenMai, "NgayKetThuc", "Kết thúc", 62, "dd/MM/yy");
            Theme.ThemCot(dgvKhuyenMai, "TinhTrang", "Tình trạng", 82);
            TaiDuLieu();
        }

        private void TaiDuLieu(int chonMa = 0)
        {
            try
            {
                List<KhuyenMai> ds = _bus.LayTatCa();
                dgvKhuyenMai.DataSource = ds;
                lblTongSo.Text = $"Tổng: {ds.Count} chương trình  •  Đang áp dụng: {ds.Count(k => k.ConHieuLuc(DateTime.Now))}";
                dgvKhuyenMai.ClearSelection();
                foreach (DataGridViewRow r in dgvKhuyenMai.Rows)
                {
                    if (((KhuyenMai)r.DataBoundItem).MaKM == chonMa)
                    {
                        r.Selected = true;
                        dgvKhuyenMai.CurrentCell = r.Cells[0];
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

        private KhuyenMai DongDangChon()
        {
            return dgvKhuyenMai.SelectedRows.Count > 0 ? dgvKhuyenMai.SelectedRows[0].DataBoundItem as KhuyenMai : null;
        }

        private void dgvKhuyenMai_SelectionChanged(object sender, EventArgs e)
        {
            KhuyenMai km = DongDangChon();
            if (km == null) return;
            _dangNap = true;
            txtTen.Text = km.TenKhuyenMai;
            cboLoai.SelectedIndex = km is KhuyenMaiPhanTram ? 0 : 1;
            numGiaTri.Value = Math.Min(km.GiaTri, numGiaTri.Maximum);
            numDonToiThieu.Value = Math.Min(km.DonToiThieu, numDonToiThieu.Maximum);
            chkKhongGioiHan.Checked = !km.GiamToiDa.HasValue;
            numGiamToiDa.Value = km.GiamToiDa ?? 0;
            dtpBatDau.Value = km.NgayBatDau.Date;
            dtpKetThuc.Value = km.NgayKetThuc.Date;
            txtMoTa.Text = km.MoTa;
            chkDangApDung.Checked = km.DangApDung;
            _dangNap = false;
            CapNhatViDu();
        }

        private void dgvKhuyenMai_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (!(dgvKhuyenMai.Rows[e.RowIndex].DataBoundItem is KhuyenMai km)) return;
            if (dgvKhuyenMai.Columns[e.ColumnIndex].Name != "colTinhTrang") return;
            e.CellStyle.ForeColor = km.ConHieuLuc(DateTime.Now) ? Theme.XanhLa : Theme.ChuPhu;
        }

        private void cboLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool phanTram = cboLoai.SelectedIndex == 0;
            lblGiaTri.Text = phanTram ? "Phần trăm giảm (%) *" : "Số tiền giảm (đ) *";
            numGiaTri.Increment = phanTram ? 1 : 1000;
            // Giam so tien thi khong can muc giam toi da
            numGiamToiDa.Enabled = chkKhongGioiHan.Enabled = phanTram;
            CapNhatViDu();
        }

        private void GiaTri_Changed(object sender, EventArgs e)
        {
            numGiamToiDa.Enabled = cboLoai.SelectedIndex == 0 && !chkKhongGioiHan.Checked;
            CapNhatViDu();
        }

        // Tao doi tuong theo loai roi goi TinhTienGiam: cung 1 loi goi nhung ket qua khac nhau
        private void CapNhatViDu()
        {
            if (_dangNap) return;
            try
            {
                KhuyenMai km = DocO(false);
                decimal[] mau = { 80000, 150000, 300000 };
                lblViDu.Text = km.MoTaNgan() + "\n" + string.Join("   ", mau.Select(t =>
                    $"{t / 1000:0}k → -{km.TinhTienGiam(t) / 1000:0.#}k"));
            }
            catch
            {
                lblViDu.Text = "Nhập giá trị để xem ví dụ tính giảm giá.";
            }
        }

        private KhuyenMai DocO(bool kiemTraTen = true)
        {
            KhuyenMai km = KhuyenMai.TaoTheoLoai(cboLoai.SelectedIndex == 0 ? "PhanTram" : "SoTien");
            km.TenKhuyenMai = kiemTraTen ? txtTen.Text : "Xem thử";
            km.GiaTri = numGiaTri.Value;
            km.DonToiThieu = numDonToiThieu.Value;
            km.GiamToiDa = (km is KhuyenMaiPhanTram && !chkKhongGioiHan.Checked && numGiamToiDa.Value > 0) ? numGiamToiDa.Value : (decimal?)null;
            km.NgayBatDau = dtpBatDau.Value.Date;
            km.NgayKetThuc = dtpKetThuc.Value.Date.AddDays(1).AddSeconds(-1);
            km.DangApDung = chkDangApDung.Checked;
            km.MoTa = KiemTraDuLieu.ChuanHoa(txtMoTa.Text);
            return km;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int ma = _bus.Them(DocO());
                ThongBao.ThanhCong("Đã thêm chương trình khuyến mãi.");
                TaiDuLieu(ma);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            KhuyenMai chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn chương trình cần sửa.");
                return;
            }
            try
            {
                KhuyenMai km = DocO();
                km.MaKM = chon.MaKM;
                _bus.Sua(km);
                ThongBao.ThanhCong("Đã cập nhật chương trình khuyến mãi.");
                TaiDuLieu(km.MaKM);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            KhuyenMai chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn chương trình cần xóa.");
                return;
            }
            if (!ThongBao.XacNhan($"Xóa chương trình \"{chon.TenKhuyenMai}\"?\nNếu đã được dùng cho hóa đơn thì chỉ tạm dừng chương trình.")) return;
            try
            {
                bool daXoa = _bus.Xoa(chon.MaKM);
                ThongBao.ThanhCong(daXoa ? "Đã xóa chương trình." : "Chương trình đã được dùng cho hóa đơn nên chỉ chuyển sang tạm dừng.");
                TaiDuLieu(daXoa ? 0 : chon.MaKM);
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
            _dangNap = true;
            txtTen.Clear();
            cboLoai.SelectedIndex = 0;
            numGiaTri.Value = 10;
            numDonToiThieu.Value = 0;
            chkKhongGioiHan.Checked = true;
            numGiamToiDa.Value = 0;
            dtpBatDau.Value = DateTime.Today;
            dtpKetThuc.Value = DateTime.Today.AddDays(30);
            txtMoTa.Clear();
            chkDangApDung.Checked = true;
            _dangNap = false;
            GiaTri_Changed(null, EventArgs.Empty);
        }
    }
}
