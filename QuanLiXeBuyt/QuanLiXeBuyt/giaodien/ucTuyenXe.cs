using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using Microsoft.EntityFrameworkCore;
using QuanLiXeBuyt.Models;
using QuanLiXeBuyt.NghiepVu;
using QuanLiXeBuyt.Report;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLiXeBuyt.GiaoDien
{
    public partial class ucTuyenXe : UserControl
    {
        GMapOverlay routeOverlay = new GMapOverlay("routes");
        string tuyenID_DangChon = "";

        public ucTuyenXe()
        {
            InitializeComponent();
            KhoiTaoBanDo();
            LoadComboBoxStops();
            LoadDataTuyen();
        }

        private void KhoiTaoBanDo()
        {
            mapTuyen.MapProvider = GMapProviders.GoogleMap;
            GMaps.Instance.Mode = AccessMode.ServerAndCache;

            mapTuyen.MinZoom = 2;
            mapTuyen.MaxZoom = 20;
            mapTuyen.Zoom = 16;

            mapTuyen.Position = new PointLatLng(10.3734, 105.4372);

            mapTuyen.CanDragMap = true;
            mapTuyen.DragButton = MouseButtons.Left;

            mapTuyen.Overlays.Add(routeOverlay);
        }

        private void LoadComboBoxStops()
        {
            using (var db = new BusContext())
            {
                var dsTram = db.Stops.Select(s => new { s.StopId, s.StopName }).ToList();

                cboTramDau.DataSource = dsTram;
                cboTramDau.DisplayMember = "StopName";
                cboTramDau.ValueMember = "StopId";

                cboTramCuoi.DataSource = dsTram.ToList(); 
                cboTramCuoi.DisplayMember = "StopName";
                cboTramCuoi.ValueMember = "StopId";
            }
        }

        private void LoadDataTuyen()
        {
            using (var db = new BusContext())
            {
                var dsTuyen = db.Routes
                    .Include(r => r.StartStop)
                    .Include(r => r.EndStop)
                    .Select(r => new
                    {
                        r.RouteId,
                        r.RouteName,
                        r.BaseFare,
                        TramBatDau = r.StartStop.StopName,
                        TramKetThuc = r.EndStop.StopName,
                        r.StartStopId,
                        r.EndStopId
                    }).ToList();

                dgvTuyenXe.DataSource = dsTuyen;
            }
        }

        private void btnThemTram_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaTuyen.Text) || string.IsNullOrEmpty(txtTenTuyen.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên tuyến!");
                return;
            }

            using (var db = new BusContext())
            {
                try
                {
                    QuanLiXeBuyt.Models.Route moi = new QuanLiXeBuyt.Models.Route
                    {
                        RouteId = txtMaTuyen.Text.Trim(), 
                        RouteName = txtTenTuyen.Text.Trim(),
                        BaseFare = int.TryParse(txtGiaVe.Text, out int fare) ? fare : 0,
                        StartStopId = (int)cboTramDau.SelectedValue,
                        EndStopId = (int)cboTramCuoi.SelectedValue
                    };
                    db.Routes.Add(moi);
                    db.SaveChanges();
                    MessageBox.Show("Thêm tuyến thành công!");
                    LoadDataTuyen();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnSuaTram_Click(object sender, EventArgs e)
        {
            using (var db = new BusContext())
            {
                var tuyen = db.Routes.Find(txtMaTuyen.Text.Trim());
                if (tuyen != null)
                {
                    tuyen.RouteName = txtTenTuyen.Text.Trim();
                    tuyen.BaseFare = int.TryParse(txtGiaVe.Text, out int fare) ? fare : 0;
                    tuyen.StartStopId = (int)cboTramDau.SelectedValue;
                    tuyen.EndStopId = (int)cboTramCuoi.SelectedValue;

                    db.SaveChanges();
                    MessageBox.Show("Cập nhật thành công!");
                    LoadDataTuyen();
                }
            }
        }
        private void btnXoaTram_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tuyenID_DangChon))
            {
                MessageBox.Show("Vui lòng chọn tuyến xe cần xóa!");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa tuyến {tuyenID_DangChon}?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            string inputPass = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập mật khẩu để xác nhận xóa:",
                "Xác thực",
                ""
            );

            if (string.IsNullOrEmpty(inputPass))
            {
                MessageBox.Show("Bạn chưa nhập mật khẩu!");
                return;
            }

            using (var db = new BusContext())
            {
                var user = db.Users.FirstOrDefault(u => u.Username == PhanQuyen.Username);

                if (user == null)
                {
                    MessageBox.Show("Không xác định được người dùng!");
                    return;
                }

                bool isCorrect = BCrypt.Net.BCrypt.Verify(inputPass, user.Password);

                if (!isCorrect)
                {
                    MessageBox.Show("Mật khẩu không đúng!");
                    return;
                }

                try
                {
                    var tuyen = db.Routes.Find(tuyenID_DangChon);

                    if (tuyen != null)
                    {
                        db.Routes.Remove(tuyen);
                        db.SaveChanges();

                        MessageBox.Show("Xóa tuyến thành công!");

                        LoadDataTuyen();
                        ResetForm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa!\n" + ex.Message);
                }
            }
        }

        private void dgvTuyenXe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTuyenXe.Rows[e.RowIndex];
                tuyenID_DangChon = row.Cells["RouteId"].Value.ToString();

                txtMaTuyen.Text = tuyenID_DangChon;
                txtTenTuyen.Text = row.Cells["RouteName"].Value.ToString();
                txtGiaVe.Text = row.Cells["BaseFare"].Value.ToString();

                cboTramDau.SelectedValue = row.Cells["StartStopId"].Value;
                cboTramCuoi.SelectedValue = row.Cells["EndStopId"].Value;

                VeTuyenDuong(row.Cells["StartStopId"].Value.ToString(), row.Cells["EndStopId"].Value.ToString());
            }
        }
        private void VeTuyenDuong(string startStopID, string endStopID)
        {
            routeOverlay.Routes.Clear();
            routeOverlay.Markers.Clear();

            using (var db = new BusContext())
            {
                if (int.TryParse(startStopID, out int id1) && int.TryParse(endStopID, out int id2))
                {
                    var s1 = db.Stops.Find(id1); 
                    var s2 = db.Stops.Find(id2);

                    if (s1 != null && s2 != null && s1.Latitude.HasValue && s1.Longitude.HasValue
                        && s2.Latitude.HasValue && s2.Longitude.HasValue)
                    {
                        PointLatLng p1 = new PointLatLng(s1.Latitude.Value, s1.Longitude.Value);
                        PointLatLng p2 = new PointLatLng(s2.Latitude.Value, s2.Longitude.Value);

                        List<PointLatLng> points = new List<PointLatLng> { p1, p2 };
                        GMapRoute route = new GMapRoute(points, "Tuyến đường");
                        route.Stroke = new Pen(Color.Red, 3);

                        routeOverlay.Routes.Add(route);

                        routeOverlay.Markers.Add(new GMap.NET.WindowsForms.Markers.GMarkerGoogle(p1, GMap.NET.WindowsForms.Markers.GMarkerGoogleType.green_pushpin));
                        routeOverlay.Markers.Add(new GMap.NET.WindowsForms.Markers.GMarkerGoogle(p2, GMap.NET.WindowsForms.Markers.GMarkerGoogleType.red_pushpin));

                        mapTuyen.SetZoomToFitRect(new RectLatLng(
                            Math.Max(p1.Lat, p2.Lat), 
                            Math.Min(p1.Lng, p2.Lng), 
                            Math.Abs(p1.Lng - p2.Lng),
                            Math.Abs(p1.Lat - p2.Lat) 
                        ));

                    }
                }
            }
        }
        private void cboTramDau_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cboTramDau.SelectedValue != null && cboTramCuoi.SelectedValue != null)
            {
                if (cboTramDau.SelectedValue is string && cboTramCuoi.SelectedValue is string)
                {
                    VeTuyenDuong(cboTramDau.SelectedValue.ToString(), cboTramCuoi.SelectedValue.ToString());
                }
            }
        }
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            frmThongKe frm = new frmThongKe();
            frm.ShowDialog();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
        private void ResetForm()
        {
            txtMaTuyen.Clear();
            txtTenTuyen.Clear();
            txtGiaVe.Clear();
            txtTimKiem.Clear();
            cboTramDau.SelectedIndex = -1;
            cboTramCuoi.SelectedIndex = -1;
            tuyenID_DangChon = "";
            routeOverlay.Routes.Clear();
            routeOverlay.Markers.Clear();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string maTuyen = txtTimKiem.Text.Trim();

            if (string.IsNullOrEmpty(maTuyen))
            {
                MessageBox.Show("Vui lòng nhập mã tuyến cần tìm!");
                return;
            }

            using (var db = new BusContext())
            {
                var ketQua = db.Routes
                    .Include(r => r.StartStop)
                    .Include(r => r.EndStop)
                    .Where(r => r.RouteId.Contains(maTuyen)) 
                    .Select(r => new
                    {
                        r.RouteId,
                        r.RouteName,
                        r.BaseFare,
                        TramBatDau = r.StartStop.StopName,
                        TramKetThuc = r.EndStop.StopName,
                        r.StartStopId,
                        r.EndStopId
                    })
                    .ToList();

                if (ketQua.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy tuyến xe!");
                    return;
                }

                dgvTuyenXe.DataSource = ketQua;
            }
        }

        private void bttnReload_Click(object sender, EventArgs e)
        {
            LoadDataTuyen();
        }
    }
}