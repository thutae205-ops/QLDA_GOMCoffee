using Microsoft.Data.SqlClient;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.DAL
{
    public class NguyenLieuDAL : BaseDAL<NguyenLieu>
    {
        private const string SelectNguyenLieu =
            "SELECT MaNL, TenNguyenLieu, DonViTinh, SoLuongTon, MucToiThieu, DonGiaNhap FROM dbo.NguyenLieu ";

        protected override NguyenLieu DocDong(SqlDataReader r)
        {
            var nl = new NguyenLieu
            {
                MaNL = (int)r["MaNL"],
                TenNguyenLieu = (string)r["TenNguyenLieu"],
                DonViTinh = (string)r["DonViTinh"],
                MucToiThieu = (decimal)r["MucToiThieu"],
                DonGiaNhap = (decimal)r["DonGiaNhap"]
            };
            nl.GanTonKho((decimal)r["SoLuongTon"]);
            return nl;
        }

        public List<NguyenLieu> TimKiem(string tuKhoa, bool chiSapHet)
        {
            string tk = (tuKhoa ?? "").Trim();
            return LayDanhSach(SelectNguyenLieu +
                "WHERE (@tk = '' OR TenNguyenLieu LIKE @like) AND (@sapHet = 0 OR SoLuongTon <= MucToiThieu) " +
                "ORDER BY CASE WHEN SoLuongTon <= MucToiThieu THEN 0 ELSE 1 END, TenNguyenLieu",
                P("@tk", tk), P("@like", "%" + tk + "%"), P("@sapHet", chiSapHet));
        }

        public NguyenLieu LayTheoMa(int maNL)
        {
            return LayMot(SelectNguyenLieu + "WHERE MaNL = @ma", P("@ma", maNL));
        }

        public int Them(NguyenLieu nl)
        {
            string sql = "INSERT INTO dbo.NguyenLieu (TenNguyenLieu, DonViTinh, SoLuongTon, MucToiThieu, DonGiaNhap) " +
                         "OUTPUT INSERTED.MaNL VALUES (@ten, @dvt, @ton, @min, @gia)";
            return Convert.ToInt32(DbHelper.LayGiaTri(sql, P("@ten", nl.TenNguyenLieu), P("@dvt", nl.DonViTinh),
                P("@ton", nl.SoLuongTon), P("@min", nl.MucToiThieu), P("@gia", nl.DonGiaNhap)));
        }

        // Sua thong tin chung, khong sua so luong ton (ton chi doi qua nhap kho hoac kiem ke)
        public bool Sua(NguyenLieu nl)
        {
            string sql = "UPDATE dbo.NguyenLieu SET TenNguyenLieu = @ten, DonViTinh = @dvt, MucToiThieu = @min, DonGiaNhap = @gia WHERE MaNL = @ma";
            return DbHelper.ThucThi(sql, P("@ten", nl.TenNguyenLieu), P("@dvt", nl.DonViTinh),
                P("@min", nl.MucToiThieu), P("@gia", nl.DonGiaNhap), P("@ma", nl.MaNL)) > 0;
        }

        public bool CapNhatTonKho(int maNL, decimal soLuongThucTe)
        {
            return DbHelper.ThucThi("UPDATE dbo.NguyenLieu SET SoLuongTon = @sl WHERE MaNL = @ma",
                P("@sl", soLuongThucTe), P("@ma", maNL)) > 0;
        }

        public bool Xoa(int maNL)
        {
            return DbHelper.ThucThi("DELETE FROM dbo.NguyenLieu WHERE MaNL = @ma", P("@ma", maNL)) > 0;
        }

        public bool DaCoPhieuNhap(int maNL)
        {
            return Convert.ToInt32(DbHelper.LayGiaTri("SELECT COUNT(*) FROM dbo.ChiTietPhieuNhap WHERE MaNL = @ma",
                P("@ma", maNL))) > 0;
        }

        public bool TrungTen(string ten, int boQuaMa)
        {
            return Convert.ToInt32(DbHelper.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.NguyenLieu WHERE TenNguyenLieu = @ten AND MaNL <> @ma",
                P("@ten", ten), P("@ma", boQuaMa))) > 0;
        }

        public int DemSapHet()
        {
            return Convert.ToInt32(DbHelper.LayGiaTri("SELECT COUNT(*) FROM dbo.NguyenLieu WHERE SoLuongTon <= MucToiThieu"));
        }
    }
}
