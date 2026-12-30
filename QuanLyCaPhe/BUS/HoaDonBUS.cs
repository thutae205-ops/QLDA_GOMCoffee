using QuanLyCaPhe.DAL;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL _dal = new HoaDonDAL();
        private readonly BanDAL _banDal = new BanDAL();
        private readonly KhuyenMaiDAL _kmDal = new KhuyenMaiDAL();

        // Lay hoa don dang mo cua ban, neu chua co thi tao hoa don moi (chua luu)
        public HoaDon MoHoaDonCuaBan(int maBan)
        {
            PhanQuyenBUS.YeuCauDangNhap();
            Ban ban = _banDal.LayTheoMa(maBan) ?? throw new NghiepVuException("Không tìm thấy bàn.");
            if (!ban.ConSuDung)
                throw new NghiepVuException("Bàn này đã ngừng sử dụng.");

            HoaDon hd = _dal.LayHoaDonDangMo(maBan);
            if (hd == null)
            {
                hd = new HoaDon
                {
                    MaBan = ban.MaBan,
                    TenBan = ban.TenBan,
                    MaNV = PhienDangNhap.MaNhanVien
                };
            }
            return hd;
        }

        // Luu cac mon dang goi, tra ve ma hoa don
        public int LuuOrder(HoaDon hd)
        {
            PhanQuyenBUS.YeuCauDangNhap();
            if (!hd.MaBan.HasValue)
                throw new NghiepVuException("Vui lòng chọn bàn trước khi gọi món.");
            if (!hd.CoMon)
            {
                if (hd.MaHD > 0)
                {
                    _dal.HuyHoaDon(hd.MaHD, "Xóa hết món khi đang order");
                    hd.MaHD = 0;
                    return 0;
                }
                throw new NghiepVuException("Hóa đơn chưa có món nào.");
            }
            if (!hd.MaNV.HasValue) hd.MaNV = PhienDangNhap.MaNhanVien;
            return _dal.LuuOrder(hd);
        }

        public int ThanhToan(HoaDon hd, ThanhToan thanhToan)
        {
            PhanQuyenBUS.YeuCauDangNhap();
            if (!hd.CoMon)
                throw new NghiepVuException("Hóa đơn chưa có món nào.");
            if (thanhToan == null)
                throw new NghiepVuException("Vui lòng chọn phương thức thanh toán.");

            // Kiem tra lai khuyen mai ngay luc thanh toan (co the vua het han)
            if (hd.MaKM.HasValue)
            {
                KhuyenMai km = _kmDal.LayTheoMa(hd.MaKM.Value);
                if (km == null || !km.CoTheApDung(hd.TongTien, DateTime.Now))
                    throw new NghiepVuException("Khuyến mãi đã chọn không còn hiệu lực, vui lòng chọn lại.");
                hd.ApDungKhuyenMai(km);
            }

            if (thanhToan.SoTienCanTra != hd.ThanhTien)
                throw new NghiepVuException("Số tiền thanh toán không khớp với hóa đơn.");
            thanhToan.KiemTra();

            if (!hd.MaNV.HasValue) hd.MaNV = PhienDangNhap.MaNhanVien;
            int maHD = _dal.ThanhToan(hd, thanhToan);
            hd.TrangThai = TrangThaiHoaDon.DaThanhToan;
            hd.ThoiGianThanhToan = DateTime.Now;
            hd.PhuongThucTT = thanhToan.MaPhuongThuc;
            hd.TienKhachDua = thanhToan.TienKhachTra;
            return maHD;
        }

        public void HuyHoaDon(int maHD, string lyDo)
        {
            PhanQuyenBUS.YeuCauDangNhap();
            if (string.IsNullOrWhiteSpace(lyDo))
                throw new NghiepVuException("Vui lòng nhập lý do hủy.");
            _dal.HuyHoaDon(maHD, lyDo.Trim());
        }

        public void ChuyenBan(int maBanCu, int maBanMoi)
        {
            PhanQuyenBUS.YeuCauDangNhap();
            if (maBanCu == maBanMoi)
                throw new NghiepVuException("Bàn đích phải khác bàn hiện tại.");
            Ban moi = _banDal.LayTheoMa(maBanMoi) ?? throw new NghiepVuException("Không tìm thấy bàn đích.");
            if (!moi.ConSuDung)
                throw new NghiepVuException("Bàn đích đã ngừng sử dụng.");
            if (moi.TrangThai == TrangThaiBan.DangPhucVu)
                throw new NghiepVuException("Bàn đích đang có khách, hãy dùng chức năng gộp bàn.");
            _dal.ChuyenBan(maBanCu, maBanMoi);
        }

        public void GopBan(int maBanNguon, int maBanDich)
        {
            PhanQuyenBUS.YeuCauDangNhap();
            if (maBanNguon == maBanDich)
                throw new NghiepVuException("Không thể gộp một bàn với chính nó.");
            _dal.GopBan(maBanNguon, maBanDich);
        }

        public List<HoaDon> TimKiem(DateTime tuNgay, DateTime denNgay, TrangThaiHoaDon? trangThai, string tuKhoa)
        {
            PhanQuyenBUS.YeuCauDangNhap();
            if (tuNgay.Date > denNgay.Date)
                throw new NghiepVuException("Từ ngày phải nhỏ hơn hoặc bằng đến ngày.");
            return _dal.TimKiem(tuNgay, denNgay, trangThai, tuKhoa);
        }

        public HoaDon LayChiTiet(int maHD)
        {
            PhanQuyenBUS.YeuCauDangNhap();
            return _dal.LayTheoMa(maHD);
        }

        public List<HoaDon> LayGanDay(int soLuong)
        {
            return _dal.LayGanDay(soLuong);
        }
    }
}
