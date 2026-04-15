namespace QuanLiXeBuyt.GiaoDien
{
    partial class ucCaiDat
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
            txtOldPass = new TextBox();
            txtNewPass = new TextBox();
            txtConfirm = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnDoiMK = new Button();
            btnReset = new Button();
            btnHuongDan = new Button();
            helpProvider1 = new HelpProvider();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(240, 46);
            label1.Name = "label1";
            label1.Size = new Size(325, 36);
            label1.TabIndex = 0;
            label1.Text = "CÀI ĐẶT HỆ THỐNG";
            // 
            // txtOldPass
            // 
            txtOldPass.Location = new Point(223, 157);
            txtOldPass.Name = "txtOldPass";
            txtOldPass.Size = new Size(441, 31);
            txtOldPass.TabIndex = 1;
            // 
            // txtNewPass
            // 
            txtNewPass.Location = new Point(223, 275);
            txtNewPass.Name = "txtNewPass";
            txtNewPass.Size = new Size(441, 31);
            txtNewPass.TabIndex = 2;
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new Point(223, 387);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new Size(441, 31);
            txtConfirm.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 157);
            label2.Name = "label2";
            label2.Size = new Size(113, 25);
            label2.TabIndex = 4;
            label2.Text = "Mật khẩu cũ:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(39, 275);
            label3.Name = "label3";
            label3.Size = new Size(126, 25);
            label3.TabIndex = 5;
            label3.Text = "Mật khẩu mới:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(39, 387);
            label4.Name = "label4";
            label4.Size = new Size(167, 25);
            label4.TabIndex = 6;
            label4.Text = "Xác nhận mật khẩu:";
            // 
            // btnDoiMK
            // 
            btnDoiMK.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDoiMK.Location = new Point(276, 463);
            btnDoiMK.Name = "btnDoiMK";
            btnDoiMK.Size = new Size(128, 34);
            btnDoiMK.TabIndex = 7;
            btnDoiMK.Text = "Đổi mật khẩu";
            btnDoiMK.UseVisualStyleBackColor = true;
            btnDoiMK.Click += btnDoiMK_Click;
            // 
            // btnReset
            // 
            btnReset.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReset.Location = new Point(453, 463);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(112, 34);
            btnReset.TabIndex = 8;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnHuongDan
            // 
            btnHuongDan.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuongDan.Location = new Point(276, 530);
            btnHuongDan.Name = "btnHuongDan";
            btnHuongDan.Size = new Size(289, 34);
            btnHuongDan.TabIndex = 9;
            btnHuongDan.Text = "Hướng dẫn sử dụng";
            btnHuongDan.UseVisualStyleBackColor = true;
            btnHuongDan.Click += btnHuongDan_Click;
            //  
            // ucCaiDat
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = SystemColors.ControlLight;
            Controls.Add(btnHuongDan);
            Controls.Add(btnReset);
            Controls.Add(btnDoiMK);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtConfirm);
            Controls.Add(txtNewPass);
            Controls.Add(txtOldPass);
            Controls.Add(label1);
            ForeColor = Color.IndianRed;
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucCaiDat";
            Size = new Size(800, 600);
            Load += ucCaiDat_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label label1;
        private TextBox txtOldPass;
        private TextBox txtNewPass;
        private TextBox txtConfirm;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnDoiMK;
        private Button btnReset;
        private Button btnHuongDan;
        private HelpProvider helpProvider1;
    }
}
