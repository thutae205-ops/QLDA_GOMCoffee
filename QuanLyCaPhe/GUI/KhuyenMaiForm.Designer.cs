namespace QuanLyCaPhe.GUI
{
    partial class KhuyenMaiForm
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
            this.lblViDu = new System.Windows.Forms.Label();
            this.btnLamMoi = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnXoa = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnSua = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnThem = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.chkDangApDung = new System.Windows.Forms.CheckBox();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.dtpKetThuc = new System.Windows.Forms.DateTimePicker();
            this.lblKetThuc = new System.Windows.Forms.Label();
            this.dtpBatDau = new System.Windows.Forms.DateTimePicker();
            this.lblBatDau = new System.Windows.Forms.Label();
            this.chkKhongGioiHan = new System.Windows.Forms.CheckBox();
            this.numGiamToiDa = new System.Windows.Forms.NumericUpDown();
            this.lblGiamToiDa = new System.Windows.Forms.Label();
            this.numDonToiThieu = new System.Windows.Forms.NumericUpDown();
            this.lblDonToiThieu = new System.Windows.Forms.Label();
            this.numGiaTri = new System.Windows.Forms.NumericUpDown();
            this.lblGiaTri = new System.Windows.Forms.Label();
            this.cboLoai = new System.Windows.Forms.ComboBox();
            this.lblLoai = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.pnlTrai = new System.Windows.Forms.Panel();
            this.dgvKhuyenMai = new System.Windows.Forms.DataGridView();
            this.pnlCongCu = new System.Windows.Forms.Panel();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.pnlPhai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGiamToiDa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonToiThieu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGiaTri)).BeginInit();
            this.pnlTrai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhuyenMai)).BeginInit();
            this.pnlCongCu.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlPhai
            //
            this.pnlPhai.AutoScroll = true;
            this.pnlPhai.BackColor = System.Drawing.Color.White;
            this.pnlPhai.Controls.Add(this.lblViDu);
            this.pnlPhai.Controls.Add(this.btnLamMoi);
            this.pnlPhai.Controls.Add(this.btnXoa);
            this.pnlPhai.Controls.Add(this.btnSua);
            this.pnlPhai.Controls.Add(this.btnThem);
            this.pnlPhai.Controls.Add(this.chkDangApDung);
            this.pnlPhai.Controls.Add(this.txtMoTa);
            this.pnlPhai.Controls.Add(this.lblMoTa);
            this.pnlPhai.Controls.Add(this.dtpKetThuc);
            this.pnlPhai.Controls.Add(this.lblKetThuc);
            this.pnlPhai.Controls.Add(this.dtpBatDau);
            this.pnlPhai.Controls.Add(this.lblBatDau);
            this.pnlPhai.Controls.Add(this.chkKhongGioiHan);
            this.pnlPhai.Controls.Add(this.numGiamToiDa);
            this.pnlPhai.Controls.Add(this.lblGiamToiDa);
            this.pnlPhai.Controls.Add(this.numDonToiThieu);
            this.pnlPhai.Controls.Add(this.lblDonToiThieu);
            this.pnlPhai.Controls.Add(this.numGiaTri);
            this.pnlPhai.Controls.Add(this.lblGiaTri);
            this.pnlPhai.Controls.Add(this.cboLoai);
            this.pnlPhai.Controls.Add(this.lblLoai);
            this.pnlPhai.Controls.Add(this.txtTen);
            this.pnlPhai.Controls.Add(this.lblTen);
            this.pnlPhai.Controls.Add(this.lblThongTin);
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlPhai.Location = new System.Drawing.Point(678, 16);
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.Size = new System.Drawing.Size(360, 661);
            this.pnlPhai.TabIndex = 1;
            //
            // lblViDu
            //
            this.lblViDu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(230)))), ((int)(((byte)(211)))));
            this.lblViDu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblViDu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblViDu.Location = new System.Drawing.Point(20, 444);
            this.lblViDu.Name = "lblViDu";
            this.lblViDu.Padding = new System.Windows.Forms.Padding(6);
            this.lblViDu.Size = new System.Drawing.Size(320, 64);
            this.lblViDu.TabIndex = 22;
            this.lblViDu.Text = "Ví dụ tính giảm giá";
            //
            // btnLamMoi
            //
            this.btnLamMoi.Icon = "\uE72C";
            this.btnLamMoi.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnLamMoi.Location = new System.Drawing.Point(184, 566);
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
            this.btnXoa.Location = new System.Drawing.Point(20, 566);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(156, 40);
            this.btnXoa.TabIndex = 12;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnSua
            //
            this.btnSua.Icon = "\uE70F";
            this.btnSua.Location = new System.Drawing.Point(184, 518);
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
            this.btnThem.Location = new System.Drawing.Point(20, 518);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(156, 40);
            this.btnThem.TabIndex = 10;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // chkDangApDung
            //
            this.chkDangApDung.AutoSize = true;
            this.chkDangApDung.Checked = true;
            this.chkDangApDung.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDangApDung.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkDangApDung.Location = new System.Drawing.Point(20, 414);
            this.chkDangApDung.Name = "chkDangApDung";
            this.chkDangApDung.Size = new System.Drawing.Size(196, 23);
            this.chkDangApDung.TabIndex = 9;
            this.chkDangApDung.Text = "Kích hoạt chương trình";
            this.chkDangApDung.UseVisualStyleBackColor = true;
            //
            // txtMoTa
            //
            this.txtMoTa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMoTa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMoTa.Location = new System.Drawing.Point(20, 380);
            this.txtMoTa.MaxLength = 200;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(320, 25);
            this.txtMoTa.TabIndex = 8;
            //
            // lblMoTa
            //
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblMoTa.Location = new System.Drawing.Point(18, 358);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(127, 17);
            this.lblMoTa.TabIndex = 21;
            this.lblMoTa.Text = "Mô tả / điều kiện";
            //
            // dtpKetThuc
            //
            this.dtpKetThuc.CustomFormat = "dd/MM/yyyy";
            this.dtpKetThuc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpKetThuc.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpKetThuc.Location = new System.Drawing.Point(184, 324);
            this.dtpKetThuc.Name = "dtpKetThuc";
            this.dtpKetThuc.Size = new System.Drawing.Size(156, 25);
            this.dtpKetThuc.TabIndex = 7;
            //
            // lblKetThuc
            //
            this.lblKetThuc.AutoSize = true;
            this.lblKetThuc.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblKetThuc.Location = new System.Drawing.Point(182, 302);
            this.lblKetThuc.Name = "lblKetThuc";
            this.lblKetThuc.Size = new System.Drawing.Size(116, 17);
            this.lblKetThuc.TabIndex = 20;
            this.lblKetThuc.Text = "Đến hết ngày *";
            //
            // dtpBatDau
            //
            this.dtpBatDau.CustomFormat = "dd/MM/yyyy";
            this.dtpBatDau.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpBatDau.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBatDau.Location = new System.Drawing.Point(20, 324);
            this.dtpBatDau.Name = "dtpBatDau";
            this.dtpBatDau.Size = new System.Drawing.Size(150, 25);
            this.dtpBatDau.TabIndex = 6;
            //
            // lblBatDau
            //
            this.lblBatDau.AutoSize = true;
            this.lblBatDau.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblBatDau.Location = new System.Drawing.Point(18, 302);
            this.lblBatDau.Name = "lblBatDau";
            this.lblBatDau.Size = new System.Drawing.Size(66, 17);
            this.lblBatDau.TabIndex = 19;
            this.lblBatDau.Text = "Từ ngày *";
            //
            // chkKhongGioiHan
            //
            this.chkKhongGioiHan.AutoSize = true;
            this.chkKhongGioiHan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkKhongGioiHan.Location = new System.Drawing.Point(184, 268);
            this.chkKhongGioiHan.Name = "chkKhongGioiHan";
            this.chkKhongGioiHan.Size = new System.Drawing.Size(118, 21);
            this.chkKhongGioiHan.TabIndex = 5;
            this.chkKhongGioiHan.Text = "Không giới hạn";
            this.chkKhongGioiHan.UseVisualStyleBackColor = true;
            this.chkKhongGioiHan.CheckedChanged += new System.EventHandler(this.GiaTri_Changed);
            //
            // numGiamToiDa
            //
            this.numGiamToiDa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numGiamToiDa.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numGiamToiDa.Location = new System.Drawing.Point(20, 266);
            this.numGiamToiDa.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numGiamToiDa.Name = "numGiamToiDa";
            this.numGiamToiDa.Size = new System.Drawing.Size(150, 25);
            this.numGiamToiDa.TabIndex = 4;
            this.numGiamToiDa.ThousandsSeparator = true;
            this.numGiamToiDa.ValueChanged += new System.EventHandler(this.GiaTri_Changed);
            //
            // lblGiamToiDa
            //
            this.lblGiamToiDa.AutoSize = true;
            this.lblGiamToiDa.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblGiamToiDa.Location = new System.Drawing.Point(18, 244);
            this.lblGiamToiDa.Name = "lblGiamToiDa";
            this.lblGiamToiDa.Size = new System.Drawing.Size(82, 17);
            this.lblGiamToiDa.TabIndex = 18;
            this.lblGiamToiDa.Text = "Giảm tối đa";
            //
            // numDonToiThieu
            //
            this.numDonToiThieu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numDonToiThieu.Increment = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numDonToiThieu.Location = new System.Drawing.Point(184, 208);
            this.numDonToiThieu.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numDonToiThieu.Name = "numDonToiThieu";
            this.numDonToiThieu.Size = new System.Drawing.Size(156, 25);
            this.numDonToiThieu.TabIndex = 3;
            this.numDonToiThieu.ThousandsSeparator = true;
            this.numDonToiThieu.ValueChanged += new System.EventHandler(this.GiaTri_Changed);
            //
            // lblDonToiThieu
            //
            this.lblDonToiThieu.AutoSize = true;
            this.lblDonToiThieu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblDonToiThieu.Location = new System.Drawing.Point(182, 186);
            this.lblDonToiThieu.Name = "lblDonToiThieu";
            this.lblDonToiThieu.Size = new System.Drawing.Size(96, 17);
            this.lblDonToiThieu.TabIndex = 17;
            this.lblDonToiThieu.Text = "Đơn tối thiểu";
            //
            // numGiaTri
            //
            this.numGiaTri.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numGiaTri.Location = new System.Drawing.Point(20, 208);
            this.numGiaTri.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numGiaTri.Name = "numGiaTri";
            this.numGiaTri.Size = new System.Drawing.Size(150, 25);
            this.numGiaTri.TabIndex = 2;
            this.numGiaTri.ThousandsSeparator = true;
            this.numGiaTri.ValueChanged += new System.EventHandler(this.GiaTri_Changed);
            //
            // lblGiaTri
            //
            this.lblGiaTri.AutoSize = true;
            this.lblGiaTri.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblGiaTri.Location = new System.Drawing.Point(18, 186);
            this.lblGiaTri.Name = "lblGiaTri";
            this.lblGiaTri.Size = new System.Drawing.Size(60, 17);
            this.lblGiaTri.TabIndex = 16;
            this.lblGiaTri.Text = "Giá trị *";
            //
            // cboLoai
            //
            this.cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoai.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboLoai.FormattingEnabled = true;
            this.cboLoai.Items.AddRange(new object[] {
            "Giảm theo phần trăm (%)",
            "Giảm số tiền cố định"});
            this.cboLoai.Location = new System.Drawing.Point(20, 146);
            this.cboLoai.Name = "cboLoai";
            this.cboLoai.Size = new System.Drawing.Size(320, 27);
            this.cboLoai.TabIndex = 1;
            this.cboLoai.SelectedIndexChanged += new System.EventHandler(this.cboLoai_SelectedIndexChanged);
            //
            // lblLoai
            //
            this.lblLoai.AutoSize = true;
            this.lblLoai.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblLoai.Location = new System.Drawing.Point(18, 122);
            this.lblLoai.Name = "lblLoai";
            this.lblLoai.Size = new System.Drawing.Size(105, 17);
            this.lblLoai.TabIndex = 15;
            this.lblLoai.Text = "Loại khuyến mãi";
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
            this.lblTen.Location = new System.Drawing.Point(18, 60);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(129, 17);
            this.lblTen.TabIndex = 14;
            this.lblTen.Text = "Tên chương trình *";
            //
            // lblThongTin
            // 
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblThongTin.Location = new System.Drawing.Point(16, 18);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(185, 21);
            this.lblThongTin.TabIndex = 23;
            this.lblThongTin.Text = "Chương trình khuyến mãi";
            // 
            // pnlTrai
            //
            this.pnlTrai.Controls.Add(this.dgvKhuyenMai);
            this.pnlTrai.Controls.Add(this.pnlCongCu);
            this.pnlTrai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrai.Location = new System.Drawing.Point(16, 16);
            this.pnlTrai.Name = "pnlTrai";
            this.pnlTrai.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlTrai.Size = new System.Drawing.Size(662, 661);
            this.pnlTrai.TabIndex = 0;
            //
            // dgvKhuyenMai
            //
            this.dgvKhuyenMai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKhuyenMai.Location = new System.Drawing.Point(0, 44);
            this.dgvKhuyenMai.Name = "dgvKhuyenMai";
            this.dgvKhuyenMai.Size = new System.Drawing.Size(646, 617);
            this.dgvKhuyenMai.TabIndex = 1;
            this.dgvKhuyenMai.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvKhuyenMai_CellFormatting);
            this.dgvKhuyenMai.SelectionChanged += new System.EventHandler(this.dgvKhuyenMai_SelectionChanged);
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
            this.lblTongSo.Size = new System.Drawing.Size(122, 19);
            this.lblTongSo.TabIndex = 0;
            this.lblTongSo.Text = "Tổng: 0 chương trình";
            //
            // KhuyenMaiForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1054, 693);
            this.Controls.Add(this.pnlTrai);
            this.Controls.Add(this.pnlPhai);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "KhuyenMaiForm";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Khuyến mãi";
            this.Load += new System.EventHandler(this.KhuyenMaiForm_Load);
            this.pnlPhai.ResumeLayout(false);
            this.pnlPhai.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGiamToiDa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonToiThieu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGiaTri)).EndInit();
            this.pnlTrai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhuyenMai)).EndInit();
            this.pnlCongCu.ResumeLayout(false);
            this.pnlCongCu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.ComboBox cboLoai;
        private System.Windows.Forms.Label lblGiaTri;
        private System.Windows.Forms.NumericUpDown numGiaTri;
        private System.Windows.Forms.Label lblDonToiThieu;
        private System.Windows.Forms.NumericUpDown numDonToiThieu;
        private System.Windows.Forms.Label lblGiamToiDa;
        private System.Windows.Forms.NumericUpDown numGiamToiDa;
        private System.Windows.Forms.CheckBox chkKhongGioiHan;
        private System.Windows.Forms.Label lblBatDau;
        private System.Windows.Forms.DateTimePicker dtpBatDau;
        private System.Windows.Forms.Label lblKetThuc;
        private System.Windows.Forms.DateTimePicker dtpKetThuc;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.CheckBox chkDangApDung;
        private System.Windows.Forms.Label lblViDu;
        private QuanLyCaPhe.GUI.Controls.NutBam btnThem;
        private QuanLyCaPhe.GUI.Controls.NutBam btnSua;
        private QuanLyCaPhe.GUI.Controls.NutBam btnXoa;
        private QuanLyCaPhe.GUI.Controls.NutBam btnLamMoi;
        private System.Windows.Forms.Panel pnlTrai;
        private System.Windows.Forms.Panel pnlCongCu;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.DataGridView dgvKhuyenMai;
    }
}
