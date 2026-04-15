namespace QuanLiXeBuyt.GiaoDien
{
    partial class ucVeXe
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
            bttnReload = new Button();
            btnReset = new Button();
            label6 = new Label();
            txtTimKiem = new TextBox();
            dtpHanSuDung = new DateTimePicker();
            label5 = new Label();
            btnTimVe = new Button();
            btnSuaVe = new Button();
            btnXoaVe = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            picQR = new PictureBox();
            btnXuatVe = new Button();
            txtSDT = new TextBox();
            txtTenKhach = new TextBox();
            label1 = new Label();
            cboLoaiVe = new ComboBox();
            dgvDanhSachVe = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picQR).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachVe).BeginInit();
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
            splitContainer1.Panel1.Controls.Add(bttnReload);
            splitContainer1.Panel1.Controls.Add(btnReset);
            splitContainer1.Panel1.Controls.Add(label6);
            splitContainer1.Panel1.Controls.Add(txtTimKiem);
            splitContainer1.Panel1.Controls.Add(dtpHanSuDung);
            splitContainer1.Panel1.Controls.Add(label5);
            splitContainer1.Panel1.Controls.Add(btnTimVe);
            splitContainer1.Panel1.Controls.Add(btnSuaVe);
            splitContainer1.Panel1.Controls.Add(btnXoaVe);
            splitContainer1.Panel1.Controls.Add(label4);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(picQR);
            splitContainer1.Panel1.Controls.Add(btnXuatVe);
            splitContainer1.Panel1.Controls.Add(txtSDT);
            splitContainer1.Panel1.Controls.Add(txtTenKhach);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(cboLoaiVe);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvDanhSachVe);
            splitContainer1.Size = new Size(1111, 1000);
            splitContainer1.SplitterDistance = 389;
            splitContainer1.TabIndex = 0;
            splitContainer1.SplitterMoved += splitContainer1_SplitterMoved;
            // 
            // bttnReload
            // 
            bttnReload.Location = new Point(29, 743);
            bttnReload.Name = "bttnReload";
            bttnReload.Size = new Size(112, 34);
            bttnReload.TabIndex = 31;
            bttnReload.Text = "Reload";
            bttnReload.UseVisualStyleBackColor = true;
            bttnReload.Click += bttnReload_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(252, 743);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(112, 34);
            btnReset.TabIndex = 30;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 551);
            label6.Name = "label6";
            label6.Size = new Size(88, 25);
            label6.TabIndex = 16;
            label6.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(152, 551);
            txtTimKiem.Margin = new Padding(3, 4, 3, 4);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(212, 31);
            txtTimKiem.TabIndex = 15;
            // 
            // dtpHanSuDung
            // 
            dtpHanSuDung.CustomFormat = "dd/MM/yyyy";
            dtpHanSuDung.Format = DateTimePickerFormat.Custom;
            dtpHanSuDung.Location = new Point(140, 388);
            dtpHanSuDung.Margin = new Padding(3, 4, 3, 4);
            dtpHanSuDung.Name = "dtpHanSuDung";
            dtpHanSuDung.Size = new Size(210, 31);
            dtpHanSuDung.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 338);
            label5.Name = "label5";
            label5.Size = new Size(119, 25);
            label5.TabIndex = 13;
            label5.Text = "Hạn sử dụng:";
            // 
            // btnTimVe
            // 
            btnTimVe.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTimVe.ForeColor = Color.FromArgb(64, 64, 64);
            btnTimVe.Location = new Point(207, 686);
            btnTimVe.Margin = new Padding(3, 4, 3, 4);
            btnTimVe.Name = "btnTimVe";
            btnTimVe.Size = new Size(180, 50);
            btnTimVe.TabIndex = 12;
            btnTimVe.Text = "Tìm vé";
            btnTimVe.UseVisualStyleBackColor = true;
            btnTimVe.Click += btnTimVe_Click;
            // 
            // btnSuaVe
            // 
            btnSuaVe.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuaVe.ForeColor = SystemColors.MenuHighlight;
            btnSuaVe.Location = new Point(3, 686);
            btnSuaVe.Margin = new Padding(3, 4, 3, 4);
            btnSuaVe.Name = "btnSuaVe";
            btnSuaVe.Size = new Size(180, 50);
            btnSuaVe.TabIndex = 11;
            btnSuaVe.Text = "Sửa vé";
            btnSuaVe.UseVisualStyleBackColor = true;
            btnSuaVe.Click += btnSuaVe_Click;
            // 
            // btnXoaVe
            // 
            btnXoaVe.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaVe.ForeColor = Color.Maroon;
            btnXoaVe.Location = new Point(207, 614);
            btnXoaVe.Margin = new Padding(3, 4, 3, 4);
            btnXoaVe.Name = "btnXoaVe";
            btnXoaVe.Size = new Size(180, 50);
            btnXoaVe.TabIndex = 10;
            btnXoaVe.Text = "Xóa vé";
            btnXoaVe.UseVisualStyleBackColor = true;
            btnXoaVe.Click += btnXoaVe_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 449);
            label4.Name = "label4";
            label4.Size = new Size(71, 25);
            label4.TabIndex = 9;
            label4.Text = "Loại vé:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 220);
            label3.Name = "label3";
            label3.Size = new Size(121, 25);
            label3.TabIndex = 8;
            label3.Text = "Số điện thoại:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 108);
            label2.Name = "label2";
            label2.Size = new Size(138, 25);
            label2.TabIndex = 7;
            label2.Text = "Tên khách hàng:";
            // 
            // picQR
            // 
            picQR.Location = new Point(100, 801);
            picQR.Margin = new Padding(3, 4, 3, 4);
            picQR.Name = "picQR";
            picQR.Size = new Size(167, 188);
            picQR.TabIndex = 6;
            picQR.TabStop = false;
            // 
            // btnXuatVe
            // 
            btnXuatVe.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXuatVe.ForeColor = Color.Red;
            btnXuatVe.Location = new Point(3, 614);
            btnXuatVe.Margin = new Padding(3, 4, 3, 4);
            btnXuatVe.Name = "btnXuatVe";
            btnXuatVe.Size = new Size(180, 50);
            btnXuatVe.TabIndex = 5;
            btnXuatVe.Text = "Xuất vé";
            btnXuatVe.UseVisualStyleBackColor = true;
            btnXuatVe.Click += btnXuatVe_Click;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(140, 271);
            txtSDT.Margin = new Padding(3, 4, 3, 4);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(212, 31);
            txtSDT.TabIndex = 4;
            // 
            // txtTenKhach
            // 
            txtTenKhach.Location = new Point(138, 161);
            txtTenKhach.Margin = new Padding(3, 4, 3, 4);
            txtTenKhach.Name = "txtTenKhach";
            txtTenKhach.Size = new Size(212, 31);
            txtTenKhach.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(122, 39);
            label1.Name = "label1";
            label1.Size = new Size(111, 36);
            label1.TabIndex = 2;
            label1.Text = "VÉ XE";
            // 
            // cboLoaiVe
            // 
            cboLoaiVe.FormattingEnabled = true;
            cboLoaiVe.Location = new Point(152, 474);
            cboLoaiVe.Margin = new Padding(3, 4, 3, 4);
            cboLoaiVe.Name = "cboLoaiVe";
            cboLoaiVe.Size = new Size(197, 33);
            cboLoaiVe.TabIndex = 0;
            // 
            // dgvDanhSachVe
            // 
            dgvDanhSachVe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDanhSachVe.Dock = DockStyle.Fill;
            dgvDanhSachVe.Location = new Point(0, 0);
            dgvDanhSachVe.Margin = new Padding(3, 4, 3, 4);
            dgvDanhSachVe.Name = "dgvDanhSachVe";
            dgvDanhSachVe.RowHeadersWidth = 62;
            dgvDanhSachVe.RowTemplate.Height = 28;
            dgvDanhSachVe.Size = new Size(718, 1000);
            dgvDanhSachVe.TabIndex = 0;
            dgvDanhSachVe.CellClick += dgvDanhSachVe_CellClick;
            // 
            // ucVeXe
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splitContainer1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucVeXe";
            Size = new Size(1111, 1000);
            Load += ucVeXe_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picQR).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachVe).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ComboBox cboLoaiVe;
        private System.Windows.Forms.DataGridView dgvDanhSachVe;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox picQR;
        private System.Windows.Forms.Button btnXuatVe;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.TextBox txtTenKhach;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnXoaVe;
        private System.Windows.Forms.Button btnTimVe;
        private System.Windows.Forms.Button btnSuaVe;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpHanSuDung;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTimKiem;
        private Button bttnReload;
        private Button btnReset;
    }
}
