using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLiXeBuyt.NghiepVu
{
    public static class PhanQuyen
    {
        // Lưu tên đầy đủ của người đang đăng nhập
        public static string FullName = "";

        // Lưu ID quyền của người dùng
        // Mặc định là -1 (chưa đăng nhập)
        public static int RoleID = -1;

        // Lưu tên đăng nhập của người dùng 
        public static string Username = "";

        /// <summary>
        /// Kiểm tra xem người dùng hiện tại có phải là Admin không
        /// </summary>
        public static bool IsAdmin() => RoleID == 1;

        /// <summary>
        /// Kiểm tra xem người dùng hiện tại có phải là Quản lý không
        /// </summary>
        public static bool IsManager() => RoleID == 2;

        /// <summary>
        /// Kiểm tra xem người dùng hiện tại có phải là Tài xế không
        /// </summary>
        public static bool IsDriver() => RoleID == 3;

        /// <summary>
        /// Hàm đăng xuất để reset thông tin
        /// </summary>
        public static void LogOut()
        {
            FullName = "";
            RoleID = -1;
        }
    }
}
