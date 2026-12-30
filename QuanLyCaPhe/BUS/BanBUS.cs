using QuanLyCaPhe.DAL;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.BUS
{
    public class BanBUS
    {
        private readonly BanDAL _dal = new BanDAL();

        public List<Ban> LayTatCa(bool chiBanConSuDung)
        {
            return _dal.LayTatCa(chiBanConSuDung);
        }

        public Ban LayTheoMa(int maBan)
        {
            return _dal.LayTheoMa(maBan);
        }

        public int Them(Ban b)
        {
            PhanQuyenBUS.YeuCauAdmin();
            if (_dal.TrungTen(b.TenBan, 0))
                throw new NghiepVuException("Tên bàn đã tồn tại.");
            if (b.TrangThai == TrangThaiBan.DangPhucVu)
                throw new NghiepVuException("Bàn mới không thể ở trạng thái đang phục vụ.");
            return _dal.Them(b);
        }

        public void Sua(Ban b)
        {
            PhanQuyenBUS.YeuCauAdmin();
            if (_dal.TrungTen(b.TenBan, b.MaBan))
                throw new NghiepVuException("Tên bàn đã tồn tại.");
            Ban cu = _dal.LayTheoMa(b.MaBan) ?? throw new NghiepVuException("Không tìm thấy bàn.");
            // Trang thai dang phuc vu chi do nghiep vu goi mon dieu khien
            if (cu.TrangThai == TrangThaiBan.DangPhucVu && b.TrangThai != TrangThaiBan.DangPhucVu)
                throw new NghiepVuException("Bàn đang phục vụ, hãy thanh toán hoặc hủy hóa đơn trước.");
            if (cu.TrangThai != TrangThaiBan.DangPhucVu && b.TrangThai == TrangThaiBan.DangPhucVu)
                throw new NghiepVuException("Không thể chuyển tay sang 'Đang phục vụ', hãy gọi món cho bàn.");
            if (cu.TrangThai == TrangThaiBan.DangPhucVu && !b.ConSuDung)
                throw new NghiepVuException("Bàn đang phục vụ, không thể ngừng sử dụng.");
            _dal.Sua(b);
        }

        // Ban da co hoa don thi chi ngung su dung, khong xoa han
        public bool Xoa(int maBan)
        {
            PhanQuyenBUS.YeuCauAdmin();
            Ban b = _dal.LayTheoMa(maBan) ?? throw new NghiepVuException("Không tìm thấy bàn.");
            if (b.TrangThai == TrangThaiBan.DangPhucVu)
                throw new NghiepVuException("Bàn đang phục vụ, không thể xóa.");
            if (_dal.DaCoHoaDon(maBan))
            {
                b.ConSuDung = false;
                _dal.Sua(b);
                return false;
            }
            _dal.Xoa(maBan);
            return true;
        }

        // Nhan vien duoc phep danh dau dat ban / huy dat ban
        public void DoiTrangThaiDatBan(int maBan)
        {
            PhanQuyenBUS.YeuCauDangNhap();
            Ban b = _dal.LayTheoMa(maBan) ?? throw new NghiepVuException("Không tìm thấy bàn.");
            if (b.TrangThai == TrangThaiBan.DangPhucVu)
                throw new NghiepVuException("Bàn đang phục vụ, không thể đặt trước.");
            _dal.CapNhatTrangThai(maBan, b.TrangThai == TrangThaiBan.DaDat ? TrangThaiBan.Trong : TrangThaiBan.DaDat);
        }
    }
}
