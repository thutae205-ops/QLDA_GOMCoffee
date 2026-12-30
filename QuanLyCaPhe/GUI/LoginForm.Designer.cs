namespace QuanLyCaPhe.GUI
{
    partial class LoginForm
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
            this.pnlTrai = new System.Windows.Forms.Panel();
            this.lblKhauHieu = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlPhai = new System.Windows.Forms.Panel();
            this.btnDong = new System.Windows.Forms.Label();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnThoat = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnDangNhap = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.chkHienMatKhau = new System.Windows.Forms.CheckBox();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.lblChaoMung = new System.Windows.Forms.Label();
            this.lblDangNhap = new System.Windows.Forms.Label();
            this.pnlTrai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlPhai.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlTrai
            //
            this.pnlTrai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.pnlTrai.Controls.Add(this.lblKhauHieu);
            this.pnlTrai.Controls.Add(this.picLogo);
            this.pnlTrai.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlTrai.Location = new System.Drawing.Point(0, 0);
            this.pnlTrai.Name = "pnlTrai";
            this.pnlTrai.Size = new System.Drawing.Size(360, 480);
            this.pnlTrai.TabIndex = 0;
            this.pnlTrai.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoForm_MouseDown);
            //
            // lblKhauHieu
            //
            this.lblKhauHieu.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblKhauHieu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(230)))), ((int)(((byte)(211)))));
            this.lblKhauHieu.Location = new System.Drawing.Point(20, 345);
            this.lblKhauHieu.Name = "lblKhauHieu";
            this.lblKhauHieu.Size = new System.Drawing.Size(320, 50);
            this.lblKhauHieu.TabIndex = 2;
            this.lblKhauHieu.Text = "Phần mềm quản lý quán cà phê";
            this.lblKhauHieu.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // picLogo
            //
            this.picLogo.Location = new System.Drawing.Point(55, 80);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(250, 240);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            //
            // pnlPhai
            //
            this.pnlPhai.BackColor = System.Drawing.Color.White;
            this.pnlPhai.Controls.Add(this.btnDong);
            this.pnlPhai.Controls.Add(this.lblLoi);
            this.pnlPhai.Controls.Add(this.btnThoat);
            this.pnlPhai.Controls.Add(this.btnDangNhap);
            this.pnlPhai.Controls.Add(this.chkHienMatKhau);
            this.pnlPhai.Controls.Add(this.txtMatKhau);
            this.pnlPhai.Controls.Add(this.lblMatKhau);
            this.pnlPhai.Controls.Add(this.txtTenDangNhap);
            this.pnlPhai.Controls.Add(this.lblTenDangNhap);
            this.pnlPhai.Controls.Add(this.lblChaoMung);
            this.pnlPhai.Controls.Add(this.lblDangNhap);
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPhai.Location = new System.Drawing.Point(360, 0);
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.Size = new System.Drawing.Size(440, 480);
            this.pnlPhai.TabIndex = 1;
            this.pnlPhai.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoForm_MouseDown);
            //
            // btnDong
            //
            this.btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDong.Font = new System.Drawing.Font("Segoe MDL2 Assets", 11F);
            this.btnDong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.btnDong.Location = new System.Drawing.Point(396, 8);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(36, 32);
            this.btnDong.TabIndex = 10;
            this.btnDong.Text = "\uE711";
            this.btnDong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDong.Click += new System.EventHandler(this.btnThoat_Click);
            //
            // lblLoi
            //
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblLoi.Location = new System.Drawing.Point(50, 312);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(340, 40);
            this.lblLoi.TabIndex = 9;
            //
            // btnThoat
            //
            this.btnThoat.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnThoat.Location = new System.Drawing.Point(250, 360);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(140, 44);
            this.btnThoat.TabIndex = 4;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            //
            // btnDangNhap
            //
            this.btnDangNhap.Location = new System.Drawing.Point(50, 360);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new System.Drawing.Size(190, 44);
            this.btnDangNhap.TabIndex = 3;
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            //
            // chkHienMatKhau
            //
            this.chkHienMatKhau.AutoSize = true;
            this.chkHienMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkHienMatKhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.chkHienMatKhau.Location = new System.Drawing.Point(50, 282);
            this.chkHienMatKhau.Name = "chkHienMatKhau";
            this.chkHienMatKhau.Size = new System.Drawing.Size(122, 21);
            this.chkHienMatKhau.TabIndex = 2;
            this.chkHienMatKhau.Text = "Hiện mật khẩu";
            this.chkHienMatKhau.UseVisualStyleBackColor = true;
            this.chkHienMatKhau.CheckedChanged += new System.EventHandler(this.chkHienMatKhau_CheckedChanged);
            //
            // txtMatKhau
            //
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtMatKhau.Location = new System.Drawing.Point(50, 243);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.PlaceholderText = "Nhập mật khẩu";
            this.txtMatKhau.Size = new System.Drawing.Size(340, 29);
            this.txtMatKhau.TabIndex = 1;
            this.txtMatKhau.UseSystemPasswordChar = true;
            this.txtMatKhau.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_KeyDown);
            //
            // lblMatKhau
            //
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblMatKhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblMatKhau.Location = new System.Drawing.Point(48, 218);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new System.Drawing.Size(67, 19);
            this.lblMatKhau.TabIndex = 6;
            this.lblMatKhau.Text = "Mật khẩu";
            //
            // txtTenDangNhap
            //
            this.txtTenDangNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtTenDangNhap.Location = new System.Drawing.Point(50, 172);
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.PlaceholderText = "Nhập tên đăng nhập";
            this.txtTenDangNhap.Size = new System.Drawing.Size(340, 29);
            this.txtTenDangNhap.TabIndex = 0;
            this.txtTenDangNhap.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_KeyDown);
            //
            // lblTenDangNhap
            //
            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblTenDangNhap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblTenDangNhap.Location = new System.Drawing.Point(48, 147);
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.Size = new System.Drawing.Size(104, 19);
            this.lblTenDangNhap.TabIndex = 5;
            this.lblTenDangNhap.Text = "Tên đăng nhập";
            //
            // lblChaoMung
            //
            this.lblChaoMung.AutoSize = true;
            this.lblChaoMung.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblChaoMung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblChaoMung.Location = new System.Drawing.Point(50, 100);
            this.lblChaoMung.Name = "lblChaoMung";
            this.lblChaoMung.Size = new System.Drawing.Size(277, 19);
            this.lblChaoMung.TabIndex = 8;
            this.lblChaoMung.Text = "Chào mừng bạn quay lại, vui lòng đăng nhập.";
            //
            // lblDangNhap
            //
            this.lblDangNhap.AutoSize = true;
            this.lblDangNhap.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblDangNhap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblDangNhap.Location = new System.Drawing.Point(44, 50);
            this.lblDangNhap.Name = "lblDangNhap";
            this.lblDangNhap.Size = new System.Drawing.Size(162, 41);
            this.lblDangNhap.TabIndex = 7;
            this.lblDangNhap.Text = "Đăng nhập";
            //
            // LoginForm
            //
            this.AcceptButton = this.btnDangNhap;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnThoat;
            this.ClientSize = new System.Drawing.Size(800, 480);
            this.Controls.Add(this.pnlPhai);
            this.Controls.Add(this.pnlTrai);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GOM Coffee - Đăng nhập";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.pnlTrai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlPhai.ResumeLayout(false);
            this.pnlPhai.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTrai;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblKhauHieu;
        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.Label lblDangNhap;
        private System.Windows.Forms.Label lblChaoMung;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.CheckBox chkHienMatKhau;
        private QuanLyCaPhe.GUI.Controls.NutBam btnDangNhap;
        private QuanLyCaPhe.GUI.Controls.NutBam btnThoat;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Label btnDong;
    }
}
