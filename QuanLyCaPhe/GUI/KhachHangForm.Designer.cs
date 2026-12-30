namespace QuanLyCaPhe.GUI
{
    partial class KhachHangForm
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
            this.dgvLichSu = new System.Windows.Forms.DataGridView();
            this.lblLichSu = new System.Windows.Forms.Label();
            this.pnlNhap = new System.Windows.Forms.Panel();
            this.btnLamMoi = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnXoa = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnSua = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnThem = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtSdt = new System.Windows.Forms.TextBox();
            this.lblSdt = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.pnlTrai = new System.Windows.Forms.Panel();
            this.dgvKhachHang = new System.Windows.Forms.DataGridView();
            this.pnlCongCu = new System.Windows.Forms.Panel();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.txtTimKiem = new QuanLyCaPhe.GUI.Controls.OTimKiem();
            this.pnlPhai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).BeginInit();
            this.pnlNhap.SuspendLayout();
            this.pnlTrai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhachHang)).BeginInit();
            this.pnlCongCu.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlPhai
            //
            this.pnlPhai.AutoScroll = true;
            this.pnlPhai.BackColor = System.Drawing.Color.White;
            this.pnlPhai.Controls.Add(this.dgvLichSu);
            this.pnlPhai.Controls.Add(this.lblLichSu);
            this.pnlPhai.Controls.Add(this.pnlNhap);
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlPhai.Location = new System.Drawing.Point(678, 16);
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlPhai.Size = new System.Drawing.Size(360, 661);
            this.pnlPhai.TabIndex = 1;
            //
            // dgvLichSu
            //
            this.dgvLichSu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLichSu.Location = new System.Drawing.Point(0, 412);
            this.dgvLichSu.Name = "dgvLichSu";
            this.dgvLichSu.Size = new System.Drawing.Size(360, 237);
            this.dgvLichSu.TabIndex = 2;
            //
            // lblLichSu
            //
            this.lblLichSu.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLichSu.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblLichSu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblLichSu.Location = new System.Drawing.Point(0, 380);
            this.lblLichSu.Name = "lblLichSu";
            this.lblLichSu.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblLichSu.Size = new System.Drawing.Size(360, 32);
            this.lblLichSu.TabIndex = 1;
            this.lblLichSu.Text = "Lịch sử mua hàng";
            this.lblLichSu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlNhap
            //
            this.pnlNhap.Controls.Add(this.btnLamMoi);
            this.pnlNhap.Controls.Add(this.btnXoa);
            this.pnlNhap.Controls.Add(this.btnSua);
            this.pnlNhap.Controls.Add(this.btnThem);
            this.pnlNhap.Controls.Add(this.txtGhiChu);
            this.pnlNhap.Controls.Add(this.lblGhiChu);
            this.pnlNhap.Controls.Add(this.txtEmail);
            this.pnlNhap.Controls.Add(this.lblEmail);
            this.pnlNhap.Controls.Add(this.txtSdt);
            this.pnlNhap.Controls.Add(this.lblSdt);
            this.pnlNhap.Controls.Add(this.txtTen);
            this.pnlNhap.Controls.Add(this.lblTen);
            this.pnlNhap.Controls.Add(this.lblThongTin);
            this.pnlNhap.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNhap.Location = new System.Drawing.Point(0, 0);
            this.pnlNhap.Name = "pnlNhap";
            this.pnlNhap.Size = new System.Drawing.Size(360, 380);
            this.pnlNhap.TabIndex = 0;
            //
            // btnLamMoi
            //
            this.btnLamMoi.Icon = "\uE72C";
            this.btnLamMoi.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnLamMoi.Location = new System.Drawing.Point(184, 332);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(156, 40);
            this.btnLamMoi.TabIndex = 7;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // btnXoa
            //
            this.btnXoa.Icon = "\uE74D";
            this.btnXoa.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Nguy;
            this.btnXoa.Location = new System.Drawing.Point(20, 332);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(156, 40);
            this.btnXoa.TabIndex = 6;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnSua
            //
            this.btnSua.Icon = "\uE70F";
            this.btnSua.Location = new System.Drawing.Point(184, 286);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(156, 40);
            this.btnSua.TabIndex = 5;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            //
            // btnThem
            //
            this.btnThem.Icon = "\uE710";
            this.btnThem.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.ThanhCong;
            this.btnThem.Location = new System.Drawing.Point(20, 286);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(156, 40);
            this.btnThem.TabIndex = 4;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // txtGhiChu
            //
            this.txtGhiChu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtGhiChu.Location = new System.Drawing.Point(20, 240);
            this.txtGhiChu.MaxLength = 200;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(320, 26);
            this.txtGhiChu.TabIndex = 3;
            //
            // lblGhiChu
            //
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblGhiChu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblGhiChu.Location = new System.Drawing.Point(18, 216);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(56, 17);
            this.lblGhiChu.TabIndex = 11;
            this.lblGhiChu.Text = "Ghi chú";
            //
            // txtEmail
            //
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtEmail.Location = new System.Drawing.Point(20, 182);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(320, 26);
            this.txtEmail.TabIndex = 2;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblEmail.Location = new System.Drawing.Point(18, 158);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(42, 17);
            this.lblEmail.TabIndex = 10;
            this.lblEmail.Text = "Email";
            //
            // txtSdt
            //
            this.txtSdt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSdt.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSdt.Location = new System.Drawing.Point(20, 124);
            this.txtSdt.MaxLength = 11;
            this.txtSdt.Name = "txtSdt";
            this.txtSdt.Size = new System.Drawing.Size(320, 26);
            this.txtSdt.TabIndex = 1;
            //
            // lblSdt
            //
            this.lblSdt.AutoSize = true;
            this.lblSdt.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblSdt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblSdt.Location = new System.Drawing.Point(18, 100);
            this.lblSdt.Name = "lblSdt";
            this.lblSdt.Size = new System.Drawing.Size(105, 17);
            this.lblSdt.TabIndex = 9;
            this.lblSdt.Text = "Số điện thoại *";
            //
            // txtTen
            //
            this.txtTen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTen.Location = new System.Drawing.Point(20, 66);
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
            this.lblTen.Location = new System.Drawing.Point(18, 42);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(61, 17);
            this.lblTen.TabIndex = 8;
            this.lblTen.Text = "Họ tên *";
            //
            // lblThongTin
            //
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblThongTin.Location = new System.Drawing.Point(16, 10);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(172, 21);
            this.lblThongTin.TabIndex = 12;
            this.lblThongTin.Text = "Thông tin khách hàng";
            //
            // pnlTrai
            //
            this.pnlTrai.Controls.Add(this.dgvKhachHang);
            this.pnlTrai.Controls.Add(this.pnlCongCu);
            this.pnlTrai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrai.Location = new System.Drawing.Point(16, 16);
            this.pnlTrai.Name = "pnlTrai";
            this.pnlTrai.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlTrai.Size = new System.Drawing.Size(662, 661);
            this.pnlTrai.TabIndex = 0;
            //
            // dgvKhachHang
            //
            this.dgvKhachHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKhachHang.Location = new System.Drawing.Point(0, 84);
            this.dgvKhachHang.Name = "dgvKhachHang";
            this.dgvKhachHang.Size = new System.Drawing.Size(646, 577);
            this.dgvKhachHang.TabIndex = 1;
            this.dgvKhachHang.SelectionChanged += new System.EventHandler(this.dgvKhachHang_SelectionChanged);
            //
            // pnlCongCu
            //
            this.pnlCongCu.Controls.Add(this.lblTongSo);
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
            this.lblTongSo.Size = new System.Drawing.Size(115, 19);
            this.lblTongSo.TabIndex = 1;
            this.lblTongSo.Text = "Tổng: 0 khách hàng";
            //
            // txtTimKiem
            //
            this.txtTimKiem.GoiY = "Tìm theo tên hoặc số điện thoại...";
            this.txtTimKiem.Location = new System.Drawing.Point(0, 0);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(340, 38);
            this.txtTimKiem.TabIndex = 0;
            this.txtTimKiem.TimKiem += new System.EventHandler(this.txtTimKiem_TimKiem);
            //
            // KhachHangForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1054, 693);
            this.Controls.Add(this.pnlTrai);
            this.Controls.Add(this.pnlPhai);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "KhachHangForm";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Khách hàng";
            this.Load += new System.EventHandler(this.KhachHangForm_Load);
            this.pnlPhai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).EndInit();
            this.pnlNhap.ResumeLayout(false);
            this.pnlNhap.PerformLayout();
            this.pnlTrai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhachHang)).EndInit();
            this.pnlCongCu.ResumeLayout(false);
            this.pnlCongCu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.Panel pnlNhap;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblSdt;
        private System.Windows.Forms.TextBox txtSdt;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private QuanLyCaPhe.GUI.Controls.NutBam btnThem;
        private QuanLyCaPhe.GUI.Controls.NutBam btnSua;
        private QuanLyCaPhe.GUI.Controls.NutBam btnXoa;
        private QuanLyCaPhe.GUI.Controls.NutBam btnLamMoi;
        private System.Windows.Forms.Label lblLichSu;
        private System.Windows.Forms.DataGridView dgvLichSu;
        private System.Windows.Forms.Panel pnlTrai;
        private System.Windows.Forms.Panel pnlCongCu;
        private QuanLyCaPhe.GUI.Controls.OTimKiem txtTimKiem;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.DataGridView dgvKhachHang;
    }
}
