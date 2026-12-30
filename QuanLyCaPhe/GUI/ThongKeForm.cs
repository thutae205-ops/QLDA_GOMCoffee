using System.Data;
using QuanLyCaPhe.BUS;
using QuanLyCaPhe.GUI.Dialogs;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI
{
    public partial class ThongKeForm : Form
    {
        private readonly ThongKeBUS _bus = new ThongKeBUS();

        public ThongKeForm()
        {
            InitializeComponent();
        }

        private void ThongKeForm_Load(object sender, EventArgs e)
        {
            Theme.DinhDangBang(dgvBanChay);
            Theme.ThemCot(dgvBanChay, "TenSanPham", "Sản phẩm", 120);
            Theme.ThemCot(dgvBanChay, "TenDanhMuc", "Danh mục", 75);
            Theme.ThemCot(dgvBanChay, "SoLuong", "SL", 40, "#,##0", true);
            Theme.ThemCot(dgvBanChay, "DoanhThu", "Doanh thu", 80, "#,##0", true);

            // Bang nay dung DataTable nen de tu sinh cot
            Theme.DinhDangBang(dgvNhanVien);
            dgvNhanVien.AutoGenerateColumns = true;

            dtpTu.Value = DateTime.Today.AddDays(-29);
            dtpDen.Value = DateTime.Today;
            numNam.Value = DateTime.Today.Year;
            cboKieu.SelectedIndex = 0;
            ThongKe();
            // doi kieu thong ke thi xem ngay
            cboKieu.SelectedIndexChanged += btnXem_Click;
        }

        private void cboKieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool theoNgay = cboKieu.SelectedIndex == 0;
            bool theoThang = cboKieu.SelectedIndex == 1;
            lblTu.Visible = dtpTu.Visible = lblDen.Visible = dtpDen.Visible = theoNgay;
            lblNam.Visible = numNam.Visible = theoThang;
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            ThongKe();
        }

        private void ThongKe()
        {
            try
            {
                KieuThongKe kieu = (KieuThongKe)cboKieu.SelectedIndex;
                int nam = (int)numNam.Value;

                // Khoang thoi gian dung cho the tong, top san pham, nhan vien
                DateTime tu, den;
                switch (kieu)
                {
                    case KieuThongKe.TheoThang:
                        tu = new DateTime(nam, 1, 1);
                        den = new DateTime(nam, 12, 31);
                        bieuDo.TieuDe = "Doanh thu theo tháng năm " + nam;
                        break;
                    case KieuThongKe.TheoNam:
                        tu = new DateTime(2000, 1, 1);
                        den = DateTime.Today;
                        bieuDo.TieuDe = "Doanh thu theo năm";
                        break;
                    default:
                        tu = dtpTu.Value.Date;
                        den = dtpDen.Value.Date;
                        bieuDo.TieuDe = $"Doanh thu theo ngày ({tu:dd/MM/yyyy} - {den:dd/MM/yyyy})";
                        break;
                }

                List<DoanhThuTheoMoc> ds = _bus.DoanhThu(kieu, tu, den, nam);
                bieuDo.HienThi(ds);

                decimal tong = ds.Sum(x => x.DoanhThu);
                int soHD = ds.Sum(x => x.SoHoaDon);
                theDoanhThu.GiaTri = DinhDang.Tien(tong);
                theSoHoaDon.GiaTri = soHD.ToString("N0", DinhDang.VietNam);
                theTrungBinh.GiaTri = DinhDang.Tien(soHD == 0 ? 0 : Math.Round(tong / soHD, 0));
                theNhapKho.GiaTri = DinhDang.Tien(_bus.TongTienNhapKho(tu, den));

                dgvBanChay.DataSource = _bus.SanPhamBanChay(tu, den, 10);
                DataTable bangNV = _bus.DoanhThuTheoNhanVien(tu, den);
                dgvNhanVien.DataSource = bangNV;
                if (dgvNhanVien.Columns.Contains("Doanh thu"))
                {
                    dgvNhanVien.Columns["Doanh thu"].DefaultCellStyle.Format = "#,##0";
                    dgvNhanVien.Columns["Doanh thu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }
    }
}
