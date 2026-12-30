namespace QuanLyCaPhe.GUI.Dialogs
{
    partial class DoiMatKhauForm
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
            this.lblCu = new System.Windows.Forms.Label();
            this.txtMatKhauCu = new System.Windows.Forms.TextBox();
            this.lblMoi = new System.Windows.Forms.Label();
            this.txtMatKhauMoi = new System.Windows.Forms.TextBox();
            this.lblXacNhan = new System.Windows.Forms.Label();
            this.txtXacNhan = new System.Windows.Forms.TextBox();
            this.lblGoiY = new System.Windows.Forms.Label();
            this.btnLuu = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnHuy = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblTieuDe.Location = new System.Drawing.Point(18, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(132, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Đổi mật khẩu";
            //
            // lblCu
            //
            this.lblCu.AutoSize = true;
            this.lblCu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblCu.Location = new System.Drawing.Point(20, 56);
            this.lblCu.Name = "lblCu";
            this.lblCu.Size = new System.Drawing.Size(123, 17);
            this.lblCu.TabIndex = 1;
            this.lblCu.Text = "Mật khẩu hiện tại";
            //
            // txtMatKhauCu
            //
            this.txtMatKhauCu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMatKhauCu.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMatKhauCu.Location = new System.Drawing.Point(20, 78);
            this.txtMatKhauCu.Name = "txtMatKhauCu";
            this.txtMatKhauCu.Size = new System.Drawing.Size(340, 27);
            this.txtMatKhauCu.TabIndex = 0;
            this.txtMatKhauCu.UseSystemPasswordChar = true;
            //
            // lblMoi
            //
            this.lblMoi.AutoSize = true;
            this.lblMoi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblMoi.Location = new System.Drawing.Point(20, 118);
            this.lblMoi.Name = "lblMoi";
            this.lblMoi.Size = new System.Drawing.Size(98, 17);
            this.lblMoi.TabIndex = 2;
            this.lblMoi.Text = "Mật khẩu mới";
            //
            // txtMatKhauMoi
            //
            this.txtMatKhauMoi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMatKhauMoi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMatKhauMoi.Location = new System.Drawing.Point(20, 140);
            this.txtMatKhauMoi.Name = "txtMatKhauMoi";
            this.txtMatKhauMoi.Size = new System.Drawing.Size(340, 27);
            this.txtMatKhauMoi.TabIndex = 1;
            this.txtMatKhauMoi.UseSystemPasswordChar = true;
            //
            // lblXacNhan
            //
            this.lblXacNhan.AutoSize = true;
            this.lblXacNhan.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblXacNhan.Location = new System.Drawing.Point(20, 180);
            this.lblXacNhan.Name = "lblXacNhan";
            this.lblXacNhan.Size = new System.Drawing.Size(156, 17);
            this.lblXacNhan.TabIndex = 3;
            this.lblXacNhan.Text = "Nhập lại mật khẩu mới";
            //
            // txtXacNhan
            //
            this.txtXacNhan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtXacNhan.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtXacNhan.Location = new System.Drawing.Point(20, 202);
            this.txtXacNhan.Name = "txtXacNhan";
            this.txtXacNhan.Size = new System.Drawing.Size(340, 27);
            this.txtXacNhan.TabIndex = 2;
            this.txtXacNhan.UseSystemPasswordChar = true;
            //
            // lblGoiY
            //
            this.lblGoiY.AutoSize = true;
            this.lblGoiY.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGoiY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblGoiY.Location = new System.Drawing.Point(20, 236);
            this.lblGoiY.Name = "lblGoiY";
            this.lblGoiY.Size = new System.Drawing.Size(250, 15);
            this.lblGoiY.TabIndex = 4;
            this.lblGoiY.Text = "Ít nhất 6 ký tự, có cả chữ và số.";
            //
            // btnLuu
            //
            this.btnLuu.Location = new System.Drawing.Point(240, 266);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(120, 40);
            this.btnLuu.TabIndex = 3;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // btnHuy
            //
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnHuy.Location = new System.Drawing.Point(130, 266);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 40);
            this.btnHuy.TabIndex = 4;
            this.btnHuy.Text = "Hủy";
            //
            // DoiMatKhauForm
            //
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(380, 324);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.lblGoiY);
            this.Controls.Add(this.txtXacNhan);
            this.Controls.Add(this.lblXacNhan);
            this.Controls.Add(this.txtMatKhauMoi);
            this.Controls.Add(this.lblMoi);
            this.Controls.Add(this.txtMatKhauCu);
            this.Controls.Add(this.lblCu);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DoiMatKhauForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Đổi mật khẩu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblCu;
        private System.Windows.Forms.TextBox txtMatKhauCu;
        private System.Windows.Forms.Label lblMoi;
        private System.Windows.Forms.TextBox txtMatKhauMoi;
        private System.Windows.Forms.Label lblXacNhan;
        private System.Windows.Forms.TextBox txtXacNhan;
        private System.Windows.Forms.Label lblGoiY;
        private QuanLyCaPhe.GUI.Controls.NutBam btnLuu;
        private QuanLyCaPhe.GUI.Controls.NutBam btnHuy;
    }
}
