using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.Models
{
    // Ten enum trung voi gia tri cot HoaDon.TrangThai
    public enum TrangThaiHoaDon
    {
        ChuaThanhToan,
        DaThanhToan,
        DaHuy
    }

    public class HoaDon
    {
        // Danh sach mon de private, chi sua qua cac phuong thuc ben duoi
        private readonly List<ChiTietHoaDon> _chiTiet = new List<ChiTietHoaDon>();
        private IKhuyenMai _khuyenMai;

        public HoaDon()
        {
            ThoiGianVao = DateTime.Now;
            TrangThai = TrangThaiHoaDon.ChuaThanhToan;
        }

        public int MaHD { get; set; }
        public int? MaBan { get; set; }
        public string TenBan { get; set; }
        public int? MaNV { get; set; }
        public string TenNhanVien { get; set; }
        public int? MaKH { get; set; }
        public string TenKhachHang { get; set; }
        public int? MaKM { get; set; }
        public string TenKhuyenMai { get; set; }
        public DateTime ThoiGianVao { get; set; }
        public DateTime? ThoiGianThanhToan { get; set; }
        public string PhuongThucTT { get; set; }
        public decimal? TienKhachDua { get; set; }
        public TrangThaiHoaDon TrangThai { get; set; }
        public string GhiChu { get; set; }

        public decimal TongTien { get; private set; }
        public decimal TienGiam { get; private set; }
        public decimal ThanhTien { get; private set; }

        public IReadOnlyList<ChiTietHoaDon> ChiTiet => _chiTiet;
        public int SoMon => _chiTiet.Count;
        public int TongSoLuong => _chiTiet.Sum(ct => ct.SoLuong);
        public bool CoMon => _chiTiet.Count > 0;

        public string TrangThaiText
        {
            get
            {
                switch (TrangThai)
                {
                    case TrangThaiHoaDon.DaThanhToan: return "Đã thanh toán";
                    case TrangThaiHoaDon.DaHuy: return "Đã hủy";
                    default: return "Chưa thanh toán";
                }
            }
        }

        public string PhuongThucText
        {
            get
            {
                if (PhuongThucTT == "TienMat") return "Tiền mặt";
                if (PhuongThucTT == "ChuyenKhoan") return "Chuyển khoản";
                return "";
            }
        }

        public void ThemMon(SanPham sp, int soLuong = 1)
        {
            if (sp == null) throw new NghiepVuException("Vui lòng chọn món.");
            if (!sp.DangBan) throw new NghiepVuException($"Món \"{sp.TenSanPham}\" đã ngừng bán.");
            if (TrangThai != TrangThaiHoaDon.ChuaThanhToan)
                throw new NghiepVuException("Hóa đơn đã đóng, không thể thêm món.");

            ChiTietHoaDon ct = _chiTiet.FirstOrDefault(x => x.MaSP == sp.MaSP);
            if (ct == null)
                _chiTiet.Add(new ChiTietHoaDon(sp, soLuong));
            else
                ct.SoLuong = ct.SoLuong + soLuong;
            TinhLaiTien();
        }

        public void DatSoLuong(int maSP, int soLuong)
        {
            ChiTietHoaDon ct = TimMon(maSP);
            if (soLuong <= 0)
                _chiTiet.Remove(ct);
            else
                ct.SoLuong = soLuong;
            TinhLaiTien();
        }

        public void GiamMon(int maSP)
        {
            ChiTietHoaDon ct = TimMon(maSP);
            DatSoLuong(maSP, ct.SoLuong - 1);
        }

        public void XoaMon(int maSP)
        {
            _chiTiet.Remove(TimMon(maSP));
            TinhLaiTien();
        }

        // Nap chi tiet da luu trong database (khong kiem tra trang thai)
        public void NapChiTiet(IEnumerable<ChiTietHoaDon> ds)
        {
            _chiTiet.Clear();
            _chiTiet.AddRange(ds);
            if (_chiTiet.Count > 0) TinhLaiTien();
        }

        public void ApDungKhuyenMai(KhuyenMai km)
        {
            if (km == null)
            {
                BoKhuyenMai();
                return;
            }
            decimal tong = _chiTiet.Sum(ct => ct.ThanhTien);
            if (!km.CoTheApDung(tong, DateTime.Now))
                throw new NghiepVuException("Hóa đơn chưa đủ điều kiện áp dụng \"" + km.TenKhuyenMai + "\".");
            _khuyenMai = km;
            MaKM = km.MaKM;
            TenKhuyenMai = km.TenKhuyenMai;
            TinhLaiTien();
        }

        public void BoKhuyenMai()
        {
            _khuyenMai = null;
            MaKM = null;
            TenKhuyenMai = null;
            TinhLaiTien();
        }

        // Gan so tien doc tu database cho hoa don chi dung de xem
        public void GanSoTien(decimal tongTien, decimal tienGiam, decimal thanhTien)
        {
            TongTien = tongTien;
            TienGiam = tienGiam;
            ThanhTien = thanhTien;
        }

        private void TinhLaiTien()
        {
            TongTien = _chiTiet.Sum(ct => ct.ThanhTien);
            // Neu tong tien giam xuong duoi muc toi thieu thi tu bo khuyen mai
            if (_khuyenMai != null && !_khuyenMai.CoTheApDung(TongTien, DateTime.Now))
            {
                _khuyenMai = null;
                MaKM = null;
                TenKhuyenMai = null;
            }
            TienGiam = _khuyenMai == null ? 0 : _khuyenMai.TinhTienGiam(TongTien);
            ThanhTien = TongTien - TienGiam;
        }

        private ChiTietHoaDon TimMon(int maSP)
        {
            ChiTietHoaDon ct = _chiTiet.FirstOrDefault(x => x.MaSP == maSP);
            if (ct == null) throw new NghiepVuException("Món này không có trong hóa đơn.");
            return ct;
        }
    }
}
