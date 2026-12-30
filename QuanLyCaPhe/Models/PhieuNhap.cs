using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.Models
{
    public class ChiTietPhieuNhap
    {
        private decimal _soLuong;
        private decimal _donGia;

        public int MaPN { get; set; }
        public int MaNL { get; set; }
        public string TenNguyenLieu { get; set; }
        public string DonViTinh { get; set; }

        public decimal SoLuong
        {
            get => _soLuong;
            set
            {
                if (value <= 0) throw new NghiepVuException("Số lượng nhập phải lớn hơn 0.");
                _soLuong = value;
            }
        }

        public decimal DonGia
        {
            get => _donGia;
            set
            {
                if (value < 0) throw new NghiepVuException("Đơn giá nhập không được âm.");
                _donGia = value;
            }
        }

        public decimal ThanhTien => Math.Round(SoLuong * DonGia, 0);
    }

    public class PhieuNhap
    {
        private readonly List<ChiTietPhieuNhap> _chiTiet = new List<ChiTietPhieuNhap>();
        private decimal _tongTienDaLuu;

        public PhieuNhap()
        {
            NgayNhap = DateTime.Now;
        }

        public int MaPN { get; set; }
        public int? MaNV { get; set; }
        public string TenNhanVien { get; set; }
        public DateTime NgayNhap { get; set; }
        public string NhaCungCap { get; set; }
        public string GhiChu { get; set; }

        public IReadOnlyList<ChiTietPhieuNhap> ChiTiet => _chiTiet;

        // Neu chua nap chi tiet thi dung tong tien luu trong database
        public decimal TongTien => _chiTiet.Count > 0 ? _chiTiet.Sum(x => x.ThanhTien) : _tongTienDaLuu;

        public void ThemNguyenLieu(NguyenLieu nl, decimal soLuong, decimal donGia)
        {
            if (nl == null) throw new NghiepVuException("Vui lòng chọn nguyên liệu.");
            ChiTietPhieuNhap ct = _chiTiet.FirstOrDefault(x => x.MaNL == nl.MaNL);
            if (ct != null)
            {
                // nhap trung nguyen lieu thi cong don so luong, lay don gia moi
                ct.SoLuong += soLuong;
                ct.DonGia = donGia;
                return;
            }
            _chiTiet.Add(new ChiTietPhieuNhap
            {
                MaNL = nl.MaNL,
                TenNguyenLieu = nl.TenNguyenLieu,
                DonViTinh = nl.DonViTinh,
                SoLuong = soLuong,
                DonGia = donGia
            });
        }

        public void XoaNguyenLieu(int maNL)
        {
            _chiTiet.RemoveAll(x => x.MaNL == maNL);
        }

        public void XoaHet()
        {
            _chiTiet.Clear();
        }

        public void NapChiTiet(IEnumerable<ChiTietPhieuNhap> ds)
        {
            _chiTiet.Clear();
            _chiTiet.AddRange(ds);
        }

        public void GanTongTien(decimal tong)
        {
            _tongTienDaLuu = tong;
        }

        public void KiemTraHopLe()
        {
            if (string.IsNullOrWhiteSpace(NhaCungCap))
                throw new NghiepVuException("Vui lòng nhập nhà cung cấp.");
            if (_chiTiet.Count == 0)
                throw new NghiepVuException("Phiếu nhập phải có ít nhất một nguyên liệu.");
        }
    }
}
