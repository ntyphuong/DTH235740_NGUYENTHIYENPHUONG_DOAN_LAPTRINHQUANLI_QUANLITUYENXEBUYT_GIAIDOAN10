namespace QuanLiXeBuyt.Report
{
    partial class frmThongKe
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
            reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            txtMin = new TextBox();
            txtMax = new TextBox();
            btnLoc = new Button();
            btnPDF = new Button();
            btnReset = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // reportViewer1
            // 
            reportViewer1.Dock = DockStyle.Fill;
            reportViewer1.Location = new Point(0, 0);
            reportViewer1.Name = "reportViewer1";
            reportViewer1.ServerReport.BearerToken = null;
            reportViewer1.Size = new Size(978, 744);
            reportViewer1.TabIndex = 0;
            // 
            // txtMin
            // 
            txtMin.Location = new Point(130, 53);
            txtMin.Name = "txtMin";
            txtMin.Size = new Size(151, 31);
            txtMin.TabIndex = 1;
            // 
            // txtMax
            // 
            txtMax.Location = new Point(412, 53);
            txtMax.Name = "txtMax";
            txtMax.Size = new Size(151, 31);
            txtMax.TabIndex = 2;
            // 
            // btnLoc
            // 
            btnLoc.Location = new Point(620, 53);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(112, 34);
            btnLoc.TabIndex = 4;
            btnLoc.Text = "Lọc";
            btnLoc.UseVisualStyleBackColor = true;
            btnLoc.Click += btnLoc_Click_1;
            // 
            // btnPDF
            // 
            btnPDF.Location = new Point(738, 51);
            btnPDF.Name = "btnPDF";
            btnPDF.Size = new Size(112, 34);
            btnPDF.TabIndex = 5;
            btnPDF.Text = "PDF";
            btnPDF.UseVisualStyleBackColor = true;
            btnPDF.Click += btnPDF_Click_1;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(856, 53);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(112, 34);
            btnReset.TabIndex = 6;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 53);
            label1.Name = "label1";
            label1.Size = new Size(63, 25);
            label1.TabIndex = 7;
            label1.Text = "Giá từ:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(322, 53);
            label2.Name = "label2";
            label2.Size = new Size(48, 25);
            label2.TabIndex = 8;
            label2.Text = "Đến:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.FlatStyle = FlatStyle.Flat;
            label3.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.Highlight;
            label3.Location = new Point(313, 9);
            label3.Name = "label3";
            label3.Size = new Size(366, 36);
            label3.TabIndex = 9;
            label3.Text = "THỐNG KÊ TUYẾN XE ";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnReset);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnPDF);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnLoc);
            panel1.Controls.Add(txtMin);
            panel1.Controls.Add(txtMax);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(978, 97);
            panel1.TabIndex = 10;
            // 
            // frmThongKe
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(978, 744);
            Controls.Add(panel1);
            Controls.Add(reportViewer1);
            Name = "frmThongKe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thống kê";
            WindowState = FormWindowState.Maximized;
            Load += frmThongKe_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private TextBox txtMin;
        private TextBox txtMax;
        private Button btnLoc;
        private Button btnPDF;
        private Button btnReset;
        private Label label1;
        private Label label2;
        private Label label3;
        private Panel panel1;
    }
}