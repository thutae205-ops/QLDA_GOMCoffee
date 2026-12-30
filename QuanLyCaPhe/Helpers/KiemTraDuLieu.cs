using System.Text.RegularExpressions;

namespace QuanLyCaPhe.Helpers
{
    // Cac ham kiem tra dinh dang du lieu dung chung
    public static class KiemTraDuLieu
    {
        public static bool LaSoDienThoai(string sdt)
        {
            return !string.IsNullOrWhiteSpace(sdt) && Regex.IsMatch(sdt, @"^0\d{9,10}$");
        }

        public static bool LaEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email) && Regex.IsMatch(email, @"^[\w\.\-]+@[\w\-]+(\.[\w\-]+)+$");
        }

        public static bool LaTenDangNhap(string ten)
        {
            return !string.IsNullOrWhiteSpace(ten) && Regex.IsMatch(ten, @"^[a-zA-Z0-9_\.]{3,50}$");
        }

        // Mat khau toi thieu 6 ky tu, co chu va so
        public static bool LaMatKhauManh(string mk)
        {
            return mk != null && mk.Length >= 6 && mk.Any(char.IsLetter) && mk.Any(char.IsDigit);
        }

        public static string ChuanHoa(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }
    }
}
