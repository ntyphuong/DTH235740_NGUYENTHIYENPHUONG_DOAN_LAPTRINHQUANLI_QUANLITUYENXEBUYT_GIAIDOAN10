using QuanLiXeBuyt.NghiepVu;
using QuanLiXeBuyt.Models;
using System;
using System.Linq;
using System.Windows.Forms;
using QuanLiXeBuyt.GiaoDien;
using QuanLiXeBuyt.Report;
namespace QuanLiXeBuyt
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
    
            ApplicationConfiguration.Initialize();
            Application.Run(new frmDangNhap());
        }
    }
}