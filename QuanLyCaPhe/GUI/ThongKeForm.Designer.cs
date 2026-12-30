namespace QuanLyCaPhe.GUI
{
    partial class ThongKeForm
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
            this.btnXem = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.numNam = new System.Windows.Forms.NumericUpDown();
            this.lblNam = new System.Windows.Forms.Label();
            this.dtpDen = new System.Windows.Forms.DateTimePicker();
            this.lblDen = new System.Windows.Forms.Label();
            this.dtpTu = new System.Windows.Forms.DateTimePicker();
            this.lblTu = new System.Windows.Forms.Label();
            this.cboKieu = new System.Windows.Forms.ComboBox();
            this.tlpChinh = new System.Windows.Forms.TableLayoutPanel();
            this.tlpThe = new System.Windows.Forms.TableLayoutPanel();
            this.theDoanhThu = new QuanLyCaPhe.GUI.Controls.TheThongKe();
            this.theSoHoaDon = new QuanLyCaPhe.GUI.Controls.TheThongKe();
            this.theTrungBinh = new QuanLyCaPhe.GUI.Controls.TheThongKe();
            this.theNhapKho = new QuanLyCaPhe.GUI.Controls.TheThongKe();
            this.tlpDuoi = new System.Windows.Forms.TableLayoutPanel();
            this.bieuDo = new QuanLyCaPhe.GUI.Controls.BieuDoCot();
            this.pnlBang = new System.Windows.Forms.Panel();
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.dgvBanChay = new System.Windows.Forms.DataGridView();
            this.lblBanChay = new System.Windows.Forms.Label();
            this.pnlCongCu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).BeginInit();
            this.tlpChinh.SuspendLayout();
            this.tlpThe.SuspendLayout();
            this.tlpDuoi.SuspendLayout();
            this.pnlBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBanChay)).BeginInit();
            this.SuspendLayout();
            //
            // pnlCongCu
            //
            this.pnlCongCu.Controls.Add(this.btnXem);
            this.pnlCongCu.Controls.Add(this.numNam);
            this.pnlCongCu.Controls.Add(this.lblNam);
            this.pnlCongCu.Controls.Add(this.dtpDen);
            this.pnlCongCu.Controls.Add(this.lblDen);
            this.pnlCongCu.Controls.Add(this.dtpTu);
            this.pnlCongCu.Controls.Add(this.lblTu);
            this.pnlCongCu.Controls.Add(this.cboKieu);
            this.pnlCongCu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCongCu.Location = new System.Drawing.Point(16, 16);
            this.pnlCongCu.Name = "pnlCongCu";
            this.pnlCongCu.Size = new System.Drawing.Size(1022, 48);
            this.pnlCongCu.TabIndex = 0;
            //
            // btnXem
            //
            this.btnXem.Icon = "\uE9D2";
            this.btnXem.Location = new System.Drawing.Point(740, 1);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(130, 36);
            this.btnXem.TabIndex = 7;
            this.btnXem.Text = "Thống kê";
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            //
            // numNam
            //
            this.numNam.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numNam.Location = new System.Drawing.Point(650, 6);
            this.numNam.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.numNam.Minimum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.numNam.Name = "numNam";
            this.numNam.Size = new System.Drawing.Size(76, 26);
            this.numNam.TabIndex = 6;
            this.numNam.Value = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            //
            // lblNam
            //
            this.lblNam.AutoSize = true;
            this.lblNam.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNam.Location = new System.Drawing.Point(610, 9);
            this.lblNam.Name = "lblNam";
            this.lblNam.Size = new System.Drawing.Size(36, 19);
            this.lblNam.TabIndex = 5;
            this.lblNam.Text = "Năm";
            //
            // dtpDen
            //
            this.dtpDen.CustomFormat = "dd/MM/yyyy";
            this.dtpDen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpDen.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDen.Location = new System.Drawing.Point(460, 6);
            this.dtpDen.Name = "dtpDen";
            this.dtpDen.Size = new System.Drawing.Size(130, 26);
            this.dtpDen.TabIndex = 4;
            //
            // lblDen
            //
            this.lblDen.AutoSize = true;
            this.lblDen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDen.Location = new System.Drawing.Point(422, 9);
            this.lblDen.Name = "lblDen";
            this.lblDen.Size = new System.Drawing.Size(31, 19);
            this.lblDen.TabIndex = 3;
            this.lblDen.Text = "đến";
            //
            // dtpTu
            //
            this.dtpTu.CustomFormat = "dd/MM/yyyy";
            this.dtpTu.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpTu.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTu.Location = new System.Drawing.Point(280, 6);
            this.dtpTu.Name = "dtpTu";
            this.dtpTu.Size = new System.Drawing.Size(130, 26);
            this.dtpTu.TabIndex = 2;
            //
            // lblTu
            //
            this.lblTu.AutoSize = true;
            this.lblTu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTu.Location = new System.Drawing.Point(214, 9);
            this.lblTu.Name = "lblTu";
            this.lblTu.Size = new System.Drawing.Size(57, 19);
            this.lblTu.TabIndex = 1;
            this.lblTu.Text = "Từ ngày";
            //
            // cboKieu
            //
            this.cboKieu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKieu.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboKieu.FormattingEnabled = true;
            this.cboKieu.Items.AddRange(new object[] {
            "Doanh thu theo ngày",
            "Doanh thu theo tháng",
            "Doanh thu theo năm"});
            this.cboKieu.Location = new System.Drawing.Point(0, 5);
            this.cboKieu.Name = "cboKieu";
            this.cboKieu.Size = new System.Drawing.Size(200, 27);
            this.cboKieu.TabIndex = 0;
            this.cboKieu.SelectedIndexChanged += new System.EventHandler(this.cboKieu_SelectedIndexChanged);
            //
            // tlpChinh
            //
            this.tlpChinh.ColumnCount = 1;
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.Controls.Add(this.tlpThe, 0, 0);
            this.tlpChinh.Controls.Add(this.tlpDuoi, 0, 1);
            this.tlpChinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpChinh.Location = new System.Drawing.Point(16, 64);
            this.tlpChinh.Name = "tlpChinh";
            this.tlpChinh.RowCount = 2;
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.Size = new System.Drawing.Size(1022, 613);
            this.tlpChinh.TabIndex = 1;
            //
            // tlpThe
            //
            this.tlpThe.ColumnCount = 4;
            this.tlpThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpThe.Controls.Add(this.theDoanhThu, 0, 0);
            this.tlpThe.Controls.Add(this.theSoHoaDon, 1, 0);
            this.tlpThe.Controls.Add(this.theTrungBinh, 2, 0);
            this.tlpThe.Controls.Add(this.theNhapKho, 3, 0);
            this.tlpThe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpThe.Location = new System.Drawing.Point(0, 0);
            this.tlpThe.Margin = new System.Windows.Forms.Padding(0);
            this.tlpThe.Name = "tlpThe";
            this.tlpThe.RowCount = 1;
            this.tlpThe.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpThe.Size = new System.Drawing.Size(1022, 124);
            this.tlpThe.TabIndex = 0;
            //
            // theDoanhThu
            //
            this.theDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theDoanhThu.Icon = "\uE8C7";
            this.theDoanhThu.Location = new System.Drawing.Point(0, 4);
            this.theDoanhThu.Margin = new System.Windows.Forms.Padding(0, 4, 12, 8);
            this.theDoanhThu.MauNhan = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.theDoanhThu.MoTa = "Hóa đơn đã thanh toán";
            this.theDoanhThu.Name = "theDoanhThu";
            this.theDoanhThu.Size = new System.Drawing.Size(243, 112);
            this.theDoanhThu.TabIndex = 0;
            this.theDoanhThu.TieuDe = "Tổng doanh thu";
            //
            // theSoHoaDon
            //
            this.theSoHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theSoHoaDon.Icon = "\uE9F9";
            this.theSoHoaDon.Location = new System.Drawing.Point(261, 4);
            this.theSoHoaDon.Margin = new System.Windows.Forms.Padding(6, 4, 6, 8);
            this.theSoHoaDon.MauNhan = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.theSoHoaDon.MoTa = "Trong khoảng thống kê";
            this.theSoHoaDon.Name = "theSoHoaDon";
            this.theSoHoaDon.Size = new System.Drawing.Size(243, 112);
            this.theSoHoaDon.TabIndex = 1;
            this.theSoHoaDon.TieuDe = "Số hóa đơn";
            //
            // theTrungBinh
            //
            this.theTrungBinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theTrungBinh.Icon = "\uE9D2";
            this.theTrungBinh.Location = new System.Drawing.Point(516, 4);
            this.theTrungBinh.Margin = new System.Windows.Forms.Padding(6, 4, 6, 8);
            this.theTrungBinh.MauNhan = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.theTrungBinh.MoTa = "Doanh thu / số hóa đơn";
            this.theTrungBinh.Name = "theTrungBinh";
            this.theTrungBinh.Size = new System.Drawing.Size(243, 112);
            this.theTrungBinh.TabIndex = 2;
            this.theTrungBinh.TieuDe = "Trung bình mỗi hóa đơn";
            //
            // theNhapKho
            //
            this.theNhapKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theNhapKho.Icon = "\uE7B8";
            this.theNhapKho.Location = new System.Drawing.Point(777, 4);
            this.theNhapKho.Margin = new System.Windows.Forms.Padding(12, 4, 0, 8);
            this.theNhapKho.MauNhan = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(108)))), ((int)(((byte)(0)))));
            this.theNhapKho.MoTa = "Tổng tiền các phiếu nhập";
            this.theNhapKho.Name = "theNhapKho";
            this.theNhapKho.Size = new System.Drawing.Size(245, 112);
            this.theNhapKho.TabIndex = 3;
            this.theNhapKho.TieuDe = "Chi phí nhập kho";
            //
            // tlpDuoi
            //
            this.tlpDuoi.ColumnCount = 2;
            this.tlpDuoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpDuoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpDuoi.Controls.Add(this.bieuDo, 0, 0);
            this.tlpDuoi.Controls.Add(this.pnlBang, 1, 0);
            this.tlpDuoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDuoi.Location = new System.Drawing.Point(0, 124);
            this.tlpDuoi.Margin = new System.Windows.Forms.Padding(0);
            this.tlpDuoi.Name = "tlpDuoi";
            this.tlpDuoi.RowCount = 1;
            this.tlpDuoi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDuoi.Size = new System.Drawing.Size(1022, 489);
            this.tlpDuoi.TabIndex = 1;
            //
            // bieuDo
            //
            this.bieuDo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bieuDo.Location = new System.Drawing.Point(0, 0);
            this.bieuDo.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.bieuDo.Name = "bieuDo";
            this.bieuDo.Size = new System.Drawing.Size(584, 489);
            this.bieuDo.TabIndex = 0;
            this.bieuDo.TieuDe = "Biểu đồ doanh thu";
            //
            // pnlBang
            //
            this.pnlBang.BackColor = System.Drawing.Color.White;
            this.pnlBang.Controls.Add(this.dgvNhanVien);
            this.pnlBang.Controls.Add(this.lblNhanVien);
            this.pnlBang.Controls.Add(this.dgvBanChay);
            this.pnlBang.Controls.Add(this.lblBanChay);
            this.pnlBang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBang.Location = new System.Drawing.Point(600, 0);
            this.pnlBang.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlBang.Name = "pnlBang";
            this.pnlBang.Padding = new System.Windows.Forms.Padding(12, 4, 12, 12);
            this.pnlBang.Size = new System.Drawing.Size(422, 489);
            this.pnlBang.TabIndex = 1;
            //
            // dgvNhanVien
            //
            this.dgvNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNhanVien.Location = new System.Drawing.Point(12, 324);
            this.dgvNhanVien.Name = "dgvNhanVien";
            this.dgvNhanVien.Size = new System.Drawing.Size(398, 153);
            this.dgvNhanVien.TabIndex = 3;
            //
            // lblNhanVien
            //
            this.lblNhanVien.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNhanVien.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblNhanVien.Location = new System.Drawing.Point(12, 292);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(398, 32);
            this.lblNhanVien.TabIndex = 2;
            this.lblNhanVien.Text = "Doanh thu theo nhân viên";
            this.lblNhanVien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dgvBanChay
            //
            this.dgvBanChay.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvBanChay.Location = new System.Drawing.Point(12, 36);
            this.dgvBanChay.Name = "dgvBanChay";
            this.dgvBanChay.Size = new System.Drawing.Size(398, 256);
            this.dgvBanChay.TabIndex = 1;
            //
            // lblBanChay
            //
            this.lblBanChay.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBanChay.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblBanChay.Location = new System.Drawing.Point(12, 4);
            this.lblBanChay.Name = "lblBanChay";
            this.lblBanChay.Size = new System.Drawing.Size(398, 32);
            this.lblBanChay.TabIndex = 0;
            this.lblBanChay.Text = "Top 10 sản phẩm bán chạy";
            this.lblBanChay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // ThongKeForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1054, 693);
            this.Controls.Add(this.tlpChinh);
            this.Controls.Add(this.pnlCongCu);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ThongKeForm";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Thống kê";
            this.Load += new System.EventHandler(this.ThongKeForm_Load);
            this.pnlCongCu.ResumeLayout(false);
            this.pnlCongCu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).EndInit();
            this.tlpChinh.ResumeLayout(false);
            this.tlpThe.ResumeLayout(false);
            this.tlpDuoi.ResumeLayout(false);
            this.pnlBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBanChay)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlCongCu;
        private System.Windows.Forms.ComboBox cboKieu;
        private System.Windows.Forms.Label lblTu;
        private System.Windows.Forms.DateTimePicker dtpTu;
        private System.Windows.Forms.Label lblDen;
        private System.Windows.Forms.DateTimePicker dtpDen;
        private System.Windows.Forms.Label lblNam;
        private System.Windows.Forms.NumericUpDown numNam;
        private QuanLyCaPhe.GUI.Controls.NutBam btnXem;
        private System.Windows.Forms.TableLayoutPanel tlpChinh;
        private System.Windows.Forms.TableLayoutPanel tlpThe;
        private QuanLyCaPhe.GUI.Controls.TheThongKe theDoanhThu;
        private QuanLyCaPhe.GUI.Controls.TheThongKe theSoHoaDon;
        private QuanLyCaPhe.GUI.Controls.TheThongKe theTrungBinh;
        private QuanLyCaPhe.GUI.Controls.TheThongKe theNhapKho;
        private System.Windows.Forms.TableLayoutPanel tlpDuoi;
        private QuanLyCaPhe.GUI.Controls.BieuDoCot bieuDo;
        private System.Windows.Forms.Panel pnlBang;
        private System.Windows.Forms.Label lblBanChay;
        private System.Windows.Forms.DataGridView dgvBanChay;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.DataGridView dgvNhanVien;
    }
}
