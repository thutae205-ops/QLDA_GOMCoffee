using QuanLyCaPhe.DAL;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.BUS
{
    public class KhachHangBUS
    {
        private readonly KhachHangDAL _dal = new KhachHangDAL();
        private readonly HoaDonDAL _hoaDonDal = new HoaDonDAL();

        public List<KhachHang> TimKiem(string tuKhoa)
        {
            PhanQuyenBUS.YeuCauDangNhap();
            return _dal.TimKiem(tuKhoa);
        }

        public KhachHang TimTheoSoDienThoai(string sdt)
        {
            PhanQuyenBUS.YeuCauDangNhap();
            sdt = (sdt ?? "").Trim();
            if (!KiemTraDuLieu.LaSoDienThoai(sdt))
                throw new NghiepVuException("Số điện thoại không hợp lệ.");
            return _dal.LayTheoSoDienThoai(sdt);
        }

        public KhachHang LayTheoMa(int maKH)
        {
            return _dal.LayTheoMa(maKH);
        }

        public int Them(KhachHang kh)
        {
            PhanQuyenBUS.YeuCauDangNhap();
            if (_dal.TrungSoDienThoai(kh.SoDienThoai, 0))
                throw new NghiepVuException("Số điện thoại này đã là khách hàng thành viên.");
            kh.MaKH = _dal.Them(kh);
            return kh.MaKH;
        }

        public void Sua(KhachHang kh)
        {
            PhanQuyenBUS.YeuCauDangNhap();
            if (_dal.TrungSoDienThoai(kh.SoDienThoai, kh.MaKH))
                throw new NghiepVuException("Số điện thoại đã thuộc về khách hàng khác.");
            if (!_dal.Sua(kh))
                throw new NghiepVuException("Không tìm thấy khách hàng cần sửa.");
        }

        // Chi Admin duoc xoa khach hang, hoa don cu van con
        public void Xoa(int maKH)
        {
            PhanQuyenBUS.YeuCauAdmin();
            _dal.Xoa(maKH);
        }

        public List<HoaDon> LichSuMuaHang(int maKH)
        {
            PhanQuyenBUS.YeuCauDangNhap();
            return _hoaDonDal.LayTheoKhachHang(maKH);
        }
    }
}
