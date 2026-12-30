namespace QuanLyCaPhe.GUI
{
    partial class BanForm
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
            this.chkConSuDung = new System.Windows.Forms.CheckBox();
            this.btnLamMoi = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnXoa = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnSua = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnThem = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.numSoGhe = new System.Windows.Forms.NumericUpDown();
            this.lblSoGhe = new System.Windows.Forms.Label();
            this.cboKhuVuc = new System.Windows.Forms.ComboBox();
            this.lblKhuVuc = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.pnlTrai = new System.Windows.Forms.Panel();
            this.flpSoDo = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlCongCu = new System.Windows.Forms.Panel();
            this.lblChuThich = new System.Windows.Forms.Label();
            this.chkHienNgung = new System.Windows.Forms.CheckBox();
            this.cboLocKhuVuc = new System.Windows.Forms.ComboBox();
            this.lblLoc = new System.Windows.Forms.Label();
            this.pnlPhai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoGhe)).BeginInit();
            this.pnlTrai.SuspendLayout();
            this.pnlCongCu.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlPhai
            //
            this.pnlPhai.AutoScroll = true;
            this.pnlPhai.BackColor = System.Drawing.Color.White;
            this.pnlPhai.Controls.Add(this.chkConSuDung);
            this.pnlPhai.Controls.Add(this.btnLamMoi);
            this.pnlPhai.Controls.Add(this.btnXoa);
            this.pnlPhai.Controls.Add(this.btnSua);
            this.pnlPhai.Controls.Add(this.btnThem);
            this.pnlPhai.Controls.Add(this.cboTrangThai);
            this.pnlPhai.Controls.Add(this.lblTrangThai);
            this.pnlPhai.Controls.Add(this.numSoGhe);
            this.pnlPhai.Controls.Add(this.lblSoGhe);
            this.pnlPhai.Controls.Add(this.cboKhuVuc);
            this.pnlPhai.Controls.Add(this.lblKhuVuc);
            this.pnlPhai.Controls.Add(this.txtTen);
            this.pnlPhai.Controls.Add(this.lblTen);
            this.pnlPhai.Controls.Add(this.lblThongTin);
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlPhai.Location = new System.Drawing.Point(678, 16);
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.Size = new System.Drawing.Size(360, 661);
            this.pnlPhai.TabIndex = 1;
            //
            // chkConSuDung
            //
            this.chkConSuDung.AutoSize = true;
            this.chkConSuDung.Checked = true;
            this.chkConSuDung.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkConSuDung.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkConSuDung.Location = new System.Drawing.Point(20, 330);
            this.chkConSuDung.Name = "chkConSuDung";
            this.chkConSuDung.Size = new System.Drawing.Size(107, 23);
            this.chkConSuDung.TabIndex = 4;
            this.chkConSuDung.Text = "Còn sử dụng";
            this.chkConSuDung.UseVisualStyleBackColor = true;
            //
            // btnLamMoi
            //
            this.btnLamMoi.Icon = "\uE72C";
            this.btnLamMoi.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnLamMoi.Location = new System.Drawing.Point(184, 422);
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
            this.btnXoa.Location = new System.Drawing.Point(20, 422);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(156, 40);
            this.btnXoa.TabIndex = 7;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnSua
            //
            this.btnSua.Icon = "\uE70F";
            this.btnSua.Location = new System.Drawing.Point(184, 374);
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
            this.btnThem.Location = new System.Drawing.Point(20, 374);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(156, 40);
            this.btnThem.TabIndex = 5;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // cboTrangThai
            //
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Location = new System.Drawing.Point(20, 276);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(320, 27);
            this.cboTrangThai.TabIndex = 3;
            //
            // lblTrangThai
            //
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblTrangThai.Location = new System.Drawing.Point(18, 252);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(70, 17);
            this.lblTrangThai.TabIndex = 12;
            this.lblTrangThai.Text = "Trạng thái";
            //
            // numSoGhe
            //
            this.numSoGhe.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numSoGhe.Location = new System.Drawing.Point(20, 212);
            this.numSoGhe.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numSoGhe.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSoGhe.Name = "numSoGhe";
            this.numSoGhe.Size = new System.Drawing.Size(320, 26);
            this.numSoGhe.TabIndex = 2;
            this.numSoGhe.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            //
            // lblSoGhe
            //
            this.lblSoGhe.AutoSize = true;
            this.lblSoGhe.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblSoGhe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblSoGhe.Location = new System.Drawing.Point(18, 188);
            this.lblSoGhe.Name = "lblSoGhe";
            this.lblSoGhe.Size = new System.Drawing.Size(52, 17);
            this.lblSoGhe.TabIndex = 11;
            this.lblSoGhe.Text = "Số ghế";
            //
            // cboKhuVuc
            //
            this.cboKhuVuc.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboKhuVuc.FormattingEnabled = true;
            this.cboKhuVuc.Location = new System.Drawing.Point(20, 148);
            this.cboKhuVuc.MaxLength = 50;
            this.cboKhuVuc.Name = "cboKhuVuc";
            this.cboKhuVuc.Size = new System.Drawing.Size(320, 27);
            this.cboKhuVuc.TabIndex = 1;
            //
            // lblKhuVuc
            //
            this.lblKhuVuc.AutoSize = true;
            this.lblKhuVuc.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblKhuVuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblKhuVuc.Location = new System.Drawing.Point(18, 124);
            this.lblKhuVuc.Name = "lblKhuVuc";
            this.lblKhuVuc.Size = new System.Drawing.Size(58, 17);
            this.lblKhuVuc.TabIndex = 10;
            this.lblKhuVuc.Text = "Khu vực";
            //
            // txtTen
            //
            this.txtTen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTen.Location = new System.Drawing.Point(20, 84);
            this.txtTen.MaxLength = 50;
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
            this.lblTen.Size = new System.Drawing.Size(66, 17);
            this.lblTen.TabIndex = 9;
            this.lblTen.Text = "Tên bàn *";
            //
            // lblThongTin
            //
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblThongTin.Location = new System.Drawing.Point(16, 18);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(126, 21);
            this.lblThongTin.TabIndex = 13;
            this.lblThongTin.Text = "Thông tin bàn";
            //
            // pnlTrai
            //
            this.pnlTrai.Controls.Add(this.flpSoDo);
            this.pnlTrai.Controls.Add(this.pnlCongCu);
            this.pnlTrai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrai.Location = new System.Drawing.Point(16, 16);
            this.pnlTrai.Name = "pnlTrai";
            this.pnlTrai.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlTrai.Size = new System.Drawing.Size(662, 661);
            this.pnlTrai.TabIndex = 0;
            //
            // flpSoDo
            //
            this.flpSoDo.AutoScroll = true;
            this.flpSoDo.BackColor = System.Drawing.Color.White;
            this.flpSoDo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSoDo.Location = new System.Drawing.Point(0, 84);
            this.flpSoDo.Name = "flpSoDo";
            this.flpSoDo.Padding = new System.Windows.Forms.Padding(10);
            this.flpSoDo.Size = new System.Drawing.Size(646, 577);
            this.flpSoDo.TabIndex = 1;
            //
            // pnlCongCu
            //
            this.pnlCongCu.Controls.Add(this.lblChuThich);
            this.pnlCongCu.Controls.Add(this.chkHienNgung);
            this.pnlCongCu.Controls.Add(this.cboLocKhuVuc);
            this.pnlCongCu.Controls.Add(this.lblLoc);
            this.pnlCongCu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCongCu.Location = new System.Drawing.Point(0, 0);
            this.pnlCongCu.Name = "pnlCongCu";
            this.pnlCongCu.Size = new System.Drawing.Size(646, 84);
            this.pnlCongCu.TabIndex = 0;
            //
            // lblChuThich
            //
            this.lblChuThich.AutoSize = true;
            this.lblChuThich.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblChuThich.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblChuThich.Location = new System.Drawing.Point(0, 50);
            this.lblChuThich.Name = "lblChuThich";
            this.lblChuThich.Size = new System.Drawing.Size(400, 17);
            this.lblChuThich.TabIndex = 3;
            this.lblChuThich.Text = "Xanh: Trống   •   Nâu: Đang phục vụ   •   Cam: Đã đặt   •   Mờ: Ngừng sử dụng";
            //
            // chkHienNgung
            //
            this.chkHienNgung.AutoSize = true;
            this.chkHienNgung.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkHienNgung.Location = new System.Drawing.Point(300, 8);
            this.chkHienNgung.Name = "chkHienNgung";
            this.chkHienNgung.Size = new System.Drawing.Size(196, 23);
            this.chkHienNgung.TabIndex = 2;
            this.chkHienNgung.Text = "Hiện cả bàn ngừng sử dụng";
            this.chkHienNgung.UseVisualStyleBackColor = true;
            this.chkHienNgung.CheckedChanged += new System.EventHandler(this.BoLoc_Changed);
            //
            // cboLocKhuVuc
            //
            this.cboLocKhuVuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocKhuVuc.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboLocKhuVuc.FormattingEnabled = true;
            this.cboLocKhuVuc.Location = new System.Drawing.Point(72, 5);
            this.cboLocKhuVuc.Name = "cboLocKhuVuc";
            this.cboLocKhuVuc.Size = new System.Drawing.Size(200, 27);
            this.cboLocKhuVuc.TabIndex = 1;
            this.cboLocKhuVuc.SelectedIndexChanged += new System.EventHandler(this.BoLoc_Changed);
            //
            // lblLoc
            //
            this.lblLoc.AutoSize = true;
            this.lblLoc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLoc.Location = new System.Drawing.Point(0, 9);
            this.lblLoc.Name = "lblLoc";
            this.lblLoc.Size = new System.Drawing.Size(58, 19);
            this.lblLoc.TabIndex = 0;
            this.lblLoc.Text = "Khu vực";
            //
            // BanForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1054, 693);
            this.Controls.Add(this.pnlTrai);
            this.Controls.Add(this.pnlPhai);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "BanForm";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Quản lý bàn";
            this.Load += new System.EventHandler(this.BanForm_Load);
            this.pnlPhai.ResumeLayout(false);
            this.pnlPhai.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoGhe)).EndInit();
            this.pnlTrai.ResumeLayout(false);
            this.pnlCongCu.ResumeLayout(false);
            this.pnlCongCu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblKhuVuc;
        private System.Windows.Forms.ComboBox cboKhuVuc;
        private System.Windows.Forms.Label lblSoGhe;
        private System.Windows.Forms.NumericUpDown numSoGhe;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.CheckBox chkConSuDung;
        private QuanLyCaPhe.GUI.Controls.NutBam btnThem;
        private QuanLyCaPhe.GUI.Controls.NutBam btnSua;
        private QuanLyCaPhe.GUI.Controls.NutBam btnXoa;
        private QuanLyCaPhe.GUI.Controls.NutBam btnLamMoi;
        private System.Windows.Forms.Panel pnlTrai;
        private System.Windows.Forms.Panel pnlCongCu;
        private System.Windows.Forms.Label lblLoc;
        private System.Windows.Forms.ComboBox cboLocKhuVuc;
        private System.Windows.Forms.CheckBox chkHienNgung;
        private System.Windows.Forms.Label lblChuThich;
        private System.Windows.Forms.FlowLayoutPanel flpSoDo;
    }
}
