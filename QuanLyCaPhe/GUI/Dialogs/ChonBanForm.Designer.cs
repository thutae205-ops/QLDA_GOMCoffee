namespace QuanLyCaPhe.GUI.Dialogs
{
    partial class ChonBanForm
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
            this.flpBan = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlDuoi = new System.Windows.Forms.Panel();
            this.lblDaChon = new System.Windows.Forms.Label();
            this.btnHuy = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.btnDongY = new QuanLyCaPhe.GUI.Controls.NutBam();
            this.pnlDuoi.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTieuDe
            //
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblTieuDe.Location = new System.Drawing.Point(16, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(488, 40);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Chọn bàn";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // flpBan
            //
            this.flpBan.AutoScroll = true;
            this.flpBan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.flpBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBan.Location = new System.Drawing.Point(16, 52);
            this.flpBan.Name = "flpBan";
            this.flpBan.Padding = new System.Windows.Forms.Padding(6);
            this.flpBan.Size = new System.Drawing.Size(488, 300);
            this.flpBan.TabIndex = 1;
            //
            // pnlDuoi
            //
            this.pnlDuoi.Controls.Add(this.lblDaChon);
            this.pnlDuoi.Controls.Add(this.btnHuy);
            this.pnlDuoi.Controls.Add(this.btnDongY);
            this.pnlDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuoi.Location = new System.Drawing.Point(16, 352);
            this.pnlDuoi.Name = "pnlDuoi";
            this.pnlDuoi.Size = new System.Drawing.Size(488, 60);
            this.pnlDuoi.TabIndex = 2;
            //
            // lblDaChon
            //
            this.lblDaChon.AutoSize = true;
            this.lblDaChon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDaChon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(123)))), ((int)(((byte)(114)))));
            this.lblDaChon.Location = new System.Drawing.Point(0, 22);
            this.lblDaChon.Name = "lblDaChon";
            this.lblDaChon.Size = new System.Drawing.Size(127, 19);
            this.lblDaChon.TabIndex = 2;
            this.lblDaChon.Text = "Chưa chọn bàn nào";
            //
            // btnHuy
            //
            this.btnHuy.Kieu = QuanLyCaPhe.GUI.Controls.KieuNut.Phu;
            this.btnHuy.Location = new System.Drawing.Point(262, 14);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 40);
            this.btnHuy.TabIndex = 1;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            //
            // btnDongY
            //
            this.btnDongY.Enabled = false;
            this.btnDongY.Location = new System.Drawing.Point(368, 14);
            this.btnDongY.Name = "btnDongY";
            this.btnDongY.Size = new System.Drawing.Size(120, 40);
            this.btnDongY.TabIndex = 0;
            this.btnDongY.Text = "Đồng ý";
            this.btnDongY.Click += new System.EventHandler(this.btnDongY_Click);
            //
            // ChonBanForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.AcceptButton = this.btnDongY;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(520, 424);
            this.Controls.Add(this.flpBan);
            this.Controls.Add(this.pnlDuoi);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ChonBanForm";
            this.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chọn bàn";
            this.pnlDuoi.ResumeLayout(false);
            this.pnlDuoi.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.FlowLayoutPanel flpBan;
        private System.Windows.Forms.Panel pnlDuoi;
        private System.Windows.Forms.Label lblDaChon;
        private QuanLyCaPhe.GUI.Controls.NutBam btnHuy;
        private QuanLyCaPhe.GUI.Controls.NutBam btnDongY;
    }
}
