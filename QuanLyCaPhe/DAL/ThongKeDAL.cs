using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.DAL
{
    public class ThongKeDAL
    {
        private static SqlParameter P(string ten, object v) => DbHelper.P(ten, v);

        public TongQuanDashboard LayTongQuan()
        {
            string sql =
                "SELECT " +
                "(SELECT ISNULL(SUM(ThanhTien), 0) FROM dbo.HoaDon WHERE TrangThai = 'DaThanhToan' AND ThoiGianThanhToan >= @hom AND ThoiGianThanhToan < @mai) AS DoanhThu, " +
                "(SELECT COUNT(*) FROM dbo.HoaDon WHERE TrangThai = 'DaThanhToan' AND ThoiGianThanhToan >= @hom AND ThoiGianThanhToan < @mai) AS SoHD, " +
                "(SELECT COUNT(*) FROM dbo.Ban WHERE ConSuDung = 1 AND TrangThai = 'DangPhucVu') AS BanDung, " +
                "(SELECT COUNT(*) FROM dbo.Ban WHERE ConSuDung = 1) AS TongBan, " +
                "(SELECT COUNT(*) FROM dbo.SanPham WHERE DangBan = 1) AS SoSP, " +
                "(SELECT COUNT(*) FROM dbo.NguyenLieu WHERE SoLuongTon <= MucToiThieu) AS SapHet";
            return DbHelper.DocDanhSach(sql, r => new TongQuanDashboard
            {
                DoanhThuHomNay = (decimal)r["DoanhThu"],
                SoHoaDonHomNay = (int)r["SoHD"],
                SoBanDangDung = (int)r["BanDung"],
                TongSoBan = (int)r["TongBan"],
                SoSanPhamDangBan = (int)r["SoSP"],
                SoNguyenLieuSapHet = (int)r["SapHet"]
            }, P("@hom", DateTime.Today), P("@mai", DateTime.Today.AddDays(1))).First();
        }

        // Doanh thu tung ngay trong khoang (chi ngay co hoa don)
        public List<DoanhThuTheoMoc> DoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string sql = "SELECT CAST(ThoiGianThanhToan AS DATE) AS Ngay, COUNT(*) AS SoHD, SUM(ThanhTien) AS DoanhThu " +
                         "FROM dbo.HoaDon WHERE TrangThai = 'DaThanhToan' AND ThoiGianThanhToan >= @tu AND ThoiGianThanhToan < @den " +
                         "GROUP BY CAST(ThoiGianThanhToan AS DATE) ORDER BY Ngay";
            return DbHelper.DocDanhSach(sql, r => new DoanhThuTheoMoc
            {
                Nhan = ((DateTime)r["Ngay"]).ToString("dd/MM"),
                SoHoaDon = (int)r["SoHD"],
                DoanhThu = (decimal)r["DoanhThu"]
            }, P("@tu", tuNgay.Date), P("@den", denNgay.Date.AddDays(1)));
        }

        public List<DoanhThuTheoMoc> DoanhThuTheoThang(int nam)
        {
            string sql = "SELECT MONTH(ThoiGianThanhToan) AS Thang, COUNT(*) AS SoHD, SUM(ThanhTien) AS DoanhThu " +
                         "FROM dbo.HoaDon WHERE TrangThai = 'DaThanhToan' AND YEAR(ThoiGianThanhToan) = @nam " +
                         "GROUP BY MONTH(ThoiGianThanhToan) ORDER BY Thang";
            return DbHelper.DocDanhSach(sql, r => new DoanhThuTheoMoc
            {
                Nhan = "T" + r["Thang"],
                SoHoaDon = (int)r["SoHD"],
                DoanhThu = (decimal)r["DoanhThu"]
            }, P("@nam", nam));
        }

        public List<DoanhThuTheoMoc> DoanhThuTheoNam()
        {
            string sql = "SELECT YEAR(ThoiGianThanhToan) AS Nam, COUNT(*) AS SoHD, SUM(ThanhTien) AS DoanhThu " +
                         "FROM dbo.HoaDon WHERE TrangThai = 'DaThanhToan' GROUP BY YEAR(ThoiGianThanhToan) ORDER BY Nam";
            return DbHelper.DocDanhSach(sql, r => new DoanhThuTheoMoc
            {
                Nhan = r["Nam"].ToString(),
                SoHoaDon = (int)r["SoHD"],
                DoanhThu = (decimal)r["DoanhThu"]
            });
        }

        public List<SanPhamBanChay> SanPhamBanChay(DateTime tuNgay, DateTime denNgay, int top)
        {
            string sql = "SELECT TOP (@top) sp.TenSanPham, dm.TenDanhMuc, SUM(ct.SoLuong) AS SoLuong, SUM(ct.ThanhTien) AS DoanhThu " +
                         "FROM dbo.ChiTietHoaDon ct JOIN dbo.HoaDon hd ON hd.MaHD = ct.MaHD " +
                         "JOIN dbo.SanPham sp ON sp.MaSP = ct.MaSP JOIN dbo.DanhMuc dm ON dm.MaDM = sp.MaDM " +
                         "WHERE hd.TrangThai = 'DaThanhToan' AND hd.ThoiGianThanhToan >= @tu AND hd.ThoiGianThanhToan < @den " +
                         "GROUP BY sp.TenSanPham, dm.TenDanhMuc ORDER BY SoLuong DESC, DoanhThu DESC";
            return DbHelper.DocDanhSach(sql, r => new SanPhamBanChay
            {
                TenSanPham = (string)r["TenSanPham"],
                TenDanhMuc = (string)r["TenDanhMuc"],
                SoLuong = (int)r["SoLuong"],
                DoanhThu = (decimal)r["DoanhThu"]
            }, P("@top", top), P("@tu", tuNgay.Date), P("@den", denNgay.Date.AddDays(1)));
        }

        // Dung SqlDataAdapter lay bang doanh thu theo nhan vien
        public DataTable DoanhThuTheoNhanVien(DateTime tuNgay, DateTime denNgay)
        {
            string sql = "SELECT ISNULL(nv.HoTen, N'(Không rõ)') AS [Nhân viên], COUNT(*) AS [Số hóa đơn], SUM(hd.ThanhTien) AS [Doanh thu] " +
                         "FROM dbo.HoaDon hd LEFT JOIN dbo.NhanVien nv ON nv.MaNV = hd.MaNV " +
                         "WHERE hd.TrangThai = 'DaThanhToan' AND hd.ThoiGianThanhToan >= @tu AND hd.ThoiGianThanhToan < @den " +
                         "GROUP BY nv.HoTen ORDER BY [Doanh thu] DESC";
            return DbHelper.LayBang(sql, P("@tu", tuNgay.Date), P("@den", denNgay.Date.AddDays(1)));
        }

        public decimal TongTienNhapKho(DateTime tuNgay, DateTime denNgay)
        {
            object kq = DbHelper.LayGiaTri("SELECT ISNULL(SUM(TongTien), 0) FROM dbo.PhieuNhap WHERE NgayNhap >= @tu AND NgayNhap < @den",
                P("@tu", tuNgay.Date), P("@den", denNgay.Date.AddDays(1)));
            return Convert.ToDecimal(kq);
        }
    }
}
