namespace QuanLiXeBuyt.GiaoDien
{
    partial class ucXeBus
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
            label1 = new Label();
            panel1 = new Panel();
            dgvXeBus = new DataGridView();
            groupBox1 = new GroupBox();
            label5 = new Label();
            cboTrangThai = new ComboBox();
            btnThemAnh = new Button();
            label4 = new Label();
            label2 = new Label();
            btnSuaXe = new Button();
            btnXoaXe = new Button();
            btnThemXe = new Button();
            cboTuyenXe = new ComboBox();
            txtBienSo = new TextBox();
            picXeBus = new PictureBox();
            btnReset = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvXeBus).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picXeBus).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.HotTrack;
            label1.Location = new Point(597, 54);
            label1.Name = "label1";
            label1.Size = new Size(156, 36);
            label1.TabIndex = 0;
            label1.Text = "XE BUÝT";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvXeBus);
            panel1.Location = new Point(630, 199);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(632, 831);
            panel1.TabIndex = 1;
            // 
            // dgvXeBus
            // 
            dgvXeBus.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvXeBus.Dock = DockStyle.Fill;
            dgvXeBus.Location = new Point(0, 0);
            dgvXeBus.Margin = new Padding(3, 4, 3, 4);
            dgvXeBus.Name = "dgvXeBus";
            dgvXeBus.RowHeadersWidth = 62;
            dgvXeBus.RowTemplate.Height = 28;
            dgvXeBus.Size = new Size(632, 831);
            dgvXeBus.TabIndex = 0;
            dgvXeBus.CellContentClick += dgvXeBus_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnReset);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(cboTrangThai);
            groupBox1.Controls.Add(btnThemAnh);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnSuaXe);
            groupBox1.Controls.Add(btnXoaXe);
            groupBox1.Controls.Add(btnThemXe);
            groupBox1.Controls.Add(cboTuyenXe);
            groupBox1.Controls.Add(txtBienSo);
            groupBox1.Location = new Point(57, 199);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(474, 482);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Chức năng";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 162);
            label5.Name = "label5";
            label5.Size = new Size(93, 25);
            label5.TabIndex = 26;
            label5.Text = "Trạng thái:";
            // 
            // cboTrangThai
            // 
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Sẵn sàng", "Đang chạy", "Bảo trì" });
            cboTrangThai.Location = new Point(257, 162);
            cboTrangThai.Margin = new Padding(3, 4, 3, 4);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(177, 33);
            cboTrangThai.TabIndex = 25;
            // 
            // btnThemAnh
            // 
            btnThemAnh.Location = new Point(256, 430);
            btnThemAnh.Margin = new Padding(3, 4, 3, 4);
            btnThemAnh.Name = "btnThemAnh";
            btnThemAnh.Size = new Size(178, 36);
            btnThemAnh.TabIndex = 24;
            btnThemAnh.Text = "Thêm ảnh";
            btnThemAnh.UseVisualStyleBackColor = true;
            btnThemAnh.Click += btnThemAnh_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 244);
            label4.Name = "label4";
            label4.Size = new Size(85, 25);
            label4.TabIndex = 23;
            label4.Text = "Tuyến xe:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 96);
            label2.Name = "label2";
            label2.Size = new Size(95, 25);
            label2.TabIndex = 21;
            label2.Text = "Biển số xe:";
            // 
            // btnSuaXe
            // 
            btnSuaXe.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuaXe.ForeColor = SystemColors.MenuHighlight;
            btnSuaXe.Location = new Point(351, 316);
            btnSuaXe.Margin = new Padding(3, 4, 3, 4);
            btnSuaXe.Name = "btnSuaXe";
            btnSuaXe.Size = new Size(83, 86);
            btnSuaXe.TabIndex = 20;
            btnSuaXe.Text = "Sửa xe";
            btnSuaXe.UseVisualStyleBackColor = true;
            btnSuaXe.Click += btnSuaXe_Click;
            // 
            // btnXoaXe
            // 
            btnXoaXe.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaXe.ForeColor = Color.Red;
            btnXoaXe.Location = new Point(202, 316);
            btnXoaXe.Margin = new Padding(3, 4, 3, 4);
            btnXoaXe.Name = "btnXoaXe";
            btnXoaXe.Size = new Size(83, 86);
            btnXoaXe.TabIndex = 19;
            btnXoaXe.Text = "Xóa xe";
            btnXoaXe.UseVisualStyleBackColor = true;
            btnXoaXe.Click += btnXoaXe_Click;
            // 
            // btnThemXe
            // 
            btnThemXe.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemXe.Location = new Point(69, 316);
            btnThemXe.Margin = new Padding(3, 4, 3, 4);
            btnThemXe.Name = "btnThemXe";
            btnThemXe.Size = new Size(83, 86);
            btnThemXe.TabIndex = 18;
            btnThemXe.Text = "Thêm xe";
            btnThemXe.UseVisualStyleBackColor = true;
            btnThemXe.Click += btnThemXe_Click;
            // 
            // cboTuyenXe
            // 
            cboTuyenXe.FormattingEnabled = true;
            cboTuyenXe.Location = new Point(257, 244);
            cboTuyenXe.Margin = new Padding(3, 4, 3, 4);
            cboTuyenXe.Name = "cboTuyenXe";
            cboTuyenXe.Size = new Size(177, 33);
            cboTuyenXe.TabIndex = 3;
            // 
            // txtBienSo
            // 
            txtBienSo.Location = new Point(123, 89);
            txtBienSo.Margin = new Padding(3, 4, 3, 4);
            txtBienSo.Name = "txtBienSo";
            txtBienSo.Size = new Size(311, 31);
            txtBienSo.TabIndex = 0;
            // 
            // picXeBus
            // 
            picXeBus.Location = new Point(57, 709);
            picXeBus.Margin = new Padding(3, 4, 3, 4);
            picXeBus.Name = "picXeBus";
            picXeBus.Size = new Size(474, 321);
            picXeBus.SizeMode = PictureBoxSizeMode.StretchImage;
            picXeBus.TabIndex = 3;
            picXeBus.TabStop = false;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(69, 430);
            btnReset.Margin = new Padding(3, 4, 3, 4);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(178, 36);
            btnReset.TabIndex = 27;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // ucXeBus
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(picXeBus);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucXeBus";
            Size = new Size(1333, 1250);
            Load += ucXeBus_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvXeBus).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picXeBus).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvXeBus;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cboTuyenXe;
        private System.Windows.Forms.TextBox txtBienSo;
        private System.Windows.Forms.Button btnSuaXe;
        private System.Windows.Forms.Button btnXoaXe;
        private System.Windows.Forms.Button btnThemXe;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnThemAnh;
        private System.Windows.Forms.PictureBox picXeBus;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private Button btnReset;
    }
}
