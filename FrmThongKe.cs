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
    public partial class FrmThongKe : Form
    {
        ThongKeBUS thongKeBUS = new ThongKeBUS();
        public FrmThongKe()
        {
            InitializeComponent();
        }
        private void LamMoiForm()
        {
            cboLoaiThongKe.SelectedIndex = -1;

            dtpTuNgay.Value = DateTime.Now;
            dtpDenNgay.Value = DateTime.Now;

            dtpTuNgay.Checked = false;
            dtpDenNgay.Checked = false;

            txtTongHoaDon.Clear();
            txtTongDoanhThu.Clear();
            txtSanPhamBanRa.Clear();

            dgvThongKe.DataSource = null;
        }
        private void HienThiTongHop(ThongKeDTO tongHop)
        {
            txtTongHoaDon.Text = tongHop.TongHoaDon.ToString("N0");
            txtTongDoanhThu.Text = tongHop.TongDoanhThu.ToString("N0") + " VNĐ";
            txtSanPhamBanRa.Text = tongHop.SanPhamBanRa.ToString("N0");
        }
        private void HienThiBangThongKe(DataTable dt)
        {
            dgvThongKe.DataSource = dt;

            DinhDangCotTien("Tạm tính");
            DinhDangCotTien("Giảm giá");
            DinhDangCotTien("Tổng tiền");
            DinhDangCotTien("Doanh thu");

            DinhDangCotSoLuong("Tổng số lượng");
            DinhDangCotSoLuong("Số lượng bán");
        }
        private void DinhDangCotTien(string tenCot)
        {
            if (dgvThongKe.Columns.Contains(tenCot))
            {
                dgvThongKe.Columns[tenCot].DefaultCellStyle.Format = "N0";
                dgvThongKe.Columns[tenCot].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void DinhDangCotSoLuong(string tenCot)
        {
            if (dgvThongKe.Columns.Contains(tenCot))
            {
                dgvThongKe.Columns[tenCot].DefaultCellStyle.Format = "N0";
                dgvThongKe.Columns[tenCot].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }
        }


        private void btnXemThongKe_Click(object sender, EventArgs e)
        {
            string loaiThongKe = "";

            if (cboLoaiThongKe.SelectedItem != null)
            {
                loaiThongKe = cboLoaiThongKe.SelectedItem.ToString();
            }

            string loi = thongKeBUS.KiemTraDuLieu(
                loaiThongKe,
                dtpTuNgay.Checked,
                dtpDenNgay.Checked,
                dtpTuNgay.Value,
                dtpDenNgay.Value
            );

            if (loi != "")
            {
                MessageBox.Show(
                    loi,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            ThongKeDTO tongHop = thongKeBUS.LayTongHop(
                dtpTuNgay.Value,
                dtpDenNgay.Value
            );

            DataTable dt = thongKeBUS.LayDuLieuThongKe(
                loaiThongKe,
                dtpTuNgay.Value,
                dtpDenNgay.Value
            );

            HienThiTongHop(tongHop);
            HienThiBangThongKe(dt);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Không có dữ liệu thống kê trong khoảng thời gian đã chọn.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void btnLammMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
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
            FrmHoaDon hoaDon = new FrmHoaDon();
            hoaDon.Show();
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

        private void btnTrangChu_Click_1(object sender, EventArgs e)
        {
            FrmChinh frm = new FrmChinh();
            frm.Show();
            this.Hide();
        }

        private void btnTaiKhoan_Click_1(object sender, EventArgs e)
        {
            FrmTaiKhoan
                taikhoan = new FrmTaiKhoan();
            taikhoan.Show();
            this.Hide();
        }

        private void btnSanPham_Click_1(object sender, EventArgs e)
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
            FrmHoaDon hoaDon = new FrmHoaDon();
            hoaDon.Show();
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
            }
        }
    }
}
