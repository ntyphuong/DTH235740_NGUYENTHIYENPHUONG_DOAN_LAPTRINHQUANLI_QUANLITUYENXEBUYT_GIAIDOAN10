namespace QuanLiXeBuyt.GiaoDien
{
    partial class ucDoanhThu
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
            groupBox1 = new GroupBox();
            dgvDoanhThu = new DataGridView();
            dtpTuNgay = new DateTimePicker();
            dtpDenNgay = new DateTimePicker();
            btnThongKe = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lblSoVe = new Label();
            lblDoanhThu = new Label();
            btnXuatExcel = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvDoanhThu);
            groupBox1.Location = new Point(3, 469);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(1327, 778);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Bảng thống kê";
            // 
            // dgvDoanhThu
            // 
            dgvDoanhThu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoanhThu.Dock = DockStyle.Fill;
            dgvDoanhThu.Location = new Point(3, 28);
            dgvDoanhThu.Margin = new Padding(3, 4, 3, 4);
            dgvDoanhThu.Name = "dgvDoanhThu";
            dgvDoanhThu.RowHeadersWidth = 62;
            dgvDoanhThu.RowTemplate.Height = 28;
            dgvDoanhThu.Size = new Size(1321, 746);
            dgvDoanhThu.TabIndex = 0;
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(284, 132);
            dtpTuNgay.Margin = new Padding(3, 4, 3, 4);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(222, 31);
            dtpTuNgay.TabIndex = 2;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(986, 126);
            dtpDenNgay.Margin = new Padding(3, 4, 3, 4);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(222, 31);
            dtpDenNgay.TabIndex = 3;
            // 
            // btnThongKe
            // 
            btnThongKe.Location = new Point(404, 232);
            btnThongKe.Margin = new Padding(3, 4, 3, 4);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(189, 62);
            btnThongKe.TabIndex = 4;
            btnThongKe.Text = "Thống kê doanh thu";
            btnThongKe.UseVisualStyleBackColor = true;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(545, 32);
            label1.Name = "label1";
            label1.Size = new Size(191, 32);
            label1.TabIndex = 6;
            label1.Text = "DOANH THU ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(83, 128);
            label2.Name = "label2";
            label2.Size = new Size(80, 25);
            label2.TabIndex = 7;
            label2.Text = "Từ ngày:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(778, 132);
            label3.Name = "label3";
            label3.Size = new Size(92, 25);
            label3.TabIndex = 8;
            label3.Text = "Đến ngày:";
            // 
            // lblSoVe
            // 
            lblSoVe.AutoSize = true;
            lblSoVe.Location = new Point(83, 308);
            lblSoVe.Name = "lblSoVe";
            lblSoVe.Size = new Size(125, 25);
            lblSoVe.TabIndex = 9;
            lblSoVe.Text = "Số vé đã bán: ";
            // 
            // lblDoanhThu
            // 
            lblDoanhThu.AutoSize = true;
            lblDoanhThu.Location = new Point(83, 400);
            lblDoanhThu.Name = "lblDoanhThu";
            lblDoanhThu.Size = new Size(96, 25);
            lblDoanhThu.TabIndex = 10;
            lblDoanhThu.Text = "Tổng tiền: ";
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Location = new Point(651, 232);
            btnXuatExcel.Margin = new Padding(3, 4, 3, 4);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(189, 62);
            btnXuatExcel.TabIndex = 11;
            btnXuatExcel.Text = "Xuất excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // ucDoanhThu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnXuatExcel);
            Controls.Add(lblDoanhThu);
            Controls.Add(lblSoVe);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnThongKe);
            Controls.Add(dtpDenNgay);
            Controls.Add(dtpTuNgay);
            Controls.Add(groupBox1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucDoanhThu";
            Size = new Size(1333, 1250);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvDoanhThu;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSoVe;
        private System.Windows.Forms.Label lblDoanhThu;
        private System.Windows.Forms.Button btnXuatExcel;
    }
}
