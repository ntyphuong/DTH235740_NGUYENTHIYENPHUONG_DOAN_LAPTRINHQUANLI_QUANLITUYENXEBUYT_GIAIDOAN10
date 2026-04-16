namespace QuanLiXeBuyt.GiaoDien
{
    partial class ucTuyenXe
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
            panel2 = new Panel();
            dgvTuyenXe = new DataGridView();
            panel1 = new Panel();
            bttnReload = new Button();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            btnReset = new Button();
            btnThongKe = new Button();
            txtMaTuyen = new TextBox();
            label5 = new Label();
            label4 = new Label();
            cboTramCuoi = new ComboBox();
            cboTramDau = new ComboBox();
            txtGiaVe = new TextBox();
            txtTenTuyen = new TextBox();
            btnSuaTram = new Button();
            btnXoaTram = new Button();
            btnThemTram = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            mapTuyen = new GMap.NET.WindowsForms.GMapControl();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTuyenXe).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Margin = new Padding(4, 6, 4, 6);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(panel2);
            splitContainer1.Panel1.Controls.Add(panel1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(mapTuyen);
            splitContainer1.Size = new Size(1800, 1160);
            splitContainer1.SplitterDistance = 597;
            splitContainer1.SplitterWidth = 7;
            splitContainer1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvTuyenXe);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 546);
            panel2.Margin = new Padding(4, 6, 4, 6);
            panel2.Name = "panel2";
            panel2.Size = new Size(597, 614);
            panel2.TabIndex = 1;
            // 
            // dgvTuyenXe
            // 
            dgvTuyenXe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTuyenXe.Dock = DockStyle.Fill;
            dgvTuyenXe.Location = new Point(0, 0);
            dgvTuyenXe.Margin = new Padding(3, 4, 3, 4);
            dgvTuyenXe.Name = "dgvTuyenXe";
            dgvTuyenXe.RowHeadersWidth = 62;
            dgvTuyenXe.RowTemplate.Height = 28;
            dgvTuyenXe.Size = new Size(597, 614);
            dgvTuyenXe.TabIndex = 0;
            dgvTuyenXe.CellContentClick += dgvTuyenXe_CellClick;
            // 
            // panel1
            // 
            panel1.Controls.Add(bttnReload);
            panel1.Controls.Add(txtTimKiem);
            panel1.Controls.Add(btnTimKiem);
            panel1.Controls.Add(btnReset);
            panel1.Controls.Add(btnThongKe);
            panel1.Controls.Add(txtMaTuyen);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(cboTramCuoi);
            panel1.Controls.Add(cboTramDau);
            panel1.Controls.Add(txtGiaVe);
            panel1.Controls.Add(txtTenTuyen);
            panel1.Controls.Add(btnSuaTram);
            panel1.Controls.Add(btnXoaTram);
            panel1.Controls.Add(btnThemTram);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 6, 4, 6);
            panel1.Name = "panel1";
            panel1.Size = new Size(597, 1160);
            panel1.TabIndex = 0;
            // 
            // bttnReload
            // 
            bttnReload.Location = new Point(428, 470);
            bttnReload.Name = "bttnReload";
            bttnReload.Size = new Size(112, 34);
            bttnReload.TabIndex = 29;
            bttnReload.Text = "Reload";
            bttnReload.UseVisualStyleBackColor = true;
            bttnReload.Click += bttnReload_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(210, 423);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(180, 31);
            txtTimKiem.TabIndex = 28;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(43, 420);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(142, 34);
            btnTimKiem.TabIndex = 27;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(428, 420);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(112, 34);
            btnReset.TabIndex = 26;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThongKe.ForeColor = SystemColors.GrayText;
            btnThongKe.Location = new Point(457, 314);
            btnThongKe.Margin = new Padding(3, 4, 3, 4);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(83, 86);
            btnThongKe.TabIndex = 25;
            btnThongKe.Text = "Thống kê";
            btnThongKe.UseVisualStyleBackColor = true;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // txtMaTuyen
            // 
            txtMaTuyen.Location = new Point(197, 205);
            txtMaTuyen.Margin = new Padding(3, 4, 3, 4);
            txtMaTuyen.Name = "txtMaTuyen";
            txtMaTuyen.Size = new Size(282, 31);
            txtMaTuyen.TabIndex = 24;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(43, 205);
            label5.Name = "label5";
            label5.Size = new Size(95, 25);
            label5.TabIndex = 23;
            label5.Text = "Mã tuyến: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 260);
            label4.Name = "label4";
            label4.Size = new Size(107, 25);
            label4.TabIndex = 22;
            label4.Text = "Chọn tuyến:";
            // 
            // cboTramCuoi
            // 
            cboTramCuoi.FormattingEnabled = true;
            cboTramCuoi.Location = new Point(344, 256);
            cboTramCuoi.Margin = new Padding(3, 4, 3, 4);
            cboTramCuoi.Name = "cboTramCuoi";
            cboTramCuoi.Size = new Size(134, 33);
            cboTramCuoi.TabIndex = 21;
            // 
            // cboTramDau
            // 
            cboTramDau.FormattingEnabled = true;
            cboTramDau.Location = new Point(197, 256);
            cboTramDau.Margin = new Padding(3, 4, 3, 4);
            cboTramDau.Name = "cboTramDau";
            cboTramDau.Size = new Size(134, 33);
            cboTramDau.TabIndex = 20;
            cboTramDau.SelectedIndexChanged += cboTramDau_SelectedIndexChanged_1;
            // 
            // txtGiaVe
            // 
            txtGiaVe.Location = new Point(197, 142);
            txtGiaVe.Margin = new Padding(3, 4, 3, 4);
            txtGiaVe.Name = "txtGiaVe";
            txtGiaVe.Size = new Size(282, 31);
            txtGiaVe.TabIndex = 19;
            // 
            // txtTenTuyen
            // 
            txtTenTuyen.Location = new Point(197, 82);
            txtTenTuyen.Margin = new Padding(3, 4, 3, 4);
            txtTenTuyen.Name = "txtTenTuyen";
            txtTenTuyen.Size = new Size(282, 31);
            txtTenTuyen.TabIndex = 18;
            // 
            // btnSuaTram
            // 
            btnSuaTram.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuaTram.ForeColor = SystemColors.MenuHighlight;
            btnSuaTram.Location = new Point(320, 314);
            btnSuaTram.Margin = new Padding(3, 4, 3, 4);
            btnSuaTram.Name = "btnSuaTram";
            btnSuaTram.Size = new Size(83, 86);
            btnSuaTram.TabIndex = 17;
            btnSuaTram.Text = "Sửa tuyến";
            btnSuaTram.UseVisualStyleBackColor = true;
            btnSuaTram.Click += btnSuaTram_Click;
            // 
            // btnXoaTram
            // 
            btnXoaTram.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaTram.ForeColor = Color.Red;
            btnXoaTram.Location = new Point(182, 314);
            btnXoaTram.Margin = new Padding(3, 4, 3, 4);
            btnXoaTram.Name = "btnXoaTram";
            btnXoaTram.Size = new Size(83, 86);
            btnXoaTram.TabIndex = 16;
            btnXoaTram.Text = "Xóa tuyến";
            btnXoaTram.UseVisualStyleBackColor = true;
            btnXoaTram.Click += btnXoaTram_Click;
            // 
            // btnThemTram
            // 
            btnThemTram.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemTram.Location = new Point(43, 314);
            btnThemTram.Margin = new Padding(3, 4, 3, 4);
            btnThemTram.Name = "btnThemTram";
            btnThemTram.Size = new Size(83, 86);
            btnThemTram.TabIndex = 15;
            btnThemTram.Text = "Thêm tuyến";
            btnThemTram.UseVisualStyleBackColor = true;
            btnThemTram.Click += btnThemTram_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 142);
            label3.Name = "label3";
            label3.Size = new Size(69, 25);
            label3.TabIndex = 13;
            label3.Text = "Giá vé: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 82);
            label2.Name = "label2";
            label2.Size = new Size(91, 25);
            label2.TabIndex = 12;
            label2.Text = "Tên tuyến:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(193, 23);
            label1.Name = "label1";
            label1.Size = new Size(239, 26);
            label1.TabIndex = 11;
            label1.Text = "QUẢN LÍ TUYẾN XE";
            // 
            // mapTuyen
            // 
            mapTuyen.Bearing = 0F;
            mapTuyen.CanDragMap = true;
            mapTuyen.Dock = DockStyle.Fill;
            mapTuyen.EmptyTileColor = Color.Navy;
            mapTuyen.GrayScaleMode = false;
            mapTuyen.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            mapTuyen.LevelsKeepInMemory = 5;
            mapTuyen.Location = new Point(0, 0);
            mapTuyen.Margin = new Padding(3, 4, 3, 4);
            mapTuyen.MarkersEnabled = true;
            mapTuyen.MaxZoom = 2;
            mapTuyen.MinZoom = 2;
            mapTuyen.MouseWheelZoomEnabled = true;
            mapTuyen.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            mapTuyen.Name = "mapTuyen";
            mapTuyen.NegativeMode = false;
            mapTuyen.PolygonsEnabled = true;
            mapTuyen.RetryLoadTile = 0;
            mapTuyen.RoutesEnabled = true;
            mapTuyen.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            mapTuyen.SelectedAreaFillColor = Color.FromArgb(33, 65, 105, 225);
            mapTuyen.ShowTileGridLines = false;
            mapTuyen.Size = new Size(1196, 1160);
            mapTuyen.TabIndex = 0;
            mapTuyen.Zoom = 0D;
            // 
            // ucTuyenXe
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splitContainer1);
            Margin = new Padding(4, 6, 4, 6);
            Name = "ucTuyenXe";
            Size = new Size(1800, 1160);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTuyenXe).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvTuyenXe;
        private System.Windows.Forms.ComboBox cboTramCuoi;
        private System.Windows.Forms.ComboBox cboTramDau;
        private System.Windows.Forms.TextBox txtGiaVe;
        private System.Windows.Forms.TextBox txtTenTuyen;
        private System.Windows.Forms.Button btnSuaTram;
        private System.Windows.Forms.Button btnXoaTram;
        private System.Windows.Forms.Button btnThemTram;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private GMap.NET.WindowsForms.GMapControl mapTuyen;
        private System.Windows.Forms.TextBox txtMaTuyen;
        private System.Windows.Forms.Label label5;
        private Button btnThongKe;
        private Button btnReset;
        private Button btnTimKiem;
        private TextBox txtTimKiem;
        private Button bttnReload;
    }
}
