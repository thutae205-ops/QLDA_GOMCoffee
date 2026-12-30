using Microsoft.Data.SqlClient;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.DAL
{
    public class KhuyenMaiDAL : BaseDAL<KhuyenMai>
    {
        private const string SelectKhuyenMai =
            "SELECT MaKM, TenKhuyenMai, LoaiKhuyenMai, GiaTri, DonToiThieu, GiamToiDa, NgayBatDau, NgayKetThuc, DangApDung, MoTa FROM dbo.KhuyenMai ";

        // Doc cot LoaiKhuyenMai de tao dung lop con (da hinh)
        protected override KhuyenMai DocDong(SqlDataReader r)
        {
            KhuyenMai km = KhuyenMai.TaoTheoLoai((string)r["LoaiKhuyenMai"]);
            km.MaKM = (int)r["MaKM"];
            km.TenKhuyenMai = (string)r["TenKhuyenMai"];
            km.GiaTri = (decimal)r["GiaTri"];
            km.DonToiThieu = (decimal)r["DonToiThieu"];
            km.GiamToiDa = DbHelper.DocSoThuc(r, "GiamToiDa");
            km.NgayBatDau = (DateTime)r["NgayBatDau"];
            km.NgayKetThuc = (DateTime)r["NgayKetThuc"];
            km.DangApDung = (bool)r["DangApDung"];
            km.MoTa = DbHelper.DocChuoi(r, "MoTa");
            return km;
        }

        public List<KhuyenMai> LayTatCa()
        {
            return LayDanhSach(SelectKhuyenMai + "ORDER BY NgayKetThuc DESC");
        }

        public KhuyenMai LayTheoMa(int maKM)
        {
            return LayMot(SelectKhuyenMai + "WHERE MaKM = @ma", P("@ma", maKM));
        }

        public List<KhuyenMai> LayDangHieuLuc(DateTime thoiDiem)
        {
            return LayDanhSach(SelectKhuyenMai +
                "WHERE DangApDung = 1 AND @t BETWEEN NgayBatDau AND NgayKetThuc ORDER BY GiaTri DESC", P("@t", thoiDiem));
        }

        public int Them(KhuyenMai km)
        {
            string sql = "INSERT INTO dbo.KhuyenMai (TenKhuyenMai, LoaiKhuyenMai, GiaTri, DonToiThieu, GiamToiDa, NgayBatDau, NgayKetThuc, DangApDung, MoTa) " +
                         "OUTPUT INSERTED.MaKM VALUES (@ten, @loai, @gt, @dtt, @gtd, @bd, @kt, @ad, @mota)";
            return Convert.ToInt32(DbHelper.LayGiaTri(sql, ThamSo(km)));
        }

        public bool Sua(KhuyenMai km)
        {
            string sql = "UPDATE dbo.KhuyenMai SET TenKhuyenMai = @ten, LoaiKhuyenMai = @loai, GiaTri = @gt, DonToiThieu = @dtt, " +
                         "GiamToiDa = @gtd, NgayBatDau = @bd, NgayKetThuc = @kt, DangApDung = @ad, MoTa = @mota WHERE MaKM = @ma";
            var ps = ThamSo(km).ToList();
            ps.Add(P("@ma", km.MaKM));
            return DbHelper.ThucThi(sql, ps.ToArray()) > 0;
        }

        public bool Xoa(int maKM)
        {
            return DbHelper.ThucThi("DELETE FROM dbo.KhuyenMai WHERE MaKM = @ma", P("@ma", maKM)) > 0;
        }

        public bool DaDuocSuDung(int maKM)
        {
            return Convert.ToInt32(DbHelper.LayGiaTri("SELECT COUNT(*) FROM dbo.HoaDon WHERE MaKM = @ma", P("@ma", maKM))) > 0;
        }

        private SqlParameter[] ThamSo(KhuyenMai km)
        {
            return new[]
            {
                P("@ten", km.TenKhuyenMai), P("@loai", km.LoaiKhuyenMai), P("@gt", km.GiaTri), P("@dtt", km.DonToiThieu),
                P("@gtd", km.GiamToiDa), P("@bd", km.NgayBatDau), P("@kt", km.NgayKetThuc), P("@ad", km.DangApDung), P("@mota", km.MoTa)
            };
        }
    }
}
