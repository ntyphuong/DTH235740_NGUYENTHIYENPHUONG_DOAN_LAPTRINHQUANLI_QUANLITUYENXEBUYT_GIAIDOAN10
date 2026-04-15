namespace QuanLiXeBuyt.GiaoDien
{
    partial class ucTaiKhoan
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            splitContainer1 = new SplitContainer();
            btnReload = new Button();
            btnReset1 = new Button();
            cboLoc = new ComboBox();
            btnLoc = new Button();
            btnReset = new Button();
            label4 = new Label();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnSuaNhanVien = new Button();
            btnXoaNhanVien = new Button();
            btnThemNhanVien = new Button();
            cboVaiTro = new ComboBox();
            txtMatKhau = new TextBox();
            txtTaiKhoan = new TextBox();
            txtHoTen = new TextBox();
            label1 = new Label();
            dgvNhanVien = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Margin = new Padding(3, 4, 3, 4);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(btnReload);
            splitContainer1.Panel1.Controls.Add(btnReset1);
            splitContainer1.Panel1.Controls.Add(cboLoc);
            splitContainer1.Panel1.Controls.Add(btnLoc);
            splitContainer1.Panel1.Controls.Add(btnReset);
            splitContainer1.Panel1.Controls.Add(label4);
            splitContainer1.Panel1.Controls.Add(label5);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(btnSuaNhanVien);
            splitContainer1.Panel1.Controls.Add(btnXoaNhanVien);
            splitContainer1.Panel1.Controls.Add(btnThemNhanVien);
            splitContainer1.Panel1.Controls.Add(cboVaiTro);
            splitContainer1.Panel1.Controls.Add(txtMatKhau);
            splitContainer1.Panel1.Controls.Add(txtTaiKhoan);
            splitContainer1.Panel1.Controls.Add(txtHoTen);
            splitContainer1.Panel1.Controls.Add(label1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvNhanVien);
            splitContainer1.Size = new Size(1300, 1000);
            splitContainer1.SplitterDistance = 433;
            splitContainer1.TabIndex = 0;
            // 
            // btnReload
            // 
            btnReload.Location = new Point(185, 953);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(108, 34);
            btnReload.TabIndex = 34;
            btnReload.Text = "Reload";
            btnReload.UseVisualStyleBackColor = true;
            btnReload.Click += btnReload_Click;
            // 
            // btnReset1
            // 
            btnReset1.Location = new Point(300, 953);
            btnReset1.Name = "btnReset1";
            btnReset1.Size = new Size(108, 34);
            btnReset1.TabIndex = 33;
            btnReset1.Text = "Reset";
            btnReset1.UseVisualStyleBackColor = true;
            btnReset1.Click += btnReset1_Click;
            // 
            // cboLoc
            // 
            cboLoc.FormattingEnabled = true;
            cboLoc.Location = new Point(185, 863);
            cboLoc.Margin = new Padding(3, 4, 3, 4);
            cboLoc.Name = "cboLoc";
            cboLoc.Size = new Size(223, 33);
            cboLoc.TabIndex = 31;
            // 
            // btnLoc
            // 
            btnLoc.Location = new Point(55, 863);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(79, 43);
            btnLoc.TabIndex = 30;
            btnLoc.Text = "Lọc";
            btnLoc.UseVisualStyleBackColor = true;
            btnLoc.Click += btnLoc_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(0, 0);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 32;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 658);
            label4.Name = "label4";
            label4.Size = new Size(67, 25);
            label4.TabIndex = 14;
            label4.Text = "Vai trò:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 479);
            label5.Name = "label5";
            label5.Size = new Size(90, 25);
            label5.TabIndex = 13;
            label5.Text = "Mật khẩu:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 328);
            label3.Name = "label3";
            label3.Size = new Size(120, 25);
            label3.TabIndex = 12;
            label3.Text = "Tên tài khoản:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 170);
            label2.Name = "label2";
            label2.Size = new Size(93, 25);
            label2.TabIndex = 11;
            label2.Text = "Họ và tên:";
            // 
            // btnSuaNhanVien
            // 
            btnSuaNhanVien.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuaNhanVien.ForeColor = SystemColors.MenuHighlight;
            btnSuaNhanVien.Location = new Point(325, 740);
            btnSuaNhanVien.Margin = new Padding(3, 4, 3, 4);
            btnSuaNhanVien.Name = "btnSuaNhanVien";
            btnSuaNhanVien.Size = new Size(83, 86);
            btnSuaNhanVien.TabIndex = 10;
            btnSuaNhanVien.Text = "Sửa tài khoản";
            btnSuaNhanVien.UseVisualStyleBackColor = true;
            btnSuaNhanVien.Click += btnSuaNhanVien_Click;
            // 
            // btnXoaNhanVien
            // 
            btnXoaNhanVien.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaNhanVien.ForeColor = Color.Red;
            btnXoaNhanVien.Location = new Point(185, 740);
            btnXoaNhanVien.Margin = new Padding(3, 4, 3, 4);
            btnXoaNhanVien.Name = "btnXoaNhanVien";
            btnXoaNhanVien.Size = new Size(83, 86);
            btnXoaNhanVien.TabIndex = 9;
            btnXoaNhanVien.Text = "Xóa tài khoản";
            btnXoaNhanVien.UseVisualStyleBackColor = true;
            btnXoaNhanVien.Click += btnXoaNhanVien_Click;
            // 
            // btnThemNhanVien
            // 
            btnThemNhanVien.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemNhanVien.Location = new Point(51, 740);
            btnThemNhanVien.Margin = new Padding(3, 4, 3, 4);
            btnThemNhanVien.Name = "btnThemNhanVien";
            btnThemNhanVien.Size = new Size(83, 86);
            btnThemNhanVien.TabIndex = 8;
            btnThemNhanVien.Text = "Thêm tài khoản";
            btnThemNhanVien.UseVisualStyleBackColor = true;
            btnThemNhanVien.Click += btnThemNhanVien_Click;
            // 
            // cboVaiTro
            // 
            cboVaiTro.FormattingEnabled = true;
            cboVaiTro.Location = new Point(200, 658);
            cboVaiTro.Margin = new Padding(3, 4, 3, 4);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Size = new Size(212, 33);
            cboVaiTro.TabIndex = 4;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(119, 530);
            txtMatKhau.Margin = new Padding(3, 4, 3, 4);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(302, 31);
            txtMatKhau.TabIndex = 3;
            // 
            // txtTaiKhoan
            // 
            txtTaiKhoan.Location = new Point(119, 386);
            txtTaiKhoan.Margin = new Padding(3, 4, 3, 4);
            txtTaiKhoan.Name = "txtTaiKhoan";
            txtTaiKhoan.Size = new Size(302, 31);
            txtTaiKhoan.TabIndex = 2;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(119, 220);
            txtHoTen.Margin = new Padding(3, 4, 3, 4);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(302, 31);
            txtHoTen.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(112, 55);
            label1.Name = "label1";
            label1.Size = new Size(200, 36);
            label1.TabIndex = 0;
            label1.Text = "TÀI KHOẢN";
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Dock = DockStyle.Fill;
            dgvNhanVien.Location = new Point(0, 0);
            dgvNhanVien.Margin = new Padding(3, 4, 3, 4);
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.RowHeadersWidth = 62;
            dgvNhanVien.RowTemplate.Height = 28;
            dgvNhanVien.Size = new Size(863, 1000);
            dgvNhanVien.TabIndex = 0;
            dgvNhanVien.CellContentClick += dgvNhanVien_CellClick;
            // 
            // ucTaiKhoan
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splitContainer1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucTaiKhoan";
            Size = new Size(1300, 1000);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ComboBox cboVaiTro;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.TextBox txtTaiKhoan;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvNhanVien;
        private System.Windows.Forms.Button btnSuaNhanVien;
        private System.Windows.Forms.Button btnXoaNhanVien;
        private System.Windows.Forms.Button btnThemNhanVien;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private Button btnLoc;
        private Button btnReset;
        private ComboBox cboLoc;
        private Button btnReset1;
        private Button btnReload;
    }
}
