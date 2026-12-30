namespace QuanLyCaPhe.GUI
{
    partial class NguyenLieuForm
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
            this.lblGhiChuTon = new System.Windows.Forms.Label();
            this.btnKiemKe = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnLamMoi = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnXoa = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnSua = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnThem = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.numDonGia = new System.Windows.Forms.NumericUpDown();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.numToiThieu = new System.Windows.Forms.NumericUpDown();
            this.lblToiThieu = new System.Windows.Forms.Label();
            this.numTonDau = new System.Windows.Forms.NumericUpDown();
            this.lblTonDau = new System.Windows.Forms.Label();
            this.cboDonViTinh = new System.Windows.Forms.ComboBox();
            this.lblDonViTinh = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.pnlTrai = new System.Windows.Forms.Panel();
            this.dgvNguyenLieu = new System.Windows.Forms.DataGridView();
            this.pnlCongCu = new System.Windows.Forms.Panel();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.chkSapHet = new System.Windows.Forms.CheckBox();
            this.txtTimKiem = new QuanLyCaPhe.GUI.Controls.OTimKiem();
            this.pnlPhai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numToiThieu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTonDau)).BeginInit();
            this.pnlTrai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNguyenLieu)).BeginInit();
            this.pnlCongCu.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlPhai
            //
            this.pnlPhai.AutoScroll = true;
            this.pnlPhai.BackColor = System.Drawing.Color.White;
            this.pnlPhai.Controls.Add(this.lblGhiChuTon);
            this.pnlPhai.Controls.Add(this.btnKiemKe);
            this.pnlPhai.Controls.Add(this.btnLamMoi);
            this.pnlPhai.Controls.Add(this.btnXoa);
            this.pnlPhai.Controls.Add(this.btnSua);
            this.pnlPhai.Controls.Add(this.btnThem);
            this.pnlPhai.Controls.Add(this.numDonGia);
            this.pnlPhai.Controls.Add(this.lblDonGia);
            this.pnlPhai.Controls.Add(this.numToiThieu);
            this.pnlPhai.Controls.Add(this.lblToiThieu);
            this.pnlPhai.Controls.Add(this.numTonDau);
            this.pnlPhai.Controls.Add(this.lblTonDau);
            this.pnlPhai.Controls.Add(this.cboDonViTinh);
            this.pnlPhai.Controls.Add(this.lblDonViTinh);
            this.pnlPhai.Controls.Add(this.txtTen);
            this.pnlPhai.Controls.Add(this.lblTen);
            this.pnlPhai.Controls.Add(this.lblThongTin);
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlPhai.Location = new System.Drawing.Point(678, 16);
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.Size = new System.Drawing.Size(360, 661);
            this.pnlPhai.TabIndex = 1;
            //
            // lblGhiChuTon
            //
            this.lblGhiChuTon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGhiChuTon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblGhiChuTon.Location = new System.Drawing.Point(18, 512);
            this.lblGhiChuTon.Name = "lblGhiChuTon";
            this.lblGhiChuTon.Size = new System.Drawing.Size(322, 80);
            this.lblGhiChuTon.TabIndex = 16;
            this.lblGhiChuTon.Text = "Số lượng tồn chỉ thay đổi qua phiếu nhập kho hoặc chức năng kiểm kê (đếm tồn thực tế cuối ngày), không sửa trực tiếp để tránh sai lệch số liệu.";
            //
            // btnKiemKe
            //
            this.btnKiemKe.Icon = "\uE9F9";
            this.btnKiemKe.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnKiemKe.Location = new System.Drawing.Point(20, 462);
            this.btnKiemKe.Name = "btnKiemKe";
            this.btnKiemKe.Size = new System.Drawing.Size(320, 40);
            this.btnKiemKe.TabIndex = 9;
            this.btnKiemKe.Text = "Kiểm kê tồn thực tế";
            this.btnKiemKe.Click += new System.EventHandler(this.btnKiemKe_Click);
            //
            // btnLamMoi
            //
            this.btnLamMoi.Icon = "\uE72C";
            this.btnLamMoi.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnLamMoi.Location = new System.Drawing.Point(184, 414);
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
            this.btnXoa.Location = new System.Drawing.Point(20, 414);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(156, 40);
            this.btnXoa.TabIndex = 7;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnSua
            //
            this.btnSua.Icon = "\uE70F";
            this.btnSua.Location = new System.Drawing.Point(184, 366);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(156, 40);
            this.btnSua.TabIndex = 6;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            //
            // btnThem
            //
            this.btnThem.Icon = "\uE710";
            this.btnThem.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.ThanhCong;
            this.btnThem.Location = new System.Drawing.Point(20, 366);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(156, 40);
            this.btnThem.TabIndex = 5;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // numDonGia
            //
            this.numDonGia.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numDonGia.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numDonGia.Location = new System.Drawing.Point(20, 316);
            this.numDonGia.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numDonGia.Name = "numDonGia";
            this.numDonGia.Size = new System.Drawing.Size(320, 26);
            this.numDonGia.TabIndex = 4;
            this.numDonGia.ThousandsSeparator = true;
            //
            // lblDonGia
            //
            this.lblDonGia.AutoSize = true;
            this.lblDonGia.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblDonGia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblDonGia.Location = new System.Drawing.Point(18, 292);
            this.lblDonGia.Name = "lblDonGia";
            this.lblDonGia.Size = new System.Drawing.Size(157, 17);
            this.lblDonGia.TabIndex = 14;
            this.lblDonGia.Text = "Đơn giá nhập gần nhất";
            //
            // numToiThieu
            //
            this.numToiThieu.DecimalPlaces = 2;
            this.numToiThieu.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numToiThieu.Location = new System.Drawing.Point(184, 252);
            this.numToiThieu.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numToiThieu.Name = "numToiThieu";
            this.numToiThieu.Size = new System.Drawing.Size(156, 26);
            this.numToiThieu.TabIndex = 3;
            //
            // lblToiThieu
            //
            this.lblToiThieu.AutoSize = true;
            this.lblToiThieu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblToiThieu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblToiThieu.Location = new System.Drawing.Point(182, 228);
            this.lblToiThieu.Name = "lblToiThieu";
            this.lblToiThieu.Size = new System.Drawing.Size(122, 17);
            this.lblToiThieu.TabIndex = 13;
            this.lblToiThieu.Text = "Mức cảnh báo (≤)";
            //
            // numTonDau
            //
            this.numTonDau.DecimalPlaces = 2;
            this.numTonDau.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numTonDau.Location = new System.Drawing.Point(20, 252);
            this.numTonDau.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numTonDau.Name = "numTonDau";
            this.numTonDau.Size = new System.Drawing.Size(150, 26);
            this.numTonDau.TabIndex = 2;
            //
            // lblTonDau
            //
            this.lblTonDau.AutoSize = true;
            this.lblTonDau.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblTonDau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblTonDau.Location = new System.Drawing.Point(18, 228);
            this.lblTonDau.Name = "lblTonDau";
            this.lblTonDau.Size = new System.Drawing.Size(68, 17);
            this.lblTonDau.TabIndex = 12;
            this.lblTonDau.Text = "Tồn kho";
            //
            // cboDonViTinh
            //
            this.cboDonViTinh.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboDonViTinh.FormattingEnabled = true;
            this.cboDonViTinh.Location = new System.Drawing.Point(20, 188);
            this.cboDonViTinh.MaxLength = 20;
            this.cboDonViTinh.Name = "cboDonViTinh";
            this.cboDonViTinh.Size = new System.Drawing.Size(320, 27);
            this.cboDonViTinh.TabIndex = 1;
            //
            // lblDonViTinh
            //
            this.lblDonViTinh.AutoSize = true;
            this.lblDonViTinh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblDonViTinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblDonViTinh.Location = new System.Drawing.Point(18, 164);
            this.lblDonViTinh.Name = "lblDonViTinh";
            this.lblDonViTinh.Size = new System.Drawing.Size(85, 17);
            this.lblDonViTinh.TabIndex = 11;
            this.lblDonViTinh.Text = "Đơn vị tính *";
            //
            // txtTen
            //
            this.txtTen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTen.Location = new System.Drawing.Point(20, 124);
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
            this.lblTen.Location = new System.Drawing.Point(18, 100);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(116, 17);
            this.lblTen.TabIndex = 10;
            this.lblTen.Text = "Tên nguyên liệu *";
            //
            // lblThongTin
            //
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblThongTin.Location = new System.Drawing.Point(16, 18);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(324, 70);
            this.lblThongTin.TabIndex = 15;
            this.lblThongTin.Text = "Thông tin nguyên liệu";
            //
            // pnlTrai
            //
            this.pnlTrai.Controls.Add(this.dgvNguyenLieu);
            this.pnlTrai.Controls.Add(this.pnlCongCu);
            this.pnlTrai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrai.Location = new System.Drawing.Point(16, 16);
            this.pnlTrai.Name = "pnlTrai";
            this.pnlTrai.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlTrai.Size = new System.Drawing.Size(662, 661);
            this.pnlTrai.TabIndex = 0;
            //
            // dgvNguyenLieu
            //
            this.dgvNguyenLieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNguyenLieu.Location = new System.Drawing.Point(0, 84);
            this.dgvNguyenLieu.Name = "dgvNguyenLieu";
            this.dgvNguyenLieu.Size = new System.Drawing.Size(646, 577);
            this.dgvNguyenLieu.TabIndex = 1;
            this.dgvNguyenLieu.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvNguyenLieu_CellFormatting);
            this.dgvNguyenLieu.SelectionChanged += new System.EventHandler(this.dgvNguyenLieu_SelectionChanged);
            //
            // pnlCongCu
            //
            this.pnlCongCu.Controls.Add(this.lblTongSo);
            this.pnlCongCu.Controls.Add(this.chkSapHet);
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
            this.lblTongSo.Size = new System.Drawing.Size(121, 19);
            this.lblTongSo.TabIndex = 2;
            this.lblTongSo.Text = "Tổng: 0 nguyên liệu";
            //
            // chkSapHet
            //
            this.chkSapHet.AutoSize = true;
            this.chkSapHet.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkSapHet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkSapHet.Location = new System.Drawing.Point(444, 8);
            this.chkSapHet.Name = "chkSapHet";
            this.chkSapHet.Size = new System.Drawing.Size(178, 23);
            this.chkSapHet.TabIndex = 1;
            this.chkSapHet.Text = "Chỉ hiện nguyên liệu sắp hết";
            this.chkSapHet.UseVisualStyleBackColor = true;
            this.chkSapHet.CheckedChanged += new System.EventHandler(this.BoLoc_Changed);
            //
            // txtTimKiem
            //
            this.txtTimKiem.GoiY = "Tìm nguyên liệu...";
            this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiem.Location = new System.Drawing.Point(0, 0);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(410, 38);
            this.txtTimKiem.TabIndex = 0;
            this.txtTimKiem.TimKiem += new System.EventHandler(this.BoLoc_Changed);
            //
            // NguyenLieuForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1054, 693);
            this.Controls.Add(this.pnlTrai);
            this.Controls.Add(this.pnlPhai);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "NguyenLieuForm";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Nguyên liệu";
            this.Load += new System.EventHandler(this.NguyenLieuForm_Load);
            this.pnlPhai.ResumeLayout(false);
            this.pnlPhai.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numToiThieu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTonDau)).EndInit();
            this.pnlTrai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNguyenLieu)).EndInit();
            this.pnlCongCu.ResumeLayout(false);
            this.pnlCongCu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblDonViTinh;
        private System.Windows.Forms.ComboBox cboDonViTinh;
        private System.Windows.Forms.Label lblTonDau;
        private System.Windows.Forms.NumericUpDown numTonDau;
        private System.Windows.Forms.Label lblToiThieu;
        private System.Windows.Forms.NumericUpDown numToiThieu;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.NumericUpDown numDonGia;
        private QuanLyCaPhe.GUI.Controls.NutBam btnThem;
        private QuanLyCaPhe.GUI.Controls.NutBam btnSua;
        private QuanLyCaPhe.GUI.Controls.NutBam btnXoa;
        private QuanLyCaPhe.GUI.Controls.NutBam btnLamMoi;
        private QuanLyCaPhe.GUI.Controls.NutBam btnKiemKe;
        private System.Windows.Forms.Label lblGhiChuTon;
        private System.Windows.Forms.Panel pnlTrai;
        private System.Windows.Forms.Panel pnlCongCu;
        private QuanLyCaPhe.GUI.Controls.OTimKiem txtTimKiem;
        private System.Windows.Forms.CheckBox chkSapHet;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.DataGridView dgvNguyenLieu;
    }
}
