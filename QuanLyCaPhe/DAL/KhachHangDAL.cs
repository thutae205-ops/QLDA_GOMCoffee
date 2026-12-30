using Microsoft.Data.SqlClient;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.DAL
{
    public class KhachHangDAL : BaseDAL<KhachHang>
    {
        // Tinh luon so lan mua va tong chi tieu tu cac hoa don da thanh toan
        private const string SelectKhachHang =
            "SELECT kh.MaKH, kh.HoTen, kh.SoDienThoai, kh.Email, kh.DiemTichLuy, kh.NgayDangKy, kh.GhiChu, " +
            "(SELECT COUNT(*) FROM dbo.HoaDon h WHERE h.MaKH = kh.MaKH AND h.TrangThai = 'DaThanhToan') AS SoLanMua, " +
            "(SELECT ISNULL(SUM(h.ThanhTien), 0) FROM dbo.HoaDon h WHERE h.MaKH = kh.MaKH AND h.TrangThai = 'DaThanhToan') AS TongChiTieu " +
            "FROM dbo.KhachHang kh ";

        protected override KhachHang DocDong(SqlDataReader r)
        {
            var kh = new KhachHang
            {
                MaKH = (int)r["MaKH"],
                HoTen = (string)r["HoTen"],
                SoDienThoai = (string)r["SoDienThoai"],
                Email = DbHelper.DocChuoi(r, "Email"),
                NgayDangKy = (DateTime)r["NgayDangKy"],
                GhiChu = DbHelper.DocChuoi(r, "GhiChu"),
                SoLanMua = (int)r["SoLanMua"],
                TongChiTieu = (decimal)r["TongChiTieu"]
            };
            kh.GanDiem((int)r["DiemTichLuy"]);
            return kh;
        }

        public List<KhachHang> TimKiem(string tuKhoa)
        {
            string tk = (tuKhoa ?? "").Trim();
            return LayDanhSach(SelectKhachHang +
                "WHERE @tk = '' OR kh.HoTen LIKE @like OR kh.SoDienThoai LIKE @like ORDER BY kh.HoTen",
                P("@tk", tk), P("@like", "%" + tk + "%"));
        }

        public KhachHang LayTheoMa(int maKH)
        {
            return LayMot(SelectKhachHang + "WHERE kh.MaKH = @ma", P("@ma", maKH));
        }

        public KhachHang LayTheoSoDienThoai(string sdt)
        {
            return LayMot(SelectKhachHang + "WHERE kh.SoDienThoai = @sdt", P("@sdt", sdt));
        }

        public int Them(KhachHang kh)
        {
            string sql = "INSERT INTO dbo.KhachHang (HoTen, SoDienThoai, Email, GhiChu) OUTPUT INSERTED.MaKH VALUES (@ten, @sdt, @email, @gc)";
            return Convert.ToInt32(DbHelper.LayGiaTri(sql, P("@ten", kh.HoTen), P("@sdt", kh.SoDienThoai),
                P("@email", kh.Email), P("@gc", kh.GhiChu)));
        }

        public bool Sua(KhachHang kh)
        {
            string sql = "UPDATE dbo.KhachHang SET HoTen = @ten, SoDienThoai = @sdt, Email = @email, GhiChu = @gc WHERE MaKH = @ma";
            return DbHelper.ThucThi(sql, P("@ten", kh.HoTen), P("@sdt", kh.SoDienThoai), P("@email", kh.Email),
                P("@gc", kh.GhiChu), P("@ma", kh.MaKH)) > 0;
        }

        // Hoa don cu van giu lai, cot MaKH tu chuyen ve NULL (ON DELETE SET NULL)
        public bool Xoa(int maKH)
        {
            return DbHelper.ThucThi("DELETE FROM dbo.KhachHang WHERE MaKH = @ma", P("@ma", maKH)) > 0;
        }

        public bool TrungSoDienThoai(string sdt, int boQuaMa)
        {
            return Convert.ToInt32(DbHelper.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.KhachHang WHERE SoDienThoai = @sdt AND MaKH <> @ma",
                P("@sdt", sdt), P("@ma", boQuaMa))) > 0;
        }
    }
}
