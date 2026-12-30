using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.Helpers
{
    // Luu thong tin nguoi dang dang nhap trong suot phien lam viec
    public static class PhienDangNhap
    {
        public static TaiKhoan TaiKhoanHienTai { get; private set; }

        public static bool DaDangNhap => TaiKhoanHienTai != null;
        public static bool LaAdmin => TaiKhoanHienTai != null && TaiKhoanHienTai.LaAdmin;
        public static int? MaNhanVien => TaiKhoanHienTai?.MaNV;

        public static void DangNhap(TaiKhoan tk)
        {
            TaiKhoanHienTai = tk;
        }

        public static void DangXuat()
        {
            TaiKhoanHienTai = null;
        }
    }
}
