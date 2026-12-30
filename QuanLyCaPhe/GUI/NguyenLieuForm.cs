using QuanLyCaPhe.BUS;
using QuanLyCaPhe.GUI.Dialogs;
using QuanLyCaPhe.Helpers;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI
{
    public partial class NguyenLieuForm : Form
    {
        private readonly KhoBUS _bus = new KhoBUS();

        public NguyenLieuForm()
        {
            InitializeComponent();
        }

        private void NguyenLieuForm_Load(object sender, EventArgs e)
        {
            Theme.DinhDangBang(dgvNguyenLieu);
            Theme.ThemCot(dgvNguyenLieu, "MaNL", "Mã", 35);
            Theme.ThemCot(dgvNguyenLieu, "TenNguyenLieu", "Tên nguyên liệu", 130);
            Theme.ThemCot(dgvNguyenLieu, "DonViTinh", "ĐVT", 45);
            Theme.ThemCot(dgvNguyenLieu, "SoLuongTon", "Tồn kho", 60, "#,##0.##", true);
            Theme.ThemCot(dgvNguyenLieu, "MucToiThieu", "Mức cảnh báo", 70, "#,##0.##", true);
            Theme.ThemCot(dgvNguyenLieu, "DonGiaNhap", "Giá nhập", 70, "#,##0", true);
            Theme.ThemCot(dgvNguyenLieu, "CanhBao", "Tình trạng", 65);
            cboDonViTinh.Items.AddRange(NguyenLieu.DanhSachDonViTinh);
            TaiDuLieu();
        }

        private void BoLoc_Changed(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void TaiDuLieu(int chonMa = 0)
        {
            try
            {
                List<NguyenLieu> ds = _bus.TimNguyenLieu(txtTimKiem.TuKhoa, chkSapHet.Checked);
                dgvNguyenLieu.DataSource = ds;
                int sapHet = ds.Count(n => n.SapHet);
                lblTongSo.Text = $"Tổng: {ds.Count} nguyên liệu  •  Sắp hết/hết: {sapHet}";
                lblTongSo.ForeColor = sapHet > 0 ? Theme.Cam : Theme.ChuPhu;
                dgvNguyenLieu.ClearSelection();
                foreach (DataGridViewRow r in dgvNguyenLieu.Rows)
                {
                    if (((NguyenLieu)r.DataBoundItem).MaNL == chonMa)
                    {
                        r.Selected = true;
                        dgvNguyenLieu.CurrentCell = r.Cells[0];
                        return;
                    }
                }
                XoaO();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private NguyenLieu DongDangChon()
        {
            return dgvNguyenLieu.SelectedRows.Count > 0 ? dgvNguyenLieu.SelectedRows[0].DataBoundItem as NguyenLieu : null;
        }

        private void dgvNguyenLieu_SelectionChanged(object sender, EventArgs e)
        {
            NguyenLieu nl = DongDangChon();
            if (nl == null) return;
            lblThongTin.Text = "Thông tin nguyên liệu";
            txtTen.Text = nl.TenNguyenLieu;
            cboDonViTinh.Text = nl.DonViTinh;
            numTonDau.Value = Math.Min(nl.SoLuongTon, numTonDau.Maximum);
            numTonDau.Enabled = false;
            numToiThieu.Value = Math.Min(nl.MucToiThieu, numToiThieu.Maximum);
            numDonGia.Value = Math.Min(nl.DonGiaNhap, numDonGia.Maximum);
        }

        // To mau theo muc ton kho
        private void dgvNguyenLieu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (!(dgvNguyenLieu.Rows[e.RowIndex].DataBoundItem is NguyenLieu nl) || !nl.SapHet) return;
            e.CellStyle.ForeColor = nl.SoLuongTon <= 0 ? Theme.Do : Theme.Cam;
            if (dgvNguyenLieu.Columns[e.ColumnIndex].Name == "colCanhBao")
                e.CellStyle.Font = Theme.FontDam;
        }

        private NguyenLieu DocO()
        {
            var nl = new NguyenLieu
            {
                TenNguyenLieu = txtTen.Text,
                DonViTinh = cboDonViTinh.Text,
                MucToiThieu = numToiThieu.Value,
                DonGiaNhap = numDonGia.Value
            };
            nl.GanTonKho(numTonDau.Value);
            return nl;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int ma = _bus.ThemNguyenLieu(DocO());
                ThongBao.ThanhCong("Đã thêm nguyên liệu.");
                TaiDuLieu(ma);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            NguyenLieu chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn nguyên liệu cần sửa.");
                return;
            }
            try
            {
                NguyenLieu nl = DocO();
                nl.MaNL = chon.MaNL;
                _bus.SuaNguyenLieu(nl);
                ThongBao.ThanhCong("Đã cập nhật nguyên liệu.");
                TaiDuLieu(nl.MaNL);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            NguyenLieu chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn nguyên liệu cần xóa.");
                return;
            }
            if (!ThongBao.XacNhan($"Xóa nguyên liệu \"{chon.TenNguyenLieu}\"?")) return;
            try
            {
                _bus.XoaNguyenLieu(chon.MaNL);
                ThongBao.ThanhCong("Đã xóa nguyên liệu.");
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnKiemKe_Click(object sender, EventArgs e)
        {
            NguyenLieu chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn nguyên liệu cần kiểm kê.");
                return;
            }
            decimal? sl = NhapLieuForm.NhapSo("Kiểm kê tồn kho",
                $"{chon.TenNguyenLieu}: hệ thống đang ghi {DinhDang.So(chon.SoLuongTon)} {chon.DonViTinh}.\nNhập số lượng thực tế đếm được:", chon.SoLuongTon);
            if (sl == null) return;
            try
            {
                _bus.KiemKe(chon.MaNL, sl.Value);
                ThongBao.ThanhCong($"Đã cập nhật tồn kho: {DinhDang.So(chon.SoLuongTon)} → {DinhDang.So(sl.Value)} {chon.DonViTinh}.");
                TaiDuLieu(chon.MaNL);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void XoaO()
        {
            lblThongTin.Text = "Thêm nguyên liệu mới";
            txtTen.Clear();
            cboDonViTinh.Text = "kg";
            numTonDau.Value = 0;
            numTonDau.Enabled = true;
            numToiThieu.Value = 0;
            numDonGia.Value = 0;
        }
    }
}
