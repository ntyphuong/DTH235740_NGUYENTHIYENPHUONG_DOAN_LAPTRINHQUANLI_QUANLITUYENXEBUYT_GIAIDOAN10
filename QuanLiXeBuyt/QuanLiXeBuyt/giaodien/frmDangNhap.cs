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

            // Dùng khối 'using' để đảm bảo giải phóng bộ nhớ sau khi dùng xong database
            using (var db = new BusContext())
            {
                // 1. Tìm User trong database bằng LINQ (thay cho SELECT * WHERE...)
                // Class 'User' là do EF Core tự đẻ ra trong thư mục Models
                var account = db.Users.FirstOrDefault(u => u.Username == user);

                // 2. Kiểm tra tài khoản tồn tại
                if (account == null)
                {
                    MessageBox.Show("Tên đăng nhập không tồn tại!");
                    return;
                }

                // 3. Kiểm tra Role (Thay vì dt.Rows[0]["RoleID"])
                if (account.RoleId == 4)
                {
                    MessageBox.Show("Tài khoản khách không được phép đăng nhập hệ thống!");
                    return;
                }

                // 4. Kiểm tra mật khẩu (Sử dụng property Password trực tiếp từ object account)
                bool dungMatKhau = BCrypt.Net.BCrypt.Verify(passNhap, account.Password);

                if (!dungMatKhau)
                {
                    MessageBox.Show("Mật khẩu không đúng!");
                    return;
                }

                // 5. Gán thông tin phân quyền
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
