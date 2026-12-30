namespace QuanLyCaPhe.GUI.Dialogs
{
    partial class ThanhToanForm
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTongTienChu = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.grpKhachHang = new System.Windows.Forms.GroupBox();
            this.btnBoKhach = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.btnTimKhach = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.txtSdtKhach = new System.Windows.Forms.TextBox();
            this.grpKhuyenMai = new System.Windows.Forms.GroupBox();
            this.lblMoTaKhuyenMai = new System.Windows.Forms.Label();
            this.cboKhuyenMai = new System.Windows.Forms.ComboBox();
            this.lblGiamGiaChu = new System.Windows.Forms.Label();
            this.lblGiamGia = new System.Windows.Forms.Label();
            this.lblCanTraChu = new System.Windows.Forms.Label();
            this.lblCanTra = new System.Windows.Forms.Label();
            this.grpPhuongThuc = new System.Windows.Forms.GroupBox();
            this.pnlChuyenKhoan = new System.Windows.Forms.Panel();
            this.txtMaGiaoDich = new System.Windows.Forms.TextBox();
            this.lblMaGiaoDich = new System.Windows.Forms.Label();
            this.lblNoiDungCK = new System.Windows.Forms.Label();
            this.pnlTienMat = new System.Windows.Forms.Panel();
            this.btn500 = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btn200 = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btn100 = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnDuTien = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.lblTienThoi = new System.Windows.Forms.Label();
            this.numTienKhachDua = new System.Windows.Forms.NumericUpDown();
            this.lblTienKhachDua = new System.Windows.Forms.Label();
            this.rdoChuyenKhoan = new System.Windows.Forms.RadioButton();
            this.rdoTienMat = new System.Windows.Forms.RadioButton();
            this.chkInHoaDon = new System.Windows.Forms.CheckBox();
            this.btnHuy = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnXacNhan = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.grpKhachHang.SuspendLayout();
            this.grpKhuyenMai.SuspendLayout();
            this.grpPhuongThuc.SuspendLayout();
            this.pnlChuyenKhoan.SuspendLayout();
            this.pnlTienMat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTienKhachDua)).BeginInit();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblTieuDe.Location = new System.Drawing.Point(18, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(114, 28);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Thanh toán";
            //
            // lblTongTienChu
            //
            this.lblTongTienChu.AutoSize = true;
            this.lblTongTienChu.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblTongTienChu.Location = new System.Drawing.Point(20, 60);
            this.lblTongTienChu.Name = "lblTongTienChu";
            this.lblTongTienChu.Size = new System.Drawing.Size(107, 19);
            this.lblTongTienChu.TabIndex = 1;
            this.lblTongTienChu.Text = "Tổng tiền hàng";
            //
            // lblTongTien
            //
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblTongTien.Location = new System.Drawing.Point(300, 58);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(200, 22);
            this.lblTongTien.TabIndex = 2;
            this.lblTongTien.Text = "0 đ";
            this.lblTongTien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // grpKhachHang
            //
            this.grpKhachHang.Controls.Add(this.btnBoKhach);
            this.grpKhachHang.Controls.Add(this.lblKhachHang);
            this.grpKhachHang.Controls.Add(this.btnTimKhach);
            this.grpKhachHang.Controls.Add(this.txtSdtKhach);
            this.grpKhachHang.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.grpKhachHang.Location = new System.Drawing.Point(20, 90);
            this.grpKhachHang.Name = "grpKhachHang";
            this.grpKhachHang.Size = new System.Drawing.Size(480, 96);
            this.grpKhachHang.TabIndex = 3;
            this.grpKhachHang.TabStop = false;
            this.grpKhachHang.Text = "Khách hàng thành viên (không bắt buộc)";
            //
            // btnBoKhach
            //
            this.btnBoKhach.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnBoKhach.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnBoKhach.Location = new System.Drawing.Point(368, 26);
            this.btnBoKhach.Name = "btnBoKhach";
            this.btnBoKhach.Size = new System.Drawing.Size(96, 32);
            this.btnBoKhach.TabIndex = 2;
            this.btnBoKhach.Text = "Khách lẻ";
            this.btnBoKhach.Click += new System.EventHandler(this.btnBoKhach_Click);
            //
            // lblKhachHang
            //
            this.lblKhachHang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblKhachHang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblKhachHang.Location = new System.Drawing.Point(14, 64);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(450, 22);
            this.lblKhachHang.TabIndex = 3;
            this.lblKhachHang.Text = "Khách lẻ (không tích điểm)";
            //
            // btnTimKhach
            //
            this.btnTimKhach.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnTimKhach.Location = new System.Drawing.Point(244, 26);
            this.btnTimKhach.Name = "btnTimKhach";
            this.btnTimKhach.Size = new System.Drawing.Size(118, 32);
            this.btnTimKhach.TabIndex = 1;
            this.btnTimKhach.Text = "Tìm / Thêm";
            this.btnTimKhach.Click += new System.EventHandler(this.btnTimKhach_Click);
            //
            // txtSdtKhach
            //
            this.txtSdtKhach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSdtKhach.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSdtKhach.Location = new System.Drawing.Point(14, 29);
            this.txtSdtKhach.MaxLength = 11;
            this.txtSdtKhach.Name = "txtSdtKhach";
            this.txtSdtKhach.PlaceholderText = "Số điện thoại khách";
            this.txtSdtKhach.Size = new System.Drawing.Size(222, 26);
            this.txtSdtKhach.TabIndex = 0;
            this.txtSdtKhach.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSdtKhach_KeyDown);
            //
            // grpKhuyenMai
            //
            this.grpKhuyenMai.Controls.Add(this.lblMoTaKhuyenMai);
            this.grpKhuyenMai.Controls.Add(this.cboKhuyenMai);
            this.grpKhuyenMai.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.grpKhuyenMai.Location = new System.Drawing.Point(20, 194);
            this.grpKhuyenMai.Name = "grpKhuyenMai";
            this.grpKhuyenMai.Size = new System.Drawing.Size(480, 88);
            this.grpKhuyenMai.TabIndex = 4;
            this.grpKhuyenMai.TabStop = false;
            this.grpKhuyenMai.Text = "Khuyến mãi";
            //
            // lblMoTaKhuyenMai
            //
            this.lblMoTaKhuyenMai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMoTaKhuyenMai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblMoTaKhuyenMai.Location = new System.Drawing.Point(14, 60);
            this.lblMoTaKhuyenMai.Name = "lblMoTaKhuyenMai";
            this.lblMoTaKhuyenMai.Size = new System.Drawing.Size(450, 20);
            this.lblMoTaKhuyenMai.TabIndex = 1;
            //
            // cboKhuyenMai
            //
            this.cboKhuyenMai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhuyenMai.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboKhuyenMai.FormattingEnabled = true;
            this.cboKhuyenMai.Location = new System.Drawing.Point(14, 28);
            this.cboKhuyenMai.Name = "cboKhuyenMai";
            this.cboKhuyenMai.Size = new System.Drawing.Size(450, 25);
            this.cboKhuyenMai.TabIndex = 0;
            this.cboKhuyenMai.SelectedIndexChanged += new System.EventHandler(this.cboKhuyenMai_SelectedIndexChanged);
            //
            // lblGiamGiaChu
            //
            this.lblGiamGiaChu.AutoSize = true;
            this.lblGiamGiaChu.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblGiamGiaChu.Location = new System.Drawing.Point(20, 292);
            this.lblGiamGiaChu.Name = "lblGiamGiaChu";
            this.lblGiamGiaChu.Size = new System.Drawing.Size(66, 19);
            this.lblGiamGiaChu.TabIndex = 5;
            this.lblGiamGiaChu.Text = "Giảm giá";
            //
            // lblGiamGia
            //
            this.lblGiamGia.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblGiamGia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblGiamGia.Location = new System.Drawing.Point(300, 290);
            this.lblGiamGia.Name = "lblGiamGia";
            this.lblGiamGia.Size = new System.Drawing.Size(200, 22);
            this.lblGiamGia.TabIndex = 6;
            this.lblGiamGia.Text = "0 đ";
            this.lblGiamGia.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblCanTraChu
            //
            this.lblCanTraChu.AutoSize = true;
            this.lblCanTraChu.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblCanTraChu.Location = new System.Drawing.Point(20, 322);
            this.lblCanTraChu.Name = "lblCanTraChu";
            this.lblCanTraChu.Size = new System.Drawing.Size(116, 21);
            this.lblCanTraChu.TabIndex = 7;
            this.lblCanTraChu.Text = "Khách cần trả";
            //
            // lblCanTra
            //
            this.lblCanTra.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblCanTra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.lblCanTra.Location = new System.Drawing.Point(250, 314);
            this.lblCanTra.Name = "lblCanTra";
            this.lblCanTra.Size = new System.Drawing.Size(250, 36);
            this.lblCanTra.TabIndex = 8;
            this.lblCanTra.Text = "0 đ";
            this.lblCanTra.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // grpPhuongThuc
            //
            this.grpPhuongThuc.Controls.Add(this.pnlChuyenKhoan);
            this.grpPhuongThuc.Controls.Add(this.pnlTienMat);
            this.grpPhuongThuc.Controls.Add(this.rdoChuyenKhoan);
            this.grpPhuongThuc.Controls.Add(this.rdoTienMat);
            this.grpPhuongThuc.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.grpPhuongThuc.Location = new System.Drawing.Point(20, 358);
            this.grpPhuongThuc.Name = "grpPhuongThuc";
            this.grpPhuongThuc.Size = new System.Drawing.Size(480, 170);
            this.grpPhuongThuc.TabIndex = 9;
            this.grpPhuongThuc.TabStop = false;
            this.grpPhuongThuc.Text = "Phương thức thanh toán";
            //
            // pnlChuyenKhoan
            //
            this.pnlChuyenKhoan.Controls.Add(this.txtMaGiaoDich);
            this.pnlChuyenKhoan.Controls.Add(this.lblMaGiaoDich);
            this.pnlChuyenKhoan.Controls.Add(this.lblNoiDungCK);
            this.pnlChuyenKhoan.Location = new System.Drawing.Point(10, 56);
            this.pnlChuyenKhoan.Name = "pnlChuyenKhoan";
            this.pnlChuyenKhoan.Size = new System.Drawing.Size(460, 106);
            this.pnlChuyenKhoan.TabIndex = 3;
            this.pnlChuyenKhoan.Visible = false;
            //
            // txtMaGiaoDich
            //
            this.txtMaGiaoDich.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaGiaoDich.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMaGiaoDich.Location = new System.Drawing.Point(4, 66);
            this.txtMaGiaoDich.MaxLength = 50;
            this.txtMaGiaoDich.Name = "txtMaGiaoDich";
            this.txtMaGiaoDich.Size = new System.Drawing.Size(450, 26);
            this.txtMaGiaoDich.TabIndex = 0;
            //
            // lblMaGiaoDich
            //
            this.lblMaGiaoDich.AutoSize = true;
            this.lblMaGiaoDich.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMaGiaoDich.Location = new System.Drawing.Point(2, 44);
            this.lblMaGiaoDich.Name = "lblMaGiaoDich";
            this.lblMaGiaoDich.Size = new System.Drawing.Size(223, 17);
            this.lblMaGiaoDich.TabIndex = 1;
            this.lblMaGiaoDich.Text = "Mã giao dịch trên app ngân hàng *";
            //
            // lblNoiDungCK
            //
            this.lblNoiDungCK.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNoiDungCK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblNoiDungCK.Location = new System.Drawing.Point(2, 4);
            this.lblNoiDungCK.Name = "lblNoiDungCK";
            this.lblNoiDungCK.Size = new System.Drawing.Size(452, 36);
            this.lblNoiDungCK.TabIndex = 2;
            this.lblNoiDungCK.Text = "Nội dung chuyển khoản";
            //
            // pnlTienMat
            //
            this.pnlTienMat.Controls.Add(this.btn500);
            this.pnlTienMat.Controls.Add(this.btn200);
            this.pnlTienMat.Controls.Add(this.btn100);
            this.pnlTienMat.Controls.Add(this.btnDuTien);
            this.pnlTienMat.Controls.Add(this.lblTienThoi);
            this.pnlTienMat.Controls.Add(this.numTienKhachDua);
            this.pnlTienMat.Controls.Add(this.lblTienKhachDua);
            this.pnlTienMat.Location = new System.Drawing.Point(10, 56);
            this.pnlTienMat.Name = "pnlTienMat";
            this.pnlTienMat.Size = new System.Drawing.Size(460, 106);
            this.pnlTienMat.TabIndex = 2;
            //
            // btn500
            //
            this.btn500.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btn500.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btn500.Location = new System.Drawing.Point(384, 30);
            this.btn500.Name = "btn500";
            this.btn500.Size = new System.Drawing.Size(70, 30);
            this.btn500.TabIndex = 4;
            this.btn500.Tag = "500000";
            this.btn500.Text = "500k";
            this.btn500.Click += new System.EventHandler(this.btnMenhGia_Click);
            //
            // btn200
            //
            this.btn200.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btn200.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btn200.Location = new System.Drawing.Point(308, 30);
            this.btn200.Name = "btn200";
            this.btn200.Size = new System.Drawing.Size(70, 30);
            this.btn200.TabIndex = 3;
            this.btn200.Tag = "200000";
            this.btn200.Text = "200k";
            this.btn200.Click += new System.EventHandler(this.btnMenhGia_Click);
            //
            // btn100
            //
            this.btn100.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btn100.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btn100.Location = new System.Drawing.Point(232, 30);
            this.btn100.Name = "btn100";
            this.btn100.Size = new System.Drawing.Size(70, 30);
            this.btn100.TabIndex = 2;
            this.btn100.Tag = "100000";
            this.btn100.Text = "100k";
            this.btn100.Click += new System.EventHandler(this.btnMenhGia_Click);
            //
            // btnDuTien
            //
            this.btnDuTien.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnDuTien.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnDuTien.Location = new System.Drawing.Point(156, 30);
            this.btnDuTien.Name = "btnDuTien";
            this.btnDuTien.Size = new System.Drawing.Size(70, 30);
            this.btnDuTien.TabIndex = 1;
            this.btnDuTien.Tag = "0";
            this.btnDuTien.Text = "Vừa đủ";
            this.btnDuTien.Click += new System.EventHandler(this.btnMenhGia_Click);
            //
            // lblTienThoi
            //
            this.lblTienThoi.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblTienThoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblTienThoi.Location = new System.Drawing.Point(2, 72);
            this.lblTienThoi.Name = "lblTienThoi";
            this.lblTienThoi.Size = new System.Drawing.Size(452, 26);
            this.lblTienThoi.TabIndex = 5;
            this.lblTienThoi.Text = "Tiền thối lại: 0 đ";
            //
            // numTienKhachDua
            //
            this.numTienKhachDua.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.numTienKhachDua.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numTienKhachDua.Location = new System.Drawing.Point(4, 30);
            this.numTienKhachDua.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numTienKhachDua.Name = "numTienKhachDua";
            this.numTienKhachDua.Size = new System.Drawing.Size(146, 27);
            this.numTienKhachDua.TabIndex = 0;
            this.numTienKhachDua.ThousandsSeparator = true;
            this.numTienKhachDua.ValueChanged += new System.EventHandler(this.numTienKhachDua_ValueChanged);
            this.numTienKhachDua.KeyUp += new System.Windows.Forms.KeyEventHandler(this.numTienKhachDua_KeyUp);
            //
            // lblTienKhachDua
            //
            this.lblTienKhachDua.AutoSize = true;
            this.lblTienKhachDua.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTienKhachDua.Location = new System.Drawing.Point(2, 6);
            this.lblTienKhachDua.Name = "lblTienKhachDua";
            this.lblTienKhachDua.Size = new System.Drawing.Size(97, 17);
            this.lblTienKhachDua.TabIndex = 6;
            this.lblTienKhachDua.Text = "Tiền khách đưa";
            //
            // rdoChuyenKhoan
            //
            this.rdoChuyenKhoan.AutoSize = true;
            this.rdoChuyenKhoan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdoChuyenKhoan.Location = new System.Drawing.Point(140, 26);
            this.rdoChuyenKhoan.Name = "rdoChuyenKhoan";
            this.rdoChuyenKhoan.Size = new System.Drawing.Size(115, 23);
            this.rdoChuyenKhoan.TabIndex = 1;
            this.rdoChuyenKhoan.Text = "Chuyển khoản";
            this.rdoChuyenKhoan.UseVisualStyleBackColor = true;
            this.rdoChuyenKhoan.CheckedChanged += new System.EventHandler(this.PhuongThuc_CheckedChanged);
            //
            // rdoTienMat
            //
            this.rdoTienMat.AutoSize = true;
            this.rdoTienMat.Checked = true;
            this.rdoTienMat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdoTienMat.Location = new System.Drawing.Point(14, 26);
            this.rdoTienMat.Name = "rdoTienMat";
            this.rdoTienMat.Size = new System.Drawing.Size(81, 23);
            this.rdoTienMat.TabIndex = 0;
            this.rdoTienMat.TabStop = true;
            this.rdoTienMat.Text = "Tiền mặt";
            this.rdoTienMat.UseVisualStyleBackColor = true;
            this.rdoTienMat.CheckedChanged += new System.EventHandler(this.PhuongThuc_CheckedChanged);
            //
            // chkInHoaDon
            //
            this.chkInHoaDon.AutoSize = true;
            this.chkInHoaDon.Checked = true;
            this.chkInHoaDon.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkInHoaDon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkInHoaDon.Location = new System.Drawing.Point(22, 546);
            this.chkInHoaDon.Name = "chkInHoaDon";
            this.chkInHoaDon.Size = new System.Drawing.Size(196, 23);
            this.chkInHoaDon.TabIndex = 10;
            this.chkInHoaDon.Text = "Xem / in hóa đơn sau khi lưu";
            this.chkInHoaDon.UseVisualStyleBackColor = true;
            //
            // btnHuy
            //
            this.btnHuy.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnHuy.Location = new System.Drawing.Point(240, 538);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(90, 40);
            this.btnHuy.TabIndex = 12;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            //
            // btnXacNhan
            //
            this.btnXacNhan.Icon = "\uE73E";
            this.btnXacNhan.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.ThanhCong;
            this.btnXacNhan.Location = new System.Drawing.Point(336, 538);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(164, 40);
            this.btnXacNhan.TabIndex = 11;
            this.btnXacNhan.Text = "Xác nhận";
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            //
            // ThanhToanForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(520, 596);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.chkInHoaDon);
            this.Controls.Add(this.grpPhuongThuc);
            this.Controls.Add(this.lblCanTra);
            this.Controls.Add(this.lblCanTraChu);
            this.Controls.Add(this.lblGiamGia);
            this.Controls.Add(this.lblGiamGiaChu);
            this.Controls.Add(this.grpKhuyenMai);
            this.Controls.Add(this.grpKhachHang);
            this.Controls.Add(this.lblTongTien);
            this.Controls.Add(this.lblTongTienChu);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(36)))), ((int)(((byte)(32)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ThanhToanForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thanh toán hóa đơn";
            this.Load += new System.EventHandler(this.ThanhToanForm_Load);
            this.grpKhachHang.ResumeLayout(false);
            this.grpKhachHang.PerformLayout();
            this.grpKhuyenMai.ResumeLayout(false);
            this.grpPhuongThuc.ResumeLayout(false);
            this.grpPhuongThuc.PerformLayout();
            this.pnlChuyenKhoan.ResumeLayout(false);
            this.pnlChuyenKhoan.PerformLayout();
            this.pnlTienMat.ResumeLayout(false);
            this.pnlTienMat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTienKhachDua)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTongTienChu;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.GroupBox grpKhachHang;
        private System.Windows.Forms.TextBox txtSdtKhach;
        private QuanLyCaPhe.GUI.Controls.NutBam btnTimKhach;
        private QuanLyCaPhe.GUI.Controls.NutBam btnBoKhach;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.GroupBox grpKhuyenMai;
        private System.Windows.Forms.ComboBox cboKhuyenMai;
        private System.Windows.Forms.Label lblMoTaKhuyenMai;
        private System.Windows.Forms.Label lblGiamGiaChu;
        private System.Windows.Forms.Label lblGiamGia;
        private System.Windows.Forms.Label lblCanTraChu;
        private System.Windows.Forms.Label lblCanTra;
        private System.Windows.Forms.GroupBox grpPhuongThuc;
        private System.Windows.Forms.RadioButton rdoTienMat;
        private System.Windows.Forms.RadioButton rdoChuyenKhoan;
        private System.Windows.Forms.Panel pnlTienMat;
        private System.Windows.Forms.Label lblTienKhachDua;
        private System.Windows.Forms.NumericUpDown numTienKhachDua;
        private QuanLyCaPhe.GUI.Controls.NutBam btnDuTien;
        private QuanLyCaPhe.GUI.Controls.NutBam btn100;
        private QuanLyCaPhe.GUI.Controls.NutBam btn200;
        private QuanLyCaPhe.GUI.Controls.NutBam btn500;
        private System.Windows.Forms.Label lblTienThoi;
        private System.Windows.Forms.Panel pnlChuyenKhoan;
        private System.Windows.Forms.Label lblNoiDungCK;
        private System.Windows.Forms.Label lblMaGiaoDich;
        private System.Windows.Forms.TextBox txtMaGiaoDich;
        private System.Windows.Forms.CheckBox chkInHoaDon;
        private QuanLyCaPhe.GUI.Controls.NutBam btnHuy;
        private QuanLyCaPhe.GUI.Controls.NutBam btnXacNhan;
    }
}
