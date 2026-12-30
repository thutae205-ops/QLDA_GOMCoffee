using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.Models
{
    // Hanh vi chung cua moi phuong thuc thanh toan
    public interface IThanhToan
    {
        string MaPhuongThuc { get; }
        string TenPhuongThuc { get; }
        void KiemTra();
        decimal TinhTienThoi();
    }

    public abstract class ThanhToan : IThanhToan
    {
        protected ThanhToan(decimal soTienCanTra)
        {
            if (soTienCanTra < 0) throw new NghiepVuException("Số tiền thanh toán không hợp lệ.");
            SoTienCanTra = soTienCanTra;
        }

        public decimal SoTienCanTra { get; }

        // Ma luu vao cot HoaDon.PhuongThucTT
        public abstract string MaPhuongThuc { get; }
        public abstract string TenPhuongThuc { get; }

        // So tien ghi vao cot TienKhachDua
        public abstract decimal TienKhachTra { get; }

        public abstract void KiemTra();

        public virtual decimal TinhTienThoi()
        {
            return 0;
        }

        public virtual string GhiChu()
        {
            return null;
        }
    }

    public class ThanhToanTienMat : ThanhToan
    {
        public ThanhToanTienMat(decimal soTienCanTra, decimal tienKhachDua) : base(soTienCanTra)
        {
            TienKhachDua = tienKhachDua;
        }

        public decimal TienKhachDua { get; }
        public override string MaPhuongThuc => "TienMat";
        public override string TenPhuongThuc => "Tiền mặt";
        public override decimal TienKhachTra => TienKhachDua;

        public override void KiemTra()
        {
            if (TienKhachDua < SoTienCanTra)
                throw new NghiepVuException("Tiền khách đưa chưa đủ. Còn thiếu " + DinhDang.Tien(SoTienCanTra - TienKhachDua) + ".");
        }

        public override decimal TinhTienThoi()
        {
            return TienKhachDua - SoTienCanTra;
        }
    }

    public class ThanhToanChuyenKhoan : ThanhToan
    {
        public ThanhToanChuyenKhoan(decimal soTienCanTra, string maGiaoDich) : base(soTienCanTra)
        {
            MaGiaoDich = KiemTraDuLieu.ChuanHoa(maGiaoDich);
        }

        public string MaGiaoDich { get; }
        public override string MaPhuongThuc => "ChuyenKhoan";
        public override string TenPhuongThuc => "Chuyển khoản";
        public override decimal TienKhachTra => SoTienCanTra;

        public override void KiemTra()
        {
            // thu ngan phai ghi lai ma giao dich de doi chieu
            if (string.IsNullOrEmpty(MaGiaoDich) || MaGiaoDich.Length < 4)
                throw new NghiepVuException("Vui lòng nhập mã giao dịch chuyển khoản (ít nhất 4 ký tự).");
        }

        public override string GhiChu()
        {
            return "Mã GD: " + MaGiaoDich;
        }

        public static string NoiDungChuyenKhoan(int maHD)
        {
            return "GOM HD" + maHD;
        }
    }
}
