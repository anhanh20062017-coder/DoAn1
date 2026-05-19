using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using thoitrangEVA.BUS;
using thoitrangEVA.DTO;

namespace thoitrangEVA
{
    public partial class FrmLoaiSanPham : Form
    {
        LoaiSanPhamBUS bus = new LoaiSanPhamBUS();
        public FrmLoaiSanPham()
        {
            InitializeComponent();
            this.Load += FrmLoaiSanPham_Load;
        }
        private void FrmLoaiSanPham_Load(object sender, EventArgs e)
        {
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvLoaiSanPham.DataSource = bus.LayDanhSachLoaiSanPham();
        }
        private void LamMoi()
        {
            txtTimKiem.Clear();
            txtMaLoai.Clear();
            txtTenLoai.Clear();

            cboTrangThai.SelectedIndex = 0;

            txtMaLoai.ReadOnly = false;
            txtMaLoai.Focus();

            dgvLoaiSanPham.ClearSelection();
        }
        // Hàm kiểm tra hợp lệ dữ liệu nhập vào
        private bool KiemTraHopLeLoaiSanPham()
        {
            string maLoai = txtMaLoai.Text.Trim();
            string tenLoai = txtTenLoai.Text.Trim();

            // Mã loại không được để trống
            if (string.IsNullOrWhiteSpace(maLoai))
            {
                MessageBox.Show("Mã loại không được để trống!");
                txtMaLoai.Focus();
                return false;
            }

            // Mã loại đúng định dạng L001, L002, L003...
            if (!Regex.IsMatch(maLoai, @"^L\d{3}$"))
            {
                MessageBox.Show("Mã loại phải đúng định dạng L001, L002, L003...");
                txtMaLoai.Focus();
                return false;
            }

            // Tên loại không được để trống
            if (string.IsNullOrWhiteSpace(tenLoai))
            {
                MessageBox.Show("Tên loại không được để trống!");
                txtTenLoai.Focus();
                return false;
            }

            // Tên loại không được chứa số
            if (Regex.IsMatch(tenLoai, @"\d"))
            {
                MessageBox.Show("Tên loại sản phẩm không được chứa số!");
                txtTenLoai.Focus();
                return false;
            }

            // Tên loại chỉ được chứa chữ cái tiếng Việt và khoảng trắng
            if (!Regex.IsMatch(tenLoai, @"^[\p{L}\s]+$"))
            {
                MessageBox.Show("Tên loại sản phẩm chỉ được chứa chữ cái!");
                txtTenLoai.Focus();
                return false;
            }

            // Trạng thái phải được chọn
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

            if (!KiemTraHopLeLoaiSanPham())
                return;
            //lay dltu giaodien roi du vao dto
            DTO_LoaiSanPham loai = new DTO_LoaiSanPham();

            loai.MaLoai = txtMaLoai.Text.Trim();
            loai.TenLoai = txtTenLoai.Text.Trim();
            loai.TrangThai = cboTrangThai.Text;
           
            string ketQua = bus.ThemLoaiSanPham(loai);

            MessageBox.Show(ketQua);

            dgvLoaiSanPham.DataSource = bus.LayDanhSachLoaiSanPham();
            LamMoi();
        }
        

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (txtMaLoai.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm cần sửa!");
                return;
            }

            if (!KiemTraHopLeLoaiSanPham())
                return;

            DialogResult hoi = MessageBox.Show(
                "Bạn có chắc muốn sửa loại sản phẩm này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (hoi == DialogResult.No)
                return;

            DTO_LoaiSanPham loai = new DTO_LoaiSanPham();

            loai.MaLoai = txtMaLoai.Text.Trim();
            loai.TenLoai = txtTenLoai.Text.Trim();
            loai.TrangThai = cboTrangThai.Text;

            string ketQua = bus.CapNhatLoaiSanPham(loai);

            MessageBox.Show(ketQua);

            dgvLoaiSanPham.DataSource = bus.LayDanhSachLoaiSanPham();
            LamMoi();
        
        }

        private void btnTrangThai_Click(object sender, EventArgs e)
        {
            if (txtMaLoai.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm cần ngừng kinh doanh!");
                return;
            }

            DialogResult hoi = MessageBox.Show(
                "Bạn có chắc muốn ngừng kinh doanh loại sản phẩm này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (hoi == DialogResult.No)
                return;

            string maLoai = txtMaLoai.Text.Trim();

            string ketQua = bus.NgungKinhDoanhLoaiSanPham(maLoai);

            MessageBox.Show(ketQua);

            dgvLoaiSanPham.DataSource = bus.LayDanhSachLoaiSanPham();
            LamMoi();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            txtTimKiem.Clear();

            cboTrangThai.SelectedIndex = -1;

            txtMaLoai.Enabled = true;
            txtMaLoai.Focus();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!");
                txtTimKiem.Focus();
                return;
            }

            DataTable dt = bus.TimKiemLoaiSanPham(tuKhoa);

            if (dt == null || dt.Rows.Count == 0)
            {
                dgvLoaiSanPham.DataSource = null;

                MessageBox.Show(
                    "Không tìm thấy loại sản phẩm phù hợp!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtTimKiem.Focus();
                return;
            }

            dgvLoaiSanPham.DataSource = dt;
        }

        private void dgvLoaiSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvLoaiSanPham.Rows[e.RowIndex];

            txtMaLoai.Text = row.Cells["MaLoai"].Value.ToString();
            txtTenLoai.Text = row.Cells["TenLoai"].Value.ToString();
            cboTrangThai.Text = row.Cells["TrangThai"].Value.ToString();

            txtMaLoai.Enabled = false;
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            FrmChinh frm = new FrmChinh();
            frm.Show(); 
            this.Hide();
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            FrmTaiKhoan taikhoan = new FrmTaiKhoan();
            taikhoan.Show();
            this.Hide();
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            FrmSanPhamm sanpham = new FrmSanPhamm();
            sanpham.Show();
            this.Hide();
        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            FrmNhapHangg nhaphang = new FrmNhapHangg();
            nhaphang.Show();
            this.Hide();
        }
        private void btnGiaBan_Click(object sender, EventArgs e)
        {
            FrmGiaBan giaban = new FrmGiaBan();
            giaban.Show();
            this.Hide();
        }
        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            FrmHoaDon hoadon = new FrmHoaDon();
            hoadon.Show();
            this.Hide();

        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            FrmThongKe thongke=new FrmThongKe();
            thongke.Show();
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

        private void btnTrangChu_Click_1(object sender, EventArgs e)
        {
            FrmChinh frm = new FrmChinh();
            frm.Show();
            this.Hide();
        }

        private void btnTaiKhoan_Click_1(object sender, EventArgs e)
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

        private void btnNhapHang_Click_1(object sender, EventArgs e)
        {
            FrmNhapHangg nhaphang = new FrmNhapHangg();
            nhaphang.Show();
            this.Hide();
        }

        private void btnHoaDon_Click_1(object sender, EventArgs e)
        {
            FrmHoaDon hoadon = new FrmHoaDon();
            hoadon.Show();
            this.Hide();
        }

        private void btnThongKe_Click_1(object sender, EventArgs e)
        {
            FrmThongKe thongke = new FrmThongKe();
               thongke.Show();
            this.Hide();
        }
    }
    
    
}
