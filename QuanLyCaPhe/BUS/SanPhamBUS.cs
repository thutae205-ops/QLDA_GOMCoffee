using QuanLyCaPhe.DAL;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.BUS
{
    public class SanPhamBUS
    {
        private readonly SanPhamDAL _dal = new SanPhamDAL();

        public List<SanPham> TimKiem(string tuKhoa, int? maDM, bool chiDangBan)
        {
            return _dal.TimKiem(tuKhoa, maDM, chiDangBan);
        }

        public int Them(SanPham sp)
        {
            PhanQuyenBUS.YeuCauAdmin();
            KiemTra(sp);
            return _dal.Them(sp);
        }

        public void Sua(SanPham sp)
        {
            PhanQuyenBUS.YeuCauAdmin();
            KiemTra(sp);
            if (!_dal.Sua(sp))
                throw new NghiepVuException("Không tìm thấy sản phẩm cần sửa.");
        }

        // Mon da tung ban thi chi ngung kinh doanh de giu lich su hoa don
        public bool Xoa(int maSP)
        {
            PhanQuyenBUS.YeuCauAdmin();
            if (_dal.DaCoTrongHoaDon(maSP))
            {
                _dal.NgungBan(maSP);
                return false;
            }
            _dal.Xoa(maSP);
            return true;
        }

        private void KiemTra(SanPham sp)
        {
            if (sp.MaDM <= 0)
                throw new NghiepVuException("Vui lòng chọn danh mục.");
            if (string.IsNullOrWhiteSpace(sp.DonViTinh))
                throw new NghiepVuException("Vui lòng nhập đơn vị tính.");
            if (_dal.TrungTen(sp.TenSanPham, sp.MaSP))
                throw new NghiepVuException("Tên sản phẩm đã tồn tại.");
        }
    }
}
