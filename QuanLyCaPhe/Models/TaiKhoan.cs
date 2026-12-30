using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.Models
{
    public enum VaiTro
    {
        Admin,
        NhanVien
    }

    public class TaiKhoan
    {
        public int MaTK { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhauHash { get; private set; }
        public string MuoiBam { get; private set; }
        public VaiTro VaiTro { get; set; }
        public int? MaNV { get; set; }
        public string TenNhanVien { get; set; }
        public bool DangHoatDong { get; set; } = true;
        public DateTime NgayTao { get; set; } = DateTime.Now;

        public bool LaAdmin => VaiTro == VaiTro.Admin;
        public string TenVaiTro => LaAdmin ? "Quản trị viên" : "Nhân viên";
        public string TrangThaiText => DangHoatDong ? "Hoạt động" : "Đã khóa";
        public string TenHienThi => string.IsNullOrEmpty(TenNhanVien) ? TenDangNhap : TenNhanVien;

        // Tao muoi moi va luu hash, khong giu mat khau goc
        public void DatMatKhau(string matKhau)
        {
            if (!KiemTraDuLieu.LaMatKhauManh(matKhau))
                throw new NghiepVuException("Mật khẩu phải có ít nhất 6 ký tự, gồm cả chữ và số.");
            MuoiBam = MatKhauHelper.TaoMuoi();
            MatKhauHash = MatKhauHelper.BamMatKhau(matKhau, MuoiBam);
        }

        public void GanMatKhauDaBam(string hash, string muoi)
        {
            MatKhauHash = hash;
            MuoiBam = muoi;
        }

        public bool KiemTraMatKhau(string matKhau)
        {
            if (string.IsNullOrEmpty(matKhau) || string.IsNullOrEmpty(MatKhauHash)) return false;
            return MatKhauHelper.KiemTra(matKhau, MuoiBam, MatKhauHash);
        }
    }
}
