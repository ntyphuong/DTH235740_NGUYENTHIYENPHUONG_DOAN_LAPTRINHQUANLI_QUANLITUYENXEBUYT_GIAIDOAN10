using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq; 
using System.Windows.Forms;
using QuanLiXeBuyt.Models;

namespace QuanLiXeBuyt.GiaoDien
{
    public partial class ucTramDung : UserControl
    {
        GMapOverlay markersOverlay = new GMapOverlay("markers");
        int stopID_DangChon = -1;
        public ucTramDung()
        {
            InitializeComponent();
            KhoiTaoBanDo();
            LoadData();
        }

        private void KhoiTaoBanDo()
        {
            mapTram.MapProvider = GMapProviders.GoogleMap;
            mapTram.Position = new PointLatLng(10.3734, 105.4372);
            mapTram.MinZoom = 5;
            mapTram.MaxZoom = 20;
            mapTram.Zoom = 14;
            mapTram.Overlays.Add(markersOverlay);
        }

        private void LoadData()
        {
            using (var db = new BusContext())
            {
                var dsTram = db.Stops.ToList();
                dgvTramDung.DataSource = dsTram;

                markersOverlay.Markers.Clear();
                foreach (var tram in dsTram)
                {
                    double lat = Convert.ToDouble(tram.Latitude);
                    double lng = Convert.ToDouble(tram.Longitude);

                    GMapMarker marker = new GMarkerGoogle(new PointLatLng(lat, lng), GMarkerGoogleType.red_pushpin);
                    marker.ToolTipText = tram.StopName;
                    markersOverlay.Markers.Add(marker);
                }
            }
        }

        private void dgvTramDung_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTramDung.Rows[e.RowIndex];
                stopID_DangChon = Convert.ToInt32(row.Cells["StopId"].Value);

                txtTenTram.Text = row.Cells["StopName"].Value?.ToString();
                txtViDo.Text = row.Cells["Latitude"].Value?.ToString();
                txtKinhDo.Text = row.Cells["Longitude"].Value?.ToString();

                // Di chuyển bản đồ đến vị trí trạm được chọn
                double lat = Convert.ToDouble(row.Cells["Latitude"].Value);
                double lng = Convert.ToDouble(row.Cells["Longitude"].Value);
                mapTram.Position = new PointLatLng(lat, lng);
                mapTram.Zoom = 16;
            }
        }

        private void btnThemTram_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenTram.Text) ||
                string.IsNullOrWhiteSpace(txtViDo.Text) ||
                string.IsNullOrWhiteSpace(txtKinhDo.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên trạm và tọa độ!");
                return;
            }

            using (var db = new BusContext())
            {
                try
                {
                    Stop moi = new Stop
                    {
                        StopName = txtTenTram.Text.Trim(),
                        Latitude = double.Parse(txtViDo.Text.Trim()),
                        Longitude = double.Parse(txtKinhDo.Text.Trim())
                    };

                    db.Stops.Add(moi);
                    db.SaveChanges();

                    MessageBox.Show("Thêm trạm thành công!");
                    LoadData();

                    txtTenTram.Clear(); txtViDo.Clear(); txtKinhDo.Clear();
                }
                catch (FormatException)
                {
                    MessageBox.Show("Tọa độ phải là định dạng số (VD: 10.3734). Vui lòng kiểm tra lại!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
                }
            }
        }


        private void btnXoaTram_Click(object sender, EventArgs e)
        {
            if (stopID_DangChon == -1)
            {
                MessageBox.Show("Chọn trạm muốn xóa đi đã!");
                return;
            }

            DialogResult dr = MessageBox.Show("Xác nhận xóa trạm này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                using (var db = new BusContext())
                {
                    var tram = db.Stops.Find(stopID_DangChon);
                    if (tram != null)
                    {
                        db.Stops.Remove(tram);
                        db.SaveChanges();

                        MessageBox.Show("Xóa xong rồi!");
                        LoadData();
                        txtTenTram.Clear(); txtViDo.Clear(); txtKinhDo.Clear();
                        stopID_DangChon = -1;
                    }
                }
            }
        }

        private void btnSuaTram_Click(object sender, EventArgs e)
        {
            if (stopID_DangChon == -1)
            {
                MessageBox.Show("Vui lòng chọn trạm cần sửa từ danh sách!");
                return;
            }

            using (var db = new BusContext())
            {
                try
                {
                    // Tìm trạm cần sửa trong CSDL bằng ID đang chọn
                    var tram = db.Stops.Find(stopID_DangChon);

                    if (tram != null)
                    {
                        // Cập nhật tên trạm
                        tram.StopName = txtTenTram.Text.Trim();

                        // Chuyển đổi tọa độ từ string sang double
                        // Dùng double.Parse vì CSDL hiện tại đã đổi sang kiểu DOUBLE
                        tram.Latitude = double.Parse(txtViDo.Text.Trim());
                        tram.Longitude = double.Parse(txtKinhDo.Text.Trim());

                        // Lưu thay đổi vào SQL qua EF Core
                        db.SaveChanges();

                        MessageBox.Show("Cập nhật trạm thành công!");
                        LoadData(); // Cập nhật lại GridView và bản đồ
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("Tọa độ không hợp lệ! Vui lòng nhập số (Ví dụ: 10.3734).");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
                }
            }
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
        private void ResetForm()
        {
            txtTenTram.Clear();
            txtViDo.Clear();
            txtKinhDo.Clear();
            txtViDo.Clear();
            txtTimKiem.Clear();
            stopID_DangChon = -1;
            mapTram.Position = new PointLatLng(10.3734, 105.4372);
            mapTram.Zoom = 14;

        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Vui lòng nhập tên trạm cần tìm!");
                return;
            }

            using (var db = new BusContext())
            {
                var ketQua = db.Stops
                    .Where(s => s.StopName.ToLower().Contains(keyword))
                    .ToList();

                if (ketQua.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy trạm!");
                    return;
                }

                dgvTramDung.DataSource = ketQua;

                // 🔥 Cập nhật lại marker trên map
                markersOverlay.Markers.Clear();

                foreach (var tram in ketQua)
                {
                    if (tram.Latitude.HasValue && tram.Longitude.HasValue)
                    {
                        PointLatLng point = new PointLatLng(tram.Latitude.Value, tram.Longitude.Value);

                        GMapMarker marker = new GMarkerGoogle(point, GMarkerGoogleType.blue_pushpin);
                        marker.ToolTipText = tram.StopName;

                        markersOverlay.Markers.Add(marker);
                    }
                }

                // 🔥 Zoom tới trạm đầu tiên
                var first = ketQua.First();
                if (first.Latitude.HasValue && first.Longitude.HasValue)
                {
                    mapTram.Position = new PointLatLng(first.Latitude.Value, first.Longitude.Value);
                    mapTram.Zoom = 16;
                }
            }
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
