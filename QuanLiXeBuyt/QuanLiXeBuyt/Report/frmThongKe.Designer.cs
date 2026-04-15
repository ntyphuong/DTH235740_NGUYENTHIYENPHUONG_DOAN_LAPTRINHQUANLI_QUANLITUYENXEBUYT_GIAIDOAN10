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
            SuspendLayout();
            // 
            // reportViewer1
            // 
            reportViewer1.Dock = DockStyle.Bottom;
            reportViewer1.Location = new Point(0, 142);
            reportViewer1.Name = "reportViewer1";
            reportViewer1.ServerReport.BearerToken = null;
            reportViewer1.Size = new Size(978, 602);
            reportViewer1.TabIndex = 0;
            // 
            // txtMin
            // 
            txtMin.Location = new Point(97, 43);
            txtMin.Name = "txtMin";
            txtMin.Size = new Size(151, 31);
            txtMin.TabIndex = 1;
            // 
            // txtMax
            // 
            txtMax.Location = new Point(344, 43);
            txtMax.Name = "txtMax";
            txtMax.Size = new Size(151, 31);
            txtMax.TabIndex = 2;
            // 
            // btnLoc
            // 
            btnLoc.Location = new Point(552, 43);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(112, 34);
            btnLoc.TabIndex = 4;
            btnLoc.Text = "Lọc";
            btnLoc.UseVisualStyleBackColor = true;
            btnLoc.Click += btnLoc_Click_1;
            // 
            // btnPDF
            // 
            btnPDF.Location = new Point(700, 43);
            btnPDF.Name = "btnPDF";
            btnPDF.Size = new Size(112, 34);
            btnPDF.TabIndex = 5;
            btnPDF.Text = "PDF";
            btnPDF.UseVisualStyleBackColor = true;
            btnPDF.Click += btnPDF_Click_1;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(854, 43);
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
            label1.Location = new Point(12, 43);
            label1.Name = "label1";
            label1.Size = new Size(63, 25);
            label1.TabIndex = 7;
            label1.Text = "Giá từ:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(266, 46);
            label2.Name = "label2";
            label2.Size = new Size(48, 25);
            label2.TabIndex = 8;
            label2.Text = "Đến:";
            // 
            // frmThongKe
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 744);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnReset);
            Controls.Add(btnPDF);
            Controls.Add(btnLoc);
            Controls.Add(txtMax);
            Controls.Add(txtMin);
            Controls.Add(reportViewer1);
            Name = "frmThongKe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thống kê";
            Load += frmThongKe_Load;
            ResumeLayout(false);
            PerformLayout();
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
    }
}