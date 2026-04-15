using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using QuanLiXeBuyt.Models;

namespace QuanLiXeBuyt.GiaoDien
{
    public partial class ucXeBus : UserControl
    {
        private string xeID_DangChon = "";
        private string duongDanAnh = "";
        public ucXeBus()
        {
            InitializeComponent();
        }
        private void ucXeBus_Load(object sender, EventArgs e)
        {
            LoadComboTuyen();
            LoadDataXe();
        }
        private void LoadComboTuyen()
        {
            using (var db = new BusContext())
            {
                var dsTuyen = db.Routes.ToList();
                cboTuyenXe.DataSource = dsTuyen;
                cboTuyenXe.DisplayMember = "RouteName";
                cboTuyenXe.ValueMember = "RouteId";
            }
        }

        private void LoadDataXe()
        {
            using (var db = new BusContext())
            {
                var dsXe = db.Buses
                    .Include(b => b.Route) // Liên kết bảng Routes
                    .Select(b => new
                    {
                        b.BusId,
                        b.LicensePlate,
                        b.Status,
                        TuyenDuong = b.Route != null ? b.Route.RouteName : "Chưa phân tuyến",
                        b.ImagePath,
                        b.RouteId
                    })
                    .ToList();

                dgvXeBus.DataSource = dsXe;

                // Ẩn các cột không cần thiết
                if (dgvXeBus.Columns["ImagePath"] != null) dgvXeBus.Columns["ImagePath"].Visible = false;
                if (dgvXeBus.Columns["RouteId"] != null) dgvXeBus.Columns["RouteId"].Visible = false;
                if (dgvXeBus.Columns["BusId"] != null) dgvXeBus.Columns["BusId"].Visible = false;

                dgvXeBus.Columns["LicensePlate"].HeaderText = "Biển số xe";
                dgvXeBus.Columns["Status"].HeaderText = "Trạng thái";
                dgvXeBus.Columns["TuyenDuong"].HeaderText = "Tuyến đang chạy";
            }
        }

        private void btnThemXe_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBienSo.Text))
            {
                MessageBox.Show("Vui lòng nhập biển số xe!");
                return;
            }

            using (var db = new BusContext())
            {
                try
                {
                    var xeMoi = new Bus
                    {
                        LicensePlate = txtBienSo.Text.Trim(),
                        Status = cboTrangThai.Text,
                        RouteId = cboTuyenXe.SelectedValue?.ToString(),
                        ImagePath = duongDanAnh
                    };

                    db.Buses.Add(xeMoi);
                    db.SaveChanges();

                    MessageBox.Show("Thêm xe thành công!");
                    LoadDataXe();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thêm: " + ex.Message);
                }
            }
        }

        private void btnXoaXe_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(xeID_DangChon)) return;

            if (MessageBox.Show("Xác nhận xóa xe này?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var db = new BusContext())
                {
                    try
                    {
                        var id = int.Parse(xeID_DangChon);
                        var xe = db.Buses.Find(id);
                        if (xe != null)
                        {
                            db.Buses.Remove(xe);
                            db.SaveChanges();
                            MessageBox.Show("Xóa thành công!");
                            LoadDataXe();
                            ResetForm();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                    }
                }
            }
        }
        private void btnSuaXe_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(xeID_DangChon))
            {
                MessageBox.Show("Vui lòng chọn xe cần sửa!");
                return;
            }

            using (var db = new BusContext())
            {
                try
                {
                    // Tìm xe trong DB (Lưu ý: Nếu BusId của bạn là int thì dùng int.Parse)
                    var id = int.Parse(xeID_DangChon);
                    var xe = db.Buses.Find(id);

                    if (xe != null)
                    {
                        xe.LicensePlate = txtBienSo.Text.Trim();
                        xe.Status = cboTrangThai.Text;
                        xe.RouteId = cboTuyenXe.SelectedValue?.ToString();
                        xe.ImagePath = duongDanAnh;

                        db.SaveChanges();
                        MessageBox.Show("Cập nhật thành công!");
                        LoadDataXe();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi sửa: " + ex.Message);
                }
            }
        }

        private void btnThemAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Ảnh xe|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    duongDanAnh = ofd.FileName;
                    // Sử dụng phương thức này để không bị khóa file ảnh khi đang mở
                    using (var stream = new FileStream(duongDanAnh, FileMode.Open, FileAccess.Read))
                    {
                        picXeBus.Image = Image.FromStream(stream);
                    }
                    picXeBus.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void dgvXeBus_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvXeBus.Rows[e.RowIndex];
                xeID_DangChon = row.Cells["BusId"].Value.ToString();

                txtBienSo.Text = row.Cells["LicensePlate"].Value?.ToString();
                cboTrangThai.Text = row.Cells["Status"].Value?.ToString();
                cboTuyenXe.Text = row.Cells["TuyenDuong"].Value?.ToString();
                duongDanAnh = row.Cells["ImagePath"].Value?.ToString() ?? "";

                if (!string.IsNullOrEmpty(duongDanAnh) && File.Exists(duongDanAnh))
                {
                    using (var stream = new FileStream(duongDanAnh, FileMode.Open, FileAccess.Read))
                    {
                        picXeBus.Image = Image.FromStream(stream);
                    }
                }
                else
                {
                    picXeBus.Image = null;
                }
            }
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
        private void ResetForm()
        {
            xeID_DangChon = "";
            txtBienSo.Clear();
            duongDanAnh = "";
            picXeBus.Image = null;
        }        
    }
}
