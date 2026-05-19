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
using thoitrangEVA.DTO;
using System.IO;
using System.Text.RegularExpressions;

namespace thoitrangEVA
{
    public partial class FrmSanPhamm : Form
    {
        SanPhamBUS bus = new SanPhamBUS();

        private string duongDanAnh = "";


        public FrmSanPhamm()
        {
            InitializeComponent();
            this.Load += FrmSanPhamm_Load;
        }

        private void FrmSanPhamm_Load(object sender, EventArgs e)
        {
            cboLoaiSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMauSac.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            dgvSanPham.DataSource = bus.LayDanhSachSanPham();
            if (dgvSanPham.Columns["HinhAnh"] != null)
                dgvSanPham.Columns["HinhAnh"].Visible = false;
            DataTable dtLoaiSP = bus.LayDanhSachLoaiSanPham();
            cboLoaiSanPham.DataSource = dtLoaiSP;
            cboLoaiSanPham.DisplayMember = "MaLoai";
            cboLoaiSanPham.ValueMember = "MaLoai";
        }
        private void HienThiAnh(string duongDan)
        {
            if (picSanPham.Image != null)
            {
                picSanPham.Image.Dispose();
                picSanPham.Image = null;
            }

            if (!string.IsNullOrWhiteSpace(duongDan) && File.Exists(duongDan))
            {
                using (Image img = Image.FromFile(duongDan))
                {
                    picSanPham.Image = new Bitmap(img);
                }

                picSanPham.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else
            {
                picSanPham.Image = null;
            }
        }
        private DTO_SanPham LayThongTinSanPham()
        {
            DTO_SanPham sp = new DTO_SanPham();
            // Số lượng tồn chỉ hiển thị, không nhập tay
           
            sp.MaSP = txtMaSanPham.Text.Trim();
            sp.TenSP = txtTenSanPham.Text.Trim();
            sp.MaLoai = cboLoaiSanPham.SelectedValue.ToString();

            // Đơn giá chỉ hiển thị ở form sản phẩm
            decimal donGia = 0;
            decimal.TryParse(txtDonGia.Text.Trim(), out donGia);
            sp.DonGia = donGia;

            sp.SoLuongTon = int.Parse(txtSoLuong.Text.Trim());

            sp.MauSac = cboMauSac.Text.Trim();
            sp.KichThuoc = cboSize.Text.Trim();
            sp.TrangThai = cboTrangThai.Text.Trim();
            sp.HinhAnh = duongDanAnh;

            return sp;
        }

        private void LamMoi()
        {
            txtMaSanPham.Clear();
            txtTenSanPham.Clear();
            txtDonGia.Clear();
            txtSoLuong.Clear();
            txtTimKiem.Clear();
            txtSoLuong.Text = "0";
            cboLoaiSanPham.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = -1;
            cboMauSac.SelectedIndex = -1;
            cboSize.SelectedIndex = -1;

            duongDanAnh = "";

            if (picSanPham.Image != null)
            {
                picSanPham.Image.Dispose();
                picSanPham.Image = null;
            }

            txtMaSanPham.Enabled = true;
            txtMaSanPham.Focus();
        }
        //Kiểm tra hợp lệ dữ liệu nhập vào trước khi thêm hoặc cập nhật sản phẩm
        private bool KiemTraHopLeSanPham()
        {
            string maSP = txtMaSanPham.Text.Trim();
            string tenSP = txtTenSanPham.Text.Trim();
            string donGiaText = txtDonGia.Text.Trim();
            string soLuongText = txtSoLuong.Text.Trim();

            // 2.1. Mã sản phẩm không được để trống và phải đúng định dạng
            if (string.IsNullOrWhiteSpace(maSP))
            {
                MessageBox.Show("Mã sản phẩm không được để trống!");
                txtMaSanPham.Focus();
                return false;
            }

            // Định dạng ví dụ: SP001, SP002, SP123
            if (!Regex.IsMatch(maSP, @"^SP\d{3}$"))
            {
                MessageBox.Show("Mã sản phẩm phải đúng định dạng SP001, SP002, SP003...");
                txtMaSanPham.Focus();
                return false;
            }

            // 2.2. Tên sản phẩm không được để trống
            if (string.IsNullOrWhiteSpace(tenSP))
            {
                MessageBox.Show("Tên sản phẩm không được để trống!");
                txtTenSanPham.Focus();
                return false;
            }

            

            // 2.4. Số lượng tồn phải lớn hơn hoặc bằng 0
            if (!int.TryParse(soLuongText, out int soLuongTon))
            {
                MessageBox.Show("Số lượng tồn phải là số nguyên!");
                txtSoLuong.Focus();
                return false;
            }

            if (soLuongTon < 0)
            {
                MessageBox.Show("Số lượng tồn phải lớn hơn hoặc bằng 0!");
                txtSoLuong.Focus();
                return false;
            }

            // 2.5. Loại sản phẩm, màu sắc, kích thước phải hợp lệ
            if (cboLoaiSanPham.SelectedIndex == -1 || cboLoaiSanPham.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm!");
                cboLoaiSanPham.Focus();
                return false;
            }

            if (cboMauSac.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cboMauSac.Text))
            {
                MessageBox.Show("Vui lòng chọn màu sắc!");
                cboMauSac.Focus();
                return false;
            }

            if (cboSize.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cboSize.Text))
            {
                MessageBox.Show("Vui lòng chọn kích thước!");
                cboSize.Focus();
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


        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!");
                txtTimKiem.Focus();
                return;
            }

            DataTable dt = bus.TimKiemSanPham(tuKhoa);

            if (dt == null || dt.Rows.Count == 0)
            {
                dgvSanPham.DataSource = null;

                MessageBox.Show(
                    "Không tìm thấy sản phẩm phù hợp!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtTimKiem.Focus();
                return;
            }

            dgvSanPham.DataSource = dt;

            if (dgvSanPham.Columns["HinhAnh"] != null)
                dgvSanPham.Columns["HinhAnh"].Visible = false;
        

        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (txtMaSanPham.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!");
                return;
            }

            if (!KiemTraHopLeSanPham())
                return;

            DialogResult hoi = MessageBox.Show(
                "Bạn có chắc muốn sửa sản phẩm này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (hoi == DialogResult.No)
                return;

            DTO_SanPham sp = LayThongTinSanPham();

            bool ketQua = bus.CapNhatSanPham(sp);

            if (ketQua)
            {
                MessageBox.Show("Cập nhật sản phẩm thành công!");
                dgvSanPham.DataSource = bus.LayDanhSachSanPham();

                if (dgvSanPham.Columns["HinhAnh"] != null)
                    dgvSanPham.Columns["HinhAnh"].Visible = false;

                LamMoi();
            }
            else
            {
                MessageBox.Show("Cập nhật sản phẩm thất bại!");
            }
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {

            if (!KiemTraHopLeSanPham())
                return;

            DTO_SanPham sp = LayThongTinSanPham();

            bool ketQua = bus.ThemSanPham(sp);

            if (ketQua)
            {
                MessageBox.Show("Thêm sản phẩm thành công!");
                dgvSanPham.DataSource = bus.LayDanhSachSanPham();

                if (dgvSanPham.Columns["HinhAnh"] != null)
                    dgvSanPham.Columns["HinhAnh"].Visible = false;

                LamMoi();
            }
            else
            {
                MessageBox.Show("Thêm sản phẩm thất bại!");
            }
        }

        private void btnTrangThai_Click(object sender, EventArgs e)
        {
            if (txtMaSanPham.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần ngừng kinh doanh!");
                return;
            }

            DialogResult hoi = MessageBox.Show(
                "Bạn có chắc muốn ngừng kinh doanh sản phẩm này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (hoi == DialogResult.No)
                return;

            string maSP = txtMaSanPham.Text.Trim();

            bool ketQua = bus.NgungKinhDoanh(maSP);

            if (ketQua)
            {
                MessageBox.Show("Ngừng kinh doanh sản phẩm thành công!");
                dgvSanPham.DataSource = bus.LayDanhSachSanPham();

                if (dgvSanPham.Columns["HinhAnh"] != null)
                    dgvSanPham.Columns["HinhAnh"].Visible = false;

                LamMoi();
            }
            else
            {
                MessageBox.Show("Ngừng kinh doanh sản phẩm thất bại!");
            }

        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaSanPham.Clear();
            txtTenSanPham.Clear();

            txtDonGia.Text = "0";
            txtSoLuong.Text = "0";

            txtTimKiem.Clear();

            cboLoaiSanPham.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = -1;
            cboMauSac.SelectedIndex = -1;
            cboSize.SelectedIndex = -1;

            duongDanAnh = "";

            if (picSanPham.Image != null)
            {
                picSanPham.Image.Dispose();
                picSanPham.Image = null;
            }

            txtMaSanPham.Enabled = true;
            txtMaSanPham.Focus();
        
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];

            txtMaSanPham.Text = row.Cells["MaSP"].Value.ToString();
            txtTenSanPham.Text = row.Cells["TenSP"].Value.ToString();
            txtDonGia.Text = row.Cells["DonGia"].Value.ToString();
            txtSoLuong.Text = row.Cells["SoLuongTon"].Value.ToString();

            cboLoaiSanPham.Text = row.Cells["MaLoai"].Value.ToString();
            cboMauSac.Text = row.Cells["MauSac"].Value.ToString();
            cboSize.Text = row.Cells["KichThuoc"].Value.ToString();
            cboTrangThai.Text = row.Cells["TrangThai"].Value.ToString();

            if (row.Cells["HinhAnh"].Value != null &&
                row.Cells["HinhAnh"].Value != DBNull.Value)
            {
                duongDanAnh = row.Cells["HinhAnh"].Value.ToString();
            }
            else
            {
                duongDanAnh = "";
            }

            HienThiAnh(duongDanAnh);

            txtMaSanPham.Enabled = false;

        }

        private void btnThemAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();

            openFile.Title = "Chọn ảnh sản phẩm";
            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                duongDanAnh = openFile.FileName;
                HienThiAnh(duongDanAnh);
            }
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            FrmChinh trangchu= new FrmChinh();
            trangchu.Show();
            this.Hide();
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            FrmTaiKhoan taikhoan = new FrmTaiKhoan();
            taikhoan.Show();
            this.Hide();
        }

        private void btnLoaiSanPham_Click(object sender, EventArgs e)
        {
            FrmLoaiSanPham loaisp = new FrmLoaiSanPham();
            loaisp.Show();
            this.Hide();
        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            FrmNhapHangg nhaphang = new FrmNhapHangg();
            nhaphang.Show();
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
            FrmThongKe thongke = new FrmThongKe();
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

        private void btnGiaBan_Click(object sender, EventArgs e)
        {
            FrmGiaBan giaban = new FrmGiaBan();
            giaban.Show();
            this.Hide();
        }

        private void btnTaiKhoan_Click_1(object sender, EventArgs e)
        {
            FrmTaiKhoan taikhoan = new FrmTaiKhoan();
            taikhoan.Show();
            this.Hide();
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {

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

        private void btnTrangChu_Click_1(object sender, EventArgs e)
        {
            FrmChinh trangchu = new FrmChinh();
            trangchu.Show();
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
