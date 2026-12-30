using QuanLyCaPhe.BUS;
using QuanLyCaPhe.GUI.Dialogs;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI
{
    public partial class DanhMucForm : Form
    {
        private readonly DanhMucBUS _bus = new DanhMucBUS();

        public DanhMucForm()
        {
            InitializeComponent();
        }

        private void DanhMucForm_Load(object sender, EventArgs e)
        {
            Theme.DinhDangBang(dgvDanhMuc);
            Theme.ThemCot(dgvDanhMuc, "MaDM", "Mã", 40);
            Theme.ThemCot(dgvDanhMuc, "TenDanhMuc", "Tên danh mục", 120);
            Theme.ThemCot(dgvDanhMuc, "MoTa", "Mô tả", 160);
            Theme.ThemCot(dgvDanhMuc, "SoSanPham", "Số sản phẩm", 70, null, true);
            TaiDuLieu();
        }

        private void TaiDuLieu(int chonMa = 0)
        {
            try
            {
                List<DanhMuc> ds = _bus.LayTatCa();
                dgvDanhMuc.DataSource = ds;
                lblTongSo.Text = $"Tổng: {ds.Count} danh mục";
                ChonDong(chonMa);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void ChonDong(int ma)
        {
            dgvDanhMuc.ClearSelection();
            foreach (DataGridViewRow r in dgvDanhMuc.Rows)
            {
                if (((DanhMuc)r.DataBoundItem).MaDM == ma)
                {
                    r.Selected = true;
                    dgvDanhMuc.CurrentCell = r.Cells[0];
                    return;
                }
            }
            XoaO();
        }

        private DanhMuc DongDangChon()
        {
            return dgvDanhMuc.SelectedRows.Count > 0 ? dgvDanhMuc.SelectedRows[0].DataBoundItem as DanhMuc : null;
        }

        private void dgvDanhMuc_SelectionChanged(object sender, EventArgs e)
        {
            DanhMuc dm = DongDangChon();
            if (dm == null) return;
            txtTen.Text = dm.TenDanhMuc;
            txtMoTa.Text = dm.MoTa;
        }

        private DanhMuc DocO()
        {
            return new DanhMuc { TenDanhMuc = txtTen.Text, MoTa = Helpers.KiemTraDuLieu.ChuanHoa(txtMoTa.Text) };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int ma = _bus.Them(DocO());
                ThongBao.ThanhCong("Đã thêm danh mục mới.");
                TaiDuLieu(ma);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            DanhMuc chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn danh mục cần sửa.");
                return;
            }
            try
            {
                DanhMuc dm = DocO();
                dm.MaDM = chon.MaDM;
                _bus.Sua(dm);
                ThongBao.ThanhCong("Đã cập nhật danh mục.");
                TaiDuLieu(dm.MaDM);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DanhMuc chon = DongDangChon();
            if (chon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn danh mục cần xóa.");
                return;
            }
            if (!ThongBao.XacNhan($"Xóa danh mục \"{chon.TenDanhMuc}\"?")) return;
            try
            {
                _bus.Xoa(chon.MaDM);
                ThongBao.ThanhCong("Đã xóa danh mục.");
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dgvDanhMuc.ClearSelection();
            XoaO();
            TaiDuLieu();
        }

        private void XoaO()
        {
            txtTen.Clear();
            txtMoTa.Clear();
            txtTen.Focus();
        }
    }
}
