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
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(278, 28);
            label1.Name = "label1";
            label1.Size = new Size(325, 36);
            label1.TabIndex = 0;
            label1.Text = "CÀI ĐẶT HỆ THỐNG";
            // 
            // txtOldPass
            // 
            txtOldPass.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtOldPass.Location = new Point(261, 139);
            txtOldPass.Name = "txtOldPass";
            txtOldPass.Size = new Size(441, 31);
            txtOldPass.TabIndex = 1;
            // 
            // txtNewPass
            // 
            txtNewPass.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtNewPass.Location = new Point(261, 257);
            txtNewPass.Name = "txtNewPass";
            txtNewPass.Size = new Size(441, 31);
            txtNewPass.TabIndex = 2;
            // 
            // txtConfirm
            // 
            txtConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtConfirm.Location = new Point(261, 369);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new Size(441, 31);
            txtConfirm.TabIndex = 3;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(77, 139);
            label2.Name = "label2";
            label2.Size = new Size(113, 25);
            label2.TabIndex = 4;
            label2.Text = "Mật khẩu cũ:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(77, 257);
            label3.Name = "label3";
            label3.Size = new Size(126, 25);
            label3.TabIndex = 5;
            label3.Text = "Mật khẩu mới:";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Location = new Point(77, 369);
            label4.Name = "label4";
            label4.Size = new Size(167, 25);
            label4.TabIndex = 6;
            label4.Text = "Xác nhận mật khẩu:";
            // 
            // btnDoiMK
            // 
            btnDoiMK.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDoiMK.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDoiMK.Location = new Point(314, 445);
            btnDoiMK.Name = "btnDoiMK";
            btnDoiMK.Size = new Size(128, 34);
            btnDoiMK.TabIndex = 7;
            btnDoiMK.Text = "Đổi mật khẩu";
            btnDoiMK.UseVisualStyleBackColor = true;
            btnDoiMK.Click += btnDoiMK_Click;
            // 
            // btnReset
            // 
            btnReset.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnReset.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReset.Location = new Point(491, 445);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(112, 34);
            btnReset.TabIndex = 8;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnHuongDan
            // 
            btnHuongDan.Anchor = AnchorStyles.Bottom;
            btnHuongDan.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuongDan.Location = new Point(314, 512);
            btnHuongDan.Name = "btnHuongDan";
            btnHuongDan.Size = new Size(289, 34);
            btnHuongDan.TabIndex = 9;
            btnHuongDan.Text = "Hướng dẫn sử dụng";
            btnHuongDan.UseVisualStyleBackColor = true;
            btnHuongDan.Click += btnHuongDan_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnHuongDan);
            panel1.Controls.Add(txtOldPass);
            panel1.Controls.Add(btnReset);
            panel1.Controls.Add(txtNewPass);
            panel1.Controls.Add(btnDoiMK);
            panel1.Controls.Add(txtConfirm);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(860, 550);
            panel1.TabIndex = 10;
            panel1.Paint += panel1_Paint;
            // 
            // ucCaiDat
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = SystemColors.ControlLight;
            Controls.Add(panel1);
            ForeColor = Color.IndianRed;
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucCaiDat";
            Size = new Size(860, 550);
            Load += ucCaiDat_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);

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
        private Panel panel1;
    }
}
