using System.Data;
using QuanLyCaPhe.DAL;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.BUS
{
    public enum KieuThongKe
    {
        TheoNgay,
        TheoThang,
        TheoNam
    }

    public class ThongKeBUS
    {
        private readonly ThongKeDAL _dal = new ThongKeDAL();

        public TongQuanDashboard LayTongQuan()
        {
            return _dal.LayTongQuan();
        }

        // Doanh thu 7 ngay gan nhat, ngay khong ban duoc van hien 0
        public List<DoanhThuTheoMoc> DoanhThu7Ngay()
        {
            DateTime tu = DateTime.Today.AddDays(-6);
            var coDuLieu = _dal.DoanhThuTheoNgay(tu, DateTime.Today).ToDictionary(x => x.Nhan);
            var ketQua = new List<DoanhThuTheoMoc>();
            for (DateTime d = tu; d <= DateTime.Today; d = d.AddDays(1))
            {
                string nhan = d.ToString("dd/MM");
                ketQua.Add(coDuLieu.TryGetValue(nhan, out var x) ? x : new DoanhThuTheoMoc { Nhan = nhan });
            }
            return ketQua;
        }

        public List<DoanhThuTheoMoc> DoanhThu(KieuThongKe kieu, DateTime tuNgay, DateTime denNgay, int nam)
        {
            PhanQuyenBUS.YeuCauAdmin();
            switch (kieu)
            {
                case KieuThongKe.TheoThang:
                    var theoThang = _dal.DoanhThuTheoThang(nam).ToDictionary(x => x.Nhan);
                    // du 12 thang de bieu do de nhin
                    return Enumerable.Range(1, 12)
                        .Select(t => theoThang.TryGetValue("T" + t, out var x) ? x : new DoanhThuTheoMoc { Nhan = "T" + t })
                        .ToList();
                case KieuThongKe.TheoNam:
                    return _dal.DoanhThuTheoNam();
                default:
                    if (tuNgay.Date > denNgay.Date)
                        throw new NghiepVuException("Từ ngày phải nhỏ hơn hoặc bằng đến ngày.");
                    if ((denNgay - tuNgay).TotalDays > 366)
                        throw new NghiepVuException("Thống kê theo ngày tối đa 1 năm, hãy chọn thống kê theo tháng.");
                    return _dal.DoanhThuTheoNgay(tuNgay, denNgay);
            }
        }

        public List<SanPhamBanChay> SanPhamBanChay(DateTime tuNgay, DateTime denNgay, int top)
        {
            PhanQuyenBUS.YeuCauAdmin();
            return _dal.SanPhamBanChay(tuNgay, denNgay, top);
        }

        public DataTable DoanhThuTheoNhanVien(DateTime tuNgay, DateTime denNgay)
        {
            PhanQuyenBUS.YeuCauAdmin();
            return _dal.DoanhThuTheoNhanVien(tuNgay, denNgay);
        }

        public decimal TongTienNhapKho(DateTime tuNgay, DateTime denNgay)
        {
            return _dal.TongTienNhapKho(tuNgay, denNgay);
        }
    }
}
