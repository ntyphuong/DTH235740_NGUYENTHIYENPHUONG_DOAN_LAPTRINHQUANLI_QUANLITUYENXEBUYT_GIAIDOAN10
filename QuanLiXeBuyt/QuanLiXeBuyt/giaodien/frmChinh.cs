using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq; 
using System.Windows.Forms;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using QuanLiXeBuyt.Models; 
using QuanLiXeBuyt.NghiepVu;

namespace QuanLiXeBuyt.GiaoDien
{

    public partial class frmChinh : Form
    {
        private GMapControl map;
        public frmChinh()
        {
            InitializeComponent();
            KhoiTaoBanDo();
            HienThiTramDungLongXuyen();
        }
        private void frmChinh_Load(object sender, EventArgs e)
        {
            int role = PhanQuyen.RoleID;

            if (role == 3)
            {
                btnNhanVien.Enabled = false;
                btnPhanCongCaTruc.Enabled = false;

                btnQuanLiTuyenXe.Enabled = true;
                btnQuanLiXe.Enabled = true;
                btnTramDung.Enabled = true;
            }

            if (role == 2)
            {
                btnNhanVien.Enabled = false;

                btnPhanCongCaTruc.Enabled = true;
                btnQuanLiTuyenXe.Enabled = true;
                btnQuanLiXe.Enabled = true;
            }

        }
        private void KhoiTaoBanDo()
        {
            map = new GMapControl();
            map.MapProvider = GMapProviders.GoogleMap;
            map.Dock = DockStyle.Fill;

            map.Position = new PointLatLng(10.3734, 105.4372);
            map.MinZoom = 5;
            map.MaxZoom = 20;
            map.Zoom = 14;
            map.DragButton = MouseButtons.Left;

            pnlNoiDung.Controls.Add(map);
        }
        private void HienThiTramDungLongXuyen()
        {
            using (var db = new BusContext())
            {
                // Dùng LINQ lấy danh sách trạm dừng thay cho SQL string
                // Lưu ý: Tên bảng 'Stops' phải khớp với tên Class trong thư mục Models
                var listStops = db.Stops.ToList();

                GMapOverlay markersOverlay = new GMapOverlay("tram_dung");

                foreach (var stop in listStops)
                {
                    // Truy cập trực tiếp qua thuộc tính của Object (không dùng row["..."])
                    double lat = Convert.ToDouble(stop.Latitude);
                    double lng = Convert.ToDouble(stop.Longitude);
                    string tenTram = stop.StopName;

                    GMapMarker marker = new GMarkerGoogle(
                        new PointLatLng(lat, lng),
                        GMarkerGoogleType.red_pushpin
                    );

                    marker.ToolTipText = "Trạm: " + tenTram;
                    marker.ToolTipMode = MarkerTooltipMode.OnMouseOver;

                    markersOverlay.Markers.Add(marker);
                }
                map.Overlays.Add(markersOverlay);
            }
        }
        private void btnTramDung_Click(object sender, EventArgs e)
        {
            ucTramDung uc = new ucTramDung();
            pnlNoiDung.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(uc);
        }
        private void btnQuanLiXe_Click(object sender, EventArgs e)
        {
            ucXeBus uc = new ucXeBus();
            pnlNoiDung.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(uc);
        }

        private void pnlChucNang_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlNoiDung_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            pnlNoiDung.Controls.Clear();
            KhoiTaoBanDo();
            HienThiTramDungLongXuyen();
        }

        private void btnQuanLiTuyenXe_Click(object sender, EventArgs e)
        {
            ucTuyenXe uc = new ucTuyenXe();
            pnlNoiDung.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(uc);
        }
        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            ucTaiKhoan uc = new ucTaiKhoan();
            pnlNoiDung.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(uc);
        }

        private void btnPhanCongCaTruc_Click(object sender, EventArgs e)
        {
            ucPhanCong uc = new ucPhanCong();
            pnlNoiDung.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(uc);
        }
        private void btnVeXe_Click(object sender, EventArgs e)
        {
            ucVeXe uc = new ucVeXe();
            pnlNoiDung.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(uc);
        }
        private void btnDoanhThu_Click(object sender, EventArgs e)
        {
            ucDoanhThu uc = new ucDoanhThu();
            pnlNoiDung.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(uc);
        }
        private void btnCaiDat_Click(object sender, EventArgs e)
        {
            ucCaiDat uc = new ucCaiDat();
            pnlNoiDung.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(uc);
        }
        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                // Reset thông tin phân quyền trước khi thoát
                PhanQuyen.LogOut();

                this.Hide();
                frmDangNhap login = new frmDangNhap();
                login.ShowDialog();
                this.Close();
            }
        }
    }
}
