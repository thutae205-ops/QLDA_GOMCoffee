using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.Models
{
    public class NguyenLieu
    {
        private string _tenNguyenLieu;
        private string _donViTinh;
        private decimal _mucToiThieu;
        private decimal _donGiaNhap;

        public static readonly string[] DanhSachDonViTinh = { "kg", "g", "lít", "ml", "hộp", "bao", "chai", "cái", "gói" };

        public int MaNL { get; set; }
        public decimal SoLuongTon { get; private set; }

        public string TenNguyenLieu
        {
            get => _tenNguyenLieu;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new NghiepVuException("Tên nguyên liệu không được để trống.");
                _tenNguyenLieu = value.Trim();
            }
        }

        public string DonViTinh
        {
            get => _donViTinh;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new NghiepVuException("Đơn vị tính không được để trống.");
                _donViTinh = value.Trim();
            }
        }

        public decimal MucToiThieu
        {
            get => _mucToiThieu;
            set
            {
                if (value < 0) throw new NghiepVuException("Mức tồn tối thiểu không được âm.");
                _mucToiThieu = value;
            }
        }

        public decimal DonGiaNhap
        {
            get => _donGiaNhap;
            set
            {
                if (value < 0) throw new NghiepVuException("Đơn giá nhập không được âm.");
                _donGiaNhap = value;
            }
        }

        public bool SapHet => SoLuongTon <= MucToiThieu;
        public string CanhBao => SoLuongTon <= 0 ? "Hết hàng" : (SapHet ? "Sắp hết" : "Đủ dùng");

        public void GanTonKho(decimal soLuong)
        {
            if (soLuong < 0) throw new NghiepVuException("Số lượng tồn không được âm.");
            SoLuongTon = soLuong;
        }

        public void NhapThem(decimal soLuong)
        {
            if (soLuong <= 0) throw new NghiepVuException("Số lượng nhập phải lớn hơn 0.");
            SoLuongTon += soLuong;
        }

        public override string ToString()
        {
            return $"{TenNguyenLieu} ({DonViTinh})";
        }
    }
}
