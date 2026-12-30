using Microsoft.Data.SqlClient;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.DAL
{
    public class TaiKhoanDAL : BaseDAL<TaiKhoan>
    {
        private const string SelectTaiKhoan =
            "SELECT tk.MaTK, tk.TenDangNhap, tk.MatKhauHash, tk.MuoiBam, tk.VaiTro, tk.MaNV, tk.DangHoatDong, tk.NgayTao, nv.HoTen " +
            "FROM dbo.TaiKhoan tk LEFT JOIN dbo.NhanVien nv ON nv.MaNV = tk.MaNV ";

        protected override TaiKhoan DocDong(SqlDataReader r)
        {
            var tk = new TaiKhoan
            {
                MaTK = (int)r["MaTK"],
                TenDangNhap = (string)r["TenDangNhap"],
                VaiTro = (string)r["VaiTro"] == "Admin" ? VaiTro.Admin : VaiTro.NhanVien,
                MaNV = DbHelper.DocSoNguyen(r, "MaNV"),
                TenNhanVien = DbHelper.DocChuoi(r, "HoTen"),
                DangHoatDong = (bool)r["DangHoatDong"],
                NgayTao = (DateTime)r["NgayTao"]
            };
            tk.GanMatKhauDaBam((string)r["MatKhauHash"], (string)r["MuoiBam"]);
            return tk;
        }

        public TaiKhoan LayTheoTenDangNhap(string tenDangNhap)
        {
            return LayMot(SelectTaiKhoan + "WHERE tk.TenDangNhap = @ten", P("@ten", tenDangNhap));
        }

        public TaiKhoan LayTheoMa(int maTK)
        {
            return LayMot(SelectTaiKhoan + "WHERE tk.MaTK = @ma", P("@ma", maTK));
        }

        public List<TaiKhoan> LayTatCa()
        {
            return LayDanhSach(SelectTaiKhoan + "ORDER BY tk.VaiTro, tk.TenDangNhap");
        }

        public int Them(TaiKhoan tk)
        {
            string sql = "INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhauHash, MuoiBam, VaiTro, MaNV, DangHoatDong) " +
                         "OUTPUT INSERTED.MaTK VALUES (@ten, @hash, @muoi, @vt, @nv, @hd)";
            return Convert.ToInt32(DbHelper.LayGiaTri(sql,
                P("@ten", tk.TenDangNhap), P("@hash", tk.MatKhauHash), P("@muoi", tk.MuoiBam),
                P("@vt", tk.VaiTro.ToString()), P("@nv", tk.MaNV), P("@hd", tk.DangHoatDong)));
        }

        public bool CapNhat(TaiKhoan tk)
        {
            string sql = "UPDATE dbo.TaiKhoan SET VaiTro = @vt, MaNV = @nv, DangHoatDong = @hd WHERE MaTK = @ma";
            return DbHelper.ThucThi(sql, P("@vt", tk.VaiTro.ToString()), P("@nv", tk.MaNV),
                P("@hd", tk.DangHoatDong), P("@ma", tk.MaTK)) > 0;
        }

        public bool DoiMatKhau(TaiKhoan tk)
        {
            return DbHelper.ThucThi("UPDATE dbo.TaiKhoan SET MatKhauHash = @hash, MuoiBam = @muoi WHERE MaTK = @ma",
                P("@hash", tk.MatKhauHash), P("@muoi", tk.MuoiBam), P("@ma", tk.MaTK)) > 0;
        }

        public bool Xoa(int maTK)
        {
            return DbHelper.ThucThi("DELETE FROM dbo.TaiKhoan WHERE MaTK = @ma", P("@ma", maTK)) > 0;
        }

        public bool TonTai(string tenDangNhap)
        {
            return Convert.ToInt32(DbHelper.LayGiaTri("SELECT COUNT(*) FROM dbo.TaiKhoan WHERE TenDangNhap = @ten",
                P("@ten", tenDangNhap))) > 0;
        }

        public int DemAdminHoatDong(int boQuaMa)
        {
            return Convert.ToInt32(DbHelper.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.TaiKhoan WHERE VaiTro = 'Admin' AND DangHoatDong = 1 AND MaTK <> @ma",
                P("@ma", boQuaMa)));
        }
    }
}
