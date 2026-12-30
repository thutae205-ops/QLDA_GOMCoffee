using System.Globalization;

namespace QuanLyCaPhe.Helpers
{
    // Dinh dang so tien, ngay gio theo kieu Viet Nam
    public static class DinhDang
    {
        public static readonly CultureInfo VietNam = new CultureInfo("vi-VN");

        public static string Tien(decimal soTien)
        {
            return soTien.ToString("N0", VietNam) + " đ";
        }

        public static string So(decimal so)
        {
            return so.ToString("#,##0.##", VietNam);
        }

        public static string NgayGio(DateTime? t)
        {
            return t.HasValue ? t.Value.ToString("dd/MM/yyyy HH:mm") : "";
        }

        public static string Ngay(DateTime? t)
        {
            return t.HasValue ? t.Value.ToString("dd/MM/yyyy") : "";
        }

        // Doc so tien nguoi dung go, cho phep co dau cham/phay
        public static bool DocTien(string s, out decimal soTien)
        {
            string sach = (s ?? "").Replace(".", "").Replace(",", "").Replace("đ", "").Trim();
            return decimal.TryParse(sach, NumberStyles.Number, CultureInfo.InvariantCulture, out soTien);
        }
    }
}
