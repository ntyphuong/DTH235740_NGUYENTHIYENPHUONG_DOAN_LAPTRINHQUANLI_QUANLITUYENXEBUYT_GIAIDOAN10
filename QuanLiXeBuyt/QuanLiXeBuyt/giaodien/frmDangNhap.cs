using QuanLiXeBuyt.NghiepVu;
using QuanLiXeBuyt.Models; 
using System;
using System.Linq; 
using System.Windows.Forms;
namespace QuanLiXeBuyt.GiaoDien
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string user = txtTaiKhoan.Text.Trim();
            string passNhap = txtMatKhau.Text;
            using (var db = new BusContext())
            {
                var account = db.Users.FirstOrDefault(u => u.Username == user);
                if (account == null)
                {
                    MessageBox.Show("Tên đăng nhập không tồn tại!");
                    return;
                }
                if (account.RoleId == 4)
                {
                    MessageBox.Show("Tài khoản khách không được phép đăng nhập hệ thống!");
                    return;
                }
                bool dungMatKhau = BCrypt.Net.BCrypt.Verify(passNhap, account.Password);

                if (!dungMatKhau)
                {
                    MessageBox.Show("Mật khẩu không đúng!");
                    return;
                }
                PhanQuyen.FullName = account.FullName;
                PhanQuyen.RoleID = (int)account.RoleId;
                PhanQuyen.Username = account.Username;

                MessageBox.Show("Chào mừng " + PhanQuyen.FullName);

                this.Hide();
                frmChinh f = new frmChinh();
                f.ShowDialog();
                this.Close();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
