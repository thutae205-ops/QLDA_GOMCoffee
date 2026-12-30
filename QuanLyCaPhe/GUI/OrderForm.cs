using QuanLyCaPhe.BUS;
using QuanLyCaPhe.GUI.Controls;
using QuanLyCaPhe.GUI.Dialogs;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI
{
    public partial class OrderForm : Form, IKiemTraDong
    {
        private readonly BanBUS _banBus = new BanBUS();
        private readonly SanPhamBUS _sanPhamBus = new SanPhamBUS();
        private readonly DanhMucBUS _danhMucBus = new DanhMucBUS();
        private readonly HoaDonBUS _hoaDonBus = new HoaDonBUS();

        private List<SanPham> _tatCaMon = new List<SanPham>();
        private HoaDon _hoaDon;          // hoa don cua ban dang chon
        private Ban _banDangChon;
        private bool _coThayDoi;          // co mon them/bot chua luu
        private int _maDanhMucLoc;        // 0 = tat ca
        private NutBam _nutDanhMucChon;

        public OrderForm()
        {
            InitializeComponent();
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            Theme.DinhDangBang(dgvOrder);
            Theme.ThemCot(dgvOrder, "TenSanPham", "Món", 140);
            Theme.ThemCot(dgvOrder, "SoLuong", "SL", 40, null, true);
            Theme.ThemCot(dgvOrder, "DonGia", "Đơn giá", 75, "#,##0", true);
            Theme.ThemCot(dgvOrder, "ThanhTien", "Thành tiền", 85, "#,##0", true);
            // khung order hep nen giam do rong toi thieu cua cot
            dgvOrder.Columns["colTenSanPham"].MinimumWidth = 100;
            dgvOrder.Columns["colSoLuong"].MinimumWidth = 40;
            dgvOrder.Columns["colDonGia"].MinimumWidth = 70;
            dgvOrder.Columns["colThanhTien"].MinimumWidth = 80;
            dgvOrder.Tag = "Chưa có món nào. Bấm vào món ở thực đơn để thêm.";

            lblChuThich.Text = "Xanh: bàn trống • Cam: đã đặt trước" + Environment.NewLine + "Nâu: đang có khách";
            flpMon.Resize += flpMon_Resize;
            flpDanhMuc.Resize += flpMon_Resize;
            Resize += OrderForm_Resize;
            OrderForm_Resize(this, EventArgs.Empty);
            cboKhuVuc.Items.Add("Tất cả khu vực");
            cboKhuVuc.Items.AddRange(Ban.DanhSachKhuVuc);
            cboKhuVuc.SelectedIndex = 0;

            try
            {
                TaoNutDanhMuc();
                _tatCaMon = _sanPhamBus.TimKiem("", null, true);
                HienThiMon();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
            CapNhatGioHang();
        }

        // ===== So do ban =====

        private void TaiSoDoBan()
        {
            try
            {
                List<Ban> ds = _banBus.LayTatCa(true);
                if (cboKhuVuc.SelectedIndex > 0)
                    ds = ds.Where(b => b.KhuVuc == cboKhuVuc.Text).ToList();

                flpBan.SuspendLayout();
                foreach (Control c in flpBan.Controls) c.Dispose();
                flpBan.Controls.Clear();
                foreach (Ban b in ds)
                {
                    var o = new OBan { Ban = b, Size = new Size(100, 78) };
                    o.DangChon = _banDangChon != null && b.MaBan == _banDangChon.MaBan;
                    o.Click += OBan_Click;
                    flpBan.Controls.Add(o);
                }
                flpBan.ResumeLayout();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void cboKhuVuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            TaiSoDoBan();
        }

        private void OBan_Click(object sender, EventArgs e)
        {
            Ban b = ((OBan)sender).Ban;
            if (_banDangChon != null && b.MaBan == _banDangChon.MaBan) return;
            if (!XuLyThayDoiChuaLuu()) return;
            ChonBan(b.MaBan);
        }

        private void ChonBan(int maBan)
        {
            try
            {
                _banDangChon = _banBus.LayTheoMa(maBan);
                _hoaDon = _hoaDonBus.MoHoaDonCuaBan(maBan);
                _coThayDoi = false;
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
                _banDangChon = null;
                _hoaDon = null;
            }
            foreach (OBan o in flpBan.Controls.OfType<OBan>())
                o.DangChon = _banDangChon != null && o.Ban.MaBan == _banDangChon.MaBan;
            CapNhatGioHang();
        }

        // Hoi luu khi con mon chua luu. Tra ve false neu nguoi dung muon o lai
        private bool XuLyThayDoiChuaLuu()
        {
            if (!_coThayDoi || _hoaDon == null) return true;
            if (!_hoaDon.CoMon && _hoaDon.MaHD == 0)
            {
                _coThayDoi = false;
                return true;
            }
            if (ThongBao.XacNhan($"{_banDangChon?.TenBan} có món chưa lưu. Lưu order trước khi rời đi?\n(Chọn Hủy để bỏ các thay đổi)", "Order chưa lưu"))
                return LuuOrder(false);
            _coThayDoi = false;
            return true;
        }

        public bool ChoPhepDong()
        {
            return XuLyThayDoiChuaLuu();
        }

        // ===== Thuc don =====

        private void TaoNutDanhMuc()
        {
            flpDanhMuc.Controls.Clear();
            var tatCa = TaoNut("Tất cả", 0);
            flpDanhMuc.Controls.Add(tatCa);
            foreach (DanhMuc dm in _danhMucBus.LayTatCa())
                flpDanhMuc.Controls.Add(TaoNut(dm.TenDanhMuc, dm.MaDM));
            ChonNutDanhMuc(tatCa);
        }

        private NutBam TaoNut(string ten, int maDM)
        {
            var n = new NutBam
            {
                Text = ten,
                Tag = maDM,
                Kieu = KieuNut.Phu,
                Font = new Font("Segoe UI Semibold", 9F),
                Margin = new Padding(0, 0, 6, 6)
            };
            n.Width = TextRenderer.MeasureText(ten, n.Font).Width + 28;
            n.Height = 34;
            n.Click += (s, e) => { ChonNutDanhMuc((NutBam)s); HienThiMon(); };
            return n;
        }

        private void ChonNutDanhMuc(NutBam n)
        {
            if (_nutDanhMucChon != null) _nutDanhMucChon.Kieu = KieuNut.Phu;
            _nutDanhMucChon = n;
            n.Kieu = KieuNut.Chinh;
            _maDanhMucLoc = (int)n.Tag;
        }

        private void txtTimMon_TimKiem(object sender, EventArgs e)
        {
            HienThiMon();
        }

        // Loc mon trong bo nho bang LINQ cho nhanh, khong can goi lai database
        private void HienThiMon()
        {
            string tk = txtTimMon.TuKhoa.ToLower();
            var ds = _tatCaMon
                .Where(sp => _maDanhMucLoc == 0 || sp.MaDM == _maDanhMucLoc)
                .Where(sp => tk == "" || sp.TenSanPham.ToLower().Contains(tk))
                .ToList();

            flpMon.SuspendLayout();
            foreach (Control c in flpMon.Controls) c.Dispose();
            flpMon.Controls.Clear();
            foreach (SanPham sp in ds)
            {
                var o = new OMon { SanPham = sp };
                o.Click += OMon_Click;
                flpMon.Controls.Add(o);
            }
            if (ds.Count == 0)
            {
                flpMon.Controls.Add(new Label
                {
                    Text = "Không tìm thấy món phù hợp.",
                    AutoSize = true,
                    ForeColor = Theme.ChuPhu,
                    Margin = new Padding(6, 12, 0, 0)
                });
            }
            flpMon.ResumeLayout();
            CanChinhTheMon();
        }

        // Chia deu chieu rong thuc don thanh cac cot, the mon rong toi thieu 120px
        private void CanChinhTheMon()
        {
            // ClientSize da tru thanh cuon neu dang hien, chua hien thi chua cho san cho no
            int rong = flpMon.ClientSize.Width - (flpMon.VerticalScroll.Visible ? 0 : SystemInformation.VerticalScrollBarWidth) - 4;
            int soCot = Math.Max(1, rong / (115 + 12));
            int rongThe = Math.Min(190, rong / soCot - 12);
            foreach (OMon o in flpMon.Controls.OfType<OMon>())
                o.Width = Math.Max(110, rongThe);

            // hang nut danh muc xuong dong bao nhieu thi khung cao bay nhieu, khong bi che
            int day = flpDanhMuc.Controls.Cast<Control>().Select(c => c.Bottom + c.Margin.Bottom).DefaultIfEmpty(40).Max();
            if (flpDanhMuc.Height != day + 4) flpDanhMuc.Height = day + 4;
        }

        private void flpMon_Resize(object sender, EventArgs e)
        {
            CanChinhTheMon();
        }

        // Man hinh hep thi thu nho khung order de thuc don con du cho
        private void OrderForm_Resize(object sender, EventArgs e)
        {
            int rongOrder = Math.Max(320, Math.Min(380, (int)(ClientSize.Width * 0.36)));
            if (pnlOrder.Width != rongOrder) pnlOrder.Width = rongOrder;
            XepNutOrder();
        }

        // Sap lai cac nut trong khung order theo chieu rong hien tai
        private void XepNutOrder()
        {
            int w = pnlOrderDuoi.Width;
            int c = (w - 12) / 3;
            btnLuuOrder.SetBounds(0, 74, c, 42);
            btnThanhToan.SetBounds(c + 6, 74, w - c - 6, 86);
            btnChuyenBan.SetBounds(0, 122, c, 38);
            btnGopBan.SetBounds(0, 166, c, 38);
            btnHuyHoaDon.SetBounds(c + 6, 166, c, 38);
            btnDatBan.SetBounds(2 * c + 12, 166, w - 2 * c - 12, 38);
            lblTongTien.SetBounds(w - 220, 30, 220, 36);
            lblThongTinHoaDon.Width = pnlOrderTren.Width;

            int n = (pnlNutMon.Width - 12) / 4;
            btnTang.SetBounds(0, 6, n, 38);
            btnGiam.SetBounds(n + 6, 6, n, 38);
            btnXoaMon.SetBounds(2 * n + 12, 6, pnlNutMon.Width - 2 * n - 12, 38);
        }

        private void OMon_Click(object sender, EventArgs e)
        {
            if (_hoaDon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn bàn trước khi gọi món.");
                return;
            }
            try
            {
                SanPham sp = ((OMon)sender).SanPham;
                _hoaDon.ThemMon(sp);
                _coThayDoi = true;
                CapNhatGioHang(sp.MaSP);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        // ===== Gio hang (chi tiet hoa don) =====

        private void CapNhatGioHang(int chonMaSP = 0)
        {
            bool coBan = _hoaDon != null;
            dgvOrder.DataSource = null;
            if (coBan) dgvOrder.DataSource = _hoaDon.ChiTiet.ToList();

            if (chonMaSP > 0)
            {
                foreach (DataGridViewRow r in dgvOrder.Rows)
                {
                    if (((ChiTietHoaDon)r.DataBoundItem).MaSP == chonMaSP)
                    {
                        r.Selected = true;
                        dgvOrder.CurrentCell = r.Cells[0];
                    }
                }
            }

            if (!coBan)
            {
                lblBanDangChon.Text = "Chưa chọn bàn";
                lblThongTinHoaDon.Text = "Chọn một bàn trên sơ đồ để bắt đầu gọi món";
            }
            else
            {
                lblBanDangChon.Text = _banDangChon.TenBan + " - " + _banDangChon.KhuVuc;
                string ma = _hoaDon.MaHD > 0 ? "HĐ #" + _hoaDon.MaHD + " • vào lúc " + _hoaDon.ThoiGianVao.ToString("HH:mm") : "Hóa đơn mới";
                lblThongTinHoaDon.Text = ma + (_coThayDoi ? " • có thay đổi chưa lưu" : "");
                lblThongTinHoaDon.ForeColor = _coThayDoi ? Theme.Cam : Theme.ChuPhu;
            }

            lblSoMon.Text = coBan ? $"{_hoaDon.SoMon} món • {_hoaDon.TongSoLuong} phần" : "0 món";
            lblTongTien.Text = DinhDang.Tien(coBan ? _hoaDon.TongTien : 0);

            bool coMon = coBan && _hoaDon.CoMon;
            bool daLuu = coBan && _hoaDon.MaHD > 0;
            btnTang.Enabled = btnGiam.Enabled = btnXoaMon.Enabled = coMon;
            btnLuuOrder.Enabled = coBan && _coThayDoi;
            btnThanhToan.Enabled = coMon;
            btnChuyenBan.Enabled = btnGopBan.Enabled = daLuu;
            btnHuyHoaDon.Enabled = daLuu;
            btnDatBan.Enabled = coBan && !daLuu && !coMon;
            btnDatBan.Text = _banDangChon != null && _banDangChon.TrangThai == TrangThaiBan.DaDat ? "Hủy đặt bàn" : "Đặt bàn";
        }

        private ChiTietHoaDon MonDangChon()
        {
            if (dgvOrder.SelectedRows.Count == 0)
            {
                ThongBao.CanhBao("Vui lòng chọn món trong danh sách order.");
                return null;
            }
            return (ChiTietHoaDon)dgvOrder.SelectedRows[0].DataBoundItem;
        }

        private void btnTang_Click(object sender, EventArgs e)
        {
            ChiTietHoaDon ct = MonDangChon();
            if (ct == null) return;
            DoiSoLuong(ct.MaSP, ct.SoLuong + 1);
        }

        private void btnGiam_Click(object sender, EventArgs e)
        {
            ChiTietHoaDon ct = MonDangChon();
            if (ct == null) return;
            DoiSoLuong(ct.MaSP, ct.SoLuong - 1);
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            ChiTietHoaDon ct = MonDangChon();
            if (ct == null) return;
            try
            {
                _hoaDon.XoaMon(ct.MaSP);
                _coThayDoi = true;
                CapNhatGioHang();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void DoiSoLuong(int maSP, int soLuong)
        {
            try
            {
                _hoaDon.DatSoLuong(maSP, soLuong);
                _coThayDoi = true;
                CapNhatGioHang(maSP);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        // ===== Cac nghiep vu =====

        private void btnLuuOrder_Click(object sender, EventArgs e)
        {
            LuuOrder(true);
        }

        private bool LuuOrder(bool thongBao)
        {
            try
            {
                int maHD = _hoaDonBus.LuuOrder(_hoaDon);
                _coThayDoi = false;
                int maBan = _banDangChon.MaBan;
                TaiSoDoBan();
                ChonBan(maBan);
                if (thongBao)
                    ThongBao.ThanhCong(maHD > 0 ? $"Đã lưu order cho {_banDangChon.TenBan} (HĐ #{maHD})." : "Order không còn món nên đã được hủy.");
                return true;
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
                return false;
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (_hoaDon == null || !_hoaDon.CoMon) return;
            using (var f = new ThanhToanForm(_hoaDon, _banDangChon.TenBan))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                int maHD = f.MaHoaDonDaThanhToan;
                _coThayDoi = false;
                int maBan = _banDangChon.MaBan;
                TaiSoDoBan();
                ChonBan(maBan);
                if (f.InHoaDon)
                    InHoaDon.XemTruoc(_hoaDonBus.LayChiTiet(maHD), this);
            }
        }

        private void btnChuyenBan_Click(object sender, EventArgs e)
        {
            ChuyenHoacGop(false);
        }

        private void btnGopBan_Click(object sender, EventArgs e)
        {
            ChuyenHoacGop(true);
        }

        private void ChuyenHoacGop(bool laGop)
        {
            if (_coThayDoi && !LuuOrder(false)) return;
            List<Ban> ds;
            try
            {
                // Chuyen: chon ban trong / da dat. Gop: chon ban dang phuc vu khac
                ds = _banBus.LayTatCa(true)
                    .Where(b => b.MaBan != _banDangChon.MaBan)
                    .Where(b => laGop ? b.TrangThai == TrangThaiBan.DangPhucVu : b.TrangThai != TrangThaiBan.DangPhucVu)
                    .ToList();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
                return;
            }
            if (ds.Count == 0)
            {
                ThongBao.CanhBao(laGop ? "Không có bàn nào khác đang phục vụ để gộp." : "Không còn bàn trống để chuyển.");
                return;
            }

            using (var f = new ChonBanForm(ds, laGop ? $"Gộp {_banDangChon.TenBan} vào bàn" : $"Chuyển {_banDangChon.TenBan} sang bàn"))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    int dich = f.BanDaChon.MaBan;
                    if (laGop)
                        _hoaDonBus.GopBan(_banDangChon.MaBan, dich);
                    else
                        _hoaDonBus.ChuyenBan(_banDangChon.MaBan, dich);
                    ThongBao.ThanhCong(laGop ? $"Đã gộp {_banDangChon.TenBan} vào {f.BanDaChon.TenBan}." : $"Đã chuyển sang {f.BanDaChon.TenBan}.");
                    TaiSoDoBan();
                    ChonBan(dich);
                }
                catch (Exception ex)
                {
                    ThongBao.BaoLoi(ex);
                    TaiSoDoBan();
                }
            }
        }

        private void btnHuyHoaDon_Click(object sender, EventArgs e)
        {
            if (_hoaDon == null || _hoaDon.MaHD == 0) return;
            string lyDo = NhapLieuForm.NhapChuoi("Hủy hóa đơn", $"Nhập lý do hủy hóa đơn #{_hoaDon.MaHD} của {_banDangChon.TenBan}:", "Khách đổi ý");
            if (lyDo == null) return;
            try
            {
                _hoaDonBus.HuyHoaDon(_hoaDon.MaHD, lyDo);
                ThongBao.ThanhCong("Đã hủy hóa đơn, bàn đã được trả về trạng thái trống.");
                int maBan = _banDangChon.MaBan;
                _coThayDoi = false;
                TaiSoDoBan();
                ChonBan(maBan);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnDatBan_Click(object sender, EventArgs e)
        {
            if (_banDangChon == null) return;
            try
            {
                _banBus.DoiTrangThaiDatBan(_banDangChon.MaBan);
                int maBan = _banDangChon.MaBan;
                TaiSoDoBan();
                ChonBan(maBan);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void pnlOrderDuoi_Paint(object sender, PaintEventArgs e)
        {
            using (Pen p = new Pen(Theme.Vien))
                e.Graphics.DrawLine(p, 0, 0, pnlOrderDuoi.Width, 0);
        }
    }
}
