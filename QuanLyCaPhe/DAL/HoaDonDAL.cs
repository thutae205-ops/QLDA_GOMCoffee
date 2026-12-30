using Microsoft.Data.SqlClient;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.DAL
{
    public class HoaDonDAL : BaseDAL<HoaDon>
    {
        private const string SelectHoaDon =
            "SELECT hd.MaHD, hd.MaBan, b.TenBan, hd.MaNV, nv.HoTen AS TenNhanVien, hd.MaKH, kh.HoTen AS TenKhachHang, " +
            "hd.MaKM, km.TenKhuyenMai, hd.ThoiGianVao, hd.ThoiGianThanhToan, hd.TongTien, hd.TienGiam, hd.ThanhTien, " +
            "hd.PhuongThucTT, hd.TienKhachDua, hd.TrangThai, hd.GhiChu " +
            "FROM dbo.HoaDon hd " +
            "LEFT JOIN dbo.Ban b ON b.MaBan = hd.MaBan " +
            "LEFT JOIN dbo.NhanVien nv ON nv.MaNV = hd.MaNV " +
            "LEFT JOIN dbo.KhachHang kh ON kh.MaKH = hd.MaKH " +
            "LEFT JOIN dbo.KhuyenMai km ON km.MaKM = hd.MaKM ";

        protected override HoaDon DocDong(SqlDataReader r)
        {
            var hd = new HoaDon
            {
                MaHD = (int)r["MaHD"],
                MaBan = DbHelper.DocSoNguyen(r, "MaBan"),
                TenBan = DbHelper.DocChuoi(r, "TenBan"),
                MaNV = DbHelper.DocSoNguyen(r, "MaNV"),
                TenNhanVien = DbHelper.DocChuoi(r, "TenNhanVien"),
                MaKH = DbHelper.DocSoNguyen(r, "MaKH"),
                TenKhachHang = DbHelper.DocChuoi(r, "TenKhachHang"),
                MaKM = DbHelper.DocSoNguyen(r, "MaKM"),
                TenKhuyenMai = DbHelper.DocChuoi(r, "TenKhuyenMai"),
                ThoiGianVao = (DateTime)r["ThoiGianVao"],
                ThoiGianThanhToan = DbHelper.DocNgay(r, "ThoiGianThanhToan"),
                PhuongThucTT = DbHelper.DocChuoi(r, "PhuongThucTT"),
                TienKhachDua = DbHelper.DocSoThuc(r, "TienKhachDua"),
                TrangThai = Enum.Parse<TrangThaiHoaDon>((string)r["TrangThai"]),
                GhiChu = DbHelper.DocChuoi(r, "GhiChu")
            };
            hd.GanSoTien((decimal)r["TongTien"], (decimal)r["TienGiam"], (decimal)r["ThanhTien"]);
            return hd;
        }

        public HoaDon LayTheoMa(int maHD)
        {
            HoaDon hd = LayMot(SelectHoaDon + "WHERE hd.MaHD = @ma", P("@ma", maHD));
            if (hd != null) NapChiTietGiuSoTien(hd);
            return hd;
        }

        // Hoa don dang mo (chua thanh toan) cua 1 ban
        public HoaDon LayHoaDonDangMo(int maBan)
        {
            HoaDon hd = LayMot(SelectHoaDon + "WHERE hd.MaBan = @ban AND hd.TrangThai = 'ChuaThanhToan'", P("@ban", maBan));
            if (hd != null) hd.NapChiTiet(LayChiTiet(hd.MaHD));
            return hd;
        }

        public List<ChiTietHoaDon> LayChiTiet(int maHD)
        {
            string sql = "SELECT ct.MaHD, ct.MaSP, sp.TenSanPham, ct.SoLuong, ct.DonGia FROM dbo.ChiTietHoaDon ct " +
                         "JOIN dbo.SanPham sp ON sp.MaSP = ct.MaSP WHERE ct.MaHD = @ma ORDER BY sp.TenSanPham";
            return DbHelper.DocDanhSach(sql, r => new ChiTietHoaDon
            {
                MaHD = (int)r["MaHD"],
                MaSP = (int)r["MaSP"],
                TenSanPham = (string)r["TenSanPham"],
                SoLuong = (int)r["SoLuong"],
                DonGia = (decimal)r["DonGia"]
            }, P("@ma", maHD));
        }

        // Loc theo khoang ngay, trang thai (null = tat ca) va tu khoa (ma HD, ban, khach)
        public List<HoaDon> TimKiem(DateTime tuNgay, DateTime denNgay, TrangThaiHoaDon? trangThai, string tuKhoa)
        {
            string tk = (tuKhoa ?? "").Trim();
            string sql = SelectHoaDon +
                "WHERE COALESCE(hd.ThoiGianThanhToan, hd.ThoiGianVao) >= @tu AND COALESCE(hd.ThoiGianThanhToan, hd.ThoiGianVao) < @den " +
                "AND (@tt IS NULL OR hd.TrangThai = @tt) " +
                "AND (@tk = '' OR CAST(hd.MaHD AS VARCHAR(20)) = @tk OR b.TenBan LIKE @like OR kh.HoTen LIKE @like OR kh.SoDienThoai LIKE @like OR nv.HoTen LIKE @like) " +
                "ORDER BY hd.MaHD DESC";
            return LayDanhSach(sql, P("@tu", tuNgay.Date), P("@den", denNgay.Date.AddDays(1)),
                P("@tt", trangThai?.ToString()), P("@tk", tk), P("@like", "%" + tk + "%"));
        }

        public List<HoaDon> LayTheoKhachHang(int maKH)
        {
            return LayDanhSach(SelectHoaDon + "WHERE hd.MaKH = @kh AND hd.TrangThai = 'DaThanhToan' ORDER BY hd.ThoiGianThanhToan DESC",
                P("@kh", maKH));
        }

        public List<HoaDon> LayGanDay(int soLuong)
        {
            return LayDanhSach("SELECT TOP (@n) " + SelectHoaDon.Substring(7) +
                "WHERE hd.TrangThai = 'DaThanhToan' ORDER BY hd.ThoiGianThanhToan DESC", P("@n", soLuong));
        }

        // ===== Cac nghiep vu can transaction =====

        // Luu order: tao hoa don neu chua co, ghi lai chi tiet, ban chuyen sang dang phuc vu
        public int LuuOrder(HoaDon hd)
        {
            return DbHelper.ChayTransaction((conn, tran) =>
            {
                int maHD = TaoHoacKiemTraHoaDon(hd, conn, tran);
                GhiChiTiet(maHD, hd, conn, tran);
                CapNhatTongTien(maHD, conn, tran);
                CapNhatTrangThaiBan(hd.MaBan.Value, TrangThaiBan.DangPhucVu, conn, tran);
                return maHD;
            });
        }

        // Thanh toan: luu chi tiet, chot tien, tra ban, cong diem cho khach
        public int ThanhToan(HoaDon hd, ThanhToan tt)
        {
            return DbHelper.ChayTransaction((conn, tran) =>
            {
                int maHD = TaoHoacKiemTraHoaDon(hd, conn, tran);
                GhiChiTiet(maHD, hd, conn, tran);

                string sql = "UPDATE dbo.HoaDon SET MaKH = @kh, MaKM = @km, TongTien = @tong, TienGiam = @giam, ThanhTien = @thanh, " +
                             "PhuongThucTT = @pt, TienKhachDua = @dua, ThoiGianThanhToan = SYSDATETIME(), TrangThai = 'DaThanhToan', " +
                             "GhiChu = @gc, MaNV = ISNULL(MaNV, @nv) WHERE MaHD = @ma AND TrangThai = 'ChuaThanhToan'";
                using (SqlCommand cmd = DbHelper.TaoLenh(sql, conn, tran,
                    P("@kh", hd.MaKH), P("@km", hd.MaKM), P("@tong", hd.TongTien), P("@giam", hd.TienGiam),
                    P("@thanh", hd.ThanhTien), P("@pt", tt.MaPhuongThuc), P("@dua", tt.TienKhachTra),
                    P("@gc", tt.GhiChu() ?? hd.GhiChu), P("@nv", hd.MaNV), P("@ma", maHD)))
                {
                    if (cmd.ExecuteNonQuery() != 1)
                        throw new NghiepVuException("Hóa đơn đã được thanh toán hoặc đã hủy ở máy khác.");
                }

                if (hd.MaBan.HasValue)
                    CapNhatTrangThaiBan(hd.MaBan.Value, TrangThaiBan.Trong, conn, tran);

                if (hd.MaKH.HasValue)
                {
                    using (SqlCommand cmd = DbHelper.TaoLenh("UPDATE dbo.KhachHang SET DiemTichLuy = DiemTichLuy + @diem WHERE MaKH = @kh",
                        conn, tran, P("@diem", KhachHang.TinhDiem(hd.ThanhTien)), P("@kh", hd.MaKH)))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                return maHD;
            });
        }

        // Huy hoa don chua thanh toan va tra ban ve trang thai trong
        public void HuyHoaDon(int maHD, string lyDo)
        {
            DbHelper.ChayTransaction((conn, tran) =>
            {
                int? maBan;
                using (SqlCommand cmd = DbHelper.TaoLenh("SELECT MaBan FROM dbo.HoaDon WITH (UPDLOCK) WHERE MaHD = @ma AND TrangThai = 'ChuaThanhToan'",
                    conn, tran, P("@ma", maHD)))
                {
                    object kq = cmd.ExecuteScalar();
                    if (kq == null) throw new NghiepVuException("Chỉ hủy được hóa đơn chưa thanh toán.");
                    maBan = kq == DBNull.Value ? (int?)null : Convert.ToInt32(kq);
                }
                using (SqlCommand cmd = DbHelper.TaoLenh("UPDATE dbo.HoaDon SET TrangThai = 'DaHuy', GhiChu = @gc WHERE MaHD = @ma",
                    conn, tran, P("@gc", lyDo), P("@ma", maHD)))
                {
                    cmd.ExecuteNonQuery();
                }
                if (maBan.HasValue)
                    CapNhatTrangThaiBan(maBan.Value, TrangThaiBan.Trong, conn, tran);
                return 0;
            });
        }

        // Chuyen hoa don dang mo tu ban cu sang ban moi dang trong
        public void ChuyenBan(int maBanCu, int maBanMoi)
        {
            DbHelper.ChayTransaction((conn, tran) =>
            {
                int maHD = LayMaHoaDonMo(maBanCu, conn, tran);
                if (maHD == 0) throw new NghiepVuException("Bàn nguồn không có hóa đơn đang phục vụ.");
                if (LayMaHoaDonMo(maBanMoi, conn, tran) != 0)
                    throw new NghiepVuException("Bàn đích đang có khách, hãy dùng chức năng gộp bàn.");

                using (SqlCommand cmd = DbHelper.TaoLenh("UPDATE dbo.HoaDon SET MaBan = @moi WHERE MaHD = @ma", conn, tran,
                    P("@moi", maBanMoi), P("@ma", maHD)))
                {
                    cmd.ExecuteNonQuery();
                }
                CapNhatTrangThaiBan(maBanCu, TrangThaiBan.Trong, conn, tran);
                CapNhatTrangThaiBan(maBanMoi, TrangThaiBan.DangPhucVu, conn, tran);
                return 0;
            });
        }

        // Gop mon cua ban nguon vao hoa don cua ban dich, xoa hoa don nguon
        public void GopBan(int maBanNguon, int maBanDich)
        {
            DbHelper.ChayTransaction((conn, tran) =>
            {
                int hdNguon = LayMaHoaDonMo(maBanNguon, conn, tran);
                int hdDich = LayMaHoaDonMo(maBanDich, conn, tran);
                if (hdNguon == 0 || hdDich == 0)
                    throw new NghiepVuException("Cả hai bàn đều phải đang có hóa đơn chưa thanh toán.");

                string sqlGop =
                    "UPDATE d SET d.SoLuong = d.SoLuong + n.SoLuong FROM dbo.ChiTietHoaDon d " +
                    "JOIN dbo.ChiTietHoaDon n ON n.MaSP = d.MaSP AND n.MaHD = @nguon WHERE d.MaHD = @dich; " +
                    "INSERT INTO dbo.ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) " +
                    "SELECT @dich, n.MaSP, n.SoLuong, n.DonGia FROM dbo.ChiTietHoaDon n " +
                    "WHERE n.MaHD = @nguon AND n.MaSP NOT IN (SELECT MaSP FROM dbo.ChiTietHoaDon WHERE MaHD = @dich); " +
                    "DELETE FROM dbo.HoaDon WHERE MaHD = @nguon;";
                using (SqlCommand cmd = DbHelper.TaoLenh(sqlGop, conn, tran, P("@nguon", hdNguon), P("@dich", hdDich)))
                {
                    cmd.ExecuteNonQuery();
                }
                CapNhatTongTien(hdDich, conn, tran);
                CapNhatTrangThaiBan(maBanNguon, TrangThaiBan.Trong, conn, tran);
                return 0;
            });
        }

        // ===== Ham phu dung trong transaction =====

        private int TaoHoacKiemTraHoaDon(HoaDon hd, SqlConnection conn, SqlTransaction tran)
        {
            if (hd.MaHD > 0)
            {
                using (SqlCommand cmd = DbHelper.TaoLenh("SELECT TrangThai FROM dbo.HoaDon WITH (UPDLOCK) WHERE MaHD = @ma",
                    conn, tran, P("@ma", hd.MaHD)))
                {
                    object tt = cmd.ExecuteScalar();
                    if (tt == null || (string)tt != "ChuaThanhToan")
                        throw new NghiepVuException("Hóa đơn không còn ở trạng thái chưa thanh toán.");
                }
                return hd.MaHD;
            }

            // Ban phai chua co hoa don mo, tranh 2 may cung mo 1 ban
            if (LayMaHoaDonMo(hd.MaBan.Value, conn, tran) != 0)
                throw new NghiepVuException("Bàn này vừa được mở hóa đơn ở máy khác, vui lòng tải lại.");

            string sql = "INSERT INTO dbo.HoaDon (MaBan, MaNV, ThoiGianVao, TrangThai) OUTPUT INSERTED.MaHD VALUES (@ban, @nv, @vao, 'ChuaThanhToan')";
            using (SqlCommand cmd = DbHelper.TaoLenh(sql, conn, tran, P("@ban", hd.MaBan), P("@nv", hd.MaNV), P("@vao", hd.ThoiGianVao)))
            {
                int ma = Convert.ToInt32(cmd.ExecuteScalar());
                hd.MaHD = ma;
                return ma;
            }
        }

        private void GhiChiTiet(int maHD, HoaDon hd, SqlConnection conn, SqlTransaction tran)
        {
            using (SqlCommand cmd = DbHelper.TaoLenh("DELETE FROM dbo.ChiTietHoaDon WHERE MaHD = @ma", conn, tran, P("@ma", maHD)))
            {
                cmd.ExecuteNonQuery();
            }
            foreach (ChiTietHoaDon ct in hd.ChiTiet)
            {
                using (SqlCommand cmd = DbHelper.TaoLenh(
                    "INSERT INTO dbo.ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@hd, @sp, @sl, @gia)", conn, tran,
                    P("@hd", maHD), P("@sp", ct.MaSP), P("@sl", ct.SoLuong), P("@gia", ct.DonGia)))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void CapNhatTongTien(int maHD, SqlConnection conn, SqlTransaction tran)
        {
            string sql = "UPDATE dbo.HoaDon SET TongTien = t.Tong, ThanhTien = t.Tong, TienGiam = 0 " +
                         "FROM (SELECT ISNULL(SUM(ThanhTien), 0) AS Tong FROM dbo.ChiTietHoaDon WHERE MaHD = @ma) t WHERE MaHD = @ma";
            using (SqlCommand cmd = DbHelper.TaoLenh(sql, conn, tran, P("@ma", maHD)))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private int LayMaHoaDonMo(int maBan, SqlConnection conn, SqlTransaction tran)
        {
            using (SqlCommand cmd = DbHelper.TaoLenh(
                "SELECT TOP 1 MaHD FROM dbo.HoaDon WITH (UPDLOCK, HOLDLOCK) WHERE MaBan = @ban AND TrangThai = 'ChuaThanhToan'",
                conn, tran, P("@ban", maBan)))
            {
                object kq = cmd.ExecuteScalar();
                return kq == null ? 0 : Convert.ToInt32(kq);
            }
        }

        private void CapNhatTrangThaiBan(int maBan, TrangThaiBan tt, SqlConnection conn, SqlTransaction tran)
        {
            using (SqlCommand cmd = DbHelper.TaoLenh("UPDATE dbo.Ban SET TrangThai = @tt WHERE MaBan = @ma", conn, tran,
                P("@tt", tt.ToString()), P("@ma", maBan)))
            {
                cmd.ExecuteNonQuery();
            }
        }

        // Nap chi tiet nhung giu nguyen so tien da chot trong database
        private void NapChiTietGiuSoTien(HoaDon hd)
        {
            decimal tong = hd.TongTien, giam = hd.TienGiam, thanh = hd.ThanhTien;
            hd.NapChiTiet(LayChiTiet(hd.MaHD));
            hd.GanSoTien(tong, giam, thanh);
        }
    }
}
