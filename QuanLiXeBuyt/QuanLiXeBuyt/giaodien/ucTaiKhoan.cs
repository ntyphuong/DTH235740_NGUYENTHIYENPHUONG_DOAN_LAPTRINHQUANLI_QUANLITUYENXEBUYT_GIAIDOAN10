using QuanLiXeBuyt.Models; // Sử dụng bộ Model mới
using QuanLiXeBuyt.NghiepVu;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq; // Cực kỳ quan trọng để dùng LINQ
using System.Windows.Forms;

namespace QuanLiXeBuyt.GiaoDien
{
    public partial class ucTaiKhoan : UserControl
    {
        int nhanVienID_DangChon = -1;
        public ucTaiKhoan()
        {
            InitializeComponent();
            LoadChucVu();
            LoadDataNhanVien();
            LoadLocVaiTro();
        }
        private void LoadChucVu()
        {
            using (var db = new BusContext())
            {
                var roles = db.Roles.ToList();
                cboVaiTro.DataSource = roles;
                cboVaiTro.DisplayMember = "RoleName";
                cboVaiTro.ValueMember = "RoleId"; // Kiểm tra lại tên property trong Model (có thể là RoleId)
            }
        }

        private void LoadDataNhanVien()
        {
            using (var db = new BusContext())
            {
                var dsNhanVien = (from u in db.Users
                                  join r in db.Roles on u.RoleId equals r.RoleId
                                  select new
                                  {
                                      u.UserId,
                                      u.Username,
                                      u.Password,
                                      u.FullName,
                                      r.RoleName,
                                      u.RoleId
                                  }).ToList();

                dgvNhanVien.DataSource = dsNhanVien;

                // Ẩn các cột ID
                if (dgvNhanVien.Columns["UserId"] != null) dgvNhanVien.Columns["UserId"].Visible = false;
                if (dgvNhanVien.Columns["RoleId"] != null) dgvNhanVien.Columns["RoleId"].Visible = false;

                dgvNhanVien.Columns["Username"].HeaderText = "Tài khoản";
                dgvNhanVien.Columns["Password"].HeaderText = "Mật khẩu";
                dgvNhanVien.Columns["FullName"].HeaderText = "Họ và Tên";
                dgvNhanVien.Columns["RoleName"].HeaderText = "Chức vụ";
            }
        }

        private void btnThemNhanVien_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTaiKhoan.Text) || string.IsNullOrEmpty(txtHoTen.Text))
            {
                MessageBox.Show("Bạn nhập đủ thông tin giùm tui nhen!");
                return;
            }

            using (var db = new BusContext())
            {
                // Mã hóa mật khẩu
                string passHashed = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text.Trim());

                // Tạo object User mới
                User moi = new User
                {
                    Username = txtTaiKhoan.Text.Trim(),
                    Password = passHashed,
                    FullName = txtHoTen.Text.Trim(),
                    RoleId = (int)cboVaiTro.SelectedValue
                };

                db.Users.Add(moi); // Thêm vào tập hợp
                db.SaveChanges(); // Lưu xuống Database

                MessageBox.Show("Thêm thành công rồi nè!");
                LoadDataNhanVien();
            }
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                nhanVienID_DangChon = Convert.ToInt32(row.Cells["UserId"].Value);
                txtTaiKhoan.Text = row.Cells["Username"].Value.ToString();
                txtMatKhau.Text = "";
                txtHoTen.Text = row.Cells["FullName"].Value.ToString();
                cboVaiTro.SelectedValue = row.Cells["RoleId"].Value;
            }
        }

        private void btnXoaNhanVien_Click(object sender, EventArgs e)
        {
            if (nhanVienID_DangChon == -1)
            {
                MessageBox.Show("Chọn nhân viên cần xóa nhen!");
                return;
            }

            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                using (var db = new BusContext())
                {
                    var nv = db.Users.Find(nhanVienID_DangChon);
                    if (nv != null)
                    {
                        db.Users.Remove(nv); // Xóa khỏi tập hợp
                        db.SaveChanges();   // Tự động tạo câu lệnh DELETE

                        MessageBox.Show("Xóa thành công!");
                        LoadDataNhanVien();
                        nhanVienID_DangChon = -1;
                    }
                }
            }
        }

        private void btnSuaNhanVien_Click(object sender, EventArgs e)
        {
            if (nhanVienID_DangChon == -1)
            {
                MessageBox.Show("Bạn chọn nhân viên cần sửa đi đã nhen!");
                return;
            }

            DialogResult dr = MessageBox.Show("Xác nhận sửa thông tin?", "Xác nhận", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                using (var db = new BusContext())
                {
                    // Tìm nhân viên trong DB theo ID
                    var nv = db.Users.FirstOrDefault(u => u.UserId == nhanVienID_DangChon);

                    if (nv != null)
                    {
                        nv.Username = txtTaiKhoan.Text.Trim();
                        nv.FullName = txtHoTen.Text.Trim();
                        nv.RoleId = (int)cboVaiTro.SelectedValue;

                        // Chỉ cập nhật mật khẩu nếu người dùng có nhập mới
                        if (!string.IsNullOrEmpty(txtMatKhau.Text))
                        {
                            nv.Password = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text.Trim());
                        }

                        db.SaveChanges(); // Tự động tạo câu lệnh UPDATE
                        MessageBox.Show("Sửa thành công!");
                        LoadDataNhanVien();
                    }
                }
            }
        }

        private void LoadLocVaiTro()
        {
            using (var db = new BusContext())
            {
                var roles = db.Roles.ToList();

                roles.Insert(0, new Role { RoleId = 0, RoleName = "Tất cả" });

                cboLoc.DataSource = roles;
                cboLoc.DisplayMember = "RoleName";
                cboLoc.ValueMember = "RoleId";
            }
        }

        private void btnReset1_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
        private void btnLoc_Click(object sender, EventArgs e)
        {
            int roleID = (int)cboLoc.SelectedValue;

            using (var db = new BusContext())
            {
                var query = from u in db.Users
                            join r in db.Roles on u.RoleId equals r.RoleId
                            select new
                            {
                                u.UserId,
                                u.Username,
                                u.Password,
                                u.FullName,
                                r.RoleName,
                                u.RoleId
                            };

                if (roleID != 0)
                {
                    query = query.Where(x => x.RoleId == roleID);
                }

                var ketQua = query.ToList();

                dgvNhanVien.DataSource = ketQua;

                if (dgvNhanVien.Columns["UserId"] != null) dgvNhanVien.Columns["UserId"].Visible = false;
                if (dgvNhanVien.Columns["RoleId"] != null) dgvNhanVien.Columns["RoleId"].Visible = false;

                dgvNhanVien.Columns["Username"].HeaderText = "Tài khoản";
                dgvNhanVien.Columns["Password"].HeaderText = "Mật khẩu";
                dgvNhanVien.Columns["FullName"].HeaderText = "Họ và Tên";
                dgvNhanVien.Columns["RoleName"].HeaderText = "Chức vụ";
            }
        }
        private void ResetForm()
        {
            txtTaiKhoan.Text = "";
            txtMatKhau.Text = "";
            txtHoTen.Text = "";
            cboVaiTro.SelectedIndex = 0;
            nhanVienID_DangChon = -1;
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadDataNhanVien();
        }
    }
}