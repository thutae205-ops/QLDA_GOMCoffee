namespace QuanLyCaPhe.Models
{
    public class KhachHang : Nguoi
    {
        // 10.000d thanh toan duoc cong 1 diem
        public const decimal SoTienMoiDiem = 10000;

        public KhachHang()
        {
            NgayDangKy = DateTime.Now;
        }

        public KhachHang(string hoTen, string soDienThoai) : base(hoTen, soDienThoai)
        {
            NgayDangKy = DateTime.Now;
        }

        public int MaKH { get; set; }
        public int DiemTichLuy { get; private set; }
        public DateTime NgayDangKy { get; set; }
        public string GhiChu { get; set; }

        // Hai thuoc tinh duoi chi de hien thi, lay tu bang HoaDon
        public int SoLanMua { get; set; }
        public decimal TongChiTieu { get; set; }

        public string HangThanhVien
        {
            get
            {
                if (DiemTichLuy >= 300) return "Vàng";
                if (DiemTichLuy >= 100) return "Bạc";
                return "Đồng";
            }
        }

        public static int TinhDiem(decimal soTienThanhToan)
        {
            return soTienThanhToan <= 0 ? 0 : (int)(soTienThanhToan / SoTienMoiDiem);
        }

        public void CongDiem(decimal soTienThanhToan)
        {
            DiemTichLuy += TinhDiem(soTienThanhToan);
        }

        // Dung khi doc tu database len
        public void GanDiem(int diem)
        {
            DiemTichLuy = Math.Max(diem, 0);
        }

        public override string LayVaiTro()
        {
            return "Khách hàng hạng " + HangThanhVien;
        }

        public override string ThongTinNgan()
        {
            return $"{HoTen} - {SoDienThoai} ({DiemTichLuy} điểm)";
        }
    }
}
