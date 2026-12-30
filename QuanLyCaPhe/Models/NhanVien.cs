using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.Models
{
    public class NhanVien : Nguoi
    {
        private string _chucVu;
        private decimal _luong;
        private DateTime? _ngaySinh;

        public static readonly string[] DanhSachChucVu = { "Quản lý", "Thu ngân", "Pha chế", "Phục vụ", "Bảo vệ" };
        public static readonly string[] DanhSachGioiTinh = { "Nam", "Nữ", "Khác" };

        public NhanVien()
        {
            GioiTinh = "Nam";
            NgayVaoLam = DateTime.Today;
            DangLam = true;
        }

        public NhanVien(string hoTen, string soDienThoai, string chucVu) : base(hoTen, soDienThoai)
        {
            ChucVu = chucVu;
            GioiTinh = "Nam";
            NgayVaoLam = DateTime.Today;
            DangLam = true;
        }

        public int MaNV { get; set; }
        public string GioiTinh { get; set; }
        public string DiaChi { get; set; }
        public DateTime NgayVaoLam { get; set; }
        public bool DangLam { get; set; }

        public DateTime? NgaySinh
        {
            get => _ngaySinh;
            set
            {
                // nhan vien phai du 16 tuoi
                if (value.HasValue && value.Value.Date > DateTime.Today.AddYears(-16))
                    throw new NghiepVuException("Nhân viên phải đủ 16 tuổi.");
                _ngaySinh = value;
            }
        }

        public string ChucVu
        {
            get => _chucVu;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new NghiepVuException("Vui lòng chọn chức vụ.");
                _chucVu = value.Trim();
            }
        }

        public decimal Luong
        {
            get => _luong;
            set
            {
                if (value < 0)
                    throw new NghiepVuException("Lương không được âm.");
                _luong = value;
            }
        }

        public string TrangThaiText => DangLam ? "Đang làm" : "Đã nghỉ";

        public int SoNamLamViec()
        {
            int nam = DateTime.Today.Year - NgayVaoLam.Year;
            if (NgayVaoLam.Date > DateTime.Today.AddYears(-nam)) nam--;
            return Math.Max(nam, 0);
        }

        public override string LayVaiTro()
        {
            return "Nhân viên - " + ChucVu;
        }

        public override string ThongTinNgan()
        {
            return $"{HoTen} ({ChucVu})";
        }
    }
}
