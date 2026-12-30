using Microsoft.Data.SqlClient;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.DAL
{
    public class SanPhamDAL : BaseDAL<SanPham>
    {
        private const string SelectSanPham =
            "SELECT sp.MaSP, sp.TenSanPham, sp.MaDM, dm.TenDanhMuc, sp.DonGia, sp.DonViTinh, sp.MoTa, sp.DangBan " +
            "FROM dbo.SanPham sp JOIN dbo.DanhMuc dm ON dm.MaDM = sp.MaDM ";

        protected override SanPham DocDong(SqlDataReader r)
        {
            return new SanPham
            {
                MaSP = (int)r["MaSP"],
                TenSanPham = (string)r["TenSanPham"],
                MaDM = (int)r["MaDM"],
                TenDanhMuc = (string)r["TenDanhMuc"],
                DonGia = (decimal)r["DonGia"],
                DonViTinh = (string)r["DonViTinh"],
                MoTa = DbHelper.DocChuoi(r, "MoTa"),
                DangBan = (bool)r["DangBan"]
            };
        }

        // maDM = null: moi danh muc; chiDangBan = true: chi lay mon con ban
        public List<SanPham> TimKiem(string tuKhoa, int? maDM, bool chiDangBan)
        {
            string tk = (tuKhoa ?? "").Trim();
            string sql = SelectSanPham +
                "WHERE (@tk = '' OR sp.TenSanPham LIKE @like) AND (@dm IS NULL OR sp.MaDM = @dm) " +
                "AND (@chiDangBan = 0 OR sp.DangBan = 1) ORDER BY sp.MaDM, sp.TenSanPham";
            return LayDanhSach(sql, P("@tk", tk), P("@like", "%" + tk + "%"), P("@dm", maDM), P("@chiDangBan", chiDangBan));
        }

        public SanPham LayTheoMa(int maSP)
        {
            return LayMot(SelectSanPham + "WHERE sp.MaSP = @ma", P("@ma", maSP));
        }

        public int Them(SanPham sp)
        {
            string sql = "INSERT INTO dbo.SanPham (TenSanPham, MaDM, DonGia, DonViTinh, MoTa, DangBan) " +
                         "OUTPUT INSERTED.MaSP VALUES (@ten, @dm, @gia, @dvt, @mota, @db)";
            return Convert.ToInt32(DbHelper.LayGiaTri(sql, P("@ten", sp.TenSanPham), P("@dm", sp.MaDM), P("@gia", sp.DonGia),
                P("@dvt", sp.DonViTinh), P("@mota", sp.MoTa), P("@db", sp.DangBan)));
        }

        public bool Sua(SanPham sp)
        {
            string sql = "UPDATE dbo.SanPham SET TenSanPham = @ten, MaDM = @dm, DonGia = @gia, DonViTinh = @dvt, " +
                         "MoTa = @mota, DangBan = @db WHERE MaSP = @ma";
            return DbHelper.ThucThi(sql, P("@ten", sp.TenSanPham), P("@dm", sp.MaDM), P("@gia", sp.DonGia),
                P("@dvt", sp.DonViTinh), P("@mota", sp.MoTa), P("@db", sp.DangBan), P("@ma", sp.MaSP)) > 0;
        }

        public bool Xoa(int maSP)
        {
            return DbHelper.ThucThi("DELETE FROM dbo.SanPham WHERE MaSP = @ma", P("@ma", maSP)) > 0;
        }

        public bool NgungBan(int maSP)
        {
            return DbHelper.ThucThi("UPDATE dbo.SanPham SET DangBan = 0 WHERE MaSP = @ma", P("@ma", maSP)) > 0;
        }

        public bool DaCoTrongHoaDon(int maSP)
        {
            return Convert.ToInt32(DbHelper.LayGiaTri("SELECT COUNT(*) FROM dbo.ChiTietHoaDon WHERE MaSP = @ma",
                P("@ma", maSP))) > 0;
        }

        public bool TrungTen(string ten, int boQuaMa)
        {
            return Convert.ToInt32(DbHelper.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.SanPham WHERE TenSanPham = @ten AND MaSP <> @ma",
                P("@ten", ten), P("@ma", boQuaMa))) > 0;
        }

        public int DemDangBan()
        {
            return Convert.ToInt32(DbHelper.LayGiaTri("SELECT COUNT(*) FROM dbo.SanPham WHERE DangBan = 1"));
        }
    }
}
