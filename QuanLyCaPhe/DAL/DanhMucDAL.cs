using Microsoft.Data.SqlClient;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.DAL
{
    public class DanhMucDAL : BaseDAL<DanhMuc>
    {
        protected override DanhMuc DocDong(SqlDataReader r)
        {
            return new DanhMuc
            {
                MaDM = (int)r["MaDM"],
                TenDanhMuc = (string)r["TenDanhMuc"],
                MoTa = DbHelper.DocChuoi(r, "MoTa"),
                SoSanPham = (int)r["SoSanPham"]
            };
        }

        public List<DanhMuc> LayTatCa()
        {
            string sql = "SELECT dm.MaDM, dm.TenDanhMuc, dm.MoTa, " +
                         "(SELECT COUNT(*) FROM dbo.SanPham sp WHERE sp.MaDM = dm.MaDM) AS SoSanPham " +
                         "FROM dbo.DanhMuc dm ORDER BY dm.MaDM";
            return LayDanhSach(sql);
        }

        public int Them(DanhMuc dm)
        {
            return Convert.ToInt32(DbHelper.LayGiaTri(
                "INSERT INTO dbo.DanhMuc (TenDanhMuc, MoTa) OUTPUT INSERTED.MaDM VALUES (@ten, @mota)",
                P("@ten", dm.TenDanhMuc), P("@mota", dm.MoTa)));
        }

        public bool Sua(DanhMuc dm)
        {
            return DbHelper.ThucThi("UPDATE dbo.DanhMuc SET TenDanhMuc = @ten, MoTa = @mota WHERE MaDM = @ma",
                P("@ten", dm.TenDanhMuc), P("@mota", dm.MoTa), P("@ma", dm.MaDM)) > 0;
        }

        public bool Xoa(int maDM)
        {
            return DbHelper.ThucThi("DELETE FROM dbo.DanhMuc WHERE MaDM = @ma", P("@ma", maDM)) > 0;
        }

        public bool TrungTen(string ten, int boQuaMa)
        {
            return Convert.ToInt32(DbHelper.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.DanhMuc WHERE TenDanhMuc = @ten AND MaDM <> @ma",
                P("@ten", ten), P("@ma", boQuaMa))) > 0;
        }

        public int DemSanPham(int maDM)
        {
            return Convert.ToInt32(DbHelper.LayGiaTri("SELECT COUNT(*) FROM dbo.SanPham WHERE MaDM = @ma", P("@ma", maDM)));
        }
    }
}
