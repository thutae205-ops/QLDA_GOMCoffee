using QuanLyCaPhe.DAL;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.BUS
{
    // Nghiep vu kho: nguyen lieu, phieu nhap, kiem ke ton
    public class KhoBUS
    {
        private readonly NguyenLieuDAL _nlDal = new NguyenLieuDAL();
        private readonly PhieuNhapDAL _pnDal = new PhieuNhapDAL();

        public List<NguyenLieu> TimNguyenLieu(string tuKhoa, bool chiSapHet)
        {
            PhanQuyenBUS.YeuCauAdmin();
            return _nlDal.TimKiem(tuKhoa, chiSapHet);
        }

        public int ThemNguyenLieu(NguyenLieu nl)
        {
            PhanQuyenBUS.YeuCauAdmin();
            if (_nlDal.TrungTen(nl.TenNguyenLieu, 0))
                throw new NghiepVuException("Tên nguyên liệu đã tồn tại.");
            return _nlDal.Them(nl);
        }

        public void SuaNguyenLieu(NguyenLieu nl)
        {
            PhanQuyenBUS.YeuCauAdmin();
            if (_nlDal.TrungTen(nl.TenNguyenLieu, nl.MaNL))
                throw new NghiepVuException("Tên nguyên liệu đã tồn tại.");
            if (!_nlDal.Sua(nl))
                throw new NghiepVuException("Không tìm thấy nguyên liệu.");
        }

        public void XoaNguyenLieu(int maNL)
        {
            PhanQuyenBUS.YeuCauAdmin();
            if (_nlDal.DaCoPhieuNhap(maNL))
                throw new NghiepVuException("Nguyên liệu đã có trong phiếu nhập, không thể xóa.");
            _nlDal.Xoa(maNL);
        }

        // Kiem ke: cap nhat so luong ton thuc te dem duoc cuoi ngay
        public void KiemKe(int maNL, decimal soLuongThucTe)
        {
            PhanQuyenBUS.YeuCauAdmin();
            if (soLuongThucTe < 0)
                throw new NghiepVuException("Số lượng thực tế không được âm.");
            _nlDal.CapNhatTonKho(maNL, soLuongThucTe);
        }

        public int LapPhieuNhap(PhieuNhap pn)
        {
            PhanQuyenBUS.YeuCauAdmin();
            pn.NhaCungCap = KiemTraDuLieu.ChuanHoa(pn.NhaCungCap);
            pn.KiemTraHopLe();
            if (pn.NgayNhap > DateTime.Now.AddMinutes(5))
                throw new NghiepVuException("Ngày nhập không được ở tương lai.");
            pn.MaNV = PhienDangNhap.MaNhanVien;
            return _pnDal.Tao(pn);
        }

        public List<PhieuNhap> LayPhieuNhap(DateTime tuNgay, DateTime denNgay)
        {
            PhanQuyenBUS.YeuCauAdmin();
            if (tuNgay.Date > denNgay.Date)
                throw new NghiepVuException("Từ ngày phải nhỏ hơn hoặc bằng đến ngày.");
            return _pnDal.LayTheoKhoangNgay(tuNgay, denNgay);
        }

        public List<ChiTietPhieuNhap> LayChiTietPhieuNhap(int maPN)
        {
            return _pnDal.LayChiTiet(maPN);
        }
    }
}
