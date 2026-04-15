using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using QuanLiXeBuyt.Models;

namespace QuanLiXeBuyt.GiaoDien
{
    public partial class ucVeXe : UserControl
    {
        public ucVeXe()
        {
            InitializeComponent();
        }
        private void ucVeXe_Load(object sender, EventArgs e)
        {
            LoadLoaiVe();
            LoadDanhSachVe();
            dtpHanSuDung.Value = DateTime.Today.AddDays(30);
            dtpHanSuDung.MinDate = DateTime.Today;
        }

        private void LoadLoaiVe()
        {
            using (var db = new BusContext())
            {
                var types = db.Tickettypes.ToList();
                cboLoaiVe.DataSource = types;
                cboLoaiVe.DisplayMember = "TypeName";
                cboLoaiVe.ValueMember = "TypeId";
            }
        }

        private void LoadDanhSachVe()
        {
            using (var db = new BusContext())
            {
                var dsVe = db.Tickets
                    .Include(t => t.Type)
                    .Include(t => t.User)
                    .OrderByDescending(t => t.TicketId)
                    .Select(t => new
                    {
                        t.TicketId,
                        t.Qrcode,
                        LoaiVe = t.Type.TypeName,
                        KhachHang = t.User.FullName,
                        t.UserId,
                        t.ExpiryDate
                    })
                    .ToList();

                dgvDanhSachVe.DataSource = dsVe;
            }
        }
        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void btnXuatVe_Click(object sender, EventArgs e)
        {

            string hoTen = txtTenKhach.Text.Trim();
            string sdt = txtSDT.Text.Trim();

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(sdt))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên và SĐT khách!");
                return;
            }

            using (var db = new BusContext())
            {
                try
                {
                    // 1. Kiểm tra/Tạo User (Khách hàng)
                    var user = db.Users.FirstOrDefault(u => u.Username == sdt);
                    if (user == null)
                    {
                        var role = db.Roles.FirstOrDefault(r => r.RoleName == "Passenger");
                        if (role == null)
                        {
                            MessageBox.Show("Lỗi: Hệ thống chưa có quyền 'Passenger'!");
                            return;
                        }

                        user = new User
                        {
                            Username = sdt,
                            Password = "",
                            FullName = hoTen,
                            RoleId = role.RoleId
                        };
                        db.Users.Add(user);
                        db.SaveChanges();
                    }

                    // 2. Tạo đối tượng Ticket
                    string maVe = "BUS" + DateTime.Now.ToString("yyyyMMddHHmmss");

                    string qrData = $"MaVe:{maVe}|Ten:{hoTen}|Loai:{cboLoaiVe.Text}|HetHan:{dtpHanSuDung.Value:dd/MM/yyyy}";

                    var ticket = new Ticket
                    {
                        Qrcode = maVe,
                        TypeId = (int)cboLoaiVe.SelectedValue,
                        UserId = user.UserId,
                        // Chuyển DateTime sang DateOnly cho MySQL Date
                        ExpiryDate = DateOnly.FromDateTime(dtpHanSuDung.Value),
                        IsActive = true
                    };

                    db.Tickets.Add(ticket);
                    db.SaveChanges();

                    // 3. Tạo QR Code hiển thị
                    TaoQRCode(qrData);

                    MessageBox.Show("Xuất vé thành công!");
                    LoadDanhSachVe();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private void TaoQRCode(string data)
        {
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
            PngByteQRCode qrCode = new PngByteQRCode(qrData);
            byte[] qrBytes = qrCode.GetGraphic(20);

            using (MemoryStream ms = new MemoryStream(qrBytes))
            {
                picQR.Image = Image.FromStream(ms);
            }
            picQR.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void btnXoaVe_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachVe.CurrentRow == null) return;

            int id = (int)dgvDanhSachVe.CurrentRow.Cells["TicketId"].Value;

            if (MessageBox.Show("Bạn có chắc muốn xóa vé này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (var db = new BusContext())
                {
                    try
                    {
                        var ticket = db.Tickets.Find(id);
                        if (ticket != null)
                        {
                            db.Tickets.Remove(ticket);
                            db.SaveChanges();
                            MessageBox.Show("Xóa vé thành công!");
                            LoadDanhSachVe();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                    }
                }
            }
        }

        private void btnSuaVe_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachVe.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn vé cần sửa!");
                return;
            }

            // Lấy ID từ Anonymous Type trong DataGridView
            int ticketID = (int)dgvDanhSachVe.CurrentRow.Cells["TicketId"].Value;

            if (MessageBox.Show("Xác nhận cập nhật vé?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (var db = new BusContext())
            {
                try
                {
                    var ticket = db.Tickets.Find(ticketID);
                    if (ticket != null)
                    {
                        ticket.TypeId = (int)cboLoaiVe.SelectedValue;
                        ticket.ExpiryDate = DateOnly.FromDateTime(dtpHanSuDung.Value);

                        db.SaveChanges();
                        MessageBox.Show("Cập nhật vé thành công!");
                        LoadDanhSachVe();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }

        }

        private void dgvDanhSachVe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDanhSachVe.CurrentRow == null) return;

            var row = dgvDanhSachVe.CurrentRow;

            if (row.Cells["ExpiryDate"].Value != null)
            {
                var date = (DateOnly)row.Cells["ExpiryDate"].Value;
                dtpHanSuDung.Value = date.ToDateTime(TimeOnly.MinValue);
            }

            cboLoaiVe.Text = row.Cells["LoaiVe"].Value.ToString();

            string qrData =
                $@"=== VÉ XE BUS ===
                Mã vé: {row.Cells["Qrcode"].Value}
                Tên: {row.Cells["KhachHang"].Value}
                Loại vé: {row.Cells["LoaiVe"].Value}
                Hết hạn: {dtpHanSuDung.Value:dd/MM/yyyy}";

            TaoQRCode(qrData); ;
        }

        private void btnTimVe_Click(object sender, EventArgs e)
        {
            string kw = txtTimKiem.Text.Trim().ToLower();
            using (var db = new BusContext())
            {
                var ketQua = db.Tickets
                    .Include(t => t.User)
                    .Include(t => t.Type)
                    .Where(t => t.User.FullName.ToLower().Contains(kw) ||
                                t.User.Username.Contains(kw) ||
                                t.Qrcode.Contains(kw))
                    .Select(t => new
                    {
                        t.TicketId,
                        t.Qrcode,
                        LoaiVe = t.Type.TypeName,
                        KhachHang = t.User.FullName,
                        t.UserId,
                        t.ExpiryDate
                    })
                    .ToList();
                dgvDanhSachVe.DataSource = ketQua;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
        private void ResetForm()
        {
            txtTenKhach.Clear();
            txtSDT.Clear();
            cboLoaiVe.SelectedIndex = 0;
            dtpHanSuDung.Value = DateTime.Today.AddDays(30);
            picQR.Image = null;
        }

        private void bttnReload_Click(object sender, EventArgs e)
        {
            LoadDanhSachVe();
        }
    }
}


