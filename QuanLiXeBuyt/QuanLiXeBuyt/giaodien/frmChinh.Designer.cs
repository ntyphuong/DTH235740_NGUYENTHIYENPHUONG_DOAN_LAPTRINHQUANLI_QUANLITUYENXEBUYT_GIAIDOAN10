namespace QuanLiXeBuyt.GiaoDien
{
    partial class frmChinh
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlChucNang = new Panel();
            label2 = new Label();
            btnTramDung = new Button();
            btnDangXuat = new Button();
            btnCaiDat = new Button();
            btnDoanhThu = new Button();
            btnVeXe = new Button();
            btnPhanCongCaTruc = new Button();
            btnNhanVien = new Button();
            btnQuanLiXe = new Button();
            btnQuanLiTuyenXe = new Button();
            btnTrangChu = new Button();
            pnlNoiDung = new Panel();
            pnlChucNang.SuspendLayout();
            SuspendLayout();
            // 
            // pnlChucNang
            // 
            pnlChucNang.BackColor = SystemColors.Control;
            pnlChucNang.Controls.Add(label2);
            pnlChucNang.Controls.Add(btnTramDung);
            pnlChucNang.Controls.Add(btnDangXuat);
            pnlChucNang.Controls.Add(btnCaiDat);
            pnlChucNang.Controls.Add(btnDoanhThu);
            pnlChucNang.Controls.Add(btnVeXe);
            pnlChucNang.Controls.Add(btnPhanCongCaTruc);
            pnlChucNang.Controls.Add(btnNhanVien);
            pnlChucNang.Controls.Add(btnQuanLiXe);
            pnlChucNang.Controls.Add(btnQuanLiTuyenXe);
            pnlChucNang.Controls.Add(btnTrangChu);
            pnlChucNang.Dock = DockStyle.Left;
            pnlChucNang.Location = new Point(0, 0);
            pnlChucNang.Margin = new Padding(3, 4, 3, 4);
            pnlChucNang.Name = "pnlChucNang";
            pnlChucNang.Size = new Size(340, 764);
            pnlChucNang.TabIndex = 3;
            pnlChucNang.Paint += pnlChucNang_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Window;
            label2.Cursor = Cursors.No;
            label2.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.MenuHighlight;
            label2.Location = new Point(3, 9);
            label2.Name = "label2";
            label2.Size = new Size(334, 36);
            label2.TabIndex = 15;
            label2.Text = "🚌LONG XUYEN BUS";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.Click += label2_Click;
            // 
            // btnTramDung
            // 
            btnTramDung.BackColor = SystemColors.HotTrack;
            btnTramDung.FlatAppearance.BorderSize = 0;
            btnTramDung.FlatAppearance.MouseOverBackColor = Color.Gray;
            btnTramDung.FlatStyle = FlatStyle.Flat;
            btnTramDung.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTramDung.ForeColor = SystemColors.ButtonHighlight;
            btnTramDung.ImageAlign = ContentAlignment.MiddleLeft;
            btnTramDung.Location = new Point(0, 207);
            btnTramDung.Margin = new Padding(3, 4, 3, 4);
            btnTramDung.Name = "btnTramDung";
            btnTramDung.Size = new Size(340, 61);
            btnTramDung.TabIndex = 14;
            btnTramDung.Text = "🚏 Trạm dừng";
            btnTramDung.TextAlign = ContentAlignment.MiddleLeft;
            btnTramDung.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTramDung.UseVisualStyleBackColor = false;
            btnTramDung.Click += btnTramDung_Click;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = SystemColors.HotTrack;
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatAppearance.MouseOverBackColor = Color.Gray;
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangXuat.ForeColor = SystemColors.ButtonHighlight;
            btnDangXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.Location = new Point(0, 276);
            btnDangXuat.Margin = new Padding(3, 4, 3, 4);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(340, 61);
            btnDangXuat.TabIndex = 12;
            btnDangXuat.Text = "🚪 Đăng xuất";
            btnDangXuat.TextAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // btnCaiDat
            // 
            btnCaiDat.BackColor = SystemColors.HotTrack;
            btnCaiDat.FlatAppearance.BorderSize = 0;
            btnCaiDat.FlatAppearance.MouseOverBackColor = Color.Gray;
            btnCaiDat.FlatStyle = FlatStyle.Flat;
            btnCaiDat.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCaiDat.ForeColor = SystemColors.ButtonHighlight;
            btnCaiDat.ImageAlign = ContentAlignment.MiddleLeft;
            btnCaiDat.Location = new Point(-3, 345);
            btnCaiDat.Margin = new Padding(3, 4, 3, 4);
            btnCaiDat.Name = "btnCaiDat";
            btnCaiDat.Size = new Size(340, 61);
            btnCaiDat.TabIndex = 11;
            btnCaiDat.Text = "⚙️ Cài đặt";
            btnCaiDat.TextAlign = ContentAlignment.MiddleLeft;
            btnCaiDat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCaiDat.UseVisualStyleBackColor = false;
            btnCaiDat.Click += btnCaiDat_Click;
            // 
            // btnDoanhThu
            // 
            btnDoanhThu.BackColor = SystemColors.HotTrack;
            btnDoanhThu.FlatAppearance.BorderSize = 0;
            btnDoanhThu.FlatAppearance.MouseOverBackColor = Color.Gray;
            btnDoanhThu.FlatStyle = FlatStyle.Flat;
            btnDoanhThu.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDoanhThu.ForeColor = SystemColors.ButtonHighlight;
            btnDoanhThu.ImageAlign = ContentAlignment.MiddleLeft;
            btnDoanhThu.Location = new Point(-3, 414);
            btnDoanhThu.Margin = new Padding(3, 4, 3, 4);
            btnDoanhThu.Name = "btnDoanhThu";
            btnDoanhThu.Size = new Size(340, 61);
            btnDoanhThu.TabIndex = 10;
            btnDoanhThu.Text = "📊 Doanh thu";
            btnDoanhThu.TextAlign = ContentAlignment.MiddleLeft;
            btnDoanhThu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDoanhThu.UseVisualStyleBackColor = false;
            btnDoanhThu.Click += btnDoanhThu_Click;
            // 
            // btnVeXe
            // 
            btnVeXe.BackColor = SystemColors.HotTrack;
            btnVeXe.FlatAppearance.BorderSize = 0;
            btnVeXe.FlatAppearance.MouseOverBackColor = Color.Gray;
            btnVeXe.FlatStyle = FlatStyle.Flat;
            btnVeXe.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVeXe.ForeColor = SystemColors.ButtonHighlight;
            btnVeXe.ImageAlign = ContentAlignment.MiddleLeft;
            btnVeXe.Location = new Point(0, 483);
            btnVeXe.Margin = new Padding(3, 4, 3, 4);
            btnVeXe.Name = "btnVeXe";
            btnVeXe.Size = new Size(340, 61);
            btnVeXe.TabIndex = 8;
            btnVeXe.Text = "💳 Quản lý Vé / QR";
            btnVeXe.TextAlign = ContentAlignment.MiddleLeft;
            btnVeXe.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnVeXe.UseVisualStyleBackColor = false;
            btnVeXe.Click += btnVeXe_Click;
            // 
            // btnPhanCongCaTruc
            // 
            btnPhanCongCaTruc.BackColor = SystemColors.HotTrack;
            btnPhanCongCaTruc.FlatAppearance.BorderSize = 0;
            btnPhanCongCaTruc.FlatAppearance.MouseOverBackColor = Color.Gray;
            btnPhanCongCaTruc.FlatStyle = FlatStyle.Flat;
            btnPhanCongCaTruc.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPhanCongCaTruc.ForeColor = SystemColors.ButtonHighlight;
            btnPhanCongCaTruc.ImageAlign = ContentAlignment.MiddleLeft;
            btnPhanCongCaTruc.Location = new Point(0, 552);
            btnPhanCongCaTruc.Margin = new Padding(3, 4, 3, 4);
            btnPhanCongCaTruc.Name = "btnPhanCongCaTruc";
            btnPhanCongCaTruc.Size = new Size(340, 61);
            btnPhanCongCaTruc.TabIndex = 6;
            btnPhanCongCaTruc.Text = "📅 Phân công ca trực";
            btnPhanCongCaTruc.TextAlign = ContentAlignment.MiddleLeft;
            btnPhanCongCaTruc.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPhanCongCaTruc.UseVisualStyleBackColor = false;
            btnPhanCongCaTruc.Click += btnPhanCongCaTruc_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.BackColor = SystemColors.HotTrack;
            btnNhanVien.FlatAppearance.BorderSize = 0;
            btnNhanVien.FlatAppearance.MouseOverBackColor = Color.Gray;
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNhanVien.ForeColor = SystemColors.ButtonHighlight;
            btnNhanVien.ImageAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.Location = new Point(0, 621);
            btnNhanVien.Margin = new Padding(3, 4, 3, 4);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(340, 61);
            btnNhanVien.TabIndex = 5;
            btnNhanVien.Text = "👥 Tài khoản";
            btnNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNhanVien.UseVisualStyleBackColor = false;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnQuanLiXe
            // 
            btnQuanLiXe.BackColor = SystemColors.HotTrack;
            btnQuanLiXe.FlatAppearance.BorderSize = 0;
            btnQuanLiXe.FlatAppearance.MouseOverBackColor = Color.Gray;
            btnQuanLiXe.FlatStyle = FlatStyle.Flat;
            btnQuanLiXe.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQuanLiXe.ForeColor = SystemColors.ButtonHighlight;
            btnQuanLiXe.ImageAlign = ContentAlignment.MiddleLeft;
            btnQuanLiXe.Location = new Point(-3, 690);
            btnQuanLiXe.Margin = new Padding(3, 4, 3, 4);
            btnQuanLiXe.Name = "btnQuanLiXe";
            btnQuanLiXe.Size = new Size(340, 61);
            btnQuanLiXe.TabIndex = 4;
            btnQuanLiXe.Text = "🚌 Quản lý Xe";
            btnQuanLiXe.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLiXe.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnQuanLiXe.UseVisualStyleBackColor = false;
            btnQuanLiXe.Click += btnQuanLiXe_Click;
            // 
            // btnQuanLiTuyenXe
            // 
            btnQuanLiTuyenXe.BackColor = SystemColors.HotTrack;
            btnQuanLiTuyenXe.FlatAppearance.BorderSize = 0;
            btnQuanLiTuyenXe.FlatAppearance.MouseOverBackColor = Color.Gray;
            btnQuanLiTuyenXe.FlatStyle = FlatStyle.Flat;
            btnQuanLiTuyenXe.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQuanLiTuyenXe.ForeColor = SystemColors.ButtonHighlight;
            btnQuanLiTuyenXe.ImageAlign = ContentAlignment.MiddleLeft;
            btnQuanLiTuyenXe.Location = new Point(0, 138);
            btnQuanLiTuyenXe.Margin = new Padding(3, 4, 3, 4);
            btnQuanLiTuyenXe.Name = "btnQuanLiTuyenXe";
            btnQuanLiTuyenXe.Size = new Size(340, 61);
            btnQuanLiTuyenXe.TabIndex = 1;
            btnQuanLiTuyenXe.Text = "📍 Quản lý Tuyến xe";
            btnQuanLiTuyenXe.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLiTuyenXe.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnQuanLiTuyenXe.UseVisualStyleBackColor = false;
            btnQuanLiTuyenXe.Click += btnQuanLiTuyenXe_Click;
            // 
            // btnTrangChu
            // 
            btnTrangChu.BackColor = SystemColors.HotTrack;
            btnTrangChu.FlatAppearance.BorderSize = 0;
            btnTrangChu.FlatAppearance.MouseOverBackColor = Color.Gray;
            btnTrangChu.FlatStyle = FlatStyle.Flat;
            btnTrangChu.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTrangChu.ForeColor = SystemColors.ButtonHighlight;
            btnTrangChu.ImageAlign = ContentAlignment.MiddleLeft;
            btnTrangChu.Location = new Point(3, 69);
            btnTrangChu.Margin = new Padding(3, 4, 3, 4);
            btnTrangChu.Name = "btnTrangChu";
            btnTrangChu.Size = new Size(340, 61);
            btnTrangChu.TabIndex = 0;
            btnTrangChu.Text = "Trang Chủ";
            btnTrangChu.TextAlign = ContentAlignment.MiddleLeft;
            btnTrangChu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTrangChu.UseVisualStyleBackColor = false;
            btnTrangChu.Click += btnTrangChu_Click;
            // 
            // pnlNoiDung
            // 
            pnlNoiDung.Dock = DockStyle.Fill;
            pnlNoiDung.Location = new Point(340, 0);
            pnlNoiDung.Margin = new Padding(3, 4, 3, 4);
            pnlNoiDung.Name = "pnlNoiDung";
            pnlNoiDung.Size = new Size(1038, 764);
            pnlNoiDung.TabIndex = 4;
            pnlNoiDung.Paint += pnlNoiDung_Paint;
            // 
            // frmChinh
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1378, 764);
            Controls.Add(pnlNoiDung);
            Controls.Add(pnlChucNang);
            IsMdiContainer = true;
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trang chủ";
            WindowState = FormWindowState.Maximized;
            Load += frmChinh_Load;
            pnlChucNang.ResumeLayout(false);
            pnlChucNang.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlChucNang;
        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.Button btnTrangChu;
        private System.Windows.Forms.Button btnNhanVien;
        private System.Windows.Forms.Button btnQuanLiXe;
        private System.Windows.Forms.Button btnQuanLiTuyenXe;
        private System.Windows.Forms.Button btnVeXe;
        private System.Windows.Forms.Button btnPhanCongCaTruc;
        private System.Windows.Forms.Button btnDoanhThu;
        private System.Windows.Forms.Button btnCaiDat;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btnTramDung;
        private Label label2;
    }
}