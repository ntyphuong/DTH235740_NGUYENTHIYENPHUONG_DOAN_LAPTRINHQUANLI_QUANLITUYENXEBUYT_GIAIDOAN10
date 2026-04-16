namespace QuanLiXeBuyt.GiaoDien
{
    partial class ucTramDung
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
            dgvTramDung = new DataGridView();
            panel1 = new Panel();
            label1 = new Label();
            btnReload = new Button();
            label2 = new Label();
            txtTimKiem = new TextBox();
            label3 = new Label();
            btnTimKiem = new Button();
            label4 = new Label();
            btnReset = new Button();
            btnThemTram = new Button();
            txtKinhDo = new TextBox();
            btnXoaTram = new Button();
            txtViDo = new TextBox();
            btnSuaTram = new Button();
            txtTenTram = new TextBox();
            mapTram = new GMap.NET.WindowsForms.GMapControl();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTramDung).BeginInit();
            panel1.SuspendLayout();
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
            splitContainer1.Panel1.Controls.Add(panel2);
            splitContainer1.Panel1.Controls.Add(panel1);
            splitContainer1.Panel1.Paint += splitContainer1_Panel1_Paint;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(mapTram);
            splitContainer1.Size = new Size(1333, 1000);
            splitContainer1.SplitterDistance = 443;
            splitContainer1.SplitterWidth = 5;
            splitContainer1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            panel2.Controls.Add(dgvTramDung);
            panel2.Location = new Point(3, 505);
            panel2.Name = "panel2";
            panel2.Size = new Size(437, 492);
            panel2.TabIndex = 34;
            // 
            // dgvTramDung
            // 
            dgvTramDung.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTramDung.Dock = DockStyle.Fill;
            dgvTramDung.Location = new Point(0, 0);
            dgvTramDung.Margin = new Padding(3, 4, 3, 4);
            dgvTramDung.Name = "dgvTramDung";
            dgvTramDung.RowHeadersWidth = 62;
            dgvTramDung.RowTemplate.Height = 28;
            dgvTramDung.Size = new Size(437, 492);
            dgvTramDung.TabIndex = 0;
            dgvTramDung.CellContentClick += dgvTramDung_CellContentClick;
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnReload);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtTimKiem);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnTimKiem);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(btnReset);
            panel1.Controls.Add(btnThemTram);
            panel1.Controls.Add(txtKinhDo);
            panel1.Controls.Add(btnXoaTram);
            panel1.Controls.Add(txtViDo);
            panel1.Controls.Add(btnSuaTram);
            panel1.Controls.Add(txtTenTram);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(439, 496);
            panel1.TabIndex = 33;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(128, 16);
            label1.Name = "label1";
            label1.Size = new Size(161, 26);
            label1.TabIndex = 1;
            label1.Text = "TRẠM DỪNG";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnReload
            // 
            btnReload.Location = new Point(271, 450);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(112, 34);
            btnReload.TabIndex = 32;
            btnReload.Text = "Reload";
            btnReload.UseVisualStyleBackColor = true;
            btnReload.Click += btnReload_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 93);
            label2.Name = "label2";
            label2.Size = new Size(84, 25);
            label2.TabIndex = 2;
            label2.Text = "Tên trạm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(203, 401);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(180, 31);
            txtTimKiem.TabIndex = 31;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 149);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 3;
            label3.Text = "Vĩ độ:";
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(36, 398);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(142, 34);
            btnTimKiem.TabIndex = 30;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 218);
            label4.Name = "label4";
            label4.Size = new Size(77, 25);
            label4.TabIndex = 4;
            label4.Text = "Kinh độ:";
            // 
            // btnReset
            // 
            btnReset.Location = new Point(36, 450);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(112, 34);
            btnReset.TabIndex = 29;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnThemTram
            // 
            btnThemTram.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemTram.Location = new Point(36, 290);
            btnThemTram.Margin = new Padding(3, 4, 3, 4);
            btnThemTram.Name = "btnThemTram";
            btnThemTram.Size = new Size(83, 87);
            btnThemTram.TabIndex = 5;
            btnThemTram.Text = "Thêm trạm";
            btnThemTram.UseVisualStyleBackColor = true;
            btnThemTram.Click += btnThemTram_Click;
            // 
            // txtKinhDo
            // 
            txtKinhDo.Location = new Point(115, 214);
            txtKinhDo.Margin = new Padding(3, 4, 3, 4);
            txtKinhDo.Name = "txtKinhDo";
            txtKinhDo.Size = new Size(282, 31);
            txtKinhDo.TabIndex = 10;
            // 
            // btnXoaTram
            // 
            btnXoaTram.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaTram.ForeColor = Color.Red;
            btnXoaTram.Location = new Point(170, 290);
            btnXoaTram.Margin = new Padding(3, 4, 3, 4);
            btnXoaTram.Name = "btnXoaTram";
            btnXoaTram.Size = new Size(83, 87);
            btnXoaTram.TabIndex = 6;
            btnXoaTram.Text = "Xóa trạm";
            btnXoaTram.UseVisualStyleBackColor = true;
            btnXoaTram.Click += btnXoaTram_Click;
            // 
            // txtViDo
            // 
            txtViDo.Location = new Point(115, 149);
            txtViDo.Margin = new Padding(3, 4, 3, 4);
            txtViDo.Name = "txtViDo";
            txtViDo.Size = new Size(282, 31);
            txtViDo.TabIndex = 9;
            // 
            // btnSuaTram
            // 
            btnSuaTram.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuaTram.ForeColor = SystemColors.MenuHighlight;
            btnSuaTram.Location = new Point(310, 290);
            btnSuaTram.Margin = new Padding(3, 4, 3, 4);
            btnSuaTram.Name = "btnSuaTram";
            btnSuaTram.Size = new Size(83, 87);
            btnSuaTram.TabIndex = 7;
            btnSuaTram.Text = "Sửa trạm";
            btnSuaTram.UseVisualStyleBackColor = true;
            btnSuaTram.Click += btnSuaTram_Click;
            // 
            // txtTenTram
            // 
            txtTenTram.Location = new Point(115, 89);
            txtTenTram.Margin = new Padding(3, 4, 3, 4);
            txtTenTram.Name = "txtTenTram";
            txtTenTram.Size = new Size(282, 31);
            txtTenTram.TabIndex = 8;
            // 
            // mapTram
            // 
            mapTram.Bearing = 0F;
            mapTram.CanDragMap = true;
            mapTram.Dock = DockStyle.Fill;
            mapTram.EmptyTileColor = Color.Navy;
            mapTram.GrayScaleMode = false;
            mapTram.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            mapTram.LevelsKeepInMemory = 5;
            mapTram.Location = new Point(0, 0);
            mapTram.Margin = new Padding(3, 4, 3, 4);
            mapTram.MarkersEnabled = true;
            mapTram.MaxZoom = 2;
            mapTram.MinZoom = 2;
            mapTram.MouseWheelZoomEnabled = true;
            mapTram.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            mapTram.Name = "mapTram";
            mapTram.NegativeMode = false;
            mapTram.PolygonsEnabled = true;
            mapTram.RetryLoadTile = 0;
            mapTram.RoutesEnabled = true;
            mapTram.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            mapTram.SelectedAreaFillColor = Color.FromArgb(33, 65, 105, 225);
            mapTram.ShowTileGridLines = false;
            mapTram.Size = new Size(885, 1000);
            mapTram.TabIndex = 0;
            mapTram.Zoom = 0D;
            // 
            // ucTramDung
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splitContainer1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucTramDung";
            Size = new Size(1333, 1000);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTramDung).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TextBox txtKinhDo;
        private System.Windows.Forms.TextBox txtViDo;
        private System.Windows.Forms.TextBox txtTenTram;
        private System.Windows.Forms.Button btnSuaTram;
        private System.Windows.Forms.Button btnXoaTram;
        private System.Windows.Forms.Button btnThemTram;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvTramDung;
        private GMap.NET.WindowsForms.GMapControl mapTram;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private Button btnReset;
        private Button btnReload;
        private Panel panel2;
        private Panel panel1;
    }
}
