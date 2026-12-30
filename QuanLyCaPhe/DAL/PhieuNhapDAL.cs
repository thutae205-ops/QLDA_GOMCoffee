using Microsoft.Data.SqlClient;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.DAL
{
    public class PhieuNhapDAL : BaseDAL<PhieuNhap>
    {
        protected override PhieuNhap DocDong(SqlDataReader r)
        {
            var pn = new PhieuNhap
            {
                MaPN = (int)r["MaPN"],
                MaNV = DbHelper.DocSoNguyen(r, "MaNV"),
                TenNhanVien = DbHelper.DocChuoi(r, "HoTen"),
                NgayNhap = (DateTime)r["NgayNhap"],
                NhaCungCap = (string)r["NhaCungCap"],
                GhiChu = DbHelper.DocChuoi(r, "GhiChu")
            };
            pn.GanTongTien((decimal)r["TongTien"]);
            return pn;
        }

        public List<PhieuNhap> LayTheoKhoangNgay(DateTime tuNgay, DateTime denNgay)
        {
            string sql = "SELECT pn.MaPN, pn.MaNV, nv.HoTen, pn.NgayNhap, pn.NhaCungCap, pn.TongTien, pn.GhiChu " +
                         "FROM dbo.PhieuNhap pn LEFT JOIN dbo.NhanVien nv ON nv.MaNV = pn.MaNV " +
                         "WHERE pn.NgayNhap >= @tu AND pn.NgayNhap < @den ORDER BY pn.NgayNhap DESC";
            return LayDanhSach(sql, P("@tu", tuNgay.Date), P("@den", denNgay.Date.AddDays(1)));
        }

        public List<ChiTietPhieuNhap> LayChiTiet(int maPN)
        {
            string sql = "SELECT ct.MaPN, ct.MaNL, nl.TenNguyenLieu, nl.DonViTinh, ct.SoLuong, ct.DonGia " +
                         "FROM dbo.ChiTietPhieuNhap ct JOIN dbo.NguyenLieu nl ON nl.MaNL = ct.MaNL WHERE ct.MaPN = @ma";
            return DbHelper.DocDanhSach(sql, r => new ChiTietPhieuNhap
            {
                MaPN = (int)r["MaPN"],
                MaNL = (int)r["MaNL"],
                TenNguyenLieu = (string)r["TenNguyenLieu"],
                DonViTinh = (string)r["DonViTinh"],
                SoLuong = (decimal)r["SoLuong"],
                DonGia = (decimal)r["DonGia"]
            }, P("@ma", maPN));
        }

        // Luu phieu nhap + chi tiet + cong ton kho trong cung 1 transaction
        public int Tao(PhieuNhap pn)
        {
            return DbHelper.ChayTransaction((conn, tran) =>
            {
                int maPN;
                using (SqlCommand cmd = DbHelper.TaoLenh(
                    "INSERT INTO dbo.PhieuNhap (MaNV, NgayNhap, NhaCungCap, TongTien, GhiChu) OUTPUT INSERTED.MaPN VALUES (@nv, @ngay, @ncc, @tong, @gc)",
                    conn, tran, P("@nv", pn.MaNV), P("@ngay", pn.NgayNhap), P("@ncc", pn.NhaCungCap), P("@tong", pn.TongTien), P("@gc", pn.GhiChu)))
                {
                    maPN = Convert.ToInt32(cmd.ExecuteScalar());
                }

                foreach (ChiTietPhieuNhap ct in pn.ChiTiet)
                {
                    using (SqlCommand cmd = DbHelper.TaoLenh(
                        "INSERT INTO dbo.ChiTietPhieuNhap (MaPN, MaNL, SoLuong, DonGia) VALUES (@pn, @nl, @sl, @gia)",
                        conn, tran, P("@pn", maPN), P("@nl", ct.MaNL), P("@sl", ct.SoLuong), P("@gia", ct.DonGia)))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    using (SqlCommand cmd = DbHelper.TaoLenh(
                        "UPDATE dbo.NguyenLieu SET SoLuongTon = SoLuongTon + @sl, DonGiaNhap = @gia WHERE MaNL = @nl",
                        conn, tran, P("@sl", ct.SoLuong), P("@gia", ct.DonGia), P("@nl", ct.MaNL)))
                    {
                        if (cmd.ExecuteNonQuery() != 1)
                            throw new Exception("Nguyên liệu mã " + ct.MaNL + " không tồn tại.");
                    }
                }
                pn.MaPN = maPN;
                return maPN;
            });
        }
    }
}
