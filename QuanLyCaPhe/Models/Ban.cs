using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.Models
{
    // Ten enum trung voi gia tri luu trong cot Ban.TrangThai
    public enum TrangThaiBan
    {
        Trong,
        DangPhucVu,
        DaDat
    }

    public class Ban
    {
        private string _tenBan;
        private int _soGhe = 4;

        public static readonly string[] DanhSachKhuVuc = { "Trong nhà", "Sân vườn", "Tầng 2" };

        public Ban()
        {
            KhuVuc = "Trong nhà";
            TrangThai = TrangThaiBan.Trong;
            ConSuDung = true;
        }

        public int MaBan { get; set; }
        public string KhuVuc { get; set; }
        public TrangThaiBan TrangThai { get; set; }
        public bool ConSuDung { get; set; }

        public string TenBan
        {
            get => _tenBan;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new NghiepVuException("Tên bàn không được để trống.");
                _tenBan = value.Trim();
            }
        }

        public int SoGhe
        {
            get => _soGhe;
            set
            {
                if (value < 1 || value > 50)
                    throw new NghiepVuException("Số ghế phải từ 1 đến 50.");
                _soGhe = value;
            }
        }

        public bool DangTrong => TrangThai == TrangThaiBan.Trong;
        public string TrangThaiText => DoiTrangThaiSangChu(TrangThai);

        public static string DoiTrangThaiSangChu(TrangThaiBan tt)
        {
            switch (tt)
            {
                case TrangThaiBan.DangPhucVu: return "Đang phục vụ";
                case TrangThaiBan.DaDat: return "Đã đặt";
                default: return "Trống";
            }
        }

        public override string ToString()
        {
            return TenBan;
        }
    }
}
