namespace QuanLyCaPhe.Models
{
    // Cac lop nho chua ket qua thong ke de hien thi

    public class DoanhThuTheoMoc
    {
        public string Nhan { get; set; }
        public int SoHoaDon { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class SanPhamBanChay
    {
        public string TenSanPham { get; set; }
        public string TenDanhMuc { get; set; }
        public int SoLuong { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class TongQuanDashboard
    {
        public decimal DoanhThuHomNay { get; set; }
        public int SoHoaDonHomNay { get; set; }
        public int SoBanDangDung { get; set; }
        public int TongSoBan { get; set; }
        public int SoSanPhamDangBan { get; set; }
        public int SoNguyenLieuSapHet { get; set; }
    }
}
