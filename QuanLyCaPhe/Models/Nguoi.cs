using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.Models
{
    // Lop truu tuong cho cac doi tuong la con nguoi (nhan vien, khach hang)
    public abstract class Nguoi
    {
        private string _hoTen;
        private string _soDienThoai;
        private string _email;

        protected Nguoi() { }

        protected Nguoi(string hoTen, string soDienThoai)
        {
            HoTen = hoTen;
            SoDienThoai = soDienThoai;
        }

        public string HoTen
        {
            get => _hoTen;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new NghiepVuException("Họ tên không được để trống.");
                if (value.Trim().Length > 100)
                    throw new NghiepVuException("Họ tên tối đa 100 ký tự.");
                _hoTen = value.Trim();
            }
        }

        public string SoDienThoai
        {
            get => _soDienThoai;
            set
            {
                string sdt = (value ?? "").Trim();
                if (!KiemTraDuLieu.LaSoDienThoai(sdt))
                    throw new NghiepVuException("Số điện thoại phải bắt đầu bằng 0 và có 10-11 chữ số.");
                _soDienThoai = sdt;
            }
        }

        // Email khong bat buoc, nhung neu nhap thi phai dung dinh dang
        public string Email
        {
            get => _email;
            set
            {
                string e = KiemTraDuLieu.ChuanHoa(value);
                if (e != null && !KiemTraDuLieu.LaEmail(e))
                    throw new NghiepVuException("Email không đúng định dạng.");
                _email = e;
            }
        }

        // Moi lop con tu mo ta vai tro cua minh
        public abstract string LayVaiTro();

        public virtual string ThongTinNgan()
        {
            return $"{HoTen} - {SoDienThoai}";
        }

        public override string ToString()
        {
            return HoTen;
        }
    }
}
