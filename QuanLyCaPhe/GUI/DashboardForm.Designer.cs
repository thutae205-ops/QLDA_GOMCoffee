namespace QuanLyCaPhe.GUI
{
    partial class DashboardForm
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
            this.tlpThe = new System.Windows.Forms.TableLayoutPanel();
            this.theDoanhThu = new QuanLyCaPhe.GUI.Controls.TheThongKe();
            this.theHoaDon = new QuanLyCaPhe.GUI.Controls.TheThongKe();
            this.theBan = new QuanLyCaPhe.GUI.Controls.TheThongKe();
            this.theSanPham = new QuanLyCaPhe.GUI.Controls.TheThongKe();
            this.pnlCanhBao = new System.Windows.Forms.Panel();
            this.btnLamMoi = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnBanHang = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.lblCanhBao = new System.Windows.Forms.Label();
            this.tlpDuoi = new System.Windows.Forms.TableLayoutPanel();
            this.bieuDo = new QuanLyCaPhe.GUI.Controls.BieuDoCot();
            this.pnlHoaDon = new System.Windows.Forms.Panel();
            this.dgvHoaDon = new System.Windows.Forms.DataGridView();
            this.lblHoaDonGanDay = new System.Windows.Forms.Label();
            this.tlpChinh.SuspendLayout();
            this.tlpThe.SuspendLayout();
            this.pnlCanhBao.SuspendLayout();
            this.tlpDuoi.SuspendLayout();
            this.pnlHoaDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            this.SuspendLayout();
            //
            // tlpChinh
            //
            this.tlpChinh.ColumnCount = 1;
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.Controls.Add(this.tlpThe, 0, 0);
            this.tlpChinh.Controls.Add(this.pnlCanhBao, 0, 1);
            this.tlpChinh.Controls.Add(this.tlpDuoi, 0, 2);
            this.tlpChinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpChinh.Location = new System.Drawing.Point(16, 16);
            this.tlpChinh.Name = "tlpChinh";
            this.tlpChinh.RowCount = 3;
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChinh.Size = new System.Drawing.Size(1022, 661);
            this.tlpChinh.TabIndex = 0;
            //
            // tlpThe
            //
            this.tlpThe.ColumnCount = 4;
            this.tlpThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpThe.Controls.Add(this.theDoanhThu, 0, 0);
            this.tlpThe.Controls.Add(this.theHoaDon, 1, 0);
            this.tlpThe.Controls.Add(this.theBan, 2, 0);
            this.tlpThe.Controls.Add(this.theSanPham, 3, 0);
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
            this.theDoanhThu.TieuDe = "Doanh thu hôm nay";
            //
            // theHoaDon
            //
            this.theHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theHoaDon.Icon = "\uE9F9";
            this.theHoaDon.Location = new System.Drawing.Point(261, 4);
            this.theHoaDon.Margin = new System.Windows.Forms.Padding(6, 4, 6, 8);
            this.theHoaDon.MauNhan = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.theHoaDon.MoTa = "Trong ngày hôm nay";
            this.theHoaDon.Name = "theHoaDon";
            this.theHoaDon.Size = new System.Drawing.Size(243, 112);
            this.theHoaDon.TabIndex = 1;
            this.theHoaDon.TieuDe = "Số hóa đơn";
            //
            // theBan
            //
            this.theBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theBan.Icon = "\uE80A";
            this.theBan.Location = new System.Drawing.Point(516, 4);
            this.theBan.Margin = new System.Windows.Forms.Padding(6, 4, 6, 8);
            this.theBan.MauNhan = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(108)))), ((int)(((byte)(0)))));
            this.theBan.MoTa = "Bàn đang có khách";
            this.theBan.Name = "theBan";
            this.theBan.Size = new System.Drawing.Size(243, 112);
            this.theBan.TabIndex = 2;
            this.theBan.TieuDe = "Bàn đang phục vụ";
            //
            // theSanPham
            //
            this.theSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.theSanPham.Icon = "\uEC32";
            this.theSanPham.Location = new System.Drawing.Point(777, 4);
            this.theSanPham.Margin = new System.Windows.Forms.Padding(12, 4, 0, 8);
            this.theSanPham.MauNhan = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.theSanPham.MoTa = "Món đang kinh doanh";
            this.theSanPham.Name = "theSanPham";
            this.theSanPham.Size = new System.Drawing.Size(245, 112);
            this.theSanPham.TabIndex = 3;
            this.theSanPham.TieuDe = "Sản phẩm";
            //
            // pnlCanhBao
            //
            this.pnlCanhBao.Controls.Add(this.btnLamMoi);
            this.pnlCanhBao.Controls.Add(this.btnBanHang);
            this.pnlCanhBao.Controls.Add(this.lblCanhBao);
            this.pnlCanhBao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCanhBao.Location = new System.Drawing.Point(0, 124);
            this.pnlCanhBao.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCanhBao.Name = "pnlCanhBao";
            this.pnlCanhBao.Size = new System.Drawing.Size(1022, 56);
            this.pnlCanhBao.TabIndex = 1;
            //
            // btnLamMoi
            //
            this.btnLamMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLamMoi.Icon = "\uE72C";
            this.btnLamMoi.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnLamMoi.Location = new System.Drawing.Point(902, 6);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(120, 38);
            this.btnLamMoi.TabIndex = 2;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // btnBanHang
            //
            this.btnBanHang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBanHang.Icon = "\uE7BF";
            this.btnBanHang.Location = new System.Drawing.Point(756, 6);
            this.btnBanHang.Name = "btnBanHang";
            this.btnBanHang.Size = new System.Drawing.Size(140, 38);
            this.btnBanHang.TabIndex = 1;
            this.btnBanHang.Text = "Bán hàng";
            this.btnBanHang.Click += new System.EventHandler(this.btnBanHang_Click);
            //
            // lblCanhBao
            //
            this.lblCanhBao.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCanhBao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this.lblCanhBao.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblCanhBao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(87)))), ((int)(((byte)(0)))));
            this.lblCanhBao.Location = new System.Drawing.Point(0, 6);
            this.lblCanhBao.Name = "lblCanhBao";
            this.lblCanhBao.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblCanhBao.Size = new System.Drawing.Size(740, 38);
            this.lblCanhBao.TabIndex = 0;
            this.lblCanhBao.Text = "Cảnh báo";
            this.lblCanhBao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCanhBao.Visible = false;
            //
            // tlpDuoi
            //
            this.tlpDuoi.ColumnCount = 2;
            this.tlpDuoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpDuoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpDuoi.Controls.Add(this.bieuDo, 0, 0);
            this.tlpDuoi.Controls.Add(this.pnlHoaDon, 1, 0);
            this.tlpDuoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDuoi.Location = new System.Drawing.Point(0, 180);
            this.tlpDuoi.Margin = new System.Windows.Forms.Padding(0);
            this.tlpDuoi.Name = "tlpDuoi";
            this.tlpDuoi.RowCount = 1;
            this.tlpDuoi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDuoi.Size = new System.Drawing.Size(1022, 481);
            this.tlpDuoi.TabIndex = 2;
            //
            // bieuDo
            //
            this.bieuDo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bieuDo.Location = new System.Drawing.Point(0, 0);
            this.bieuDo.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.bieuDo.Name = "bieuDo";
            this.bieuDo.Size = new System.Drawing.Size(584, 481);
            this.bieuDo.TabIndex = 0;
            this.bieuDo.TieuDe = "Doanh thu 7 ngày gần nhất";
            //
            // pnlHoaDon
            //
            this.pnlHoaDon.BackColor = System.Drawing.Color.White;
            this.pnlHoaDon.Controls.Add(this.dgvHoaDon);
            this.pnlHoaDon.Controls.Add(this.lblHoaDonGanDay);
            this.pnlHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHoaDon.Location = new System.Drawing.Point(600, 0);
            this.pnlHoaDon.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlHoaDon.Name = "pnlHoaDon";
            this.pnlHoaDon.Padding = new System.Windows.Forms.Padding(14, 8, 14, 14);
            this.pnlHoaDon.Size = new System.Drawing.Size(422, 481);
            this.pnlHoaDon.TabIndex = 1;
            //
            // dgvHoaDon
            //
            this.dgvHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHoaDon.Location = new System.Drawing.Point(14, 48);
            this.dgvHoaDon.Name = "dgvHoaDon";
            this.dgvHoaDon.Size = new System.Drawing.Size(394, 419);
            this.dgvHoaDon.TabIndex = 1;
            //
            // lblHoaDonGanDay
            //
            this.lblHoaDonGanDay.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHoaDonGanDay.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblHoaDonGanDay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(36)))), ((int)(((byte)(32)))));
            this.lblHoaDonGanDay.Location = new System.Drawing.Point(14, 8);
            this.lblHoaDonGanDay.Name = "lblHoaDonGanDay";
            this.lblHoaDonGanDay.Size = new System.Drawing.Size(394, 40);
            this.lblHoaDonGanDay.TabIndex = 0;
            this.lblHoaDonGanDay.Text = "Hóa đơn gần đây";
            this.lblHoaDonGanDay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // DashboardForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1054, 693);
            this.Controls.Add(this.tlpChinh);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DashboardForm";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Tổng quan";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.tlpChinh.ResumeLayout(false);
            this.tlpThe.ResumeLayout(false);
            this.pnlCanhBao.ResumeLayout(false);
            this.tlpDuoi.ResumeLayout(false);
            this.pnlHoaDon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpChinh;
        private System.Windows.Forms.TableLayoutPanel tlpThe;
        private QuanLyCaPhe.GUI.Controls.TheThongKe theDoanhThu;
        private QuanLyCaPhe.GUI.Controls.TheThongKe theHoaDon;
        private QuanLyCaPhe.GUI.Controls.TheThongKe theBan;
        private QuanLyCaPhe.GUI.Controls.TheThongKe theSanPham;
        private System.Windows.Forms.Panel pnlCanhBao;
        private System.Windows.Forms.Label lblCanhBao;
        private QuanLyCaPhe.GUI.Controls.NutBam btnBanHang;
        private QuanLyCaPhe.GUI.Controls.NutBam btnLamMoi;
        private System.Windows.Forms.TableLayoutPanel tlpDuoi;
        private QuanLyCaPhe.GUI.Controls.BieuDoCot bieuDo;
        private System.Windows.Forms.Panel pnlHoaDon;
        private System.Windows.Forms.Label lblHoaDonGanDay;
        private System.Windows.Forms.DataGridView dgvHoaDon;
    }
}
