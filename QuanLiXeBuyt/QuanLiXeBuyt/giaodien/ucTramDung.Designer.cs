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
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            btnReset = new Button();
            txtKinhDo = new TextBox();
            txtViDo = new TextBox();
            txtTenTram = new TextBox();
            btnSuaTram = new Button();
            btnXoaTram = new Button();
            btnThemTram = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvTramDung = new DataGridView();
            mapTram = new GMap.NET.WindowsForms.GMapControl();
            btnReload = new Button();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTramDung).BeginInit();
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
            splitContainer1.Panel1.Controls.Add(txtTimKiem);
            splitContainer1.Panel1.Controls.Add(btnTimKiem);
            splitContainer1.Panel1.Controls.Add(btnReset);
            splitContainer1.Panel1.Controls.Add(txtKinhDo);
            splitContainer1.Panel1.Controls.Add(txtViDo);
            splitContainer1.Panel1.Controls.Add(txtTenTram);
            splitContainer1.Panel1.Controls.Add(btnSuaTram);
            splitContainer1.Panel1.Controls.Add(btnXoaTram);
            splitContainer1.Panel1.Controls.Add(btnThemTram);
            splitContainer1.Panel1.Controls.Add(label4);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(dgvTramDung);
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
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(200, 414);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(180, 31);
            txtTimKiem.TabIndex = 31;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(33, 411);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(142, 34);
            btnTimKiem.TabIndex = 30;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(33, 463);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(112, 34);
            btnReset.TabIndex = 29;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // txtKinhDo
            // 
            txtKinhDo.Location = new Point(112, 227);
            txtKinhDo.Margin = new Padding(3, 4, 3, 4);
            txtKinhDo.Name = "txtKinhDo";
            txtKinhDo.Size = new Size(282, 31);
            txtKinhDo.TabIndex = 10;
            // 
            // txtViDo
            // 
            txtViDo.Location = new Point(112, 162);
            txtViDo.Margin = new Padding(3, 4, 3, 4);
            txtViDo.Name = "txtViDo";
            txtViDo.Size = new Size(282, 31);
            txtViDo.TabIndex = 9;
            // 
            // txtTenTram
            // 
            txtTenTram.Location = new Point(112, 102);
            txtTenTram.Margin = new Padding(3, 4, 3, 4);
            txtTenTram.Name = "txtTenTram";
            txtTenTram.Size = new Size(282, 31);
            txtTenTram.TabIndex = 8;
            // 
            // btnSuaTram
            // 
            btnSuaTram.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuaTram.ForeColor = SystemColors.MenuHighlight;
            btnSuaTram.Location = new Point(307, 303);
            btnSuaTram.Margin = new Padding(3, 4, 3, 4);
            btnSuaTram.Name = "btnSuaTram";
            btnSuaTram.Size = new Size(83, 87);
            btnSuaTram.TabIndex = 7;
            btnSuaTram.Text = "Sửa trạm";
            btnSuaTram.UseVisualStyleBackColor = true;
            btnSuaTram.Click += btnSuaTram_Click;
            // 
            // btnXoaTram
            // 
            btnXoaTram.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaTram.ForeColor = Color.Red;
            btnXoaTram.Location = new Point(167, 303);
            btnXoaTram.Margin = new Padding(3, 4, 3, 4);
            btnXoaTram.Name = "btnXoaTram";
            btnXoaTram.Size = new Size(83, 87);
            btnXoaTram.TabIndex = 6;
            btnXoaTram.Text = "Xóa trạm";
            btnXoaTram.UseVisualStyleBackColor = true;
            btnXoaTram.Click += btnXoaTram_Click;
            // 
            // btnThemTram
            // 
            btnThemTram.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemTram.Location = new Point(33, 303);
            btnThemTram.Margin = new Padding(3, 4, 3, 4);
            btnThemTram.Name = "btnThemTram";
            btnThemTram.Size = new Size(83, 87);
            btnThemTram.TabIndex = 5;
            btnThemTram.Text = "Thêm trạm";
            btnThemTram.UseVisualStyleBackColor = true;
            btnThemTram.Click += btnThemTram_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 231);
            label4.Name = "label4";
            label4.Size = new Size(77, 25);
            label4.TabIndex = 4;
            label4.Text = "Kinh độ:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 162);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 3;
            label3.Text = "Vĩ độ:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 106);
            label2.Name = "label2";
            label2.Size = new Size(84, 25);
            label2.TabIndex = 2;
            label2.Text = "Tên trạm:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(125, 29);
            label1.Name = "label1";
            label1.Size = new Size(161, 26);
            label1.TabIndex = 1;
            label1.Text = "TRẠM DỪNG";
            // 
            // dgvTramDung
            // 
            dgvTramDung.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTramDung.Location = new Point(3, 504);
            dgvTramDung.Margin = new Padding(3, 4, 3, 4);
            dgvTramDung.Name = "dgvTramDung";
            dgvTramDung.RowHeadersWidth = 62;
            dgvTramDung.RowTemplate.Height = 28;
            dgvTramDung.Size = new Size(442, 494);
            dgvTramDung.TabIndex = 0;
            dgvTramDung.CellContentClick += dgvTramDung_CellContentClick;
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
            // btnReload
            // 
            btnReload.Location = new Point(268, 463);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(112, 34);
            btnReload.TabIndex = 32;
            btnReload.Text = "Reload";
            btnReload.UseVisualStyleBackColor = true;
            btnReload.Click += btnReload_Click;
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
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTramDung).EndInit();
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
    }
}
