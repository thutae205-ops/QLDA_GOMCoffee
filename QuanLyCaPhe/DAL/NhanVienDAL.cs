using Microsoft.Data.SqlClient;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.DAL
{
    public class NhanVienDAL : BaseDAL<NhanVien>
    {
        private const string SelectNhanVien =
            "SELECT MaNV, HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, ChucVu, Luong, NgayVaoLam, DangLam FROM dbo.NhanVien ";

        protected override NhanVien DocDong(SqlDataReader r)
        {
            return new NhanVien
            {
                MaNV = (int)r["MaNV"],
                HoTen = (string)r["HoTen"],
                GioiTinh = (string)r["GioiTinh"],
                NgaySinh = DbHelper.DocNgay(r, "NgaySinh"),
                SoDienThoai = (string)r["SoDienThoai"],
                Email = DbHelper.DocChuoi(r, "Email"),
                DiaChi = DbHelper.DocChuoi(r, "DiaChi"),
                ChucVu = (string)r["ChucVu"],
                Luong = (decimal)r["Luong"],
                NgayVaoLam = (DateTime)r["NgayVaoLam"],
                DangLam = (bool)r["DangLam"]
            };
        }

        // dangLam = null nghia la lay tat ca
        public List<NhanVien> TimKiem(string tuKhoa, bool? dangLam)
        {
            string sql = SelectNhanVien +
                "WHERE (@tk = '' OR HoTen LIKE @like OR SoDienThoai LIKE @like OR ChucVu LIKE @like) " +
                "AND (@dangLam IS NULL OR DangLam = @dangLam) ORDER BY DangLam DESC, HoTen";
            string tk = (tuKhoa ?? "").Trim();
            return LayDanhSach(sql, P("@tk", tk), P("@like", "%" + tk + "%"), P("@dangLam", dangLam));
        }

        public NhanVien LayTheoMa(int maNV)
        {
            return LayMot(SelectNhanVien + "WHERE MaNV = @ma", P("@ma", maNV));
        }

        // Nhan vien dang lam va chua co tai khoan (de tao tai khoan moi)
        public List<NhanVien> LayChuaCoTaiKhoan(int? giuLaiMaNV)
        {
            string sql = SelectNhanVien +
                "WHERE DangLam = 1 AND (MaNV = @giu OR MaNV NOT IN (SELECT MaNV FROM dbo.TaiKhoan WHERE MaNV IS NOT NULL)) ORDER BY HoTen";
            return LayDanhSach(sql, P("@giu", giuLaiMaNV));
        }

        public int Them(NhanVien nv)
        {
            string sql = "INSERT INTO dbo.NhanVien (HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, ChucVu, Luong, NgayVaoLam, DangLam) " +
                         "OUTPUT INSERTED.MaNV VALUES (@ten, @gt, @ns, @sdt, @email, @dc, @cv, @luong, @nvl, @dl)";
            return Convert.ToInt32(DbHelper.LayGiaTri(sql, ThamSo(nv)));
        }

        public bool Sua(NhanVien nv)
        {
            string sql = "UPDATE dbo.NhanVien SET HoTen = @ten, GioiTinh = @gt, NgaySinh = @ns, SoDienThoai = @sdt, Email = @email, " +
                         "DiaChi = @dc, ChucVu = @cv, Luong = @luong, NgayVaoLam = @nvl, DangLam = @dl WHERE MaNV = @ma";
            var ps = ThamSo(nv).ToList();
            ps.Add(P("@ma", nv.MaNV));
            return DbHelper.ThucThi(sql, ps.ToArray()) > 0;
        }

        public bool Xoa(int maNV)
        {
            return DbHelper.ThucThi("DELETE FROM dbo.NhanVien WHERE MaNV = @ma", P("@ma", maNV)) > 0;
        }

        public bool CapNhatTrangThai(int maNV, bool dangLam)
        {
            return DbHelper.ThucThi("UPDATE dbo.NhanVien SET DangLam = @dl WHERE MaNV = @ma",
                P("@dl", dangLam), P("@ma", maNV)) > 0;
        }

        public bool TrungSoDienThoai(string sdt, int boQuaMa)
        {
            object kq = DbHelper.LayGiaTri("SELECT COUNT(*) FROM dbo.NhanVien WHERE SoDienThoai = @sdt AND MaNV <> @ma",
                P("@sdt", sdt), P("@ma", boQuaMa));
            return Convert.ToInt32(kq) > 0;
        }

        // Kiem tra nhan vien da lap hoa don, phieu nhap hoac co tai khoan chua
        public bool CoDuLieuLienQuan(int maNV)
        {
            string sql = "SELECT (SELECT COUNT(*) FROM dbo.HoaDon WHERE MaNV = @ma) + " +
                         "(SELECT COUNT(*) FROM dbo.PhieuNhap WHERE MaNV = @ma) + " +
                         "(SELECT COUNT(*) FROM dbo.TaiKhoan WHERE MaNV = @ma)";
            return Convert.ToInt32(DbHelper.LayGiaTri(sql, P("@ma", maNV))) > 0;
        }

        private SqlParameter[] ThamSo(NhanVien nv)
        {
            return new[]
            {
                P("@ten", nv.HoTen), P("@gt", nv.GioiTinh), P("@ns", nv.NgaySinh), P("@sdt", nv.SoDienThoai),
                P("@email", nv.Email), P("@dc", nv.DiaChi), P("@cv", nv.ChucVu), P("@luong", nv.Luong),
                P("@nvl", nv.NgayVaoLam.Date), P("@dl", nv.DangLam)
            };
        }
    }
}
