namespace QuanLyCaPhe.GUI.Dialogs
{
    partial class NhapLieuForm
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
            this.lblNoiDung = new System.Windows.Forms.Label();
            this.txtGiaTri = new System.Windows.Forms.TextBox();
            this.btnDongY = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnHuy = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.SuspendLayout();
            //
            // lblNoiDung
            //
            this.lblNoiDung.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblNoiDung.Location = new System.Drawing.Point(18, 16);
            this.lblNoiDung.Name = "lblNoiDung";
            this.lblNoiDung.Size = new System.Drawing.Size(384, 50);
            this.lblNoiDung.TabIndex = 0;
            this.lblNoiDung.Text = "Nhập giá trị";
            //
            // txtGiaTri
            //
            this.txtGiaTri.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGiaTri.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtGiaTri.Location = new System.Drawing.Point(20, 72);
            this.txtGiaTri.MaxLength = 200;
            this.txtGiaTri.Name = "txtGiaTri";
            this.txtGiaTri.Size = new System.Drawing.Size(380, 27);
            this.txtGiaTri.TabIndex = 1;
            //
            // btnDongY
            //
            this.btnDongY.Location = new System.Drawing.Point(290, 116);
            this.btnDongY.Name = "btnDongY";
            this.btnDongY.Size = new System.Drawing.Size(110, 38);
            this.btnDongY.TabIndex = 2;
            this.btnDongY.Text = "Đồng ý";
            this.btnDongY.Click += new System.EventHandler(this.btnDongY_Click);
            //
            // btnHuy
            //
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnHuy.Location = new System.Drawing.Point(184, 116);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 38);
            this.btnHuy.TabIndex = 3;
            this.btnHuy.Text = "Hủy";
            //
            // NhapLieuForm
            //
            this.AcceptButton = this.btnDongY;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(420, 170);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnDongY);
            this.Controls.Add(this.txtGiaTri);
            this.Controls.Add(this.lblNoiDung);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NhapLieuForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nhập thông tin";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNoiDung;
        private System.Windows.Forms.TextBox txtGiaTri;
        private QuanLyCaPhe.GUI.Controls.NutBam btnDongY;
        private QuanLyCaPhe.GUI.Controls.NutBam btnHuy;
    }
}
