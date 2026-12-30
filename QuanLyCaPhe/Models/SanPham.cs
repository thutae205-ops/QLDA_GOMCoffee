using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.Models
{
    public class SanPham
    {
        private string _tenSanPham;
        private decimal _donGia;

        public static readonly string[] DanhSachDonViTinh = { "Ly", "Chai", "Cái", "Phần", "Đĩa", "Hộp" };

        public SanPham()
        {
            DonViTinh = "Ly";
            DangBan = true;
        }

        public int MaSP { get; set; }
        public int MaDM { get; set; }
        public string TenDanhMuc { get; set; }
        public string DonViTinh { get; set; }
        public string MoTa { get; set; }
        public bool DangBan { get; set; }

        public string TenSanPham
        {
            get => _tenSanPham;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new NghiepVuException("Tên sản phẩm không được để trống.");
                _tenSanPham = value.Trim();
            }
        }

        public decimal DonGia
        {
            get => _donGia;
            set
            {
                if (value <= 0)
                    throw new NghiepVuException("Đơn giá phải lớn hơn 0.");
                if (value > 10000000)
                    throw new NghiepVuException("Đơn giá quá lớn, vui lòng kiểm tra lại.");
                _donGia = value;
            }
        }

        public string TrangThaiText => DangBan ? "Đang bán" : "Ngừng bán";

        public override string ToString()
        {
            return TenSanPham;
        }
    }
}
