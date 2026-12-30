using Microsoft.Data.SqlClient;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.DAL
{
    public class BanDAL : BaseDAL<Ban>
    {
        private const string SelectBan = "SELECT MaBan, TenBan, KhuVuc, SoGhe, TrangThai, ConSuDung FROM dbo.Ban ";

        protected override Ban DocDong(SqlDataReader r)
        {
            return new Ban
            {
                MaBan = (int)r["MaBan"],
                TenBan = (string)r["TenBan"],
                KhuVuc = (string)r["KhuVuc"],
                SoGhe = (int)r["SoGhe"],
                TrangThai = Enum.Parse<TrangThaiBan>((string)r["TrangThai"]),
                ConSuDung = (bool)r["ConSuDung"]
            };
        }

        public List<Ban> LayTatCa(bool chiBanConSuDung)
        {
            return LayDanhSach(SelectBan + "WHERE @chi = 0 OR ConSuDung = 1 ORDER BY TenBan", P("@chi", chiBanConSuDung));
        }

        public Ban LayTheoMa(int maBan)
        {
            return LayMot(SelectBan + "WHERE MaBan = @ma", P("@ma", maBan));
        }

        public int Them(Ban b)
        {
            string sql = "INSERT INTO dbo.Ban (TenBan, KhuVuc, SoGhe, TrangThai, ConSuDung) OUTPUT INSERTED.MaBan " +
                         "VALUES (@ten, @kv, @ghe, @tt, @sd)";
            return Convert.ToInt32(DbHelper.LayGiaTri(sql, P("@ten", b.TenBan), P("@kv", b.KhuVuc), P("@ghe", b.SoGhe),
                P("@tt", b.TrangThai.ToString()), P("@sd", b.ConSuDung)));
        }

        public bool Sua(Ban b)
        {
            string sql = "UPDATE dbo.Ban SET TenBan = @ten, KhuVuc = @kv, SoGhe = @ghe, TrangThai = @tt, ConSuDung = @sd WHERE MaBan = @ma";
            return DbHelper.ThucThi(sql, P("@ten", b.TenBan), P("@kv", b.KhuVuc), P("@ghe", b.SoGhe),
                P("@tt", b.TrangThai.ToString()), P("@sd", b.ConSuDung), P("@ma", b.MaBan)) > 0;
        }

        public bool Xoa(int maBan)
        {
            return DbHelper.ThucThi("DELETE FROM dbo.Ban WHERE MaBan = @ma", P("@ma", maBan)) > 0;
        }

        public bool CapNhatTrangThai(int maBan, TrangThaiBan tt)
        {
            return DbHelper.ThucThi("UPDATE dbo.Ban SET TrangThai = @tt WHERE MaBan = @ma",
                P("@tt", tt.ToString()), P("@ma", maBan)) > 0;
        }

        public bool DaCoHoaDon(int maBan)
        {
            return Convert.ToInt32(DbHelper.LayGiaTri("SELECT COUNT(*) FROM dbo.HoaDon WHERE MaBan = @ma", P("@ma", maBan))) > 0;
        }

        public bool TrungTen(string ten, int boQuaMa)
        {
            return Convert.ToInt32(DbHelper.LayGiaTri("SELECT COUNT(*) FROM dbo.Ban WHERE TenBan = @ten AND MaBan <> @ma",
                P("@ten", ten), P("@ma", boQuaMa))) > 0;
        }
    }
}
