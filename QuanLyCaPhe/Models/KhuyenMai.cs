using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.Models
{
    // Interface cho cach tinh giam gia, hoa don chi can goi qua interface nay
    public interface IKhuyenMai
    {
        bool CoTheApDung(decimal tongTien, DateTime thoiDiem);
        decimal TinhTienGiam(decimal tongTien);
        string MoTaNgan();
    }

    // Lop cha chua phan chung, lop con quyet dinh cach tinh so tien giam
    public abstract class KhuyenMai : IKhuyenMai
    {
        private string _tenKhuyenMai;
        private decimal _giaTri;
        private decimal _donToiThieu;

        protected KhuyenMai()
        {
            NgayBatDau = DateTime.Today;
            NgayKetThuc = DateTime.Today.AddDays(30).AddSeconds(-1);
            DangApDung = true;
        }

        public int MaKM { get; set; }
        public decimal? GiamToiDa { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public bool DangApDung { get; set; }
        public string MoTa { get; set; }

        public string TenKhuyenMai
        {
            get => _tenKhuyenMai;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new NghiepVuException("Tên chương trình không được để trống.");
                _tenKhuyenMai = value.Trim();
            }
        }

        public decimal GiaTri
        {
            get => _giaTri;
            set
            {
                if (value <= 0)
                    throw new NghiepVuException("Giá trị khuyến mãi phải lớn hơn 0.");
                _giaTri = value;
            }
        }

        public decimal DonToiThieu
        {
            get => _donToiThieu;
            set
            {
                if (value < 0)
                    throw new NghiepVuException("Đơn tối thiểu không được âm.");
                _donToiThieu = value;
            }
        }

        // Ma luu trong database: PhanTram / SoTien
        public abstract string LoaiKhuyenMai { get; }
        public abstract string TenLoai { get; }

        // Moi loai khuyen mai co cach tinh rieng
        protected abstract decimal TinhGiamGoc(decimal tongTien);

        public bool ConHieuLuc(DateTime thoiDiem)
        {
            return DangApDung && thoiDiem >= NgayBatDau && thoiDiem <= NgayKetThuc;
        }

        public string TinhTrang
        {
            get
            {
                DateTime now = DateTime.Now;
                if (!DangApDung) return "Tạm dừng";
                if (now < NgayBatDau) return "Chưa bắt đầu";
                if (now > NgayKetThuc) return "Hết hạn";
                return "Đang áp dụng";
            }
        }

        public bool CoTheApDung(decimal tongTien, DateTime thoiDiem)
        {
            return ConHieuLuc(thoiDiem) && tongTien > 0 && tongTien >= DonToiThieu;
        }

        public decimal TinhTienGiam(decimal tongTien)
        {
            if (tongTien <= 0 || tongTien < DonToiThieu) return 0;
            decimal giam = TinhGiamGoc(tongTien);
            if (GiamToiDa.HasValue && giam > GiamToiDa.Value) giam = GiamToiDa.Value;
            return Math.Min(giam, tongTien);
        }

        public virtual void KiemTraHopLe()
        {
            if (NgayKetThuc <= NgayBatDau)
                throw new NghiepVuException("Ngày kết thúc phải sau ngày bắt đầu.");
            if (GiamToiDa.HasValue && GiamToiDa.Value <= 0)
                throw new NghiepVuException("Mức giảm tối đa phải lớn hơn 0.");
        }

        public abstract string MoTaNgan();

        public override string ToString()
        {
            return TenKhuyenMai;
        }

        // Tao dung lop con theo ma loai doc tu database
        public static KhuyenMai TaoTheoLoai(string loai)
        {
            if (loai == "PhanTram") return new KhuyenMaiPhanTram();
            if (loai == "SoTien") return new KhuyenMaiSoTien();
            throw new NghiepVuException("Loại khuyến mãi không hợp lệ: " + loai);
        }
    }

    public class KhuyenMaiPhanTram : KhuyenMai
    {
        public override string LoaiKhuyenMai => "PhanTram";
        public override string TenLoai => "Theo %";

        protected override decimal TinhGiamGoc(decimal tongTien)
        {
            return Math.Floor(tongTien * GiaTri / 100);
        }

        public override void KiemTraHopLe()
        {
            base.KiemTraHopLe();
            if (GiaTri > 100)
                throw new NghiepVuException("Phần trăm giảm không được vượt quá 100%.");
        }

        public override string MoTaNgan()
        {
            string s = $"Giảm {GiaTri:0}%";
            if (GiamToiDa.HasValue) s += ", tối đa " + DinhDang.Tien(GiamToiDa.Value);
            if (DonToiThieu > 0) s += ", đơn từ " + DinhDang.Tien(DonToiThieu);
            return s;
        }
    }

    public class KhuyenMaiSoTien : KhuyenMai
    {
        public override string LoaiKhuyenMai => "SoTien";
        public override string TenLoai => "Số tiền";

        protected override decimal TinhGiamGoc(decimal tongTien)
        {
            return GiaTri;
        }

        public override string MoTaNgan()
        {
            string s = "Giảm " + DinhDang.Tien(GiaTri);
            if (DonToiThieu > 0) s += ", đơn từ " + DinhDang.Tien(DonToiThieu);
            return s;
        }
    }
}
