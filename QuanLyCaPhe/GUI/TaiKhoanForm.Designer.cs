namespace QuanLyCaPhe.GUI
{
    partial class TaiKhoanForm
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
            this.lblGhiChuQuyen = new System.Windows.Forms.Label();
            this.btnDatLaiMatKhau = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.chkHoatDong = new System.Windows.Forms.CheckBox();
            this.btnLamMoi = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnXoa = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnSua = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnThem = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.cboVaiTro = new System.Windows.Forms.ComboBox();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.pnlTrai = new System.Windows.Forms.Panel();
            this.dgvTaiKhoan = new System.Windows.Forms.DataGridView();
            this.pnlCongCu = new System.Windows.Forms.Panel();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.pnlPhai.SuspendLayout();
            this.pnlTrai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).BeginInit();
            this.pnlCongCu.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlPhai
            //
            this.pnlPhai.AutoScroll = true;
            this.pnlPhai.BackColor = System.Drawing.Color.White;
            this.pnlPhai.Controls.Add(this.lblGhiChuQuyen);
            this.pnlPhai.Controls.Add(this.btnDatLaiMatKhau);
            this.pnlPhai.Controls.Add(this.chkHoatDong);
            this.pnlPhai.Controls.Add(this.btnLamMoi);
            this.pnlPhai.Controls.Add(this.btnXoa);
            this.pnlPhai.Controls.Add(this.btnSua);
            this.pnlPhai.Controls.Add(this.btnThem);
            this.pnlPhai.Controls.Add(this.cboNhanVien);
            this.pnlPhai.Controls.Add(this.lblNhanVien);
            this.pnlPhai.Controls.Add(this.cboVaiTro);
            this.pnlPhai.Controls.Add(this.lblVaiTro);
            this.pnlPhai.Controls.Add(this.txtMatKhau);
            this.pnlPhai.Controls.Add(this.lblMatKhau);
            this.pnlPhai.Controls.Add(this.txtTenDangNhap);
            this.pnlPhai.Controls.Add(this.lblTenDangNhap);
            this.pnlPhai.Controls.Add(this.lblThongTin);
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlPhai.Location = new System.Drawing.Point(678, 16);
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.Size = new System.Drawing.Size(360, 661);
            this.pnlPhai.TabIndex = 1;
            //
            // lblGhiChuQuyen
            //
            this.lblGhiChuQuyen.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGhiChuQuyen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblGhiChuQuyen.Location = new System.Drawing.Point(18, 516);
            this.lblGhiChuQuyen.Name = "lblGhiChuQuyen";
            this.lblGhiChuQuyen.Size = new System.Drawing.Size(322, 110);
            this.lblGhiChuQuyen.TabIndex = 15;
            this.lblGhiChuQuyen.Text = "Phân quyền:\r\n• Quản trị viên: dùng toàn bộ chức năng.\r\n• Nhân viên: Tổng quan, Bán hàng, Hóa đơn, Khách hàng.\r\nMật khẩu được băm PBKDF2-SHA256 có muối trước khi lưu.";
            //
            // btnDatLaiMatKhau
            //
            this.btnDatLaiMatKhau.Icon = "\uE72E";
            this.btnDatLaiMatKhau.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnDatLaiMatKhau.Location = new System.Drawing.Point(20, 458);
            this.btnDatLaiMatKhau.Name = "btnDatLaiMatKhau";
            this.btnDatLaiMatKhau.Size = new System.Drawing.Size(320, 40);
            this.btnDatLaiMatKhau.TabIndex = 9;
            this.btnDatLaiMatKhau.Text = "Đặt lại mật khẩu";
            this.btnDatLaiMatKhau.Click += new System.EventHandler(this.btnDatLaiMatKhau_Click);
            //
            // chkHoatDong
            //
            this.chkHoatDong.AutoSize = true;
            this.chkHoatDong.Checked = true;
            this.chkHoatDong.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHoatDong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkHoatDong.Location = new System.Drawing.Point(20, 318);
            this.chkHoatDong.Name = "chkHoatDong";
            this.chkHoatDong.Size = new System.Drawing.Size(157, 23);
            this.chkHoatDong.TabIndex = 4;
            this.chkHoatDong.Text = "Tài khoản hoạt động";
            this.chkHoatDong.UseVisualStyleBackColor = true;
            //
            // btnLamMoi
            //
            this.btnLamMoi.Icon = "\uE72C";
            this.btnLamMoi.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnLamMoi.Location = new System.Drawing.Point(184, 410);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(156, 40);
            this.btnLamMoi.TabIndex = 8;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // btnXoa
            //
            this.btnXoa.Icon = "\uE74D";
            this.btnXoa.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Nguy;
            this.btnXoa.Location = new System.Drawing.Point(20, 410);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(156, 40);
            this.btnXoa.TabIndex = 7;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnSua
            //
            this.btnSua.Icon = "\uE70F";
            this.btnSua.Location = new System.Drawing.Point(184, 362);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(156, 40);
            this.btnSua.TabIndex = 6;
            this.btnSua.Text = "Cập nhật";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            //
            // btnThem
            //
            this.btnThem.Icon = "\uE710";
            this.btnThem.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.ThanhCong;
            this.btnThem.Location = new System.Drawing.Point(20, 362);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(156, 40);
            this.btnThem.TabIndex = 5;
            this.btnThem.Text = "Tạo tài khoản";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // cboNhanVien
            //
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(20, 276);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(320, 27);
            this.cboNhanVien.TabIndex = 3;
            //
            // lblNhanVien
            //
            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNhanVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblNhanVien.Location = new System.Drawing.Point(18, 252);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(132, 17);
            this.lblNhanVien.TabIndex = 13;
            this.lblNhanVien.Text = "Nhân viên sử dụng";
            //
            // cboVaiTro
            //
            this.cboVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVaiTro.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboVaiTro.FormattingEnabled = true;
            this.cboVaiTro.Items.AddRange(new object[] {
            "Quản trị viên (Admin)",
            "Nhân viên"});
            this.cboVaiTro.Location = new System.Drawing.Point(20, 212);
            this.cboVaiTro.Name = "cboVaiTro";
            this.cboVaiTro.Size = new System.Drawing.Size(320, 27);
            this.cboVaiTro.TabIndex = 2;
            //
            // lblVaiTro
            //
            this.lblVaiTro.AutoSize = true;
            this.lblVaiTro.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblVaiTro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblVaiTro.Location = new System.Drawing.Point(18, 188);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Size = new System.Drawing.Size(51, 17);
            this.lblVaiTro.TabIndex = 12;
            this.lblVaiTro.Text = "Vai trò";
            //
            // txtMatKhau
            //
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMatKhau.Location = new System.Drawing.Point(20, 148);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.PlaceholderText = "Chỉ nhập khi tạo tài khoản mới";
            this.txtMatKhau.Size = new System.Drawing.Size(320, 26);
            this.txtMatKhau.TabIndex = 1;
            this.txtMatKhau.UseSystemPasswordChar = true;
            //
            // lblMatKhau
            //
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblMatKhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblMatKhau.Location = new System.Drawing.Point(18, 124);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new System.Drawing.Size(64, 17);
            this.lblMatKhau.TabIndex = 11;
            this.lblMatKhau.Text = "Mật khẩu";
            //
            // txtTenDangNhap
            //
            this.txtTenDangNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTenDangNhap.Location = new System.Drawing.Point(20, 84);
            this.txtTenDangNhap.MaxLength = 50;
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new System.Drawing.Size(320, 26);
            this.txtTenDangNhap.TabIndex = 0;
            //
            // lblTenDangNhap
            //
            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblTenDangNhap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblTenDangNhap.Location = new System.Drawing.Point(18, 60);
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.Size = new System.Drawing.Size(110, 17);
            this.lblTenDangNhap.TabIndex = 10;
            this.lblTenDangNhap.Text = "Tên đăng nhập *";
            //
            // lblThongTin
            //
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblThongTin.Location = new System.Drawing.Point(16, 18);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(158, 21);
            this.lblThongTin.TabIndex = 14;
            this.lblThongTin.Text = "Thông tin tài khoản";
            //
            // pnlTrai
            //
            this.pnlTrai.Controls.Add(this.dgvTaiKhoan);
            this.pnlTrai.Controls.Add(this.pnlCongCu);
            this.pnlTrai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrai.Location = new System.Drawing.Point(16, 16);
            this.pnlTrai.Name = "pnlTrai";
            this.pnlTrai.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlTrai.Size = new System.Drawing.Size(662, 661);
            this.pnlTrai.TabIndex = 0;
            //
            // dgvTaiKhoan
            //
            this.dgvTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTaiKhoan.Location = new System.Drawing.Point(0, 44);
            this.dgvTaiKhoan.Name = "dgvTaiKhoan";
            this.dgvTaiKhoan.Size = new System.Drawing.Size(646, 617);
            this.dgvTaiKhoan.TabIndex = 1;
            this.dgvTaiKhoan.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvTaiKhoan_CellFormatting);
            this.dgvTaiKhoan.SelectionChanged += new System.EventHandler(this.dgvTaiKhoan_SelectionChanged);
            //
            // pnlCongCu
            //
            this.pnlCongCu.Controls.Add(this.lblTongSo);
            this.pnlCongCu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCongCu.Location = new System.Drawing.Point(0, 0);
            this.pnlCongCu.Name = "pnlCongCu";
            this.pnlCongCu.Size = new System.Drawing.Size(646, 44);
            this.pnlCongCu.TabIndex = 0;
            //
            // lblTongSo
            //
            this.lblTongSo.AutoSize = true;
            this.lblTongSo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTongSo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblTongSo.Location = new System.Drawing.Point(0, 10);
            this.lblTongSo.Name = "lblTongSo";
            this.lblTongSo.Size = new System.Drawing.Size(112, 19);
            this.lblTongSo.TabIndex = 0;
            this.lblTongSo.Text = "Tổng: 0 tài khoản";
            //
            // TaiKhoanForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1054, 693);
            this.Controls.Add(this.pnlTrai);
            this.Controls.Add(this.pnlPhai);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "TaiKhoanForm";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Tài khoản";
            this.Load += new System.EventHandler(this.TaiKhoanForm_Load);
            this.pnlPhai.ResumeLayout(false);
            this.pnlPhai.PerformLayout();
            this.pnlTrai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).EndInit();
            this.pnlCongCu.ResumeLayout(false);
            this.pnlCongCu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.ComboBox cboVaiTro;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.CheckBox chkHoatDong;
        private QuanLyCaPhe.GUI.Controls.NutBam btnThem;
        private QuanLyCaPhe.GUI.Controls.NutBam btnSua;
        private QuanLyCaPhe.GUI.Controls.NutBam btnXoa;
        private QuanLyCaPhe.GUI.Controls.NutBam btnLamMoi;
        private QuanLyCaPhe.GUI.Controls.NutBam btnDatLaiMatKhau;
        private System.Windows.Forms.Label lblGhiChuQuyen;
        private System.Windows.Forms.Panel pnlTrai;
        private System.Windows.Forms.Panel pnlCongCu;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.DataGridView dgvTaiKhoan;
    }
}
