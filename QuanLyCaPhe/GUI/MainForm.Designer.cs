namespace QuanLyCaPhe.GUI
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.flpMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.mnuTongQuan = new QuanLyCaPhe.GUI.Controls.MenuButton();
            this.mnuBanHang = new QuanLyCaPhe.GUI.Controls.MenuButton();
            this.mnuHoaDon = new QuanLyCaPhe.GUI.Controls.MenuButton();
            this.mnuKhachHang = new QuanLyCaPhe.GUI.Controls.MenuButton();
            this.mnuBan = new QuanLyCaPhe.GUI.Controls.MenuButton();
            this.mnuDanhMuc = new QuanLyCaPhe.GUI.Controls.MenuButton();
            this.mnuSanPham = new QuanLyCaPhe.GUI.Controls.MenuButton();
            this.mnuKhuyenMai = new QuanLyCaPhe.GUI.Controls.MenuButton();
            this.mnuNguyenLieu = new QuanLyCaPhe.GUI.Controls.MenuButton();
            this.mnuNhapKho = new QuanLyCaPhe.GUI.Controls.MenuButton();
            this.mnuNhanVien = new QuanLyCaPhe.GUI.Controls.MenuButton();
            this.mnuTaiKhoan = new QuanLyCaPhe.GUI.Controls.MenuButton();
            this.mnuThongKe = new QuanLyCaPhe.GUI.Controls.MenuButton();
            this.pnlSidebarDuoi = new System.Windows.Forms.Panel();
            this.mnuDoiMatKhau = new QuanLyCaPhe.GUI.Controls.MenuButton();
            this.mnuDangXuat = new QuanLyCaPhe.GUI.Controls.MenuButton();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.lblTenQuan = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.lblTenNguoiDung = new System.Windows.Forms.Label();
            this.lblAvatar = new System.Windows.Forms.Label();
            this.lblThoiGian = new System.Windows.Forms.Label();
            this.lblTieuDeTrang = new System.Windows.Forms.Label();
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.tmrDongHo = new System.Windows.Forms.Timer(this.components);
            this.pnlSidebar.SuspendLayout();
            this.flpMenu.SuspendLayout();
            this.pnlSidebarDuoi.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlSidebar
            //
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.pnlSidebar.Controls.Add(this.flpMenu);
            this.pnlSidebar.Controls.Add(this.pnlSidebarDuoi);
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(230, 761);
            this.pnlSidebar.TabIndex = 0;
            //
            // flpMenu
            //
            this.flpMenu.AutoScroll = true;
            this.flpMenu.Controls.Add(this.mnuTongQuan);
            this.flpMenu.Controls.Add(this.mnuBanHang);
            this.flpMenu.Controls.Add(this.mnuHoaDon);
            this.flpMenu.Controls.Add(this.mnuKhachHang);
            this.flpMenu.Controls.Add(this.mnuBan);
            this.flpMenu.Controls.Add(this.mnuDanhMuc);
            this.flpMenu.Controls.Add(this.mnuSanPham);
            this.flpMenu.Controls.Add(this.mnuKhuyenMai);
            this.flpMenu.Controls.Add(this.mnuNguyenLieu);
            this.flpMenu.Controls.Add(this.mnuNhapKho);
            this.flpMenu.Controls.Add(this.mnuNhanVien);
            this.flpMenu.Controls.Add(this.mnuTaiKhoan);
            this.flpMenu.Controls.Add(this.mnuThongKe);
            this.flpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMenu.Location = new System.Drawing.Point(0, 110);
            this.flpMenu.Name = "flpMenu";
            this.flpMenu.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flpMenu.Size = new System.Drawing.Size(230, 551);
            this.flpMenu.TabIndex = 1;
            this.flpMenu.WrapContents = false;
            this.flpMenu.ClientSizeChanged += new System.EventHandler(this.flpMenu_ClientSizeChanged);
            //
            // mnuTongQuan
            //
            this.mnuTongQuan.Icon = "\uE80F";
            this.mnuTongQuan.Location = new System.Drawing.Point(0, 8);
            this.mnuTongQuan.Margin = new System.Windows.Forms.Padding(0);
            this.mnuTongQuan.Name = "mnuTongQuan";
            this.mnuTongQuan.Size = new System.Drawing.Size(230, 38);
            this.mnuTongQuan.TabIndex = 0;
            this.mnuTongQuan.Tag = "TongQuan";
            this.mnuTongQuan.Text = "Tổng quan";
            this.mnuTongQuan.Click += new System.EventHandler(this.Menu_Click);
            //
            // mnuBanHang
            //
            this.mnuBanHang.Icon = "\uE7BF";
            this.mnuBanHang.Location = new System.Drawing.Point(0, 48);
            this.mnuBanHang.Margin = new System.Windows.Forms.Padding(0);
            this.mnuBanHang.Name = "mnuBanHang";
            this.mnuBanHang.Size = new System.Drawing.Size(230, 38);
            this.mnuBanHang.TabIndex = 1;
            this.mnuBanHang.Tag = "BanHang";
            this.mnuBanHang.Text = "Bán hàng";
            this.mnuBanHang.Click += new System.EventHandler(this.Menu_Click);
            //
            // mnuHoaDon
            //
            this.mnuHoaDon.Icon = "\uE9F9";
            this.mnuHoaDon.Location = new System.Drawing.Point(0, 88);
            this.mnuHoaDon.Margin = new System.Windows.Forms.Padding(0);
            this.mnuHoaDon.Name = "mnuHoaDon";
            this.mnuHoaDon.Size = new System.Drawing.Size(230, 38);
            this.mnuHoaDon.TabIndex = 2;
            this.mnuHoaDon.Tag = "HoaDon";
            this.mnuHoaDon.Text = "Hóa đơn";
            this.mnuHoaDon.Click += new System.EventHandler(this.Menu_Click);
            //
            // mnuKhachHang
            //
            this.mnuKhachHang.Icon = "\uE716";
            this.mnuKhachHang.Location = new System.Drawing.Point(0, 128);
            this.mnuKhachHang.Margin = new System.Windows.Forms.Padding(0);
            this.mnuKhachHang.Name = "mnuKhachHang";
            this.mnuKhachHang.Size = new System.Drawing.Size(230, 38);
            this.mnuKhachHang.TabIndex = 3;
            this.mnuKhachHang.Tag = "KhachHang";
            this.mnuKhachHang.Text = "Khách hàng";
            this.mnuKhachHang.Click += new System.EventHandler(this.Menu_Click);
            //
            // mnuBan
            //
            this.mnuBan.Icon = "\uE80A";
            this.mnuBan.Location = new System.Drawing.Point(0, 168);
            this.mnuBan.Margin = new System.Windows.Forms.Padding(0);
            this.mnuBan.Name = "mnuBan";
            this.mnuBan.Size = new System.Drawing.Size(230, 38);
            this.mnuBan.TabIndex = 4;
            this.mnuBan.Tag = "Ban";
            this.mnuBan.Text = "Quản lý bàn";
            this.mnuBan.Click += new System.EventHandler(this.Menu_Click);
            //
            // mnuDanhMuc
            //
            this.mnuDanhMuc.Icon = "\uE8FD";
            this.mnuDanhMuc.Location = new System.Drawing.Point(0, 208);
            this.mnuDanhMuc.Margin = new System.Windows.Forms.Padding(0);
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Size = new System.Drawing.Size(230, 38);
            this.mnuDanhMuc.TabIndex = 5;
            this.mnuDanhMuc.Tag = "DanhMuc";
            this.mnuDanhMuc.Text = "Danh mục";
            this.mnuDanhMuc.Click += new System.EventHandler(this.Menu_Click);
            //
            // mnuSanPham
            //
            this.mnuSanPham.Icon = "\uEC32";
            this.mnuSanPham.Location = new System.Drawing.Point(0, 248);
            this.mnuSanPham.Margin = new System.Windows.Forms.Padding(0);
            this.mnuSanPham.Name = "mnuSanPham";
            this.mnuSanPham.Size = new System.Drawing.Size(230, 38);
            this.mnuSanPham.TabIndex = 6;
            this.mnuSanPham.Tag = "SanPham";
            this.mnuSanPham.Text = "Sản phẩm";
            this.mnuSanPham.Click += new System.EventHandler(this.Menu_Click);
            //
            // mnuKhuyenMai
            //
            this.mnuKhuyenMai.Icon = "\uE8EC";
            this.mnuKhuyenMai.Location = new System.Drawing.Point(0, 288);
            this.mnuKhuyenMai.Margin = new System.Windows.Forms.Padding(0);
            this.mnuKhuyenMai.Name = "mnuKhuyenMai";
            this.mnuKhuyenMai.Size = new System.Drawing.Size(230, 38);
            this.mnuKhuyenMai.TabIndex = 7;
            this.mnuKhuyenMai.Tag = "KhuyenMai";
            this.mnuKhuyenMai.Text = "Khuyến mãi";
            this.mnuKhuyenMai.Click += new System.EventHandler(this.Menu_Click);
            //
            // mnuNguyenLieu
            //
            this.mnuNguyenLieu.Icon = "\uE7B8";
            this.mnuNguyenLieu.Location = new System.Drawing.Point(0, 328);
            this.mnuNguyenLieu.Margin = new System.Windows.Forms.Padding(0);
            this.mnuNguyenLieu.Name = "mnuNguyenLieu";
            this.mnuNguyenLieu.Size = new System.Drawing.Size(230, 38);
            this.mnuNguyenLieu.TabIndex = 8;
            this.mnuNguyenLieu.Tag = "NguyenLieu";
            this.mnuNguyenLieu.Text = "Nguyên liệu";
            this.mnuNguyenLieu.Click += new System.EventHandler(this.Menu_Click);
            //
            // mnuNhapKho
            //
            this.mnuNhapKho.Icon = "\uE8F4";
            this.mnuNhapKho.Location = new System.Drawing.Point(0, 368);
            this.mnuNhapKho.Margin = new System.Windows.Forms.Padding(0);
            this.mnuNhapKho.Name = "mnuNhapKho";
            this.mnuNhapKho.Size = new System.Drawing.Size(230, 38);
            this.mnuNhapKho.TabIndex = 9;
            this.mnuNhapKho.Tag = "NhapKho";
            this.mnuNhapKho.Text = "Nhập kho";
            this.mnuNhapKho.Click += new System.EventHandler(this.Menu_Click);
            //
            // mnuNhanVien
            //
            this.mnuNhanVien.Icon = "\uE8D4";
            this.mnuNhanVien.Location = new System.Drawing.Point(0, 408);
            this.mnuNhanVien.Margin = new System.Windows.Forms.Padding(0);
            this.mnuNhanVien.Name = "mnuNhanVien";
            this.mnuNhanVien.Size = new System.Drawing.Size(230, 38);
            this.mnuNhanVien.TabIndex = 10;
            this.mnuNhanVien.Tag = "NhanVien";
            this.mnuNhanVien.Text = "Nhân viên";
            this.mnuNhanVien.Click += new System.EventHandler(this.Menu_Click);
            //
            // mnuTaiKhoan
            //
            this.mnuTaiKhoan.Icon = "\uE8D7";
            this.mnuTaiKhoan.Location = new System.Drawing.Point(0, 448);
            this.mnuTaiKhoan.Margin = new System.Windows.Forms.Padding(0);
            this.mnuTaiKhoan.Name = "mnuTaiKhoan";
            this.mnuTaiKhoan.Size = new System.Drawing.Size(230, 38);
            this.mnuTaiKhoan.TabIndex = 11;
            this.mnuTaiKhoan.Tag = "TaiKhoan";
            this.mnuTaiKhoan.Text = "Tài khoản";
            this.mnuTaiKhoan.Click += new System.EventHandler(this.Menu_Click);
            //
            // mnuThongKe
            //
            this.mnuThongKe.Icon = "\uE9D2";
            this.mnuThongKe.Location = new System.Drawing.Point(0, 488);
            this.mnuThongKe.Margin = new System.Windows.Forms.Padding(0);
            this.mnuThongKe.Name = "mnuThongKe";
            this.mnuThongKe.Size = new System.Drawing.Size(230, 38);
            this.mnuThongKe.TabIndex = 12;
            this.mnuThongKe.Tag = "ThongKe";
            this.mnuThongKe.Text = "Thống kê";
            this.mnuThongKe.Click += new System.EventHandler(this.Menu_Click);
            //
            // pnlSidebarDuoi
            //
            this.pnlSidebarDuoi.Controls.Add(this.mnuDoiMatKhau);
            this.pnlSidebarDuoi.Controls.Add(this.mnuDangXuat);
            this.pnlSidebarDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSidebarDuoi.Location = new System.Drawing.Point(0, 661);
            this.pnlSidebarDuoi.Name = "pnlSidebarDuoi";
            this.pnlSidebarDuoi.Size = new System.Drawing.Size(230, 90);
            this.pnlSidebarDuoi.TabIndex = 2;
            //
            // mnuDoiMatKhau
            //
            this.mnuDoiMatKhau.Icon = "\uE72E";
            this.mnuDoiMatKhau.Location = new System.Drawing.Point(0, 4);
            this.mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            this.mnuDoiMatKhau.Size = new System.Drawing.Size(230, 38);
            this.mnuDoiMatKhau.TabIndex = 0;
            this.mnuDoiMatKhau.Text = "Đổi mật khẩu";
            this.mnuDoiMatKhau.Click += new System.EventHandler(this.mnuDoiMatKhau_Click);
            //
            // mnuDangXuat
            //
            this.mnuDangXuat.Icon = "\uE7E8";
            this.mnuDangXuat.Location = new System.Drawing.Point(0, 46);
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Size = new System.Drawing.Size(230, 38);
            this.mnuDangXuat.TabIndex = 1;
            this.mnuDangXuat.Text = "Đăng xuất";
            this.mnuDangXuat.Click += new System.EventHandler(this.mnuDangXuat_Click);
            //
            // pnlLogo
            //
            this.pnlLogo.Controls.Add(this.lblPhuDe);
            this.pnlLogo.Controls.Add(this.lblTenQuan);
            this.pnlLogo.Controls.Add(this.picLogo);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(230, 92);
            this.pnlLogo.TabIndex = 0;
            //
            // lblPhuDe
            //
            this.lblPhuDe.AutoSize = true;
            this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(180)))), ((int)(((byte)(160)))));
            this.lblPhuDe.Location = new System.Drawing.Point(84, 52);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(122, 15);
            this.lblPhuDe.TabIndex = 2;
            this.lblPhuDe.Text = "Quản lý quán cà phê";
            //
            // lblTenQuan
            //
            this.lblTenQuan.AutoSize = true;
            this.lblTenQuan.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTenQuan.ForeColor = System.Drawing.Color.White;
            this.lblTenQuan.Location = new System.Drawing.Point(80, 22);
            this.lblTenQuan.Name = "lblTenQuan";
            this.lblTenQuan.Size = new System.Drawing.Size(125, 28);
            this.lblTenQuan.TabIndex = 1;
            this.lblTenQuan.Text = "GOM Coffee";
            //
            // picLogo
            //
            this.picLogo.Location = new System.Drawing.Point(18, 18);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(56, 56);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblVaiTro);
            this.pnlHeader.Controls.Add(this.lblTenNguoiDung);
            this.pnlHeader.Controls.Add(this.lblAvatar);
            this.pnlHeader.Controls.Add(this.lblThoiGian);
            this.pnlHeader.Controls.Add(this.lblTieuDeTrang);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(230, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1054, 68);
            this.pnlHeader.TabIndex = 1;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            //
            // lblVaiTro
            //
            this.lblVaiTro.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVaiTro.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblVaiTro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblVaiTro.Location = new System.Drawing.Point(800, 36);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Size = new System.Drawing.Size(190, 18);
            this.lblVaiTro.TabIndex = 4;
            this.lblVaiTro.Text = "Quản trị viên";
            this.lblVaiTro.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblTenNguoiDung
            //
            this.lblTenNguoiDung.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTenNguoiDung.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblTenNguoiDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(36)))), ((int)(((byte)(32)))));
            this.lblTenNguoiDung.Location = new System.Drawing.Point(740, 14);
            this.lblTenNguoiDung.Name = "lblTenNguoiDung";
            this.lblTenNguoiDung.Size = new System.Drawing.Size(250, 22);
            this.lblTenNguoiDung.TabIndex = 3;
            this.lblTenNguoiDung.Text = "Người dùng";
            this.lblTenNguoiDung.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblAvatar
            //
            this.lblAvatar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(230)))), ((int)(((byte)(211)))));
            this.lblAvatar.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblAvatar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.lblAvatar.Location = new System.Drawing.Point(1000, 12);
            this.lblAvatar.Name = "lblAvatar";
            this.lblAvatar.Size = new System.Drawing.Size(42, 42);
            this.lblAvatar.TabIndex = 2;
            this.lblAvatar.Text = "A";
            this.lblAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblThoiGian
            //
            this.lblThoiGian.AutoSize = true;
            this.lblThoiGian.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblThoiGian.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblThoiGian.Location = new System.Drawing.Point(26, 42);
            this.lblThoiGian.Name = "lblThoiGian";
            this.lblThoiGian.Size = new System.Drawing.Size(60, 15);
            this.lblThoiGian.TabIndex = 1;
            this.lblThoiGian.Text = "Thời gian";
            //
            // lblTieuDeTrang
            //
            this.lblTieuDeTrang.AutoSize = true;
            this.lblTieuDeTrang.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTieuDeTrang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblTieuDeTrang.Location = new System.Drawing.Point(22, 10);
            this.lblTieuDeTrang.Name = "lblTieuDeTrang";
            this.lblTieuDeTrang.Size = new System.Drawing.Size(105, 28);
            this.lblTieuDeTrang.TabIndex = 0;
            this.lblTieuDeTrang.Text = "Tổng quan";
            //
            // pnlNoiDung
            //
            this.pnlNoiDung.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Location = new System.Drawing.Point(230, 68);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Size = new System.Drawing.Size(1054, 693);
            this.pnlNoiDung.TabIndex = 2;
            //
            // tmrDongHo
            //
            this.tmrDongHo.Interval = 1000;
            this.tmrDongHo.Tick += new System.EventHandler(this.tmrDongHo_Tick);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1284, 761);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(1180, 720);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GOM Coffee - Quản lý quán cà phê";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.flpMenu.ResumeLayout(false);
            this.pnlSidebarDuoi.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTenQuan;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.FlowLayoutPanel flpMenu;
        private QuanLyCaPhe.GUI.Controls.MenuButton mnuTongQuan;
        private QuanLyCaPhe.GUI.Controls.MenuButton mnuBanHang;
        private QuanLyCaPhe.GUI.Controls.MenuButton mnuHoaDon;
        private QuanLyCaPhe.GUI.Controls.MenuButton mnuKhachHang;
        private QuanLyCaPhe.GUI.Controls.MenuButton mnuBan;
        private QuanLyCaPhe.GUI.Controls.MenuButton mnuDanhMuc;
        private QuanLyCaPhe.GUI.Controls.MenuButton mnuSanPham;
        private QuanLyCaPhe.GUI.Controls.MenuButton mnuKhuyenMai;
        private QuanLyCaPhe.GUI.Controls.MenuButton mnuNguyenLieu;
        private QuanLyCaPhe.GUI.Controls.MenuButton mnuNhapKho;
        private QuanLyCaPhe.GUI.Controls.MenuButton mnuNhanVien;
        private QuanLyCaPhe.GUI.Controls.MenuButton mnuTaiKhoan;
        private QuanLyCaPhe.GUI.Controls.MenuButton mnuThongKe;
        private System.Windows.Forms.Panel pnlSidebarDuoi;
        private QuanLyCaPhe.GUI.Controls.MenuButton mnuDoiMatKhau;
        private QuanLyCaPhe.GUI.Controls.MenuButton mnuDangXuat;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDeTrang;
        private System.Windows.Forms.Label lblThoiGian;
        private System.Windows.Forms.Label lblAvatar;
        private System.Windows.Forms.Label lblTenNguoiDung;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.Timer tmrDongHo;
    }
}
