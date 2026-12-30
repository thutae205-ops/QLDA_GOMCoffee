using QuanLyCaPhe.BUS;
using QuanLyCaPhe.GUI.Controls;
using QuanLyCaPhe.GUI.Dialogs;
using QuanLyCaPhe.Models;

namespace QuanLyCaPhe.GUI
{
    public partial class BanForm : Form
    {
        private readonly BanBUS _bus = new BanBUS();
        private OBan _oDangChon;
        private bool _dangTai;

        public BanForm()
        {
            InitializeComponent();
        }

        private void BanForm_Load(object sender, EventArgs e)
        {
            _dangTai = true;
            cboKhuVuc.Items.AddRange(Ban.DanhSachKhuVuc);
            cboLocKhuVuc.Items.Add("Tất cả");
            cboLocKhuVuc.Items.AddRange(Ban.DanhSachKhuVuc);
            cboLocKhuVuc.SelectedIndex = 0;

            // Chi cho chon Trong / Da dat, trang thai dang phuc vu do order quyet dinh
            cboTrangThai.DisplayMember = "Value";
            cboTrangThai.ValueMember = "Key";
            cboTrangThai.DataSource = new List<KeyValuePair<TrangThaiBan, string>>
            {
                new KeyValuePair<TrangThaiBan, string>(TrangThaiBan.Trong, "Trống"),
                new KeyValuePair<TrangThaiBan, string>(TrangThaiBan.DaDat, "Đã đặt"),
                new KeyValuePair<TrangThaiBan, string>(TrangThaiBan.DangPhucVu, "Đang phục vụ")
            };
            _dangTai = false;
            XoaO();
            TaiDuLieu();
        }

        private void TaiDuLieu(int chonMa = 0)
        {
            try
            {
                List<Ban> ds = _bus.LayTatCa(!chkHienNgung.Checked);
                if (cboLocKhuVuc.SelectedIndex > 0)
                    ds = ds.Where(b => b.KhuVuc == cboLocKhuVuc.Text).ToList();

                flpSoDo.SuspendLayout();
                foreach (Control c in flpSoDo.Controls) c.Dispose();
                flpSoDo.Controls.Clear();
                _oDangChon = null;
                foreach (Ban b in ds)
                {
                    var o = new OBan { Ban = b };
                    if (!b.ConSuDung) o.BackColor = Color.FromArgb(235, 230, 225);
                    o.Click += OBan_Click;
                    flpSoDo.Controls.Add(o);
                    if (b.MaBan == chonMa) Chon(o);
                }
                flpSoDo.ResumeLayout();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void OBan_Click(object sender, EventArgs e)
        {
            Chon((OBan)sender);
        }

        private void Chon(OBan o)
        {
            if (_oDangChon != null) _oDangChon.DangChon = false;
            _oDangChon = o;
            o.DangChon = true;
            Ban b = o.Ban;
            txtTen.Text = b.TenBan;
            cboKhuVuc.Text = b.KhuVuc;
            numSoGhe.Value = b.SoGhe;
            cboTrangThai.SelectedValue = b.TrangThai;
            chkConSuDung.Checked = b.ConSuDung;
        }

        private void BoLoc_Changed(object sender, EventArgs e)
        {
            if (!_dangTai) TaiDuLieu();
        }

        private Ban DocO()
        {
            return new Ban
            {
                TenBan = txtTen.Text,
                KhuVuc = string.IsNullOrWhiteSpace(cboKhuVuc.Text) ? "Trong nhà" : cboKhuVuc.Text.Trim(),
                SoGhe = (int)numSoGhe.Value,
                TrangThai = (TrangThaiBan)cboTrangThai.SelectedValue,
                ConSuDung = chkConSuDung.Checked
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int ma = _bus.Them(DocO());
                ThongBao.ThanhCong("Đã thêm bàn mới.");
                TaiDuLieu(ma);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_oDangChon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn bàn cần sửa trên sơ đồ.");
                return;
            }
            try
            {
                Ban b = DocO();
                b.MaBan = _oDangChon.Ban.MaBan;
                _bus.Sua(b);
                ThongBao.ThanhCong("Đã cập nhật bàn.");
                TaiDuLieu(b.MaBan);
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_oDangChon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn bàn cần xóa trên sơ đồ.");
                return;
            }
            Ban chon = _oDangChon.Ban;
            if (!ThongBao.XacNhan($"Xóa {chon.TenBan}?\nBàn đã có hóa đơn sẽ được chuyển sang ngừng sử dụng.")) return;
            try
            {
                bool daXoa = _bus.Xoa(chon.MaBan);
                ThongBao.ThanhCong(daXoa ? "Đã xóa bàn." : "Bàn đã có lịch sử hóa đơn nên được chuyển sang ngừng sử dụng.");
                XoaO();
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                ThongBao.BaoLoi(ex);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            XoaO();
            TaiDuLieu();
        }

        private void XoaO()
        {
            if (_oDangChon != null) _oDangChon.DangChon = false;
            _oDangChon = null;
            txtTen.Clear();
            cboKhuVuc.Text = Ban.DanhSachKhuVuc[0];
            numSoGhe.Value = 4;
            cboTrangThai.SelectedValue = TrangThaiBan.Trong;
            chkConSuDung.Checked = true;
        }
    }
}
