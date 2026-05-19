using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using thoitrangEVA.BUS;

namespace thoitrangEVA
{
    public partial class Form1 : Form
    {
        
        TaiKhoanBUS taikhoanBUS = new TaiKhoanBUS();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            
            DataTable dt = taikhoanBUS.DangNhap(txtTaiKhoan.Text, txtMatKhau.Text);

            if (dt != null && dt.Rows.Count > 0)
            {
                //Lưu vai trò và mã tài khoản 
                Program.ChucVu = dt.Rows[0]["VaiTro"].ToString().Trim();// pquyn
                Program.MaTK = dt.Rows[0]["MaTK"].ToString().Trim();//bietai đangung

                MessageBox.Show("Đăng nhập thành công! ");
                FrmChinh frm = new FrmChinh();
                frm.Show();
                this.Hide();
               
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");
            }

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
