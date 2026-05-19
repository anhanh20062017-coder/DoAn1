using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using thoitrangEVA.BUS;

using thoitrangEVA.DTO;

namespace thoitrangEVA
{
    public partial class FrmTaiKhoan : Form
    {
        TaiKhoanBUS bus = new TaiKhoanBUS();
        public FrmTaiKhoan()
        {
            InitializeComponent();
            this.Load += FrmTaiKhoan_Load;
        }
        private void FrmTaiKhoan_Load(object sender, EventArgs e)
        {
            cboChucVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvTaiKhoan.DataSource = bus.LayDanhSachTaiKhoan();
        }
        private void LamMoi()
        {
            txtMaTaiKhoan.Enabled = true;      
            txtMaTaiKhoan.ReadOnly = false;    

            txtMaTaiKhoan.Clear();
            txtTenDangNhap.Clear();
            txtHoTen.Clear();
            txtMatKhau.Clear();
            txtTimKiem.Clear();

            cboChucVu.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = -1;

            dgvTaiKhoan.DataSource = bus.LayDanhSachTaiKhoan();

            txtMaTaiKhoan.Focus();
        }
        
        private bool KiemTraHopLeTaiKhoan()
        {
            string maTK = txtMaTaiKhoan.Text.Trim();
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrWhiteSpace(maTK))
            {
                MessageBox.Show("Mã tài khoản không được để trống!");
                txtMaTaiKhoan.Focus();
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(maTK, @"^TK\d{3}$"))
            {
                MessageBox.Show("Mã tài khoản phải đúng định dạng TK001, TK002, TK003...");
                txtMaTaiKhoan.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                MessageBox.Show("Tên đăng nhập không được để trống!");
                txtTenDangNhap.Focus();
                return false;
            }

            

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Họ và tên không được để trống!");
                txtHoTen.Focus();
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(hoTen, @"^[\p{L}\s]+$"))
            {
                MessageBox.Show("Họ và tên chỉ được chứa chữ cái và khoảng trắng!");
                txtHoTen.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhau))
            {
                MessageBox.Show("Mật khẩu không được để trống!");
                txtMatKhau.Focus();
                return false;
            }

            if (cboChucVu.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cboChucVu.Text))
            {
                MessageBox.Show("Vui lòng chọn chức vụ!");
                cboChucVu.Focus();
                return false;
            }

            if (cboTrangThai.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cboTrangThai.Text))
            {
                MessageBox.Show("Vui lòng chọn trạng thái!");
                cboTrangThai.Focus();
                return false;
            }

            return true;
        }
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            txtMaTaiKhoan.Enabled = true;
            txtMaTaiKhoan.ReadOnly = false;

            if (!KiemTraHopLeTaiKhoan())
                return;

            DialogResult hoi = MessageBox.Show(
                "Bạn có chắc muốn thêm tài khoản này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (hoi == DialogResult.No)
                return;

            DTO_TaiKhoan tk = new DTO_TaiKhoan();

            tk.MaTK = txtMaTaiKhoan.Text.Trim();
            tk.TenDangNhap = txtTenDangNhap.Text.Trim();
            tk.HoTen = txtHoTen.Text.Trim();
            tk.MatKhau = txtMatKhau.Text.Trim();
            tk.VaiTro = cboChucVu.Text.Trim();
            tk.TrangThai = cboTrangThai.Text.Trim();

            string ketQua = bus.ThemTaiKhoan(tk);

            MessageBox.Show(ketQua);

            dgvTaiKhoan.DataSource = bus.LayDanhSachTaiKhoan();
            LamMoi();

        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (txtMaTaiKhoan.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!");
                return;
            }

            DialogResult hoi = MessageBox.Show(
                "Bạn có chắc muốn sửa tài khoản này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (hoi == DialogResult.No)
                return;

            DTO_TaiKhoan tk = new DTO_TaiKhoan();

            tk.MaTK = txtMaTaiKhoan.Text.Trim();
            tk.TenDangNhap = txtTenDangNhap.Text.Trim();
            tk.HoTen = txtHoTen.Text.Trim();
            tk.MatKhau = txtMatKhau.Text.Trim();
            tk.VaiTro = cboChucVu.Text;
            tk.TrangThai = cboTrangThai.Text;

            string ketQua = bus.CapNhatTaiKhoan(tk);

            MessageBox.Show(ketQua);

            dgvTaiKhoan.DataSource = bus.LayDanhSachTaiKhoan();
            LamMoi();
        }

        private void btnKhoaTaiKhoan_Click(object sender, EventArgs e)
        {
            if (txtMaTaiKhoan.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần khóa!");
                return;
            }

            DialogResult hoi = MessageBox.Show(
                "Bạn có chắc muốn khóa tài khoản này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (hoi == DialogResult.No)
                return;

            string maTaiKhoan = txtMaTaiKhoan.Text.Trim();

            string ketQua = bus.KhoaTaiKhoan(maTaiKhoan);

            MessageBox.Show(ketQua);

            dgvTaiKhoan.DataSource = bus.LayDanhSachTaiKhoan();
            LamMoi();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaTaiKhoan.Clear();
            txtTenDangNhap.Clear();
            txtHoTen.Clear();
            txtMatKhau.Clear();

            cboChucVu.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = -1;

            txtMaTaiKhoan.Focus();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            dgvTaiKhoan.DataSource = bus.TimKiemTaiKhoan(tuKhoa);
        }

        private void dgvTaiKhoan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            
        }
        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            
        }

        private void btnLoaiSanPham_Click(object sender, EventArgs e)
        {
            FrmLoaiSanPham loaisanpham = new FrmLoaiSanPham();
            loaisanpham.Show();
            this.Hide();

        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            FrmNhapHangg nhaphang = new FrmNhapHangg();
            nhaphang.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            FrmHoaDon hoadon = new FrmHoaDon();
            hoadon.Show();
            this.Hide();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            FrmThongKe thongke = new FrmThongKe();
            thongke.Show();
            this.Hide();

        }

        

        

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];

            txtMaTaiKhoan.Text = row.Cells["MaTaiKhoan"].Value.ToString();
            txtTenDangNhap.Text = row.Cells["TenDangNhap"].Value.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
            txtMatKhau.Text = row.Cells["MatKhau"].Value.ToString();
            cboChucVu.Text = row.Cells["ChucVu"].Value.ToString();
            cboTrangThai.Text = row.Cells["TrangThai"].Value.ToString();

            txtMaTaiKhoan.Enabled = false;
        }

        private void btnTrangChu_Click_1(object sender, EventArgs e)
        {
            FrmChinh frm = new FrmChinh();
            frm.Show();
            this.Hide();
        }

        private void btnSanPham_Click_1(object sender, EventArgs e)
        {
            FrmSanPhamm sanpham = new FrmSanPhamm();
            sanpham.Show();
            this.Hide();
        }

        private void btnGiaBan_Click(object sender, EventArgs e)
        {
            FrmGiaBan giaban = new FrmGiaBan();
            giaban.Show();
            this.Hide();
        }

        private void btnTrangChu_Click_2(object sender, EventArgs e)
        {
            FrmChinh frm = new FrmChinh();
            frm.Show();
            this.Hide();
        }

        private void btnSanPham_Click_2(object sender, EventArgs e)
        {
            FrmSanPhamm sanpham = new FrmSanPhamm();
            sanpham.Show();
            this.Hide();

        }

        private void btnLoaiSanPham_Click_1(object sender, EventArgs e)
        {
            FrmLoaiSanPham loaisp = new FrmLoaiSanPham();
            loaisp.Show();
            this.Hide();
        }

        private void btnNhapHang_Click_1(object sender, EventArgs e)
        {
            FrmNhapHangg nhaphang = new FrmNhapHangg();
            nhaphang.Show();
            this.Hide();
        }

        private void btnHoaDon_Click_1(object sender, EventArgs e)
        {
            FrmHoaDon
                hoadon = new FrmHoaDon();
            hoadon.Show();
            this.Hide();
        }

        private void btnThongKe_Click_1(object sender, EventArgs e)
        {
            FrmThongKe thongke = new FrmThongKe();
            thongke.Show();
            this.Hide();
        }

        private void btnDangXuat_Click_1(object sender, EventArgs e)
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
