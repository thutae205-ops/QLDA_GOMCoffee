namespace QuanLyCaPhe.GUI.Dialogs
{
    partial class ThongBaoForm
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
            this.pnlNen = new System.Windows.Forms.Panel();
            this.lblNoiDung = new System.Windows.Forms.Label();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblIcon = new System.Windows.Forms.Label();
            this.pnlNut = new System.Windows.Forms.FlowLayoutPanel();
            this.btnDongY = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnHuy = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.pnlNen.SuspendLayout();
            this.pnlNut.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlNen
            //
            this.pnlNen.BackColor = System.Drawing.Color.White;
            this.pnlNen.Controls.Add(this.lblNoiDung);
            this.pnlNen.Controls.Add(this.lblTieuDe);
            this.pnlNen.Controls.Add(this.lblIcon);
            this.pnlNen.Controls.Add(this.pnlNut);
            this.pnlNen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNen.Location = new System.Drawing.Point(1, 1);
            this.pnlNen.Name = "pnlNen";
            this.pnlNen.Padding = new System.Windows.Forms.Padding(20);
            this.pnlNen.Size = new System.Drawing.Size(438, 208);
            this.pnlNen.TabIndex = 0;
            //
            // lblNoiDung
            //
            this.lblNoiDung.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblNoiDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(36)))), ((int)(((byte)(32)))));
            this.lblNoiDung.Location = new System.Drawing.Point(88, 58);
            this.lblNoiDung.Name = "lblNoiDung";
            this.lblNoiDung.Size = new System.Drawing.Size(330, 82);
            this.lblNoiDung.TabIndex = 2;
            this.lblNoiDung.Text = "Nội dung thông báo";
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblTieuDe.Location = new System.Drawing.Point(86, 22);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(92, 30);
            this.lblTieuDe.TabIndex = 1;
            this.lblTieuDe.Text = "Thông báo";
            //
            // lblIcon
            //
            this.lblIcon.Font = new System.Drawing.Font("Segoe MDL2 Assets", 26F);
            this.lblIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.lblIcon.Location = new System.Drawing.Point(20, 24);
            this.lblIcon.Name = "lblIcon";
            this.lblIcon.Size = new System.Drawing.Size(56, 56);
            this.lblIcon.TabIndex = 0;
            this.lblIcon.Text = "";
            this.lblIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlNut
            //
            this.pnlNut.Controls.Add(this.btnDongY);
            this.pnlNut.Controls.Add(this.btnHuy);
            this.pnlNut.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlNut.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlNut.Location = new System.Drawing.Point(20, 142);
            this.pnlNut.Name = "pnlNut";
            this.pnlNut.Size = new System.Drawing.Size(398, 46);
            this.pnlNut.TabIndex = 3;
            //
            // btnDongY
            //
            this.btnDongY.Location = new System.Drawing.Point(285, 3);
            this.btnDongY.Name = "btnDongY";
            this.btnDongY.Size = new System.Drawing.Size(110, 38);
            this.btnDongY.TabIndex = 0;
            this.btnDongY.Text = "Đồng ý";
            this.btnDongY.Click += new System.EventHandler(this.btnDongY_Click);
            //
            // btnHuy
            //
            this.btnHuy.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnHuy.Location = new System.Drawing.Point(169, 3);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(110, 38);
            this.btnHuy.TabIndex = 1;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            //
            // ThongBaoForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(110)))), ((int)(((byte)(99)))));
            this.ClientSize = new System.Drawing.Size(440, 210);
            this.Controls.Add(this.pnlNen);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "ThongBaoForm";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thông báo";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ThongBaoForm_KeyDown);
            this.pnlNen.ResumeLayout(false);
            this.pnlNen.PerformLayout();
            this.pnlNut.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlNen;
        private System.Windows.Forms.Label lblIcon;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblNoiDung;
        private System.Windows.Forms.FlowLayoutPanel pnlNut;
        private QuanLyCaPhe.GUI.Controls.NutBam btnDongY;
        private QuanLyCaPhe.GUI.Controls.NutBam btnHuy;
    }
}
