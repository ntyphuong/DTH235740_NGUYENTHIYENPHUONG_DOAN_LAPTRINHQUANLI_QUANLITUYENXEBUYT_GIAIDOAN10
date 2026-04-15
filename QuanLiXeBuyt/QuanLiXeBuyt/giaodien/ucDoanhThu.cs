using System;
using System.Collections.Generic;
using System.Data;
using System.Linq; 
using System.Windows.Forms;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.IO;
using QuanLiXeBuyt.Models;

namespace QuanLiXeBuyt.GiaoDien
{
    public partial class ucDoanhThu : UserControl
    {
        private List<DoanhThuViewModel> dsThongKe = new List<DoanhThuViewModel>();
        public ucDoanhThu()
        {
            InitializeComponent();
        }
        public class DoanhThuViewModel
        {
            public int TicketID { get; set; }
            public string TypeName { get; set; }
            public decimal Price { get; set; }
            public DateTime CreatedAt { get; set; }
        }
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1);

            using (var db = new BusContext())
            {
                // Truy vấn LINQ Join giữa bảng Tickets và TicketTypes
                dsThongKe = (from t in db.Tickets
                             join tt in db.Tickettypes on t.TypeId equals tt.TypeId
                             where t.CreatedAt >= tuNgay && t.CreatedAt <= denNgay
                             orderby t.CreatedAt descending
                             select new DoanhThuViewModel
                             {
                                 TicketID = t.TicketId,
                                 TypeName = tt.TypeName,
                                 Price = tt.Price ?? 0,
                                 CreatedAt = t.CreatedAt ?? DateTime.Now
                             }).ToList();

                // Đổ dữ liệu vào DataGridView
                dgvDoanhThu.DataSource = dsThongKe;

                // Tính toán bằng LINQ cực nhanh
                int soVe = dsThongKe.Count;
                decimal tongTien = dsThongKe.Sum(x => x.Price);

                lblSoVe.Text = $"Số vé bán: {soVe}";
                lblDoanhThu.Text = $"Doanh thu: {tongTien:N0} VNĐ";
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {

            if (dsThongKe == null || dsThongKe.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu để xuất!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                Title = "Lưu báo cáo doanh thu",
                FileName = "BaoCaoDoanhThu.xlsx"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExcelPackage.License.SetNonCommercialPersonal("Đồ án cá nhân");
                FileInfo file = new FileInfo(sfd.FileName);

                using (ExcelPackage package = new ExcelPackage(file))
                {
                    ExcelWorksheet ws = package.Workbook.Worksheets.Add("DoanhThu");

                    // TIÊU ĐỀ
                    ws.Cells["A1"].Value = "BÁO CÁO DOANH THU";
                    ws.Cells["A1:D1"].Merge = true;
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // HEADER TABLE
                    ws.Cells["A4"].Value = "Mã vé";
                    ws.Cells["B4"].Value = "Loại vé";
                    ws.Cells["C4"].Value = "Giá vé";
                    ws.Cells["D4"].Value = "Ngày bán";

                    using (var range = ws.Cells["A4:D4"])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                    }

                    // GHI DỮ LIỆU TỪ LIST (Không cần dùng DataTable nữa)
                    int row = 5;
                    foreach (var item in dsThongKe)
                    {
                        ws.Cells[row, 1].Value = item.TicketID;
                        ws.Cells[row, 2].Value = item.TypeName;
                        ws.Cells[row, 3].Value = item.Price;
                        ws.Cells[row, 4].Value = item.CreatedAt.ToString("dd/MM/yyyy HH:mm");
                        row++;
                    }

                    // TỔNG KẾT
                    ws.Cells[row + 1, 2].Value = "Tổng số vé:";
                    ws.Cells[row + 1, 3].Value = dsThongKe.Count;

                    decimal tongTien = dsThongKe.Sum(x => x.Price);
                    ws.Cells[row + 2, 2].Value = "Tổng doanh thu:";
                    ws.Cells[row + 2, 3].Value = tongTien;
                    ws.Cells[row + 2, 3].Style.Numberformat.Format = "#,##0";

                    ws.Cells.AutoFitColumns();
                    package.Save();
                }
                MessageBox.Show("Xuất Excel thành công!");
            }
        }
    }
}
