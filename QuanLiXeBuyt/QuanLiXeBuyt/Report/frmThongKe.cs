using System;
using System.Data;
using System.Linq;
using System.IO;
using System.Windows.Forms;
using QuanLiXeBuyt.Models;
using Microsoft.Reporting.WinForms;

namespace QuanLiXeBuyt.Report
{
    public partial class frmThongKe : Form
    {
        // 🔥 Lưu dữ liệu để filter
        DataTable dtTuyen = new DataTable();

        public frmThongKe()
        {
            InitializeComponent();
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Thống kê thành công!");

            using var context = new BusContext();

            var danhSachTuyen = context.Routes.Select(r => new
            {
                MaTuyen = r.RouteId,
                TenTuyen = r.RouteName,
                DiemDau = r.StartStop != null ? r.StartStop.StopName : "Đang cập nhật",
                DiemCuoi = r.EndStop != null ? r.EndStop.StopName : "Đang cập nhật",
                GiaVe = r.BaseFare ?? 0
            }).ToList();

            // 🔥 Đổ vào DataTable
            dtTuyen.Columns.Add("MaTuyen");
            dtTuyen.Columns.Add("TenTuyen");
            dtTuyen.Columns.Add("DiemDau");
            dtTuyen.Columns.Add("DiemCuoi");
            dtTuyen.Columns.Add("GiaVe", typeof(int));

            foreach (var row in danhSachTuyen)
            {
                dtTuyen.Rows.Add(row.MaTuyen, row.TenTuyen, row.DiemDau, row.DiemCuoi, row.GiaVe);
            }

            // Load report lần đầu
            LoadReport(dtTuyen);
        }

        // 🔥 Hàm load report
        void LoadReport(DataTable data)
        {
            reportViewer1.LocalReport.DataSources.Clear();

            ReportDataSource rds = new ReportDataSource("DatasetTuyenXe", data);
            reportViewer1.LocalReport.DataSources.Add(rds);

            reportViewer1.LocalReport.ReportPath = @"Report\rptTuyenXe.rdlc";

            reportViewer1.RefreshReport();
        }

        // ================= LỌC =================
        private void btnLoc_Click_1(object sender, EventArgs e)
        {
            var query = dtTuyen.AsEnumerable();

            // Lọc giá từ
            if (!string.IsNullOrEmpty(txtMin.Text))
            {
                if (int.TryParse(txtMin.Text, out int min))
                    query = query.Where(x => x.Field<int>("GiaVe") >= min);
            }

            // Lọc giá đến
            if (!string.IsNullOrEmpty(txtMax.Text))
            {
                if (int.TryParse(txtMax.Text, out int max))
                    query = query.Where(x => x.Field<int>("GiaVe") <= max);
            }

            DataTable filtered = query.Any() ? query.CopyToDataTable() : dtTuyen.Clone();

            LoadReport(filtered);
        }

        // ================= RESET =================
        private void btnReset_Click_1(object sender, EventArgs e)
        {
            txtMin.Clear();
            txtMax.Clear();

            LoadReport(dtTuyen);
        }

        // ================= XUẤT PDF =================
        private void btnPDF_Click_1(object sender, EventArgs e)
        {
            Warning[] warnings;
            string[] streamIds;
            string mimeType, encoding, extension;

            byte[] bytes = reportViewer1.LocalReport.Render(
                "PDF", null,
                out mimeType, out encoding, out extension,
                out streamIds, out warnings);

            string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\ThongKe.pdf";

            File.WriteAllBytes(path, bytes);

            MessageBox.Show("Xuất PDF thành công!");
        }
    }
}