namespace QuanLyCaPhe.GUI
{
    partial class HoaDonForm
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
            this.pnlCongCu = new System.Windows.Forms.Panel();
            this.lblTongKet = new System.Windows.Forms.Label();
            this.btnLoc = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.txtTimKiem = new QuanLyCaPhe.GUI.Controls.OTimKiem();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDen = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTu = new System.Windows.Forms.Label();
            this.pnlChiTiet = new System.Windows.Forms.Panel();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.pnlChiTietDuoi = new System.Windows.Forms.Panel();
            this.btnHuy = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnIn = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.lblTien = new System.Windows.Forms.Label();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.lblMaHoaDon = new System.Windows.Forms.Label();
            this.pnlBang = new System.Windows.Forms.Panel();
            this.dgvHoaDon = new System.Windows.Forms.DataGridView();
            this.pnlCongCu.SuspendLayout();
            this.pnlChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.pnlChiTietDuoi.SuspendLayout();
            this.pnlBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            this.SuspendLayout();
            //
            // pnlCongCu
            //
            this.pnlCongCu.Controls.Add(this.lblTongKet);
            this.pnlCongCu.Controls.Add(this.btnLoc);
            this.pnlCongCu.Controls.Add(this.txtTimKiem);
            this.pnlCongCu.Controls.Add(this.cboTrangThai);
            this.pnlCongCu.Controls.Add(this.dtpDenNgay);
            this.pnlCongCu.Controls.Add(this.lblDen);
            this.pnlCongCu.Controls.Add(this.dtpTuNgay);
            this.pnlCongCu.Controls.Add(this.lblTu);
            this.pnlCongCu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCongCu.Location = new System.Drawing.Point(16, 16);
            this.pnlCongCu.Name = "pnlCongCu";
            this.pnlCongCu.Size = new System.Drawing.Size(1022, 84);
            this.pnlCongCu.TabIndex = 0;
            //
            // lblTongKet
            //
            this.lblTongKet.AutoSize = true;
            this.lblTongKet.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblTongKet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.lblTongKet.Location = new System.Drawing.Point(0, 54);
            this.lblTongKet.Name = "lblTongKet";
            this.lblTongKet.Size = new System.Drawing.Size(73, 19);
            this.lblTongKet.TabIndex = 7;
            this.lblTongKet.Text = "0 hóa đơn";
            //
            // btnLoc
            //
            this.btnLoc.Icon = "\uE721";
            this.btnLoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLoc.Location = new System.Drawing.Point(902, 2);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new System.Drawing.Size(120, 36);
            this.btnLoc.TabIndex = 6;
            this.btnLoc.Text = "Lọc";
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);
            //
            // txtTimKiem
            //
            this.txtTimKiem.GoiY = "Mã HĐ, bàn, khách, nhân viên...";
            this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiem.Location = new System.Drawing.Point(592, 1);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(298, 38);
            this.txtTimKiem.TabIndex = 5;
            this.txtTimKiem.TimKiem += new System.EventHandler(this.btnLoc_Click);
            //
            // cboTrangThai
            //
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Items.AddRange(new object[] {
            "Tất cả trạng thái",
            "Chưa thanh toán",
            "Đã thanh toán",
            "Đã hủy"});
            this.cboTrangThai.Location = new System.Drawing.Point(420, 6);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(160, 27);
            this.cboTrangThai.TabIndex = 4;
            this.cboTrangThai.SelectedIndexChanged += new System.EventHandler(this.btnLoc_Click);
            //
            // dtpDenNgay
            //
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(270, 6);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(130, 26);
            this.dtpDenNgay.TabIndex = 3;
            //
            // lblDen
            //
            this.lblDen.AutoSize = true;
            this.lblDen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDen.Location = new System.Drawing.Point(232, 9);
            this.lblDen.Name = "lblDen";
            this.lblDen.Size = new System.Drawing.Size(31, 19);
            this.lblDen.TabIndex = 2;
            this.lblDen.Text = "đến";
            //
            // dtpTuNgay
            //
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(90, 6);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(130, 26);
            this.dtpTuNgay.TabIndex = 1;
            //
            // lblTu
            //
            this.lblTu.AutoSize = true;
            this.lblTu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTu.Location = new System.Drawing.Point(0, 9);
            this.lblTu.Name = "lblTu";
            this.lblTu.Size = new System.Drawing.Size(84, 19);
            this.lblTu.TabIndex = 0;
            this.lblTu.Text = "Từ ngày";
            //
            // pnlChiTiet
            //
            this.pnlChiTiet.BackColor = System.Drawing.Color.White;
            this.pnlChiTiet.Controls.Add(this.dgvChiTiet);
            this.pnlChiTiet.Controls.Add(this.pnlChiTietDuoi);
            this.pnlChiTiet.Controls.Add(this.lblThongTin);
            this.pnlChiTiet.Controls.Add(this.lblMaHoaDon);
            this.pnlChiTiet.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlChiTiet.Location = new System.Drawing.Point(658, 100);
            this.pnlChiTiet.Name = "pnlChiTiet";
            this.pnlChiTiet.Padding = new System.Windows.Forms.Padding(14, 8, 14, 8);
            this.pnlChiTiet.Size = new System.Drawing.Size(350, 577);
            this.pnlChiTiet.TabIndex = 2;
            //
            // dgvChiTiet
            //
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.Location = new System.Drawing.Point(14, 180);
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.Size = new System.Drawing.Size(352, 209);
            this.dgvChiTiet.TabIndex = 2;
            //
            // pnlChiTietDuoi
            //
            this.pnlChiTietDuoi.Controls.Add(this.btnHuy);
            this.pnlChiTietDuoi.Controls.Add(this.btnIn);
            this.pnlChiTietDuoi.Controls.Add(this.lblTien);
            this.pnlChiTietDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChiTietDuoi.Location = new System.Drawing.Point(14, 389);
            this.pnlChiTietDuoi.Name = "pnlChiTietDuoi";
            this.pnlChiTietDuoi.Size = new System.Drawing.Size(352, 180);
            this.pnlChiTietDuoi.TabIndex = 3;
            //
            // btnHuy
            //
            this.btnHuy.Icon = "\uE711";
            this.btnHuy.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Nguy;
            this.btnHuy.Location = new System.Drawing.Point(164, 132);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(158, 40);
            this.btnHuy.TabIndex = 2;
            this.btnHuy.Text = "Hủy hóa đơn";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            //
            // btnIn
            //
            this.btnIn.Icon = "\uE749";
            this.btnIn.Location = new System.Drawing.Point(0, 132);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(158, 40);
            this.btnIn.TabIndex = 1;
            this.btnIn.Text = "Xem / In";
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            //
            // lblTien
            //
            this.lblTien.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTien.Location = new System.Drawing.Point(0, 8);
            this.lblTien.Name = "lblTien";
            this.lblTien.Size = new System.Drawing.Size(322, 116);
            this.lblTien.TabIndex = 0;
            //
            // lblThongTin
            //
            this.lblThongTin.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(36)))), ((int)(((byte)(32)))));
            this.lblThongTin.Location = new System.Drawing.Point(14, 44);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(352, 136);
            this.lblThongTin.TabIndex = 1;
            this.lblThongTin.Text = "Chọn một hóa đơn để xem chi tiết.";
            //
            // lblMaHoaDon
            //
            this.lblMaHoaDon.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMaHoaDon.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblMaHoaDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblMaHoaDon.Location = new System.Drawing.Point(14, 8);
            this.lblMaHoaDon.Name = "lblMaHoaDon";
            this.lblMaHoaDon.Size = new System.Drawing.Size(352, 36);
            this.lblMaHoaDon.TabIndex = 0;
            this.lblMaHoaDon.Text = "Chi tiết hóa đơn";
            this.lblMaHoaDon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlBang
            //
            this.pnlBang.Controls.Add(this.dgvHoaDon);
            this.pnlBang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBang.Location = new System.Drawing.Point(16, 100);
            this.pnlBang.Name = "pnlBang";
            this.pnlBang.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlBang.Size = new System.Drawing.Size(642, 577);
            this.pnlBang.TabIndex = 1;
            //
            // dgvHoaDon
            //
            this.dgvHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHoaDon.Location = new System.Drawing.Point(0, 0);
            this.dgvHoaDon.Name = "dgvHoaDon";
            this.dgvHoaDon.Size = new System.Drawing.Size(626, 577);
            this.dgvHoaDon.TabIndex = 0;
            this.dgvHoaDon.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvHoaDon_CellFormatting);
            this.dgvHoaDon.SelectionChanged += new System.EventHandler(this.dgvHoaDon_SelectionChanged);
            //
            // HoaDonForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1054, 693);
            this.Controls.Add(this.pnlBang);
            this.Controls.Add(this.pnlChiTiet);
            this.Controls.Add(this.pnlCongCu);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "HoaDonForm";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Hóa đơn";
            this.Load += new System.EventHandler(this.HoaDonForm_Load);
            this.pnlCongCu.ResumeLayout(false);
            this.pnlCongCu.PerformLayout();
            this.pnlChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.pnlChiTietDuoi.ResumeLayout(false);
            this.pnlBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlCongCu;
        private System.Windows.Forms.Label lblTu;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDen;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private QuanLyCaPhe.GUI.Controls.OTimKiem txtTimKiem;
        private QuanLyCaPhe.GUI.Controls.NutBam btnLoc;
        private System.Windows.Forms.Label lblTongKet;
        private System.Windows.Forms.Panel pnlChiTiet;
        private System.Windows.Forms.Label lblMaHoaDon;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.Panel pnlChiTietDuoi;
        private System.Windows.Forms.Label lblTien;
        private QuanLyCaPhe.GUI.Controls.NutBam btnIn;
        private QuanLyCaPhe.GUI.Controls.NutBam btnHuy;
        private System.Windows.Forms.Panel pnlBang;
        private System.Windows.Forms.DataGridView dgvHoaDon;
    }
}
