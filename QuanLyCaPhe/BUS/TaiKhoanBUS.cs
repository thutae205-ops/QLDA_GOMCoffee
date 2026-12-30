using QuanLyCaPhe.DAL;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.BUS
{
    public class TaiKhoanBUS
    {
        private readonly TaiKhoanDAL _dal = new TaiKhoanDAL();
        private readonly NhanVienDAL _nhanVienDal = new NhanVienDAL();

        public TaiKhoan DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrEmpty(matKhau))
                throw new NghiepVuException("Vui lòng nhập tên đăng nhập và mật khẩu.");

            TaiKhoan tk = _dal.LayTheoTenDangNhap(tenDangNhap.Trim());
            // Bao chung 1 loi de khong lo ten dang nhap nao ton tai
            if (tk == null || !tk.KiemTraMatKhau(matKhau))
                throw new NghiepVuException("Tên đăng nhập hoặc mật khẩu không đúng.");
            if (!tk.DangHoatDong)
                throw new NghiepVuException("Tài khoản đã bị khóa, vui lòng liên hệ quản lý.");
            if (tk.MaNV.HasValue)
            {
                NhanVien nv = _nhanVienDal.LayTheoMa(tk.MaNV.Value);
                if (nv != null && !nv.DangLam)
                    throw new NghiepVuException("Nhân viên gắn với tài khoản này đã nghỉ làm.");
            }

            PhienDangNhap.DangNhap(tk);
            return tk;
        }

        public void DangXuat()
        {
            PhienDangNhap.DangXuat();
        }

        public void DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhan)
        {
            PhanQuyenBUS.YeuCauDangNhap();
            TaiKhoan tk = _dal.LayTheoMa(PhienDangNhap.TaiKhoanHienTai.MaTK);
            if (tk == null || !tk.KiemTraMatKhau(matKhauCu))
                throw new NghiepVuException("Mật khẩu hiện tại không đúng.");
            if (matKhauMoi != xacNhan)
                throw new NghiepVuException("Xác nhận mật khẩu mới không khớp.");
            if (matKhauMoi == matKhauCu)
                throw new NghiepVuException("Mật khẩu mới phải khác mật khẩu cũ.");
            tk.DatMatKhau(matKhauMoi);
            _dal.DoiMatKhau(tk);
        }

        public List<TaiKhoan> LayTatCa()
        {
            PhanQuyenBUS.YeuCauAdmin();
            return _dal.LayTatCa();
        }

        public List<NhanVien> LayNhanVienChuaCoTaiKhoan(int? giuLaiMaNV)
        {
            return _nhanVienDal.LayChuaCoTaiKhoan(giuLaiMaNV);
        }

        public int Them(TaiKhoan tk, string matKhau)
        {
            PhanQuyenBUS.YeuCauAdmin();
            tk.TenDangNhap = (tk.TenDangNhap ?? "").Trim();
            if (!KiemTraDuLieu.LaTenDangNhap(tk.TenDangNhap))
                throw new NghiepVuException("Tên đăng nhập 3-50 ký tự, chỉ gồm chữ không dấu, số, dấu chấm hoặc gạch dưới.");
            if (_dal.TonTai(tk.TenDangNhap))
                throw new NghiepVuException("Tên đăng nhập đã tồn tại.");
            if (!tk.LaAdmin && !tk.MaNV.HasValue)
                throw new NghiepVuException("Tài khoản nhân viên phải gắn với một nhân viên.");
            tk.DatMatKhau(matKhau);
            return _dal.Them(tk);
        }

        public void CapNhat(TaiKhoan tk)
        {
            PhanQuyenBUS.YeuCauAdmin();
            if (!tk.LaAdmin && !tk.MaNV.HasValue)
                throw new NghiepVuException("Tài khoản nhân viên phải gắn với một nhân viên.");
            KiemTraConAdmin(tk.MaTK, tk.LaAdmin && tk.DangHoatDong);
            if (tk.MaTK == PhienDangNhap.TaiKhoanHienTai.MaTK && !tk.DangHoatDong)
                throw new NghiepVuException("Không thể tự khóa tài khoản đang đăng nhập.");
            _dal.CapNhat(tk);
        }

        public void DatLaiMatKhau(int maTK, string matKhauMoi)
        {
            PhanQuyenBUS.YeuCauAdmin();
            TaiKhoan tk = _dal.LayTheoMa(maTK) ?? throw new NghiepVuException("Không tìm thấy tài khoản.");
            tk.DatMatKhau(matKhauMoi);
            _dal.DoiMatKhau(tk);
        }

        public void Xoa(int maTK)
        {
            PhanQuyenBUS.YeuCauAdmin();
            if (maTK == PhienDangNhap.TaiKhoanHienTai.MaTK)
                throw new NghiepVuException("Không thể xóa tài khoản đang đăng nhập.");
            KiemTraConAdmin(maTK, false);
            _dal.Xoa(maTK);
        }

        // He thong luon phai con it nhat 1 Admin hoat dong
        private void KiemTraConAdmin(int maTK, bool taiKhoanNayVanLaAdmin)
        {
            if (!taiKhoanNayVanLaAdmin && _dal.DemAdminHoatDong(maTK) == 0)
                throw new NghiepVuException("Hệ thống phải còn ít nhất một tài khoản Admin đang hoạt động.");
        }
    }
}
