using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using thoitrangEVA.BUS;

namespace thoitrangEVA
{
    
    public partial class FrmGiaBan : Form
    {
       SanPhamBUS bus = new SanPhamBUS();
        public FrmGiaBan()
        {
            InitializeComponent();
            this.Load += FrmGiaBan_Load;
            cboSanPham.SelectedIndexChanged += cboSanPham_SelectedIndexChanged;
        }
        private void FrmGiaBan_Load(object sender, EventArgs e)
        {
            txtMaSanPham.ReadOnly = true;
            txtTenSanPham.ReadOnly = true;
            txtGiaCu.ReadOnly = true;

            dtpNgayCapNhat.Value = DateTime.Now;

            LoadComboSanPham();
            // Hiển thị tất cả lịch sử giá đã cập nhật
            LoadTatCaLichSuGia();

        }
        private void LoadComboSanPham()
        {
            DataTable dt = bus.LayDanhSachSanPhamGiaBan();

            cboSanPham.DataSource = dt;
            cboSanPham.DisplayMember = "HienThi";
            cboSanPham.ValueMember = "MaSP";

            cboSanPham.SelectedIndex = -1;
        }
        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedIndex == -1)
                return;

            DataRowView row = cboSanPham.SelectedItem as DataRowView;

            if (row == null)
                return;

            txtMaSanPham.Text = row["MaSP"].ToString();
            txtTenSanPham.Text = row["TenSP"].ToString();
            txtGiaCu.Text = row["DonGia"].ToString();

            txtGiaMoi.Clear();
            dtpNgayCapNhat.Value = DateTime.Now;

            // Không gọi LoadLichSuGia(maSP) nữa
            // Vì bảng sẽ hiển thị tất cả lịch sử giá
        }
        private void LamMoi()
        {

            cboSanPham.SelectedIndex = -1;

            txtMaSanPham.Clear();
            txtTenSanPham.Clear();
            txtGiaCu.Clear();
            txtGiaMoi.Clear();

            dtpNgayCapNhat.Value = DateTime.Now;

            LoadTatCaLichSuGia();
        }
        private bool KiemTraHopLeGia()
        {
            if (cboSanPham.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtMaSanPham.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật giá!");
                cboSanPham.Focus();
                return false;
            }

            if (!decimal.TryParse(txtGiaCu.Text.Trim(), out decimal giaCu))
            {
                MessageBox.Show("Giá cũ không hợp lệ!");
                return false;
            }

            if (!decimal.TryParse(txtGiaMoi.Text.Trim(), out decimal giaMoi))
            {
                MessageBox.Show("Giá mới phải là số!");
                txtGiaMoi.Focus();
                return false;
            }

            if (giaMoi <= 0)
            {
                MessageBox.Show("Giá mới phải lớn hơn 0!");
                txtGiaMoi.Focus();
                return false;
            }

            if (giaMoi == giaCu)
            {
                MessageBox.Show("Giá mới phải khác giá cũ!");
                txtGiaMoi.Focus();
                return false;
            }

            return true;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
           

        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (!KiemTraHopLeGia())
                return;

            DialogResult hoi = MessageBox.Show(
                "Bạn có chắc muốn cập nhật giá bán sản phẩm này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (hoi == DialogResult.No)
                return;

            string maSP = txtMaSanPham.Text.Trim();
            decimal giaMoi = decimal.Parse(txtGiaMoi.Text.Trim());

            bool ketQua = bus.CapNhatGiaSanPham(maSP, giaMoi);

            if (ketQua)
            {
                MessageBox.Show("Cập nhật giá bán thành công!");

                txtGiaCu.Text = giaMoi.ToString();
                txtGiaMoi.Clear();
                dtpNgayCapNhat.Value = DateTime.Now;
                 
                LoadComboSanPham();
                LoadTatCaLichSuGia();
                
            }
            else
            {
                MessageBox.Show("Cập nhật giá bán thất bại!");

            }
           
        }
        //lấy toàn bộ lịch sử giá từ BUS và hiển thị lên DataGridView.
        private void LoadTatCaLichSuGia()
        {
            dgvLichSuGia.DataSource = bus.LayTatCaLichSuGiaSanPham();

            if (dgvLichSuGia.Columns["MaLichSuGia"] != null)
                dgvLichSuGia.Columns["MaLichSuGia"].HeaderText = "Mã lịch sử";

            if (dgvLichSuGia.Columns["MaSP"] != null)
                dgvLichSuGia.Columns["MaSP"].HeaderText = "Mã sản phẩm";

            if (dgvLichSuGia.Columns["TenSP"] != null)
                dgvLichSuGia.Columns["TenSP"].HeaderText = "Tên sản phẩm";

            if (dgvLichSuGia.Columns["GiaCu"] != null)
                dgvLichSuGia.Columns["GiaCu"].HeaderText = "Giá cũ";

            if (dgvLichSuGia.Columns["GiaMoi"] != null)
                dgvLichSuGia.Columns["GiaMoi"].HeaderText = "Giá mới";

            if (dgvLichSuGia.Columns["NgayCapNhat"] != null)
                dgvLichSuGia.Columns["NgayCapNhat"].HeaderText = "Ngày cập nhật";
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
            FrmHoaDon thongke = new FrmHoaDon();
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
    }
    
    
}
