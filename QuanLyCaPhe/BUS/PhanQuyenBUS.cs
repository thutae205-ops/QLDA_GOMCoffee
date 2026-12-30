using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.BUS
{
    public enum ChucNang
    {
        TongQuan,
        BanHang,
        HoaDon,
        KhachHang,
        Ban,
        DanhMuc,
        SanPham,
        NhanVien,
        TaiKhoan,
        NguyenLieu,
        NhapKho,
        KhuyenMai,
        ThongKe
    }

    // Quy dinh vai tro nao duoc dung chuc nang nao
    public static class PhanQuyenBUS
    {
        private static readonly ChucNang[] QuyenNhanVien =
        {
            ChucNang.TongQuan, ChucNang.BanHang, ChucNang.HoaDon, ChucNang.KhachHang
        };

        public static bool CoQuyen(ChucNang cn)
        {
            if (!PhienDangNhap.DaDangNhap) return false;
            if (PhienDangNhap.LaAdmin) return true;
            return QuyenNhanVien.Contains(cn);
        }

        public static void YeuCauDangNhap()
        {
            if (!PhienDangNhap.DaDangNhap)
                throw new NghiepVuException("Bạn cần đăng nhập để thực hiện thao tác này.");
        }

        // Goi o dau cac ham BUS chi danh cho Admin
        public static void YeuCauAdmin()
        {
            YeuCauDangNhap();
            if (!PhienDangNhap.LaAdmin)
                throw new NghiepVuException("Chỉ quản trị viên mới được thực hiện thao tác này.");
        }
    }
}
