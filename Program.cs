using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace thoitrangEVA
{
    internal static class Program
    {
        

        public static string MaTK = "";
        public static string TenDangNhap = "";
        public static string HoTen = "";
        public static string ChucVu = "";
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());

        }
    }
}
