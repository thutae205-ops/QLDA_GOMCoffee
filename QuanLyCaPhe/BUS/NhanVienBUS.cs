using QuanLyCaPhe.DAL;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.BUS
{
    public class NhanVienBUS
    {
        private readonly NhanVienDAL _dal = new NhanVienDAL();

        public List<NhanVien> TimKiem(string tuKhoa, bool? dangLam)
        {
            PhanQuyenBUS.YeuCauAdmin();
            return _dal.TimKiem(tuKhoa, dangLam);
        }

        public int Them(NhanVien nv)
        {
            PhanQuyenBUS.YeuCauAdmin();
            KiemTra(nv);
            return _dal.Them(nv);
        }

        public void Sua(NhanVien nv)
        {
            PhanQuyenBUS.YeuCauAdmin();
            KiemTra(nv);
            if (!nv.DangLam && nv.MaNV == PhienDangNhap.MaNhanVien)
                throw new NghiepVuException("Không thể chuyển chính bạn sang trạng thái nghỉ làm.");
            if (!_dal.Sua(nv))
                throw new NghiepVuException("Không tìm thấy nhân viên cần sửa.");
        }

        // Tra ve true neu xoa han, false neu chi chuyen sang nghi lam
        public bool Xoa(int maNV)
        {
            PhanQuyenBUS.YeuCauAdmin();
            if (maNV == PhienDangNhap.MaNhanVien)
                throw new NghiepVuException("Không thể xóa nhân viên đang đăng nhập.");
            if (_dal.CoDuLieuLienQuan(maNV))
            {
                _dal.CapNhatTrangThai(maNV, false);
                return false;
            }
            _dal.Xoa(maNV);
            return true;
        }

        private void KiemTra(NhanVien nv)
        {
            if (!NhanVien.DanhSachGioiTinh.Contains(nv.GioiTinh))
                throw new NghiepVuException("Giới tính không hợp lệ.");
            if (nv.NgayVaoLam.Date > DateTime.Today)
                throw new NghiepVuException("Ngày vào làm không được ở tương lai.");
            if (nv.NgaySinh.HasValue && nv.NgayVaoLam < nv.NgaySinh.Value)
                throw new NghiepVuException("Ngày vào làm phải sau ngày sinh.");
            if (_dal.TrungSoDienThoai(nv.SoDienThoai, nv.MaNV))
                throw new NghiepVuException("Số điện thoại đã được dùng cho nhân viên khác.");
        }
    }
}
