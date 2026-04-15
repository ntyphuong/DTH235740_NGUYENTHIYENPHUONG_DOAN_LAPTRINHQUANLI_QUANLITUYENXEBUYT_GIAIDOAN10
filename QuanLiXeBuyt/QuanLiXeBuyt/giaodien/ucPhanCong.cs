using System;
using System.Collections.Generic;
using System.Data;
using System.Linq; // Để sử dụng LINQ (Join, ToList, Find,...)
using System.Windows.Forms;
using QuanLiXeBuyt.Models; // Sử dụng bộ Model EF Core

namespace QuanLiXeBuyt.GiaoDien
{
    public partial class ucPhanCong : UserControl
    {
        int assignmentID_DangChon = -1; 
        public ucPhanCong()
        {
            InitializeComponent();
            LoadDataCombo();
            LoadLichPhanCong();
        }
        private void LoadDataCombo()
        {
            using (var db = new BusContext())
            {
                // Load Tuyến xe
                cboTuyenXe.DataSource = db.Routes.ToList();
                cboTuyenXe.DisplayMember = "RouteName";
                cboTuyenXe.ValueMember = "RouteId";

                // Load Xe Bus (Chỉ lấy xe đang 'Sẵn sàng')
                cboXeBus.DataSource = db.Buses.Where(b => b.Status == "Sẵn sàng").ToList();
                cboXeBus.DisplayMember = "LicensePlate";
                cboXeBus.ValueMember = "BusId";

                // Load Tài xế (RoleID = 3)
                cboTaiXe.DataSource = db.Users.Where(u => u.RoleId == 3).ToList();
                cboTaiXe.DisplayMember = "FullName";
                cboTaiXe.ValueMember = "UserId";

                // Giả sử cboCaTruc bạn đã thêm Item thủ công: "Sáng", "Chiều"
            }
        }


        private void LoadLichPhanCong()
        {
            using (var db = new BusContext())
            {
                var query = from a in db.Assignments
                            join r in db.Routes on a.RouteId equals r.RouteId
                            join b in db.Buses on a.BusId equals b.BusId
                            join u in db.Users on a.DriverId equals u.UserId
                            select new
                            {
                                a.AssignmentId,
                                r.RouteName,
                                b.LicensePlate,
                                u.FullName,
                                a.AssignedDate,
                                ShiftName = a.Shift == 1 ? "Sáng" : "Chiều", // Chuyển số thành chữ
                                a.Shift
                            };

                dgvPhanCong.DataSource = query.ToList();

                // Ẩn cột ID và cột Shift gốc
                if (dgvPhanCong.Columns["AssignmentId"] != null) dgvPhanCong.Columns["AssignmentId"].Visible = false;
                if (dgvPhanCong.Columns["Shift"] != null) dgvPhanCong.Columns["Shift"].Visible = false;

                dgvPhanCong.Columns["RouteName"].HeaderText = "Tuyến xe";
                dgvPhanCong.Columns["LicensePlate"].HeaderText = "Biển số";
                dgvPhanCong.Columns["FullName"].HeaderText = "Tài xế";
                dgvPhanCong.Columns["AssignedDate"].HeaderText = "Ngày trực";
                dgvPhanCong.Columns["ShiftName"].HeaderText = "Ca trực";
            }
        }

        private void btnPhanCong_Click(object sender, EventArgs e)
        {
            if (cboTuyenXe.SelectedValue == null || cboXeBus.SelectedValue == null || cboTaiXe.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ thông tin!");
                return;
            }

            using (var db = new BusContext())
            {
                Assignment moi = new Assignment
                {
                    
                    RouteId = cboTuyenXe.SelectedValue.ToString(),
                    BusId = Convert.ToInt32(cboXeBus.SelectedValue),
                    DriverId = Convert.ToInt32(cboTaiXe.SelectedValue),
                    AssignedDate = DateOnly.FromDateTime(dtpNgayTruc.Value),
                    Shift = cboCaTruc.SelectedIndex + 1
                };

                db.Assignments.Add(moi);
                db.SaveChanges();

                MessageBox.Show("Đã phân công lịch trực thành công!");
                LoadLichPhanCong();
            }
        }
        private void dgvPhanCong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                assignmentID_DangChon = Convert.ToInt32(dgvPhanCong.Rows[e.RowIndex].Cells["AssignmentId"].Value);
            }
        }

        private void btnXoaPhanCong_Click(object sender, EventArgs e)
        {
            if (assignmentID_DangChon == -1)
            {
                MessageBox.Show("Vui lòng chọn một lịch phân công để xóa!");
                return;
            }

            DialogResult dr = MessageBox.Show("Hủy lịch phân công này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                using (var db = new BusContext())
                {
                    var record = db.Assignments.Find(assignmentID_DangChon);
                    if (record != null)
                    {
                        db.Assignments.Remove(record);
                        db.SaveChanges();

                        MessageBox.Show("Đã xóa lịch phân công!");
                        assignmentID_DangChon = -1;
                        LoadLichPhanCong();
                    }
                }
            }
        }    
    }
}
