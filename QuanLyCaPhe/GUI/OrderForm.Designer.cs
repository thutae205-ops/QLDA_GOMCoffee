namespace QuanLyCaPhe.GUI
{
    partial class OrderForm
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
            this.pnlBan = new System.Windows.Forms.Panel();
            this.flpBan = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlBanTren = new System.Windows.Forms.Panel();
            this.lblChuThich = new System.Windows.Forms.Label();
            this.cboKhuVuc = new System.Windows.Forms.ComboBox();
            this.lblSoDoBan = new System.Windows.Forms.Label();
            this.pnlOrder = new System.Windows.Forms.Panel();
            this.dgvOrder = new System.Windows.Forms.DataGridView();
            this.pnlNutMon = new System.Windows.Forms.Panel();
            this.btnXoaMon = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnGiam = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnTang = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.pnlOrderDuoi = new System.Windows.Forms.Panel();
            this.btnDatBan = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnHuyHoaDon = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnGopBan = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnChuyenBan = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnThanhToan = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnLuuOrder = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.lblTongTienChu = new System.Windows.Forms.Label();
            this.lblSoMon = new System.Windows.Forms.Label();
            this.pnlOrderTren = new System.Windows.Forms.Panel();
            this.lblThongTinHoaDon = new System.Windows.Forms.Label();
            this.lblBanDangChon = new System.Windows.Forms.Label();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.flpMon = new System.Windows.Forms.FlowLayoutPanel();
            this.flpDanhMuc = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlMenuTren = new System.Windows.Forms.Panel();
            this.txtTimMon = new QuanLyCaPhe.GUI.Controls.OTimKiem();
            this.lblThucDon = new System.Windows.Forms.Label();
            this.pnlBan.SuspendLayout();
            this.pnlBanTren.SuspendLayout();
            this.pnlOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrder)).BeginInit();
            this.pnlNutMon.SuspendLayout();
            this.pnlOrderDuoi.SuspendLayout();
            this.pnlOrderTren.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.pnlMenuTren.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlBan
            //
            this.pnlBan.BackColor = System.Drawing.Color.White;
            this.pnlBan.Controls.Add(this.flpBan);
            this.pnlBan.Controls.Add(this.pnlBanTren);
            this.pnlBan.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBan.Location = new System.Drawing.Point(12, 12);
            this.pnlBan.Name = "pnlBan";
            this.pnlBan.Size = new System.Drawing.Size(250, 669);
            this.pnlBan.TabIndex = 0;
            //
            // flpBan
            //
            this.flpBan.AutoScroll = true;
            this.flpBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBan.Location = new System.Drawing.Point(0, 104);
            this.flpBan.Name = "flpBan";
            this.flpBan.Padding = new System.Windows.Forms.Padding(6, 0, 0, 6);
            this.flpBan.Size = new System.Drawing.Size(250, 565);
            this.flpBan.TabIndex = 1;
            //
            // pnlBanTren
            //
            this.pnlBanTren.Controls.Add(this.lblChuThich);
            this.pnlBanTren.Controls.Add(this.cboKhuVuc);
            this.pnlBanTren.Controls.Add(this.lblSoDoBan);
            this.pnlBanTren.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBanTren.Location = new System.Drawing.Point(0, 0);
            this.pnlBanTren.Name = "pnlBanTren";
            this.pnlBanTren.Size = new System.Drawing.Size(250, 118);
            this.pnlBanTren.TabIndex = 0;
            //
            // lblChuThich
            //
            this.lblChuThich.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblChuThich.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblChuThich.Location = new System.Drawing.Point(12, 78);
            this.lblChuThich.Name = "lblChuThich";
            this.lblChuThich.Size = new System.Drawing.Size(230, 34);
            this.lblChuThich.TabIndex = 2;
            this.lblChuThich.Text = "Xanh: bàn trống • Cam: đã đặt trước • Nâu: đang có khách";
            //
            // cboKhuVuc
            //
            this.cboKhuVuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhuVuc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboKhuVuc.FormattingEnabled = true;
            this.cboKhuVuc.Location = new System.Drawing.Point(12, 44);
            this.cboKhuVuc.Name = "cboKhuVuc";
            this.cboKhuVuc.Size = new System.Drawing.Size(226, 25);
            this.cboKhuVuc.TabIndex = 1;
            this.cboKhuVuc.SelectedIndexChanged += new System.EventHandler(this.cboKhuVuc_SelectedIndexChanged);
            //
            // lblSoDoBan
            //
            this.lblSoDoBan.AutoSize = true;
            this.lblSoDoBan.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblSoDoBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblSoDoBan.Location = new System.Drawing.Point(10, 12);
            this.lblSoDoBan.Name = "lblSoDoBan";
            this.lblSoDoBan.Size = new System.Drawing.Size(83, 21);
            this.lblSoDoBan.TabIndex = 0;
            this.lblSoDoBan.Text = "Sơ đồ bàn";
            //
            // pnlOrder
            //
            this.pnlOrder.BackColor = System.Drawing.Color.White;
            this.pnlOrder.Controls.Add(this.dgvOrder);
            this.pnlOrder.Controls.Add(this.pnlNutMon);
            this.pnlOrder.Controls.Add(this.pnlOrderDuoi);
            this.pnlOrder.Controls.Add(this.pnlOrderTren);
            this.pnlOrder.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlOrder.Location = new System.Drawing.Point(662, 12);
            this.pnlOrder.Name = "pnlOrder";
            this.pnlOrder.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.pnlOrder.Size = new System.Drawing.Size(380, 669);
            this.pnlOrder.TabIndex = 2;
            //
            // dgvOrder
            //
            this.dgvOrder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrder.Location = new System.Drawing.Point(12, 70);
            this.dgvOrder.Name = "dgvOrder";
            this.dgvOrder.Size = new System.Drawing.Size(356, 333);
            this.dgvOrder.TabIndex = 1;
            //
            // pnlNutMon
            //
            this.pnlNutMon.Controls.Add(this.btnXoaMon);
            this.pnlNutMon.Controls.Add(this.btnGiam);
            this.pnlNutMon.Controls.Add(this.btnTang);
            this.pnlNutMon.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlNutMon.Location = new System.Drawing.Point(12, 403);
            this.pnlNutMon.Name = "pnlNutMon";
            this.pnlNutMon.Size = new System.Drawing.Size(356, 50);
            this.pnlNutMon.TabIndex = 2;
            //
            // btnXoaMon
            //
            this.btnXoaMon.Icon = "\uE74D";
            this.btnXoaMon.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnXoaMon.Location = new System.Drawing.Point(196, 6);
            this.btnXoaMon.Name = "btnXoaMon";
            this.btnXoaMon.Size = new System.Drawing.Size(160, 38);
            this.btnXoaMon.TabIndex = 2;
            this.btnXoaMon.Text = "Xóa món";
            this.btnXoaMon.Click += new System.EventHandler(this.btnXoaMon_Click);
            //
            // btnGiam
            //
            this.btnGiam.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnGiam.Location = new System.Drawing.Point(98, 6);
            this.btnGiam.Name = "btnGiam";
            this.btnGiam.Size = new System.Drawing.Size(90, 38);
            this.btnGiam.TabIndex = 1;
            this.btnGiam.Text = "− 1";
            this.btnGiam.Click += new System.EventHandler(this.btnGiam_Click);
            //
            // btnTang
            //
            this.btnTang.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnTang.Location = new System.Drawing.Point(0, 6);
            this.btnTang.Name = "btnTang";
            this.btnTang.Size = new System.Drawing.Size(90, 38);
            this.btnTang.TabIndex = 0;
            this.btnTang.Text = "+ 1";
            this.btnTang.Click += new System.EventHandler(this.btnTang_Click);
            //
            // pnlOrderDuoi
            //
            this.pnlOrderDuoi.Controls.Add(this.btnDatBan);
            this.pnlOrderDuoi.Controls.Add(this.btnHuyHoaDon);
            this.pnlOrderDuoi.Controls.Add(this.btnGopBan);
            this.pnlOrderDuoi.Controls.Add(this.btnChuyenBan);
            this.pnlOrderDuoi.Controls.Add(this.btnThanhToan);
            this.pnlOrderDuoi.Controls.Add(this.btnLuuOrder);
            this.pnlOrderDuoi.Controls.Add(this.lblTongTien);
            this.pnlOrderDuoi.Controls.Add(this.lblTongTienChu);
            this.pnlOrderDuoi.Controls.Add(this.lblSoMon);
            this.pnlOrderDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlOrderDuoi.Location = new System.Drawing.Point(12, 453);
            this.pnlOrderDuoi.Name = "pnlOrderDuoi";
            this.pnlOrderDuoi.Size = new System.Drawing.Size(356, 216);
            this.pnlOrderDuoi.TabIndex = 3;
            this.pnlOrderDuoi.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlOrderDuoi_Paint);
            //
            // btnDatBan
            //
            this.btnDatBan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnDatBan.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnDatBan.Location = new System.Drawing.Point(240, 166);
            this.btnDatBan.Name = "btnDatBan";
            this.btnDatBan.Size = new System.Drawing.Size(116, 38);
            this.btnDatBan.TabIndex = 5;
            this.btnDatBan.Text = "Đặt bàn";
            this.btnDatBan.Click += new System.EventHandler(this.btnDatBan_Click);
            //
            // btnHuyHoaDon
            //
            this.btnHuyHoaDon.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnHuyHoaDon.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnHuyHoaDon.Location = new System.Drawing.Point(120, 166);
            this.btnHuyHoaDon.Name = "btnHuyHoaDon";
            this.btnHuyHoaDon.Size = new System.Drawing.Size(114, 38);
            this.btnHuyHoaDon.TabIndex = 4;
            this.btnHuyHoaDon.Text = "Hủy hóa đơn";
            this.btnHuyHoaDon.Click += new System.EventHandler(this.btnHuyHoaDon_Click);
            //
            // btnGopBan
            //
            this.btnGopBan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnGopBan.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnGopBan.Location = new System.Drawing.Point(0, 166);
            this.btnGopBan.Name = "btnGopBan";
            this.btnGopBan.Size = new System.Drawing.Size(114, 38);
            this.btnGopBan.TabIndex = 3;
            this.btnGopBan.Text = "Gộp bàn";
            this.btnGopBan.Click += new System.EventHandler(this.btnGopBan_Click);
            //
            // btnChuyenBan
            //
            this.btnChuyenBan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnChuyenBan.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnChuyenBan.Location = new System.Drawing.Point(0, 122);
            this.btnChuyenBan.Name = "btnChuyenBan";
            this.btnChuyenBan.Size = new System.Drawing.Size(114, 38);
            this.btnChuyenBan.TabIndex = 2;
            this.btnChuyenBan.Text = "Chuyển bàn";
            this.btnChuyenBan.Click += new System.EventHandler(this.btnChuyenBan_Click);
            //
            // btnThanhToan
            //
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnThanhToan.Icon = "\uE8C7";
            this.btnThanhToan.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.ThanhCong;
            this.btnThanhToan.Location = new System.Drawing.Point(120, 74);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(236, 86);
            this.btnThanhToan.TabIndex = 1;
            this.btnThanhToan.Text = "Thanh toán";
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            //
            // btnLuuOrder
            //
            this.btnLuuOrder.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnLuuOrder.Icon = "\uE73E";
            this.btnLuuOrder.Location = new System.Drawing.Point(0, 74);
            this.btnLuuOrder.Name = "btnLuuOrder";
            this.btnLuuOrder.Size = new System.Drawing.Size(114, 42);
            this.btnLuuOrder.TabIndex = 0;
            this.btnLuuOrder.Text = "Lưu order";
            this.btnLuuOrder.Click += new System.EventHandler(this.btnLuuOrder_Click);
            //
            // lblTongTien
            //
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.lblTongTien.Location = new System.Drawing.Point(140, 30);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(216, 36);
            this.lblTongTien.TabIndex = 8;
            this.lblTongTien.Text = "0 đ";
            this.lblTongTien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblTongTienChu
            //
            this.lblTongTienChu.AutoSize = true;
            this.lblTongTienChu.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblTongTienChu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(36)))), ((int)(((byte)(32)))));
            this.lblTongTienChu.Location = new System.Drawing.Point(0, 38);
            this.lblTongTienChu.Name = "lblTongTienChu";
            this.lblTongTienChu.Size = new System.Drawing.Size(75, 20);
            this.lblTongTienChu.TabIndex = 7;
            this.lblTongTienChu.Text = "Tổng tiền";
            //
            // lblSoMon
            //
            this.lblSoMon.AutoSize = true;
            this.lblSoMon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSoMon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblSoMon.Location = new System.Drawing.Point(0, 10);
            this.lblSoMon.Name = "lblSoMon";
            this.lblSoMon.Size = new System.Drawing.Size(65, 17);
            this.lblSoMon.TabIndex = 6;
            this.lblSoMon.Text = "0 món";
            //
            // pnlOrderTren
            //
            this.pnlOrderTren.Controls.Add(this.lblThongTinHoaDon);
            this.pnlOrderTren.Controls.Add(this.lblBanDangChon);
            this.pnlOrderTren.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrderTren.Location = new System.Drawing.Point(12, 0);
            this.pnlOrderTren.Name = "pnlOrderTren";
            this.pnlOrderTren.Size = new System.Drawing.Size(356, 70);
            this.pnlOrderTren.TabIndex = 0;
            //
            // lblThongTinHoaDon
            //
            this.lblThongTinHoaDon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblThongTinHoaDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblThongTinHoaDon.Location = new System.Drawing.Point(0, 42);
            this.lblThongTinHoaDon.Name = "lblThongTinHoaDon";
            this.lblThongTinHoaDon.Size = new System.Drawing.Size(356, 20);
            this.lblThongTinHoaDon.TabIndex = 1;
            this.lblThongTinHoaDon.Text = "Chọn một bàn trên sơ đồ để bắt đầu gọi món";
            //
            // lblBanDangChon
            //
            this.lblBanDangChon.AutoSize = true;
            this.lblBanDangChon.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblBanDangChon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblBanDangChon.Location = new System.Drawing.Point(-2, 12);
            this.lblBanDangChon.Name = "lblBanDangChon";
            this.lblBanDangChon.Size = new System.Drawing.Size(118, 25);
            this.lblBanDangChon.TabIndex = 0;
            this.lblBanDangChon.Text = "Chưa chọn bàn";
            //
            // pnlMenu
            //
            this.pnlMenu.Controls.Add(this.flpMon);
            this.pnlMenu.Controls.Add(this.flpDanhMuc);
            this.pnlMenu.Controls.Add(this.pnlMenuTren);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenu.Location = new System.Drawing.Point(262, 12);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.pnlMenu.Size = new System.Drawing.Size(400, 669);
            this.pnlMenu.TabIndex = 1;
            //
            // flpMon
            //
            this.flpMon.AutoScroll = true;
            this.flpMon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMon.Location = new System.Drawing.Point(12, 136);
            this.flpMon.Name = "flpMon";
            this.flpMon.Size = new System.Drawing.Size(376, 533);
            this.flpMon.TabIndex = 2;
            //
            // flpDanhMuc
            //
            this.flpDanhMuc.AutoScroll = false;
            this.flpDanhMuc.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpDanhMuc.Location = new System.Drawing.Point(12, 52);
            this.flpDanhMuc.Name = "flpDanhMuc";
            this.flpDanhMuc.Size = new System.Drawing.Size(376, 84);
            this.flpDanhMuc.TabIndex = 1;
            //
            // pnlMenuTren
            //
            this.pnlMenuTren.Controls.Add(this.txtTimMon);
            this.pnlMenuTren.Controls.Add(this.lblThucDon);
            this.pnlMenuTren.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMenuTren.Location = new System.Drawing.Point(12, 0);
            this.pnlMenuTren.Name = "pnlMenuTren";
            this.pnlMenuTren.Size = new System.Drawing.Size(376, 52);
            this.pnlMenuTren.TabIndex = 0;
            //
            // txtTimMon
            //
            this.txtTimMon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimMon.GoiY = "Tìm món...";
            this.txtTimMon.Location = new System.Drawing.Point(96, 6);
            this.txtTimMon.Name = "txtTimMon";
            this.txtTimMon.Size = new System.Drawing.Size(280, 38);
            this.txtTimMon.TabIndex = 1;
            this.txtTimMon.TimKiem += new System.EventHandler(this.txtTimMon_TimKiem);
            //
            // lblThucDon
            //
            this.lblThucDon.AutoSize = true;
            this.lblThucDon.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblThucDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblThucDon.Location = new System.Drawing.Point(0, 14);
            this.lblThucDon.Name = "lblThucDon";
            this.lblThucDon.Size = new System.Drawing.Size(79, 21);
            this.lblThucDon.TabIndex = 0;
            this.lblThucDon.Text = "Thực đơn";
            //
            // OrderForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1054, 693);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.pnlOrder);
            this.Controls.Add(this.pnlBan);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "OrderForm";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Text = "Bán hàng";
            this.Load += new System.EventHandler(this.OrderForm_Load);
            this.pnlBan.ResumeLayout(false);
            this.pnlBanTren.ResumeLayout(false);
            this.pnlBanTren.PerformLayout();
            this.pnlOrder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrder)).EndInit();
            this.pnlNutMon.ResumeLayout(false);
            this.pnlOrderDuoi.ResumeLayout(false);
            this.pnlOrderDuoi.PerformLayout();
            this.pnlOrderTren.ResumeLayout(false);
            this.pnlOrderTren.PerformLayout();
            this.pnlMenu.ResumeLayout(false);
            this.pnlMenuTren.ResumeLayout(false);
            this.pnlMenuTren.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBan;
        private System.Windows.Forms.Panel pnlBanTren;
        private System.Windows.Forms.Label lblSoDoBan;
        private System.Windows.Forms.ComboBox cboKhuVuc;
        private System.Windows.Forms.Label lblChuThich;
        private System.Windows.Forms.FlowLayoutPanel flpBan;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Panel pnlMenuTren;
        private System.Windows.Forms.Label lblThucDon;
        private QuanLyCaPhe.GUI.Controls.OTimKiem txtTimMon;
        private System.Windows.Forms.FlowLayoutPanel flpDanhMuc;
        private System.Windows.Forms.FlowLayoutPanel flpMon;
        private System.Windows.Forms.Panel pnlOrder;
        private System.Windows.Forms.Panel pnlOrderTren;
        private System.Windows.Forms.Label lblBanDangChon;
        private System.Windows.Forms.Label lblThongTinHoaDon;
        private System.Windows.Forms.DataGridView dgvOrder;
        private System.Windows.Forms.Panel pnlNutMon;
        private QuanLyCaPhe.GUI.Controls.NutBam btnTang;
        private QuanLyCaPhe.GUI.Controls.NutBam btnGiam;
        private QuanLyCaPhe.GUI.Controls.NutBam btnXoaMon;
        private System.Windows.Forms.Panel pnlOrderDuoi;
        private System.Windows.Forms.Label lblSoMon;
        private System.Windows.Forms.Label lblTongTienChu;
        private System.Windows.Forms.Label lblTongTien;
        private QuanLyCaPhe.GUI.Controls.NutBam btnLuuOrder;
        private QuanLyCaPhe.GUI.Controls.NutBam btnThanhToan;
        private QuanLyCaPhe.GUI.Controls.NutBam btnChuyenBan;
        private QuanLyCaPhe.GUI.Controls.NutBam btnGopBan;
        private QuanLyCaPhe.GUI.Controls.NutBam btnHuyHoaDon;
        private QuanLyCaPhe.GUI.Controls.NutBam btnDatBan;
    }
}
