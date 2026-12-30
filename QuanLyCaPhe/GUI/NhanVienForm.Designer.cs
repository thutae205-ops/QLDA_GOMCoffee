namespace QuanLyCaPhe.GUI
{
    partial class NhanVienForm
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
            this.pnlPhai = new System.Windows.Forms.Panel();
            this.chkDangLam = new System.Windows.Forms.CheckBox();
            this.btnLamMoi = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnXoa = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnSua = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnThem = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.dtpNgayVaoLam = new System.Windows.Forms.DateTimePicker();
            this.lblNgayVaoLam = new System.Windows.Forms.Label();
            this.numLuong = new System.Windows.Forms.NumericUpDown();
            this.lblLuong = new System.Windows.Forms.Label();
            this.cboChucVu = new System.Windows.Forms.ComboBox();
            this.lblChucVu = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtSdt = new System.Windows.Forms.TextBox();
            this.lblSdt = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.cboGioiTinh = new System.Windows.Forms.ComboBox();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.pnlTrai = new System.Windows.Forms.Panel();
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            this.pnlCongCu = new System.Windows.Forms.Panel();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.txtTimKiem = new QuanLyCaPhe.GUI.Controls.OTimKiem();
            this.pnlPhai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLuong)).BeginInit();
            this.pnlTrai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            this.pnlCongCu.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlPhai
            //
            this.pnlPhai.AutoScroll = true;
            this.pnlPhai.BackColor = System.Drawing.Color.White;
            this.pnlPhai.Controls.Add(this.chkDangLam);
            this.pnlPhai.Controls.Add(this.btnLamMoi);
            this.pnlPhai.Controls.Add(this.btnXoa);
            this.pnlPhai.Controls.Add(this.btnSua);
            this.pnlPhai.Controls.Add(this.btnThem);
            this.pnlPhai.Controls.Add(this.dtpNgayVaoLam);
            this.pnlPhai.Controls.Add(this.lblNgayVaoLam);
            this.pnlPhai.Controls.Add(this.numLuong);
            this.pnlPhai.Controls.Add(this.lblLuong);
            this.pnlPhai.Controls.Add(this.cboChucVu);
            this.pnlPhai.Controls.Add(this.lblChucVu);
            this.pnlPhai.Controls.Add(this.txtDiaChi);
            this.pnlPhai.Controls.Add(this.lblDiaChi);
            this.pnlPhai.Controls.Add(this.txtEmail);
            this.pnlPhai.Controls.Add(this.lblEmail);
            this.pnlPhai.Controls.Add(this.txtSdt);
            this.pnlPhai.Controls.Add(this.lblSdt);
            this.pnlPhai.Controls.Add(this.dtpNgaySinh);
            this.pnlPhai.Controls.Add(this.lblNgaySinh);
            this.pnlPhai.Controls.Add(this.cboGioiTinh);
            this.pnlPhai.Controls.Add(this.lblGioiTinh);
            this.pnlPhai.Controls.Add(this.txtTen);
            this.pnlPhai.Controls.Add(this.lblTen);
            this.pnlPhai.Controls.Add(this.lblThongTin);
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlPhai.Location = new System.Drawing.Point(678, 16);
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.Size = new System.Drawing.Size(360, 661);
            this.pnlPhai.TabIndex = 1;
            //
            // chkDangLam
            //
            this.chkDangLam.AutoSize = true;
            this.chkDangLam.Checked = true;
            this.chkDangLam.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDangLam.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkDangLam.Location = new System.Drawing.Point(184, 424);
            this.chkDangLam.Name = "chkDangLam";
            this.chkDangLam.Size = new System.Drawing.Size(115, 23);
            this.chkDangLam.TabIndex = 9;
            this.chkDangLam.Text = "Đang làm việc";
            this.chkDangLam.UseVisualStyleBackColor = true;
            //
            // btnLamMoi
            //
            this.btnLamMoi.Icon = "\uE72C";
            this.btnLamMoi.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnLamMoi.Location = new System.Drawing.Point(184, 518);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(156, 40);
            this.btnLamMoi.TabIndex = 13;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // btnXoa
            //
            this.btnXoa.Icon = "\uE74D";
            this.btnXoa.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Nguy;
            this.btnXoa.Location = new System.Drawing.Point(20, 518);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(156, 40);
            this.btnXoa.TabIndex = 12;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnSua
            //
            this.btnSua.Icon = "\uE70F";
            this.btnSua.Location = new System.Drawing.Point(184, 470);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(156, 40);
            this.btnSua.TabIndex = 11;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            //
            // btnThem
            //
            this.btnThem.Icon = "\uE710";
            this.btnThem.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.ThanhCong;
            this.btnThem.Location = new System.Drawing.Point(20, 470);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(156, 40);
            this.btnThem.TabIndex = 10;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // dtpNgayVaoLam
            //
            this.dtpNgayVaoLam.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayVaoLam.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpNgayVaoLam.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayVaoLam.Location = new System.Drawing.Point(20, 422);
            this.dtpNgayVaoLam.Name = "dtpNgayVaoLam";
            this.dtpNgayVaoLam.Size = new System.Drawing.Size(150, 26);
            this.dtpNgayVaoLam.TabIndex = 8;
            //
            // lblNgayVaoLam
            //
            this.lblNgayVaoLam.AutoSize = true;
            this.lblNgayVaoLam.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNgayVaoLam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblNgayVaoLam.Location = new System.Drawing.Point(18, 398);
            this.lblNgayVaoLam.Name = "lblNgayVaoLam";
            this.lblNgayVaoLam.Size = new System.Drawing.Size(94, 17);
            this.lblNgayVaoLam.TabIndex = 20;
            this.lblNgayVaoLam.Text = "Ngày vào làm";
            //
            // numLuong
            //
            this.numLuong.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numLuong.Increment = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numLuong.Location = new System.Drawing.Point(184, 360);
            this.numLuong.Maximum = new decimal(new int[] {
            200000000,
            0,
            0,
            0});
            this.numLuong.Name = "numLuong";
            this.numLuong.Size = new System.Drawing.Size(156, 26);
            this.numLuong.TabIndex = 7;
            this.numLuong.ThousandsSeparator = true;
            //
            // lblLuong
            //
            this.lblLuong.AutoSize = true;
            this.lblLuong.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblLuong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblLuong.Location = new System.Drawing.Point(182, 336);
            this.lblLuong.Name = "lblLuong";
            this.lblLuong.Size = new System.Drawing.Size(121, 17);
            this.lblLuong.TabIndex = 19;
            this.lblLuong.Text = "Lương (VNĐ/tháng)";
            //
            // cboChucVu
            //
            this.cboChucVu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChucVu.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboChucVu.FormattingEnabled = true;
            this.cboChucVu.Location = new System.Drawing.Point(20, 360);
            this.cboChucVu.Name = "cboChucVu";
            this.cboChucVu.Size = new System.Drawing.Size(150, 27);
            this.cboChucVu.TabIndex = 6;
            //
            // lblChucVu
            //
            this.lblChucVu.AutoSize = true;
            this.lblChucVu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblChucVu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblChucVu.Location = new System.Drawing.Point(18, 336);
            this.lblChucVu.Name = "lblChucVu";
            this.lblChucVu.Size = new System.Drawing.Size(67, 17);
            this.lblChucVu.TabIndex = 18;
            this.lblChucVu.Text = "Chức vụ *";
            //
            // txtDiaChi
            //
            this.txtDiaChi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiaChi.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtDiaChi.Location = new System.Drawing.Point(20, 298);
            this.txtDiaChi.MaxLength = 200;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(320, 26);
            this.txtDiaChi.TabIndex = 5;
            //
            // lblDiaChi
            //
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblDiaChi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblDiaChi.Location = new System.Drawing.Point(18, 274);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(52, 17);
            this.lblDiaChi.TabIndex = 17;
            this.lblDiaChi.Text = "Địa chỉ";
            //
            // txtEmail
            //
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtEmail.Location = new System.Drawing.Point(20, 236);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(320, 26);
            this.txtEmail.TabIndex = 4;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblEmail.Location = new System.Drawing.Point(18, 212);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(42, 17);
            this.lblEmail.TabIndex = 16;
            this.lblEmail.Text = "Email";
            //
            // txtSdt
            //
            this.txtSdt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSdt.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSdt.Location = new System.Drawing.Point(20, 174);
            this.txtSdt.MaxLength = 11;
            this.txtSdt.Name = "txtSdt";
            this.txtSdt.Size = new System.Drawing.Size(320, 26);
            this.txtSdt.TabIndex = 3;
            //
            // lblSdt
            //
            this.lblSdt.AutoSize = true;
            this.lblSdt.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblSdt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblSdt.Location = new System.Drawing.Point(18, 150);
            this.lblSdt.Name = "lblSdt";
            this.lblSdt.Size = new System.Drawing.Size(105, 17);
            this.lblSdt.TabIndex = 15;
            this.lblSdt.Text = "Số điện thoại *";
            //
            // dtpNgaySinh
            //
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(184, 112);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.ShowCheckBox = true;
            this.dtpNgaySinh.Size = new System.Drawing.Size(156, 26);
            this.dtpNgaySinh.TabIndex = 2;
            //
            // lblNgaySinh
            //
            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNgaySinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblNgaySinh.Location = new System.Drawing.Point(182, 88);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Size = new System.Drawing.Size(69, 17);
            this.lblNgaySinh.TabIndex = 14;
            this.lblNgaySinh.Text = "Ngày sinh";
            //
            // cboGioiTinh
            //
            this.cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGioiTinh.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboGioiTinh.FormattingEnabled = true;
            this.cboGioiTinh.Location = new System.Drawing.Point(20, 112);
            this.cboGioiTinh.Name = "cboGioiTinh";
            this.cboGioiTinh.Size = new System.Drawing.Size(150, 27);
            this.cboGioiTinh.TabIndex = 1;
            //
            // lblGioiTinh
            //
            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblGioiTinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblGioiTinh.Location = new System.Drawing.Point(18, 88);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(60, 17);
            this.lblGioiTinh.TabIndex = 21;
            this.lblGioiTinh.Text = "Giới tính";
            //
            // txtTen
            //
            this.txtTen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTen.Location = new System.Drawing.Point(20, 52);
            this.txtTen.MaxLength = 100;
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(320, 26);
            this.txtTen.TabIndex = 0;
            //
            // lblTen
            //
            this.lblTen.AutoSize = true;
            this.lblTen.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblTen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblTen.Location = new System.Drawing.Point(18, 28);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(61, 17);
            this.lblTen.TabIndex = 22;
            this.lblTen.Text = "Họ tên *";
            //
            // lblThongTin
            //
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblThongTin.Location = new System.Drawing.Point(16, 4);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(155, 20);
            this.lblThongTin.TabIndex = 23;
            this.lblThongTin.Text = "Thông tin nhân viên";
            //
            // pnlTrai
            //
            this.pnlTrai.Controls.Add(this.dgvNhanVien);
            this.pnlTrai.Controls.Add(this.pnlCongCu);
            this.pnlTrai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrai.Location = new System.Drawing.Point(16, 16);
            this.pnlTrai.Name = "pnlTrai";
            this.pnlTrai.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlTrai.Size = new System.Drawing.Size(662, 661);
            this.pnlTrai.TabIndex = 0;
            //
            // dgvNhanVien
            //
            this.dgvNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNhanVien.Location = new System.Drawing.Point(0, 84);
            this.dgvNhanVien.Name = "dgvNhanVien";
            this.dgvNhanVien.Size = new System.Drawing.Size(646, 577);
            this.dgvNhanVien.TabIndex = 1;
            this.dgvNhanVien.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvNhanVien_CellFormatting);
            this.dgvNhanVien.SelectionChanged += new System.EventHandler(this.dgvNhanVien_SelectionChanged);
            //
            // pnlCongCu
            //
            this.pnlCongCu.Controls.Add(this.lblTongSo);
            this.pnlCongCu.Controls.Add(this.cboLocTrangThai);
            this.pnlCongCu.Controls.Add(this.txtTimKiem);
            this.pnlCongCu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCongCu.Location = new System.Drawing.Point(0, 0);
            this.pnlCongCu.Name = "pnlCongCu";
            this.pnlCongCu.Size = new System.Drawing.Size(646, 84);
            this.pnlCongCu.TabIndex = 0;
            //
            // lblTongSo
            //
            this.lblTongSo.AutoSize = true;
            this.lblTongSo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTongSo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblTongSo.Location = new System.Drawing.Point(0, 52);
            this.lblTongSo.Name = "lblTongSo";
            this.lblTongSo.Size = new System.Drawing.Size(111, 19);
            this.lblTongSo.TabIndex = 2;
            this.lblTongSo.Text = "Tổng: 0 nhân viên";
            //
            // cboLocTrangThai
            //
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboLocTrangThai.FormattingEnabled = true;
            this.cboLocTrangThai.Items.AddRange(new object[] {
            "Tất cả",
            "Đang làm",
            "Đã nghỉ"});
            this.cboLocTrangThai.Location = new System.Drawing.Point(330, 5);
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Size = new System.Drawing.Size(150, 27);
            this.cboLocTrangThai.TabIndex = 1;
            this.cboLocTrangThai.SelectedIndexChanged += new System.EventHandler(this.BoLoc_Changed);
            //
            // txtTimKiem
            //
            this.txtTimKiem.GoiY = "Tìm theo tên, SĐT, chức vụ...";
            this.txtTimKiem.Location = new System.Drawing.Point(0, 0);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(318, 38);
            this.txtTimKiem.TabIndex = 0;
            this.txtTimKiem.TimKiem += new System.EventHandler(this.BoLoc_Changed);
            //
            // NhanVienForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1054, 693);
            this.Controls.Add(this.pnlTrai);
            this.Controls.Add(this.pnlPhai);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "NhanVienForm";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Nhân viên";
            this.Load += new System.EventHandler(this.NhanVienForm_Load);
            this.pnlPhai.ResumeLayout(false);
            this.pnlPhai.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLuong)).EndInit();
            this.pnlTrai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            this.pnlCongCu.ResumeLayout(false);
            this.pnlCongCu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblSdt;
        private System.Windows.Forms.TextBox txtSdt;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblChucVu;
        private System.Windows.Forms.ComboBox cboChucVu;
        private System.Windows.Forms.Label lblLuong;
        private System.Windows.Forms.NumericUpDown numLuong;
        private System.Windows.Forms.Label lblNgayVaoLam;
        private System.Windows.Forms.DateTimePicker dtpNgayVaoLam;
        private System.Windows.Forms.CheckBox chkDangLam;
        private QuanLyCaPhe.GUI.Controls.NutBam btnThem;
        private QuanLyCaPhe.GUI.Controls.NutBam btnSua;
        private QuanLyCaPhe.GUI.Controls.NutBam btnXoa;
        private QuanLyCaPhe.GUI.Controls.NutBam btnLamMoi;
        private System.Windows.Forms.Panel pnlTrai;
        private System.Windows.Forms.Panel pnlCongCu;
        private QuanLyCaPhe.GUI.Controls.OTimKiem txtTimKiem;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.DataGridView dgvNhanVien;
    }
}
