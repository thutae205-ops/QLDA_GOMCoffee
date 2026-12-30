using QuanLyCaPhe.DAL;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.BUS
{
    public class KhuyenMaiBUS
    {
        private readonly KhuyenMaiDAL _dal = new KhuyenMaiDAL();

        public List<KhuyenMai> LayTatCa()
        {
            return _dal.LayTatCa();
        }

        public List<KhuyenMai> LayDangHieuLuc()
        {
            return _dal.LayDangHieuLuc(DateTime.Now);
        }

        // Cac khuyen mai hoa don dang du dieu kien, sap xep theo so tien giam
        public List<KhuyenMai> LayCoTheApDung(decimal tongTien)
        {
            return LayDangHieuLuc()
                .Where(km => km.CoTheApDung(tongTien, DateTime.Now))
                .OrderByDescending(km => km.TinhTienGiam(tongTien))
                .ToList();
        }

        public int Them(KhuyenMai km)
        {
            PhanQuyenBUS.YeuCauAdmin();
            km.KiemTraHopLe();
            return _dal.Them(km);
        }

        public void Sua(KhuyenMai km)
        {
            PhanQuyenBUS.YeuCauAdmin();
            km.KiemTraHopLe();
            if (!_dal.Sua(km))
                throw new NghiepVuException("Không tìm thấy chương trình khuyến mãi.");
        }

        // Khuyen mai da dung cho hoa don thi chi tam dung
        public bool Xoa(int maKM)
        {
            PhanQuyenBUS.YeuCauAdmin();
            if (_dal.DaDuocSuDung(maKM))
            {
                KhuyenMai km = _dal.LayTheoMa(maKM);
                km.DangApDung = false;
                _dal.Sua(km);
                return false;
            }
            _dal.Xoa(maKM);
            return true;
        }
    }
}
