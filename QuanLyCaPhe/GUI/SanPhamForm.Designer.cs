namespace QuanLyCaPhe.GUI
{
    partial class SanPhamForm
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
            this.chkDangBan = new System.Windows.Forms.CheckBox();
            this.btnLamMoi = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnXoa = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnSua = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnThem = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.cboDonViTinh = new System.Windows.Forms.ComboBox();
            this.lblDonViTinh = new System.Windows.Forms.Label();
            this.numDonGia = new System.Windows.Forms.NumericUpDown();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.cboDanhMuc = new System.Windows.Forms.ComboBox();
            this.lblDanhMuc = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.pnlTrai = new System.Windows.Forms.Panel();
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.pnlCongCu = new System.Windows.Forms.Panel();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.chkChiDangBan = new System.Windows.Forms.CheckBox();
            this.cboLocDanhMuc = new System.Windows.Forms.ComboBox();
            this.txtTimKiem = new QuanLyCaPhe.GUI.Controls.OTimKiem();
            this.pnlPhai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).BeginInit();
            this.pnlTrai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.pnlCongCu.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlPhai
            //
            this.pnlPhai.AutoScroll = true;
            this.pnlPhai.BackColor = System.Drawing.Color.White;
            this.pnlPhai.Controls.Add(this.chkDangBan);
            this.pnlPhai.Controls.Add(this.btnLamMoi);
            this.pnlPhai.Controls.Add(this.btnXoa);
            this.pnlPhai.Controls.Add(this.btnSua);
            this.pnlPhai.Controls.Add(this.btnThem);
            this.pnlPhai.Controls.Add(this.txtMoTa);
            this.pnlPhai.Controls.Add(this.lblMoTa);
            this.pnlPhai.Controls.Add(this.cboDonViTinh);
            this.pnlPhai.Controls.Add(this.lblDonViTinh);
            this.pnlPhai.Controls.Add(this.numDonGia);
            this.pnlPhai.Controls.Add(this.lblDonGia);
            this.pnlPhai.Controls.Add(this.cboDanhMuc);
            this.pnlPhai.Controls.Add(this.lblDanhMuc);
            this.pnlPhai.Controls.Add(this.txtTen);
            this.pnlPhai.Controls.Add(this.lblTen);
            this.pnlPhai.Controls.Add(this.lblThongTin);
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlPhai.Location = new System.Drawing.Point(678, 16);
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.Size = new System.Drawing.Size(360, 661);
            this.pnlPhai.TabIndex = 1;
            //
            // chkDangBan
            //
            this.chkDangBan.AutoSize = true;
            this.chkDangBan.Checked = true;
            this.chkDangBan.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDangBan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkDangBan.Location = new System.Drawing.Point(20, 432);
            this.chkDangBan.Name = "chkDangBan";
            this.chkDangBan.Size = new System.Drawing.Size(135, 23);
            this.chkDangBan.TabIndex = 5;
            this.chkDangBan.Text = "Đang kinh doanh";
            this.chkDangBan.UseVisualStyleBackColor = true;
            //
            // btnLamMoi
            //
            this.btnLamMoi.Icon = "\uE72C";
            this.btnLamMoi.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnLamMoi.Location = new System.Drawing.Point(184, 524);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(156, 40);
            this.btnLamMoi.TabIndex = 9;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // btnXoa
            //
            this.btnXoa.Icon = "\uE74D";
            this.btnXoa.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Nguy;
            this.btnXoa.Location = new System.Drawing.Point(20, 524);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(156, 40);
            this.btnXoa.TabIndex = 8;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnSua
            //
            this.btnSua.Icon = "\uE70F";
            this.btnSua.Location = new System.Drawing.Point(184, 476);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(156, 40);
            this.btnSua.TabIndex = 7;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            //
            // btnThem
            //
            this.btnThem.Icon = "\uE710";
            this.btnThem.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.ThanhCong;
            this.btnThem.Location = new System.Drawing.Point(20, 476);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(156, 40);
            this.btnThem.TabIndex = 6;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // txtMoTa
            //
            this.txtMoTa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMoTa.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMoTa.Location = new System.Drawing.Point(20, 340);
            this.txtMoTa.MaxLength = 200;
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(320, 80);
            this.txtMoTa.TabIndex = 4;
            //
            // lblMoTa
            //
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblMoTa.Location = new System.Drawing.Point(18, 316);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(42, 17);
            this.lblMoTa.TabIndex = 14;
            this.lblMoTa.Text = "Mô tả";
            //
            // cboDonViTinh
            //
            this.cboDonViTinh.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboDonViTinh.FormattingEnabled = true;
            this.cboDonViTinh.Location = new System.Drawing.Point(20, 276);
            this.cboDonViTinh.MaxLength = 20;
            this.cboDonViTinh.Name = "cboDonViTinh";
            this.cboDonViTinh.Size = new System.Drawing.Size(320, 27);
            this.cboDonViTinh.TabIndex = 3;
            //
            // lblDonViTinh
            //
            this.lblDonViTinh.AutoSize = true;
            this.lblDonViTinh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblDonViTinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblDonViTinh.Location = new System.Drawing.Point(18, 252);
            this.lblDonViTinh.Name = "lblDonViTinh";
            this.lblDonViTinh.Size = new System.Drawing.Size(85, 17);
            this.lblDonViTinh.TabIndex = 13;
            this.lblDonViTinh.Text = "Đơn vị tính *";
            //
            // numDonGia
            //
            this.numDonGia.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numDonGia.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numDonGia.Location = new System.Drawing.Point(20, 212);
            this.numDonGia.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.numDonGia.Name = "numDonGia";
            this.numDonGia.Size = new System.Drawing.Size(320, 26);
            this.numDonGia.TabIndex = 2;
            this.numDonGia.ThousandsSeparator = true;
            //
            // lblDonGia
            //
            this.lblDonGia.AutoSize = true;
            this.lblDonGia.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblDonGia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblDonGia.Location = new System.Drawing.Point(18, 188);
            this.lblDonGia.Name = "lblDonGia";
            this.lblDonGia.Size = new System.Drawing.Size(117, 17);
            this.lblDonGia.TabIndex = 12;
            this.lblDonGia.Text = "Đơn giá (VNĐ) *";
            //
            // cboDanhMuc
            //
            this.cboDanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDanhMuc.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboDanhMuc.FormattingEnabled = true;
            this.cboDanhMuc.Location = new System.Drawing.Point(20, 148);
            this.cboDanhMuc.Name = "cboDanhMuc";
            this.cboDanhMuc.Size = new System.Drawing.Size(320, 27);
            this.cboDanhMuc.TabIndex = 1;
            //
            // lblDanhMuc
            //
            this.lblDanhMuc.AutoSize = true;
            this.lblDanhMuc.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblDanhMuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblDanhMuc.Location = new System.Drawing.Point(18, 124);
            this.lblDanhMuc.Name = "lblDanhMuc";
            this.lblDanhMuc.Size = new System.Drawing.Size(76, 17);
            this.lblDanhMuc.TabIndex = 11;
            this.lblDanhMuc.Text = "Danh mục *";
            //
            // txtTen
            //
            this.txtTen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTen.Location = new System.Drawing.Point(20, 84);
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
            this.lblTen.Location = new System.Drawing.Point(18, 60);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(100, 17);
            this.lblTen.TabIndex = 10;
            this.lblTen.Text = "Tên sản phẩm *";
            //
            // lblThongTin
            //
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblThongTin.Location = new System.Drawing.Point(16, 18);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(160, 21);
            this.lblThongTin.TabIndex = 15;
            this.lblThongTin.Text = "Thông tin sản phẩm";
            //
            // pnlTrai
            //
            this.pnlTrai.Controls.Add(this.dgvSanPham);
            this.pnlTrai.Controls.Add(this.pnlCongCu);
            this.pnlTrai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrai.Location = new System.Drawing.Point(16, 16);
            this.pnlTrai.Name = "pnlTrai";
            this.pnlTrai.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlTrai.Size = new System.Drawing.Size(662, 661);
            this.pnlTrai.TabIndex = 0;
            //
            // dgvSanPham
            //
            this.dgvSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSanPham.Location = new System.Drawing.Point(0, 92);
            this.dgvSanPham.Name = "dgvSanPham";
            this.dgvSanPham.Size = new System.Drawing.Size(646, 569);
            this.dgvSanPham.TabIndex = 1;
            this.dgvSanPham.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvSanPham_CellFormatting);
            this.dgvSanPham.SelectionChanged += new System.EventHandler(this.dgvSanPham_SelectionChanged);
            //
            // pnlCongCu
            //
            this.pnlCongCu.Controls.Add(this.lblTongSo);
            this.pnlCongCu.Controls.Add(this.chkChiDangBan);
            this.pnlCongCu.Controls.Add(this.cboLocDanhMuc);
            this.pnlCongCu.Controls.Add(this.txtTimKiem);
            this.pnlCongCu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCongCu.Location = new System.Drawing.Point(0, 0);
            this.pnlCongCu.Name = "pnlCongCu";
            this.pnlCongCu.Size = new System.Drawing.Size(646, 92);
            this.pnlCongCu.TabIndex = 0;
            //
            // lblTongSo
            //
            this.lblTongSo.AutoSize = true;
            this.lblTongSo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTongSo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblTongSo.Location = new System.Drawing.Point(0, 56);
            this.lblTongSo.Name = "lblTongSo";
            this.lblTongSo.Size = new System.Drawing.Size(103, 19);
            this.lblTongSo.TabIndex = 3;
            this.lblTongSo.Text = "Tổng: 0 sản phẩm";
            //
            // chkChiDangBan
            //
            this.chkChiDangBan.AutoSize = true;
            this.chkChiDangBan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkChiDangBan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkChiDangBan.Location = new System.Drawing.Point(498, 8);
            this.chkChiDangBan.Name = "chkChiDangBan";
            this.chkChiDangBan.Size = new System.Drawing.Size(138, 23);
            this.chkChiDangBan.TabIndex = 2;
            this.chkChiDangBan.Text = "Chỉ món đang bán";
            this.chkChiDangBan.UseVisualStyleBackColor = true;
            this.chkChiDangBan.CheckedChanged += new System.EventHandler(this.BoLoc_Changed);
            //
            // cboLocDanhMuc
            //
            this.cboLocDanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocDanhMuc.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboLocDanhMuc.FormattingEnabled = true;
            this.cboLocDanhMuc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLocDanhMuc.Location = new System.Drawing.Point(306, 5);
            this.cboLocDanhMuc.Name = "cboLocDanhMuc";
            this.cboLocDanhMuc.Size = new System.Drawing.Size(180, 27);
            this.cboLocDanhMuc.TabIndex = 1;
            this.cboLocDanhMuc.SelectedIndexChanged += new System.EventHandler(this.BoLoc_Changed);
            //
            // txtTimKiem
            //
            this.txtTimKiem.GoiY = "Tìm theo tên sản phẩm...";
            this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiem.Location = new System.Drawing.Point(0, 0);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(294, 38);
            this.txtTimKiem.TabIndex = 0;
            this.txtTimKiem.TimKiem += new System.EventHandler(this.BoLoc_Changed);
            //
            // SanPhamForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1054, 693);
            this.Controls.Add(this.pnlTrai);
            this.Controls.Add(this.pnlPhai);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SanPhamForm";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Sản phẩm";
            this.Load += new System.EventHandler(this.SanPhamForm_Load);
            this.pnlPhai.ResumeLayout(false);
            this.pnlPhai.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).EndInit();
            this.pnlTrai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.pnlCongCu.ResumeLayout(false);
            this.pnlCongCu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblDanhMuc;
        private System.Windows.Forms.ComboBox cboDanhMuc;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.NumericUpDown numDonGia;
        private System.Windows.Forms.Label lblDonViTinh;
        private System.Windows.Forms.ComboBox cboDonViTinh;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.CheckBox chkDangBan;
        private QuanLyCaPhe.GUI.Controls.NutBam btnThem;
        private QuanLyCaPhe.GUI.Controls.NutBam btnSua;
        private QuanLyCaPhe.GUI.Controls.NutBam btnXoa;
        private QuanLyCaPhe.GUI.Controls.NutBam btnLamMoi;
        private System.Windows.Forms.Panel pnlTrai;
        private System.Windows.Forms.Panel pnlCongCu;
        private QuanLyCaPhe.GUI.Controls.OTimKiem txtTimKiem;
        private System.Windows.Forms.ComboBox cboLocDanhMuc;
        private System.Windows.Forms.CheckBox chkChiDangBan;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.DataGridView dgvSanPham;
    }
}
