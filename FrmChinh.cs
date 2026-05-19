using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace thoitrangEVA
{
    public partial class FrmChinh : Form
    {
        public FrmChinh()
        {
            InitializeComponent();
          
            this.Load += FrmChinh_Load;
        }
        private void FrmChinh_Load(object sender, EventArgs e)
        {
            
        }
        

       

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            if (Program.ChucVu != "Quản lý")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FrmTaiKhoan frm = new FrmTaiKhoan();
            frm.Show();
            this.Hide();
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            if (Program.ChucVu != "Quản lý")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FrmSanPhamm sanPham = new FrmSanPhamm();
            sanPham.Show();
            this.Hide();
        }

        private void btnLoaiSanPham_Click(object sender, EventArgs e)
        {
            if (Program.ChucVu != "Quản lý")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FrmLoaiSanPham frm = new FrmLoaiSanPham();
            frm.Show();
            this.Hide();
        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            if (Program.ChucVu != "Quản lý")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FrmNhapHangg frm = new FrmNhapHangg();
            frm.Show();
            this.Hide();
        }

        private void btnGiaBan_Click(object sender, EventArgs e)
        {
            if (Program.ChucVu != "Quản lý")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FrmGiaBan frm = new FrmGiaBan();
            frm.Show();
            this.Hide();
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            FrmHoaDon frm = new FrmHoaDon();
            frm.Show();
            this.Hide();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
           if(Program.ChucVu != "Quản lý")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }   
            FrmThongKe frm = new FrmThongKe();
            frm.Show();
            this.Hide();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult hoi = MessageBox.Show(
       "Bạn có chắc muốn đăng xuất không?",
       "Xác nhận",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question
   );

            if (hoi == DialogResult.Yes)
            {
                Form1 frm = new Form1();
                frm.Show();
                this.Hide();
            }
        }
    }
}