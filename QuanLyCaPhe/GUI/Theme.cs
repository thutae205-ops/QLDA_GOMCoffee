using System.Drawing.Drawing2D;

namespace QuanLyCaPhe.GUI
{
    // Bang mau va font dung chung cho toan bo giao dien
    public static class Theme
    {
        public static readonly Color CafeDam = Color.FromArgb(62, 39, 35);
        public static readonly Color Cafe = Color.FromArgb(111, 78, 55);
        public static readonly Color CafeNhat = Color.FromArgb(141, 110, 99);
        public static readonly Color Kem = Color.FromArgb(245, 230, 211);
        public static readonly Color NenSang = Color.FromArgb(251, 247, 242);
        public static readonly Color Trang = Color.White;
        public static readonly Color ChuDam = Color.FromArgb(45, 36, 32);
        public static readonly Color ChuPhu = Color.FromArgb(138, 123, 114);
        public static readonly Color Vien = Color.FromArgb(232, 221, 211);
        public static readonly Color XanhLa = Color.FromArgb(46, 125, 50);
        public static readonly Color Do = Color.FromArgb(198, 40, 40);
        public static readonly Color Cam = Color.FromArgb(239, 108, 0);
        public static readonly Color XanhDuong = Color.FromArgb(21, 101, 192);

        public static readonly Font FontThuong = new Font("Segoe UI", 10F);
        public static readonly Font FontDam = new Font("Segoe UI Semibold", 10F);
        public static readonly Font FontTieuDe = new Font("Segoe UI Semibold", 16F);
        public const string FontIcon = "Segoe MDL2 Assets";

        // Ky tu icon trong font Segoe MDL2 Assets (font co san cua Windows)
        public static class Icon
        {
            public const string TongQuan = "\uE80F";
            public const string BanHang = "\uE7BF";
            public const string Ban = "\uE80A";
            public const string DanhMuc = "\uE8FD";
            public const string SanPham = "\uEC32";
            public const string HoaDon = "\uE9F9";
            public const string KhachHang = "\uE716";
            public const string NhanVien = "\uE8D4";
            public const string TaiKhoan = "\uE8D7";
            public const string NguyenLieu = "\uE7B8";
            public const string NhapKho = "\uE8F4";
            public const string KhuyenMai = "\uE8EC";
            public const string ThongKe = "\uE9D2";
            public const string DangXuat = "\uE7E8";
            public const string KhoaMatKhau = "\uE72E";
            public const string Them = "\uE710";
            public const string Sua = "\uE70F";
            public const string Xoa = "\uE74D";
            public const string LamMoi = "\uE72C";
            public const string TimKiem = "\uE721";
            public const string Luu = "\uE73E";
            public const string Huy = "\uE711";
            public const string ChuyenBan = "\uE8AB";
            public const string GopBan = "\uE8C8";
            public const string In = "\uE749";
            public const string CanhBao = "\uE7BA";
            public const string ThongTin = "\uE946";
            public const string TienMat = "\uE8C7";
        }

        // Tao duong vien bo goc cho cac control tu ve
        public static GraphicsPath BoGoc(Rectangle r, int banKinh)
        {
            var path = new GraphicsPath();
            int d = banKinh * 2;
            if (d <= 0)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Dinh dang DataGridView theo tong mau cua quan
        public static void DinhDangBang(DataGridView dgv)
        {
            dgv.BackgroundColor = Trang;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Vien;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Kem;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = CafeDam;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontDam;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Kem;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 40;
            dgv.DefaultCellStyle.Font = FontThuong;
            dgv.DefaultCellStyle.ForeColor = ChuDam;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 224, 207);
            dgv.DefaultCellStyle.SelectionForeColor = ChuDam;
            dgv.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(253, 251, 248);
            dgv.RowTemplate.Height = 36;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoGenerateColumns = false;
            dgv.ScrollBars = ScrollBars.Both;
            dgv.ShowCellToolTips = true;
            dgv.ColumnHeaderMouseClick += (s, e) => SapXep(dgv, e.ColumnIndex);
            dgv.Paint += (s, e) => VeKhiTrong(dgv, e);
        }

        // Them nhanh 1 cot text cho DataGridView
        public static DataGridViewTextBoxColumn ThemCot(DataGridView dgv, string thuocTinh, string tieuDe, float tiLe = 100, string dinhDang = null, bool canPhai = false)
        {
            var cot = new DataGridViewTextBoxColumn
            {
                DataPropertyName = thuocTinh,
                Name = "col" + thuocTinh,
                HeaderText = tieuDe,
                FillWeight = tiLe,
                SortMode = DataGridViewColumnSortMode.Programmatic
            };
            if (dinhDang != null) cot.DefaultCellStyle.Format = dinhDang;
            if (canPhai) cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            // Cot khong duoc hep hon tieu de, man hinh nho thi hien thanh cuon ngang thay vi cat chu
            int toiThieu = TextRenderer.MeasureText(tieuDe, FontDam).Width + 34;
            if (dinhDang != null && dinhDang.Contains("yyyy")) toiThieu = Math.Max(toiThieu, dinhDang.Contains("HH") ? 140 : 100);
            else if (dinhDang != null && dinhDang.Contains("HH")) toiThieu = Math.Max(toiThieu, 100);
            else if (canPhai) toiThieu = Math.Max(toiThieu, 80);
            if (tiLe >= 120) toiThieu = Math.Max(toiThieu, 130);
            cot.MinimumWidth = toiThieu;
            dgv.Columns.Add(cot);
            return cot;
        }

        // Bam vao tieu de cot de sap xep tang / giam
        private static void SapXep(DataGridView dgv, int chiSo)
        {
            if (chiSo < 0) return;
            DataGridViewColumn cot = dgv.Columns[chiSo];
            if (string.IsNullOrEmpty(cot.DataPropertyName) || cot.SortMode == DataGridViewColumnSortMode.NotSortable) return;
            if (!(dgv.DataSource is System.Collections.IList ds) || ds.Count == 0) return;
            Type kieu = ds[0].GetType();
            var prop = kieu.GetProperty(cot.DataPropertyName);
            if (prop == null) return;

            bool tang = cot.HeaderCell.SortGlyphDirection != SortOrder.Ascending;
            var soSanh = Comparer<object>.Create((a, b) =>
            {
                if (a == null) return b == null ? 0 : -1;
                if (b == null) return 1;
                if (a is string sa && b is string sb) return string.Compare(sa, sb, Helpers.DinhDang.VietNam, System.Globalization.CompareOptions.None);
                return a is IComparable ca ? ca.CompareTo(b) : 0;
            });
            var daSap = tang ? ds.Cast<object>().OrderBy(x => prop.GetValue(x), soSanh) : ds.Cast<object>().OrderByDescending(x => prop.GetValue(x), soSanh);

            // tao lai List<T> dung kieu de DataGridView van doc duoc thuoc tinh
            var moi = (System.Collections.IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(kieu));
            foreach (object x in daSap) moi.Add(x);
            dgv.DataSource = moi;
            foreach (DataGridViewColumn c in dgv.Columns) c.HeaderCell.SortGlyphDirection = SortOrder.None;
            cot.HeaderCell.SortGlyphDirection = tang ? SortOrder.Ascending : SortOrder.Descending;
        }

        // Bang khong co dong nao thi hien dong chu thong bao
        private static void VeKhiTrong(DataGridView dgv, PaintEventArgs e)
        {
            if (dgv.Rows.Count > 0 || dgv.Columns.Count == 0) return;
            var vung = new Rectangle(0, dgv.ColumnHeadersHeight + 10, dgv.Width, 40);
            // form co the dat cau thong bao rieng vao Tag cua bang
            string chu = dgv.Tag as string ?? "Không có dữ liệu phù hợp";
            TextRenderer.DrawText(e.Graphics, chu, FontThuong, vung, ChuPhu,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
