using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLiXeBuyt.NghiepVu
{
    public static class PhanQuyen
    {
        public static string FullName = "";
        public static int RoleID = -1;
        public static string Username = "";

        public static bool IsAdmin() => RoleID == 1;

        public static bool IsManager() => RoleID == 2;

        public static bool IsDriver() => RoleID == 3;
        public static void LogOut()
        {
            FullName = "";
            RoleID = -1;
        }
    }
}
