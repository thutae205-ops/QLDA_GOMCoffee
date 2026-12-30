using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.Models
{
    public class ChiTietHoaDon
    {
        public const int SoLuongToiDa = 999;
        private int _soLuong;

        public ChiTietHoaDon() { }

        public ChiTietHoaDon(SanPham sp, int soLuong)
        {
            MaSP = sp.MaSP;
            TenSanPham = sp.TenSanPham;
            DonGia = sp.DonGia;
            SoLuong = soLuong;
        }

        public int MaHD { get; set; }
        public int MaSP { get; set; }
        public string TenSanPham { get; set; }
        public decimal DonGia { get; set; }

        public int SoLuong
        {
            get => _soLuong;
            set
            {
                if (value <= 0)
                    throw new NghiepVuException("Số lượng phải lớn hơn 0.");
                if (value > SoLuongToiDa)
                    throw new NghiepVuException("Số lượng tối đa mỗi món là " + SoLuongToiDa + ".");
                _soLuong = value;
            }
        }

        public decimal ThanhTien => SoLuong * DonGia;
    }
}
