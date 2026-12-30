namespace QuanLyCaPhe.GUI
{
    partial class NhapKhoForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tlpChinh = new System.Windows.Forms.TableLayoutPanel();
            this.pnlLapPhieu = new System.Windows.Forms.Panel();
            this.dgvDongPhieu = new System.Windows.Forms.DataGridView();
            this.pnlPhieuDuoi = new System.Windows.Forms.Panel();
            this.btnHuyPhieu = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnLuuPhieu = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnXoaDong = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.lblTongPhieu = new System.Windows.Forms.Label();
            this.pnlPhieuTren = new System.Windows.Forms.Panel();
            this.btnThemDong = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.numDonGia = new System.Windows.Forms.NumericUpDown();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.cboNguyenLieu = new System.Windows.Forms.ComboBox();
            this.lblNguyenLieu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.dtpNgayNhap = new System.Windows.Forms.DateTimePicker();
            this.lblNgayNhap = new System.Windows.Forms.Label();
            this.txtNhaCungCap = new System.Windows.Forms.TextBox();
            this.lblNhaCungCap = new System.Windows.Forms.Label();
            this.lblLapPhieu = new System.Windows.Forms.Label();
            this.pnlLichSu = new System.Windows.Forms.Panel();
            this.dgvChiTietPhieu = new System.Windows.Forms.DataGridView();
            this.lblChiTietPhieu = new System.Windows.Forms.Label();
            this.dgvPhieuNhap = new System.Windows.Forms.DataGridView();
            this.pnlLichSuTren = new System.Windows.Forms.Panel();
            this.lblTongLichSu = new System.Windows.Forms.Label();
            this.btnXem = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.dtpDen = new System.Windows.Forms.DateTimePicker();
            this.dtpTu = new System.Windows.Forms.DateTimePicker();
            this.lblLichSu = new System.Windows.Forms.Label();
            this.tlpChinh.SuspendLayout();
            this.pnlLapPhieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDongPhieu)).BeginInit();
            this.pnlPhieuDuoi.SuspendLayout();
            this.pnlPhieuTren.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            this.pnlLichSu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietPhieu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuNhap)).BeginInit();
            this.pnlLichSuTren.SuspendLayout();
            this.SuspendLayout();
            //
            // tlpChinh
            //
            this.tlpChinh.ColumnCount = 2;
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tlpChinh.Controls.Add(this.pnlLapPhieu, 0, 0);
            this.tlpChinh.Controls.Add(this.pnlLichSu, 1, 0);
            this.tlpChinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpChinh.Location = new System.Drawing.Point(16, 16);
            this.tlpChinh.Name = "tlpChinh";
            this.tlpChinh.RowCount = 1;
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.Size = new System.Drawing.Size(1022, 661);
            this.tlpChinh.TabIndex = 0;
            //
            // pnlLapPhieu
            //
            this.pnlLapPhieu.BackColor = System.Drawing.Color.White;
            this.pnlLapPhieu.Controls.Add(this.dgvDongPhieu);
            this.pnlLapPhieu.Controls.Add(this.pnlPhieuDuoi);
            this.pnlLapPhieu.Controls.Add(this.pnlPhieuTren);
            this.pnlLapPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLapPhieu.Location = new System.Drawing.Point(0, 0);
            this.pnlLapPhieu.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlLapPhieu.Name = "pnlLapPhieu";
            this.pnlLapPhieu.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.pnlLapPhieu.Size = new System.Drawing.Size(523, 661);
            this.pnlLapPhieu.TabIndex = 0;
            //
            // dgvDongPhieu
            //
            this.dgvDongPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDongPhieu.Location = new System.Drawing.Point(16, 250);
            this.dgvDongPhieu.Name = "dgvDongPhieu";
            this.dgvDongPhieu.Size = new System.Drawing.Size(491, 307);
            this.dgvDongPhieu.TabIndex = 1;
            //
            // pnlPhieuDuoi
            //
            this.pnlPhieuDuoi.Controls.Add(this.btnHuyPhieu);
            this.pnlPhieuDuoi.Controls.Add(this.btnLuuPhieu);
            this.pnlPhieuDuoi.Controls.Add(this.btnXoaDong);
            this.pnlPhieuDuoi.Controls.Add(this.lblTongPhieu);
            this.pnlPhieuDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPhieuDuoi.Location = new System.Drawing.Point(16, 557);
            this.pnlPhieuDuoi.Name = "pnlPhieuDuoi";
            this.pnlPhieuDuoi.Size = new System.Drawing.Size(491, 96);
            this.pnlPhieuDuoi.TabIndex = 2;
            //
            // btnHuyPhieu
            //
            this.btnHuyPhieu.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnHuyPhieu.Location = new System.Drawing.Point(128, 50);
            this.btnHuyPhieu.Name = "btnHuyPhieu";
            this.btnHuyPhieu.Size = new System.Drawing.Size(130, 40);
            this.btnHuyPhieu.TabIndex = 2;
            this.btnHuyPhieu.Text = "Làm lại phiếu";
            this.btnHuyPhieu.Click += new System.EventHandler(this.btnHuyPhieu_Click);
            //
            // btnLuuPhieu
            //
            this.btnLuuPhieu.Icon = "\uE73E";
            this.btnLuuPhieu.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.ThanhCong;
            this.btnLuuPhieu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuuPhieu.Location = new System.Drawing.Point(331, 50);
            this.btnLuuPhieu.Name = "btnLuuPhieu";
            this.btnLuuPhieu.Size = new System.Drawing.Size(160, 40);
            this.btnLuuPhieu.TabIndex = 3;
            this.btnLuuPhieu.Text = "Lưu phiếu nhập";
            this.btnLuuPhieu.Click += new System.EventHandler(this.btnLuuPhieu_Click);
            //
            // btnXoaDong
            //
            this.btnXoaDong.Icon = "\uE74D";
            this.btnXoaDong.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnXoaDong.Location = new System.Drawing.Point(0, 50);
            this.btnXoaDong.Name = "btnXoaDong";
            this.btnXoaDong.Size = new System.Drawing.Size(120, 40);
            this.btnXoaDong.TabIndex = 1;
            this.btnXoaDong.Text = "Xóa dòng";
            this.btnXoaDong.Click += new System.EventHandler(this.btnXoaDong_Click);
            //
            // lblTongPhieu
            //
            this.lblTongPhieu.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblTongPhieu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.lblTongPhieu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTongPhieu.Location = new System.Drawing.Point(0, 8);
            this.lblTongPhieu.Name = "lblTongPhieu";
            this.lblTongPhieu.Size = new System.Drawing.Size(491, 32);
            this.lblTongPhieu.TabIndex = 0;
            this.lblTongPhieu.Text = "Tổng tiền phiếu: 0 đ";
            this.lblTongPhieu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pnlPhieuTren
            //
            this.pnlPhieuTren.Controls.Add(this.btnThemDong);
            this.pnlPhieuTren.Controls.Add(this.numDonGia);
            this.pnlPhieuTren.Controls.Add(this.lblDonGia);
            this.pnlPhieuTren.Controls.Add(this.numSoLuong);
            this.pnlPhieuTren.Controls.Add(this.lblSoLuong);
            this.pnlPhieuTren.Controls.Add(this.cboNguyenLieu);
            this.pnlPhieuTren.Controls.Add(this.lblNguyenLieu);
            this.pnlPhieuTren.Controls.Add(this.txtGhiChu);
            this.pnlPhieuTren.Controls.Add(this.lblGhiChu);
            this.pnlPhieuTren.Controls.Add(this.dtpNgayNhap);
            this.pnlPhieuTren.Controls.Add(this.lblNgayNhap);
            this.pnlPhieuTren.Controls.Add(this.txtNhaCungCap);
            this.pnlPhieuTren.Controls.Add(this.lblNhaCungCap);
            this.pnlPhieuTren.Controls.Add(this.lblLapPhieu);
            this.pnlPhieuTren.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPhieuTren.Location = new System.Drawing.Point(16, 8);
            this.pnlPhieuTren.Name = "pnlPhieuTren";
            this.pnlPhieuTren.Size = new System.Drawing.Size(491, 242);
            this.pnlPhieuTren.TabIndex = 0;
            //
            // btnThemDong
            //
            this.btnThemDong.Icon = "\uE710";
            this.btnThemDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemDong.Location = new System.Drawing.Point(391, 194);
            this.btnThemDong.Name = "btnThemDong";
            this.btnThemDong.Size = new System.Drawing.Size(100, 36);
            this.btnThemDong.TabIndex = 6;
            this.btnThemDong.Text = "Thêm";
            this.btnThemDong.Click += new System.EventHandler(this.btnThemDong_Click);
            //
            // numDonGia
            //
            this.numDonGia.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numDonGia.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numDonGia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numDonGia.Location = new System.Drawing.Point(258, 198);
            this.numDonGia.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numDonGia.Name = "numDonGia";
            this.numDonGia.Size = new System.Drawing.Size(122, 26);
            this.numDonGia.TabIndex = 5;
            this.numDonGia.ThousandsSeparator = true;
            //
            // lblDonGia
            //
            this.lblDonGia.AutoSize = true;
            this.lblDonGia.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblDonGia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDonGia.Location = new System.Drawing.Point(256, 174);
            this.lblDonGia.Name = "lblDonGia";
            this.lblDonGia.Size = new System.Drawing.Size(58, 17);
            this.lblDonGia.TabIndex = 12;
            this.lblDonGia.Text = "Đơn giá";
            //
            // numSoLuong
            //
            this.numSoLuong.DecimalPlaces = 2;
            this.numSoLuong.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numSoLuong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numSoLuong.Location = new System.Drawing.Point(160, 198);
            this.numSoLuong.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numSoLuong.Name = "numSoLuong";
            this.numSoLuong.Size = new System.Drawing.Size(90, 26);
            this.numSoLuong.TabIndex = 4;
            this.numSoLuong.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // lblSoLuong
            //
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblSoLuong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSoLuong.Location = new System.Drawing.Point(158, 174);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(66, 17);
            this.lblSoLuong.TabIndex = 11;
            this.lblSoLuong.Text = "Số lượng";
            //
            // cboNguyenLieu
            //
            this.cboNguyenLieu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNguyenLieu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboNguyenLieu.FormattingEnabled = true;
            this.cboNguyenLieu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboNguyenLieu.Location = new System.Drawing.Point(0, 198);
            this.cboNguyenLieu.Name = "cboNguyenLieu";
            this.cboNguyenLieu.Size = new System.Drawing.Size(150, 25);
            this.cboNguyenLieu.TabIndex = 3;
            this.cboNguyenLieu.SelectedIndexChanged += new System.EventHandler(this.cboNguyenLieu_SelectedIndexChanged);
            //
            // lblNguyenLieu
            //
            this.lblNguyenLieu.AutoSize = true;
            this.lblNguyenLieu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNguyenLieu.Location = new System.Drawing.Point(-2, 174);
            this.lblNguyenLieu.Name = "lblNguyenLieu";
            this.lblNguyenLieu.Size = new System.Drawing.Size(86, 17);
            this.lblNguyenLieu.TabIndex = 10;
            this.lblNguyenLieu.Text = "Nguyên liệu";
            //
            // txtGhiChu
            //
            this.txtGhiChu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGhiChu.Location = new System.Drawing.Point(0, 134);
            this.txtGhiChu.MaxLength = 200;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(491, 26);
            this.txtGhiChu.TabIndex = 2;
            //
            // lblGhiChu
            //
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblGhiChu.Location = new System.Drawing.Point(-2, 110);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(56, 17);
            this.lblGhiChu.TabIndex = 9;
            this.lblGhiChu.Text = "Ghi chú";
            //
            // dtpNgayNhap
            //
            this.dtpNgayNhap.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpNgayNhap.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpNgayNhap.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayNhap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpNgayNhap.Location = new System.Drawing.Point(320, 72);
            this.dtpNgayNhap.Name = "dtpNgayNhap";
            this.dtpNgayNhap.Size = new System.Drawing.Size(171, 26);
            this.dtpNgayNhap.TabIndex = 1;
            //
            // lblNgayNhap
            //
            this.lblNgayNhap.AutoSize = true;
            this.lblNgayNhap.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNgayNhap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNgayNhap.Location = new System.Drawing.Point(318, 48);
            this.lblNgayNhap.Name = "lblNgayNhap";
            this.lblNgayNhap.Size = new System.Drawing.Size(76, 17);
            this.lblNgayNhap.TabIndex = 8;
            this.lblNgayNhap.Text = "Ngày nhập";
            //
            // txtNhaCungCap
            //
            this.txtNhaCungCap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNhaCungCap.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtNhaCungCap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNhaCungCap.Location = new System.Drawing.Point(0, 72);
            this.txtNhaCungCap.MaxLength = 100;
            this.txtNhaCungCap.Name = "txtNhaCungCap";
            this.txtNhaCungCap.Size = new System.Drawing.Size(306, 26);
            this.txtNhaCungCap.TabIndex = 0;
            //
            // lblNhaCungCap
            //
            this.lblNhaCungCap.AutoSize = true;
            this.lblNhaCungCap.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhaCungCap.Location = new System.Drawing.Point(-2, 48);
            this.lblNhaCungCap.Name = "lblNhaCungCap";
            this.lblNhaCungCap.Size = new System.Drawing.Size(105, 17);
            this.lblNhaCungCap.TabIndex = 7;
            this.lblNhaCungCap.Text = "Nhà cung cấp *";
            //
            // lblLapPhieu
            //
            this.lblLapPhieu.AutoSize = true;
            this.lblLapPhieu.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblLapPhieu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblLapPhieu.Location = new System.Drawing.Point(-2, 10);
            this.lblLapPhieu.Name = "lblLapPhieu";
            this.lblLapPhieu.Size = new System.Drawing.Size(140, 21);
            this.lblLapPhieu.TabIndex = 13;
            this.lblLapPhieu.Text = "Lập phiếu nhập kho";
            //
            // pnlLichSu
            //
            this.pnlLichSu.BackColor = System.Drawing.Color.White;
            this.pnlLichSu.Controls.Add(this.dgvChiTietPhieu);
            this.pnlLichSu.Controls.Add(this.lblChiTietPhieu);
            this.pnlLichSu.Controls.Add(this.dgvPhieuNhap);
            this.pnlLichSu.Controls.Add(this.pnlLichSuTren);
            this.pnlLichSu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLichSu.Location = new System.Drawing.Point(539, 0);
            this.pnlLichSu.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlLichSu.Name = "pnlLichSu";
            this.pnlLichSu.Padding = new System.Windows.Forms.Padding(16, 8, 16, 12);
            this.pnlLichSu.Size = new System.Drawing.Size(483, 661);
            this.pnlLichSu.TabIndex = 1;
            //
            // dgvChiTietPhieu
            //
            this.dgvChiTietPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTietPhieu.Location = new System.Drawing.Point(16, 438);
            this.dgvChiTietPhieu.Name = "dgvChiTietPhieu";
            this.dgvChiTietPhieu.Size = new System.Drawing.Size(451, 211);
            this.dgvChiTietPhieu.TabIndex = 3;
            //
            // lblChiTietPhieu
            //
            this.lblChiTietPhieu.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChiTietPhieu.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblChiTietPhieu.Location = new System.Drawing.Point(16, 406);
            this.lblChiTietPhieu.Name = "lblChiTietPhieu";
            this.lblChiTietPhieu.Size = new System.Drawing.Size(451, 32);
            this.lblChiTietPhieu.TabIndex = 2;
            this.lblChiTietPhieu.Text = "Chi tiết phiếu";
            this.lblChiTietPhieu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dgvPhieuNhap
            //
            this.dgvPhieuNhap.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvPhieuNhap.Location = new System.Drawing.Point(16, 106);
            this.dgvPhieuNhap.Name = "dgvPhieuNhap";
            this.dgvPhieuNhap.Size = new System.Drawing.Size(451, 300);
            this.dgvPhieuNhap.TabIndex = 1;
            this.dgvPhieuNhap.SelectionChanged += new System.EventHandler(this.dgvPhieuNhap_SelectionChanged);
            //
            // pnlLichSuTren
            //
            this.pnlLichSuTren.Controls.Add(this.lblTongLichSu);
            this.pnlLichSuTren.Controls.Add(this.btnXem);
            this.pnlLichSuTren.Controls.Add(this.dtpDen);
            this.pnlLichSuTren.Controls.Add(this.dtpTu);
            this.pnlLichSuTren.Controls.Add(this.lblLichSu);
            this.pnlLichSuTren.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLichSuTren.Location = new System.Drawing.Point(16, 8);
            this.pnlLichSuTren.Name = "pnlLichSuTren";
            this.pnlLichSuTren.Size = new System.Drawing.Size(451, 98);
            this.pnlLichSuTren.TabIndex = 0;
            //
            // lblTongLichSu
            //
            this.lblTongLichSu.AutoSize = true;
            this.lblTongLichSu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTongLichSu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.lblTongLichSu.Location = new System.Drawing.Point(0, 76);
            this.lblTongLichSu.Name = "lblTongLichSu";
            this.lblTongLichSu.Size = new System.Drawing.Size(48, 17);
            this.lblTongLichSu.TabIndex = 4;
            this.lblTongLichSu.Text = "0 phiếu";
            //
            // btnXem
            //
            this.btnXem.Icon = "\uE721";
            this.btnXem.Location = new System.Drawing.Point(276, 38);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(90, 32);
            this.btnXem.TabIndex = 3;
            this.btnXem.Text = "Xem";
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            //
            // dtpDen
            //
            this.dtpDen.CustomFormat = "dd/MM/yyyy";
            this.dtpDen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDen.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDen.Location = new System.Drawing.Point(138, 42);
            this.dtpDen.Name = "dtpDen";
            this.dtpDen.Size = new System.Drawing.Size(130, 25);
            this.dtpDen.TabIndex = 2;
            //
            // dtpTu
            //
            this.dtpTu.CustomFormat = "dd/MM/yyyy";
            this.dtpTu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTu.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTu.Location = new System.Drawing.Point(0, 42);
            this.dtpTu.Name = "dtpTu";
            this.dtpTu.Size = new System.Drawing.Size(130, 25);
            this.dtpTu.TabIndex = 1;
            //
            // lblLichSu
            //
            this.lblLichSu.AutoSize = true;
            this.lblLichSu.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblLichSu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblLichSu.Location = new System.Drawing.Point(-2, 8);
            this.lblLichSu.Name = "lblLichSu";
            this.lblLichSu.Size = new System.Drawing.Size(139, 21);
            this.lblLichSu.TabIndex = 0;
            this.lblLichSu.Text = "Lịch sử nhập kho";
            //
            // NhapKhoForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1054, 693);
            this.Controls.Add(this.tlpChinh);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "NhapKhoForm";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Nhập kho";
            this.Load += new System.EventHandler(this.NhapKhoForm_Load);
            this.tlpChinh.ResumeLayout(false);
            this.pnlLapPhieu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDongPhieu)).EndInit();
            this.pnlPhieuDuoi.ResumeLayout(false);
            this.pnlPhieuTren.ResumeLayout(false);
            this.pnlPhieuTren.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            this.pnlLichSu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietPhieu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuNhap)).EndInit();
            this.pnlLichSuTren.ResumeLayout(false);
            this.pnlLichSuTren.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpChinh;
        private System.Windows.Forms.Panel pnlLapPhieu;
        private System.Windows.Forms.Panel pnlPhieuTren;
        private System.Windows.Forms.Label lblLapPhieu;
        private System.Windows.Forms.Label lblNhaCungCap;
        private System.Windows.Forms.TextBox txtNhaCungCap;
        private System.Windows.Forms.Label lblNgayNhap;
        private System.Windows.Forms.DateTimePicker dtpNgayNhap;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblNguyenLieu;
        private System.Windows.Forms.ComboBox cboNguyenLieu;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.NumericUpDown numDonGia;
        private QuanLyCaPhe.GUI.Controls.NutBam btnThemDong;
        private System.Windows.Forms.DataGridView dgvDongPhieu;
        private System.Windows.Forms.Panel pnlPhieuDuoi;
        private System.Windows.Forms.Label lblTongPhieu;
        private QuanLyCaPhe.GUI.Controls.NutBam btnXoaDong;
        private QuanLyCaPhe.GUI.Controls.NutBam btnHuyPhieu;
        private QuanLyCaPhe.GUI.Controls.NutBam btnLuuPhieu;
        private System.Windows.Forms.Panel pnlLichSu;
        private System.Windows.Forms.Panel pnlLichSuTren;
        private System.Windows.Forms.Label lblLichSu;
        private System.Windows.Forms.DateTimePicker dtpTu;
        private System.Windows.Forms.DateTimePicker dtpDen;
        private QuanLyCaPhe.GUI.Controls.NutBam btnXem;
        private System.Windows.Forms.Label lblTongLichSu;
        private System.Windows.Forms.DataGridView dgvPhieuNhap;
        private System.Windows.Forms.Label lblChiTietPhieu;
        private System.Windows.Forms.DataGridView dgvChiTietPhieu;
    }
}
