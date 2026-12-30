using QuanLyCaPhe.BUS;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI.Dialogs
{
    public partial class ThanhToanForm : Form
    {
        private readonly HoaDon _hoaDon;
        private readonly KhuyenMaiBUS _kmBus = new KhuyenMaiBUS();
        private readonly KhachHangBUS _khBus = new KhachHangBUS();
        private readonly HoaDonBUS _hoaDonBus = new HoaDonBUS();
        private KhachHang _khachHang;

        public ThanhToanForm()
        {
            InitializeComponent();
        }

        public ThanhToanForm(HoaDon hoaDon, string tenBan) : this()
        {
            _hoaDon = hoaDon;
            lblTieuDe.Text = "Thanh toán - " + tenBan;
        }

        public int MaHoaDonDaThanhToan { get; private set; }
        public bool InHoaDon => chkInHoaDon.Checked;

        private void ThanhToanForm_Load(object sender, EventArgs e)
        {
            if (_hoaDon == null) return;
            lblTongTien.Text = DinhDang.Tien(_hoaDon.TongTien);
            lblNoiDungCK.Text = "Nội dung chuyển khoản gợi ý: " +
                (_hoaDon.MaHD > 0 ? ThanhToanChuyenKhoan.NoiDungChuyenKhoan(_hoaDon.MaHD) : "GOM " + DateTime.Now.ToString("ddMMHHmm")) +
                "\nSố tiền: (xem ô Khách cần trả)";

            // Chi hien khuyen mai dang hieu luc va hoa don du dieu kien
            cboKhuyenMai.Items.Add("Không áp dụng khuyến mãi");
            try
            {
                foreach (KhuyenMai km in _kmBus.LayCoTheApDung(_hoaDon.TongTien))
                    cboKhuyenMai.Items.Add(km);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
            cboKhuyenMai.SelectedIndex = 0;
            if (cboKhuyenMai.Items.Count == 1)
                lblMoTaKhuyenMai.Text = "Không có chương trình phù hợp với hóa đơn này.";

            if (_hoaDon.MaKH.HasValue)
            {
                _khachHang = _khBus.LayTheoMa(_hoaDon.MaKH.Value);
                HienKhachHang();
            }
            CapNhatTien();
        }

        private void cboKhuyenMai_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                KhuyenMai km = cboKhuyenMai.SelectedItem as KhuyenMai;
                _hoaDon.ApDungKhuyenMai(km);
                lblMoTaKhuyenMai.Text = km == null ? "" : km.MoTaNgan();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
                cboKhuyenMai.SelectedIndex = 0;
            }
            CapNhatTien();
        }

        private void CapNhatTien()
        {
            lblGiamGia.Text = "- " + DinhDang.Tien(_hoaDon.TienGiam);
            lblCanTra.Text = DinhDang.Tien(_hoaDon.ThanhTien);
            if (numTienKhachDua.Value < _hoaDon.ThanhTien)
                numTienKhachDua.Value = Math.Min(_hoaDon.ThanhTien, numTienKhachDua.Maximum);
            CapNhatTienThoi();
        }

        private void CapNhatTienThoi()
        {
            decimal thoi = numTienKhachDua.Value - _hoaDon.ThanhTien;
            lblTienThoi.Text = thoi >= 0 ? "Tiền thối lại: " + DinhDang.Tien(thoi) : "Còn thiếu: " + DinhDang.Tien(-thoi);
            lblTienThoi.ForeColor = thoi >= 0 ? Theme.XanhLa : Theme.Do;
        }

        private void numTienKhachDua_ValueChanged(object sender, EventArgs e) => CapNhatTienThoi();

        private void numTienKhachDua_KeyUp(object sender, KeyEventArgs e)
        {
            // NumericUpDown chi cap nhat Value khi roi o, nen doc text de tinh ngay
            if (DinhDang.DocTien(numTienKhachDua.Text, out decimal v) && v <= numTienKhachDua.Maximum)
                numTienKhachDua.Value = v;
        }

        private void btnMenhGia_Click(object sender, EventArgs e)
        {
            decimal menhGia = decimal.Parse(((Control)sender).Tag.ToString());
            numTienKhachDua.Value = menhGia == 0 ? _hoaDon.ThanhTien : Math.Max(menhGia, 0);
        }

        private void PhuongThuc_CheckedChanged(object sender, EventArgs e)
        {
            pnlTienMat.Visible = rdoTienMat.Checked;
            pnlChuyenKhoan.Visible = rdoChuyenKhoan.Checked;
        }

        private void txtSdtKhach_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnTimKhach_Click(sender, e);
            }
        }

        private void btnTimKhach_Click(object sender, EventArgs e)
        {
            try
            {
                KhachHang kh = _khBus.TimTheoSoDienThoai(txtSdtKhach.Text);
                if (kh == null)
                {
                    // Chua co thi hoi tao nhanh khach hang moi
                    string ten = NhapLieuForm.NhapChuoi("Khách hàng mới", $"Số {txtSdtKhach.Text.Trim()} chưa là thành viên.\nNhập họ tên để đăng ký:", "");
                    if (ten == null) return;
                    kh = new KhachHang(ten, txtSdtKhach.Text.Trim());
                    _khBus.Them(kh);
                    kh = _khBus.LayTheoMa(kh.MaKH);
                }
                _khachHang = kh;
                HienKhachHang();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnBoKhach_Click(object sender, EventArgs e)
        {
            _khachHang = null;
            txtSdtKhach.Clear();
            HienKhachHang();
        }

        private void HienKhachHang()
        {
            if (_khachHang == null)
            {
                lblKhachHang.Text = "Khách lẻ (không tích điểm)";
                lblKhachHang.ForeColor = Theme.ChuPhu;
                return;
            }
            txtSdtKhach.Text = _khachHang.SoDienThoai;
            lblKhachHang.Text = $"{_khachHang.HoTen} • hạng {_khachHang.HangThanhVien} • {_khachHang.DiemTichLuy} điểm (+{KhachHang.TinhDiem(_hoaDon.ThanhTien)} sau hóa đơn này)";
            lblKhachHang.ForeColor = Theme.XanhLa;
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                // Tao doi tuong thanh toan theo lua chon, BUS chi lam viec qua lop cha ThanhToan
                ThanhToan tt;
                if (rdoTienMat.Checked)
                    tt = new ThanhToanTienMat(_hoaDon.ThanhTien, numTienKhachDua.Value);
                else
                    tt = new ThanhToanChuyenKhoan(_hoaDon.ThanhTien, txtMaGiaoDich.Text);

                tt.KiemTra();
                _hoaDon.MaKH = _khachHang?.MaKH;
                if (!ThongBao.XacNhan($"Xác nhận thanh toán {DinhDang.Tien(_hoaDon.ThanhTien)} bằng {tt.TenPhuongThuc.ToLower()}?")) return;

                MaHoaDonDaThanhToan = _hoaDonBus.ThanhToan(_hoaDon, tt);
                string thongBao = $"Thanh toán thành công hóa đơn #{MaHoaDonDaThanhToan}.";
                if (tt.TinhTienThoi() > 0) thongBao += "\nTiền thối lại khách: " + DinhDang.Tien(tt.TinhTienThoi());
                ThongBao.ThanhCong(thongBao);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        // Dong form ma khong thanh toan thi bo khuyen mai da chon
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (DialogResult != DialogResult.OK) _hoaDon?.BoKhuyenMai();
            base.OnFormClosed(e);
        }
    }
}
