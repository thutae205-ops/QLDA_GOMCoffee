using QuanLyCaPhe.DAL;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.BUS
{
    public class DanhMucBUS
    {
        private readonly DanhMucDAL _dal = new DanhMucDAL();

        public List<DanhMuc> LayTatCa()
        {
            return _dal.LayTatCa();
        }

        public int Them(DanhMuc dm)
        {
            PhanQuyenBUS.YeuCauAdmin();
            if (_dal.TrungTen(dm.TenDanhMuc, 0))
                throw new NghiepVuException("Tên danh mục đã tồn tại.");
            return _dal.Them(dm);
        }

        public void Sua(DanhMuc dm)
        {
            PhanQuyenBUS.YeuCauAdmin();
            if (_dal.TrungTen(dm.TenDanhMuc, dm.MaDM))
                throw new NghiepVuException("Tên danh mục đã tồn tại.");
            if (!_dal.Sua(dm))
                throw new NghiepVuException("Không tìm thấy danh mục cần sửa.");
        }

        public void Xoa(int maDM)
        {
            PhanQuyenBUS.YeuCauAdmin();
            int soSP = _dal.DemSanPham(maDM);
            if (soSP > 0)
                throw new NghiepVuException($"Danh mục đang có {soSP} sản phẩm, hãy chuyển hoặc xóa sản phẩm trước.");
            _dal.Xoa(maDM);
        }
    }
}
