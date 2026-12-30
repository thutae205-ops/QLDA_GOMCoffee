using System.Drawing.Printing;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI
{
    // Ve hoa don kho giay 80mm va mo cua so xem truoc khi in
    public static class InHoaDon
    {
        public static void XemTruoc(HoaDon hd, IWin32Window chu)
        {
            if (hd == null) return;
            using (var doc = new PrintDocument())
            using (var xem = new PrintPreviewDialog())
            {
                doc.DocumentName = "Hoa don " + hd.MaHD;
                // 80mm ~ 3.15 inch, chieu dai tuy so mon
                int cao = 520 + hd.ChiTiet.Count * 22;
                doc.DefaultPageSettings.PaperSize = new PaperSize("K80", 315, cao);
                doc.DefaultPageSettings.Margins = new Margins(10, 10, 10, 10);
                doc.PrintPage += (s, e) => Ve(e.Graphics, hd);
                xem.Document = doc;
                xem.Width = 520;
                xem.Height = 760;
                xem.StartPosition = FormStartPosition.CenterParent;
                xem.Text = "Xem trước hóa đơn #" + hd.MaHD;
                xem.ShowDialog(chu);
            }
        }

        private static void Ve(Graphics g, HoaDon hd)
        {
            float x = 12, y = 12, rong = 290;
            using (var fTen = new Font("Segoe UI", 13, FontStyle.Bold))
            using (var fThuong = new Font("Segoe UI", 8.5f))
            using (var fDam = new Font("Segoe UI", 9, FontStyle.Bold))
            using (var fTong = new Font("Segoe UI", 11, FontStyle.Bold))
            using (var giua = new StringFormat { Alignment = StringAlignment.Center })
            using (var phai = new StringFormat { Alignment = StringAlignment.Far })
            {
                Brush den = Brushes.Black;
                g.DrawString("GOM Coffee", fTen, den, new RectangleF(x, y, rong, 24), giua); y += 26;
                g.DrawString("Hóa đơn thanh toán", fThuong, den, new RectangleF(x, y, rong, 16), giua); y += 24;

                g.DrawString("Số HĐ: #" + hd.MaHD, fThuong, den, x, y); y += 16;
                g.DrawString("Bàn: " + (hd.TenBan ?? "-"), fThuong, den, x, y); y += 16;
                g.DrawString("Giờ vào: " + DinhDang.NgayGio(hd.ThoiGianVao), fThuong, den, x, y); y += 16;
                g.DrawString("Thanh toán: " + DinhDang.NgayGio(hd.ThoiGianThanhToan), fThuong, den, x, y); y += 16;
                g.DrawString("Thu ngân: " + (hd.TenNhanVien ?? "-"), fThuong, den, x, y); y += 16;
                if (!string.IsNullOrEmpty(hd.TenKhachHang))
                {
                    g.DrawString("Khách hàng: " + hd.TenKhachHang, fThuong, den, x, y); y += 16;
                }
                y += 4;
                g.DrawLine(Pens.Black, x, y, x + rong, y); y += 4;

                g.DrawString("Món", fDam, den, x, y);
                g.DrawString("SL", fDam, den, new RectangleF(x + 150, y, 30, 16), phai);
                g.DrawString("T.Tiền", fDam, den, new RectangleF(x + 180, y, rong - 180, 16), phai);
                y += 18;
                foreach (ChiTietHoaDon ct in hd.ChiTiet)
                {
                    g.DrawString(ct.TenSanPham, fThuong, den, new RectangleF(x, y, 150, 16));
                    g.DrawString(ct.SoLuong.ToString(), fThuong, den, new RectangleF(x + 150, y, 30, 16), phai);
                    g.DrawString(ct.ThanhTien.ToString("N0", DinhDang.VietNam), fThuong, den, new RectangleF(x + 180, y, rong - 180, 16), phai);
                    y += 22;
                }
                g.DrawLine(Pens.Black, x, y, x + rong, y); y += 6;

                DongTien(g, "Tổng tiền hàng", hd.TongTien, fThuong, x, ref y, rong);
                if (hd.TienGiam > 0)
                {
                    DongTien(g, "Giảm giá", -hd.TienGiam, fThuong, x, ref y, rong);
                    // ten khuyen mai co the dai nen in rieng 1 dong, chu nho
                    using (var fNho = new Font("Segoe UI", 7.5f))
                        g.DrawString("(" + hd.TenKhuyenMai + ")", fNho, den, new RectangleF(x, y - 4, rong, 14));
                    y += 12;
                }
                DongTien(g, "THÀNH TIỀN", hd.ThanhTien, fTong, x, ref y, rong);
                y += 4;
                g.DrawString("Phương thức: " + hd.PhuongThucText, fThuong, den, x, y); y += 16;
                if (hd.PhuongThucTT == "TienMat" && hd.TienKhachDua.HasValue)
                {
                    DongTien(g, "Tiền khách đưa", hd.TienKhachDua.Value, fThuong, x, ref y, rong);
                    DongTien(g, "Tiền thối", hd.TienKhachDua.Value - hd.ThanhTien, fThuong, x, ref y, rong);
                }
                y += 12;
                g.DrawString("Cảm ơn quý khách, hẹn gặp lại!", fThuong, den, new RectangleF(x, y, rong, 16), giua);
            }
        }

        private static void DongTien(Graphics g, string nhan, decimal tien, Font f, float x, ref float y, float rong)
        {
            using (var phai = new StringFormat { Alignment = StringAlignment.Far })
            {
                g.DrawString(nhan, f, Brushes.Black, x, y);
                g.DrawString(DinhDang.Tien(tien), f, Brushes.Black, new RectangleF(x, y, rong, 20), phai);
            }
            y += f.Height + 4;
        }
    }
}
