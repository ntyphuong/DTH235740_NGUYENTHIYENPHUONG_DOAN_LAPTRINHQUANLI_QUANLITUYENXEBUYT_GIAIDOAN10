using BCrypt.Net;
using QuanLiXeBuyt.Models;
using QuanLiXeBuyt.NghiepVu;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace QuanLiXeBuyt.GiaoDien
{
    public partial class ucCaiDat : UserControl
    {
        public ucCaiDat()
        {
            InitializeComponent();
        }

        private void ucCaiDat_Load(object sender, EventArgs e)
        {
            txtOldPass.UseSystemPasswordChar = true;
            txtNewPass.UseSystemPasswordChar = true;
            txtConfirm.UseSystemPasswordChar = true;


            helpProvider1.SetShowHelp(txtOldPass, true);
            helpProvider1.SetHelpString(txtOldPass, "Nhập mật khẩu hiện tại");

            helpProvider1.SetShowHelp(txtNewPass, true);
            helpProvider1.SetHelpString(txtNewPass, "Mật khẩu mới phải có ít nhất 6 ký tự");

            helpProvider1.SetShowHelp(txtConfirm, true);
            helpProvider1.SetHelpString(txtConfirm, "Nhập lại mật khẩu mới");

            helpProvider1.SetShowHelp(btnDoiMK, true);
            helpProvider1.SetHelpString(btnDoiMK, "Nhấn để đổi mật khẩu");

            helpProvider1.SetShowHelp(btnHuongDan, true);
            helpProvider1.SetHelpString(btnHuongDan, "Mở hướng dẫn sử dụng chi tiết");
        }

        // ================= ĐỔI MẬT KHẨU =================
        private void btnDoiMK_Click(object sender, EventArgs e)
        {
            string oldPass = txtOldPass.Text.Trim();
            string newPass = txtNewPass.Text.Trim();
            string confirm = txtConfirm.Text.Trim();

            if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirm))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (newPass != confirm)
            {
                MessageBox.Show("Xác nhận mật khẩu không khớp!");
                txtConfirm.Focus();
                return;
            }

            if (newPass.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải >= 6 ký tự!");
                txtNewPass.Focus();
                return;
            }

            using var context = new BusContext();

            var user = context.Users.FirstOrDefault(u => u.Username == PhanQuyen.Username);

            if (user == null)
            {
                MessageBox.Show("Không tìm thấy người dùng!");
                return;
            }

            bool isCorrect = BCrypt.Net.BCrypt.Verify(oldPass, user.Password);

            if (!isCorrect)
            {
                MessageBox.Show("Mật khẩu cũ không đúng!");
                txtOldPass.Focus();
                return;
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(newPass);
            context.SaveChanges();

            MessageBox.Show("Đổi mật khẩu thành công!");
            ResetForm();
        }

        // ================= RESET =================
        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            txtOldPass.Clear();
            txtNewPass.Clear();
            txtConfirm.Clear();
            txtOldPass.Focus();
        }

        // ================= HƯỚNG DẪN =================
        private void btnHuongDan_Click(object sender, EventArgs e)
        {
            string path = Application.StartupPath + "\\huongdan.html";

            if (!System.IO.File.Exists(path))
            {
                MessageBox.Show("Không tìm thấy file hướng dẫn!");
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}