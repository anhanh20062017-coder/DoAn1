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

namespace thoitrangEVA
{
    public partial class FrmNhapHangg : Form
    {

        private SanPhamBUS sanPhamBUS = new SanPhamBUS();
        private PhieuNhapBUS phieuNhapBUS = new PhieuNhapBUS();
        private List<DTO_ChiTietPhieuNhap> dsNhap = new List<DTO_ChiTietPhieuNhap>();
        public FrmNhapHangg()
        {
            InitializeComponent();
            this.Load += FrmNhapHangg_Load;
        }
        // Làm mới form về trạng thái ban đầu
        private void LamMoi()
        {

            dtpNgayNhap.Value = DateTime.Now;
            txtNguoiNhap.Text = Program.MaTK;
            txtSoLuong.Text = "0";

            cboTimSP.SelectedIndex = -1;

            txtMaSP.Clear();
            txtTenSP.Clear();
            txtLoaiSP.Clear();
            txtMauSac.Clear();
            txtSize.Clear();
            txtSoLuongNhap.Clear();

            dsNhap.Clear();
            HienThiDanhSachNhap();
        }
        // Sự kiện khi form được load
        private void LoadSanPhamVaoComboBox()
        {
            DataTable dt = sanPhamBUS.LayDanhSachSanPhamNhapHang();

            cboTimSP.DataSource = dt;
            cboTimSP.DisplayMember = "TenSP";
            cboTimSP.ValueMember = "MaSP";
            

            cboTimSP.SelectedIndex = -1;
        }
        
      
        private void TinhTongSoLuong()
        {
            txtSoLuong.Text = dsNhap.Sum(x => x.SoLuong).ToString();
        }
        private void HienThiDanhSachNhap()
        {
            dgvDanhSachNhap.DataSource = null;

            dgvDanhSachNhap.DataSource = dsNhap.Select(x => new
            {
                x.MaSP,
                x.TenSP,
                x.LoaiSP,
                x.MauSac,
                x.Size,
                x.SoLuong
            }).ToList();

            dgvDanhSachNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void btnThemVaoPhieuNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPN.Text))
            {
                MessageBox.Show("Mã phiếu nhập không được để trống");
                txtMaPN.Focus();
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(txtMaPN.Text.Trim().ToUpper(), @"^PN\d{3}$"))
            {
                MessageBox.Show("Mã phiếu nhập phải đúng định dạng PN001");
                txtMaPN.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSoLuongNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập số lượng nhập");
                return;
            }

            int soLuongNhap;

            if (!int.TryParse(txtSoLuongNhap.Text, out soLuongNhap))
            {
                MessageBox.Show("Số lượng nhập không hợp lệ");
                return;
            }
            
            if (soLuongNhap <= 0)
            {
                MessageBox.Show("Số lượng nhập phải lớn hơn 0");
                return;
            }

            if (!sanPhamBUS.KiemTraTonTai(txtMaSP.Text))
            {
                MessageBox.Show("Sản phẩm không tồn tại");
                return;
            }

            DTO_ChiTietPhieuNhap spDaCo =
                dsNhap.FirstOrDefault(x => x.MaSP == txtMaSP.Text);

            if (spDaCo != null)
            {
                spDaCo.SoLuong += soLuongNhap;
            }
            else
            {
                DTO_ChiTietPhieuNhap ct = new DTO_ChiTietPhieuNhap();

                ct.MaPN = txtMaPN.Text;
                ct.MaSP = txtMaSP.Text;
                ct.TenSP = txtTenSP.Text;
                ct.LoaiSP = txtLoaiSP.Text;
                ct.MauSac = txtMauSac.Text;
                ct.Size = txtSize.Text;
                ct.SoLuong = soLuongNhap;

                dsNhap.Add(ct);
            }

            HienThiDanhSachNhap();
            TinhTongSoLuong();

            txtSoLuongNhap.Clear();
        }

        private void FrmNhapHangg_Load(object sender, EventArgs e)
        {

            txtMaPN.Clear();
            txtMaPN.ReadOnly = false;

            dtpNgayNhap.Value = DateTime.Now;
            txtNguoiNhap.Text = Program.MaTK;
            txtSoLuong.Text = "0";

            LoadSanPhamVaoComboBox();

            dsNhap.Clear();
            HienThiDanhSachNhap();
        }

        private void btnLMoi_Click(object sender, EventArgs e)
        {


            dtpNgayNhap.Value = DateTime.Now;
            txtSoLuong.Text = "0";

            cboTimSP.SelectedIndex = -1;

            txtMaSP.Clear();
            txtTenSP.Clear();
            txtLoaiSP.Clear();
            txtMauSac.Clear();
            txtSize.Clear();
            txtSoLuongNhap.Clear();

            dsNhap.Clear();
            HienThiDanhSachNhap();
        }

        private void btnLuuPhieuNhap_Click(object sender, EventArgs e)
        {
            DTO_PhieuNhap pn = new DTO_PhieuNhap();

            pn.MaPN = txtMaPN.Text.Trim().ToUpper();
            pn.MaTK = txtNguoiNhap.Text.Trim();
            pn.NgayNhap = dtpNgayNhap.Value;
            pn.TongSoLuong = dsNhap.Sum(x => x.SoLuong);

            string thongBao;
            bool ketQua = phieuNhapBUS.LuuPhieuNhap(pn, dsNhap, out thongBao);

            MessageBox.Show(thongBao);

            if (ketQua)
            {
                LamMoi();
            }
        
        }
        // Sự kiện khi chọn sản phẩm từ ComboBox
        private void cboTimSP_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cboTimSP.SelectedIndex == -1)
                return;

            DataRowView row = cboTimSP.SelectedItem as DataRowView;

            if (row == null)
                return;

            txtMaSP.Text = row["MaSP"].ToString();
            txtTenSP.Text = row["TenSP"].ToString();
            txtLoaiSP.Text = row["TenLoai"].ToString();
            txtMauSac.Text = row["MauSac"].ToString();
            txtSize.Text = row["Size"].ToString();
            string hinhAnh = row["HinhAnh"].ToString();

            if (!string.IsNullOrWhiteSpace(hinhAnh) && System.IO.File.Exists(hinhAnh))
            {
                picHinhAnh.Image = Image.FromFile(hinhAnh);
                picHinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else
            {
                picHinhAnh.Image = null;
            }
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            FrmChinh frmChinh = new FrmChinh();
            frmChinh.Show();
            this.Hide();
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            FrmTaiKhoan frmTaiKhoan = new FrmTaiKhoan();
            frmTaiKhoan.Show();
            this.Hide();
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            FrmSanPhamm frmSanPhamm = new FrmSanPhamm();
            frmSanPhamm.Show();
            this.Hide();
        }

        private void btnLoaiSanPham_Click(object sender, EventArgs e)
        {
            FrmLoaiSanPham frmLoaiSanPham = new FrmLoaiSanPham();
            frmLoaiSanPham.Show();
            this.Hide();
        }

        private void btnGiaBan_Click(object sender, EventArgs e)
        {
            FrmGiaBan frmGiaBan = new FrmGiaBan();
            frmGiaBan.Show();
            this.Hide();
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            FrmHoaDon frmHoaDon = new FrmHoaDon();
            frmHoaDon.Show();
            this.Hide();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            FrmHoaDon frmHoaDon = new FrmHoaDon();
            frmHoaDon.Show();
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
