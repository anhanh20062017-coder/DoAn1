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
using thoitrangEVA.DAL;
using thoitrangEVA.DTO;

namespace thoitrangEVA
{
    public partial class FrmHoaDon : Form
    {
        HoaDonBUS bus = new HoaDonBUS();
        DataTable dtChiTiet = new DataTable();
        public FrmHoaDon()
        {
            InitializeComponent();
            this.Load += FrmHoaDon_Load;
        }
        // Sự kiện khi form được load
        private void FrmHoaDon_Load(object sender, EventArgs e)
        {
            txtMaHD.Text = "Tự động";
            txtNguoiLap.Text = Program.MaTK;
            dtpNgayLap.Value = DateTime.Now;

            txtMaHD.ReadOnly = true;
            txtNguoiLap.ReadOnly = true;
            txtSoLuong.ReadOnly = true;
            txtTamTinh.ReadOnly = true;
            txtTongTien.ReadOnly = true;

            numSoLuong.Minimum = 1;
            numSoLuong.Value = 1;

            LoadSanPham();
            TaoBangChiTiet();
            TinhTongTien();
            LoadDanhSachHoaDon();
        }
        private void LoadSanPham()
        {
            dgvSanPham.DataSource = bus.LayDanhSachSanPham();
        }

        private void TaoBangChiTiet()
        {
            dtChiTiet = new DataTable();

            dtChiTiet.Columns.Add("MaSP", typeof(string));
            dtChiTiet.Columns.Add("TenSP", typeof(string));
            dtChiTiet.Columns.Add("MauSac", typeof(string));
            dtChiTiet.Columns.Add("KichThuoc", typeof(string));
            dtChiTiet.Columns.Add("DonGia", typeof(decimal));
            dtChiTiet.Columns.Add("SoLuong", typeof(int));
            dtChiTiet.Columns.Add("ThanhTien", typeof(decimal));

            dgvChiTietHoaDon.AutoGenerateColumns = true;
            dgvChiTietHoaDon.DataSource = dtChiTiet;
        }
        private void TinhTongTien()
        {
            int tongSoLuong = 0;
            decimal tamTinh = 0;

            foreach (DataRow row in dtChiTiet.Rows)
            {
                tongSoLuong += Convert.ToInt32(row["SoLuong"]);
                tamTinh += Convert.ToDecimal(row["ThanhTien"]);
            }

            txtSoLuong.Text = tongSoLuong.ToString();
            txtTamTinh.Text = tamTinh.ToString("0");
            txtTongTien.Text = tamTinh.ToString("0");
        }


        private void btnTimKiemSP_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiemSP.Text.Trim();

            if (tuKhoa == "")
            {
                LoadSanPham();
            }
            else
            {
                dgvSanPham.DataSource = bus.TimKiemSanPham(tuKhoa);
            }
        }

        private void btnThemVaoHoaDon_Click(object sender, EventArgs e)
        {

            if (dgvSanPham.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return;
            }

            string maSP = dgvSanPham.CurrentRow.Cells["MaSP"].Value.ToString();
            string tenSP = dgvSanPham.CurrentRow.Cells["TenSP"].Value.ToString();
            string mauSac = dgvSanPham.CurrentRow.Cells["MauSac"].Value.ToString();
            string kichThuoc = dgvSanPham.CurrentRow.Cells["KichThuoc"].Value.ToString();
            decimal donGia = Convert.ToDecimal(dgvSanPham.CurrentRow.Cells["DonGia"].Value);
            int soLuongTon = Convert.ToInt32(dgvSanPham.CurrentRow.Cells["SoLuongTon"].Value);
            int soLuong = Convert.ToInt32(numSoLuong.Value);

            if (soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0!");
                return;
            }

            if (soLuong > soLuongTon)
            {
                MessageBox.Show("Số lượng bán không được lớn hơn số lượng tồn!");
                return;
            }

            foreach (DataRow row in dtChiTiet.Rows)
            {
                if (row["MaSP"].ToString() == maSP)
                {
                    int soLuongCu = Convert.ToInt32(row["SoLuong"]);
                    int soLuongMoi = soLuongCu + soLuong;

                    if (soLuongMoi > soLuongTon)
                    {
                        MessageBox.Show("Tổng số lượng bán vượt quá số lượng tồn!");
                        return;
                    }

                    row["SoLuong"] = soLuongMoi;
                    row["ThanhTien"] = soLuongMoi * donGia;

                    TinhTongTien();
                    return;
                }
            }

            decimal thanhTien = soLuong * donGia;

            if (dtChiTiet == null || dtChiTiet.Columns.Count < 7)
            {
                TaoBangChiTiet();
            }

            DataRow dong = dtChiTiet.NewRow();

            dong["MaSP"] = maSP;
            dong["TenSP"] = tenSP;
            dong["MauSac"] = mauSac;
            dong["KichThuoc"] = kichThuoc;
            dong["DonGia"] = donGia;
            dong["SoLuong"] = soLuong;
            dong["ThanhTien"] = thanhTien;

            dtChiTiet.Rows.Add(dong);

            TinhTongTien();

        }

        private void btnXoaSanPham_Click(object sender, EventArgs e)
        {
            if (dgvChiTietHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            dgvChiTietHoaDon.Rows.RemoveAt(dgvChiTietHoaDon.CurrentRow.Index);

            TinhTongTien();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            
            if (dtChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Hóa đơn chưa có sản phẩm!");
                return;
            }

            DialogResult hoi = MessageBox.Show(
                "Bạn có chắc muốn thanh toán hóa đơn này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (hoi == DialogResult.No)
                return;

            string maTK = Program.MaTK;
            DateTime ngayLap = dtpNgayLap.Value;
            int tongSoLuong = Convert.ToInt32(txtSoLuong.Text);
            decimal tamTinh = Convert.ToDecimal(txtTamTinh.Text);
            decimal tongTien = Convert.ToDecimal(txtTongTien.Text);
           DTO_HoaDon hd = new DTO_HoaDon(maTK, ngayLap, tongSoLuong, tamTinh, tongTien);

            int maHD = bus.ThemHoaDon(hd);

            if (maHD <= 0)
            {
                MessageBox.Show("Lưu hóa đơn thất bại!");
                return;
            }

            foreach (DataRow row in dtChiTiet.Rows)
            {
                ChiTietHoaDonDTO ct = new ChiTietHoaDonDTO(
                    maHD,
                    row["MaSP"].ToString(),
                    Convert.ToInt32(row["SoLuong"]),
                    Convert.ToDecimal(row["DonGia"]),
                    Convert.ToDecimal(row["ThanhTien"])
                );

                bus.ThemChiTietHoaDon(ct);
                bus.CapNhatSoLuongTon(ct.MaSP, ct.SoLuong);
            }

            MessageBox.Show("Thanh toán thành công! Mã hóa đơn: " + maHD);

            LamMoiHoaDon();
        }

        private void btnHuyHoaDon_Click(object sender, EventArgs e)
        {
            LamMoiHoaDon();
        }
        private void LamMoiHoaDon()
        {
            txtMaHD.Text = "Tự động";
            dtpNgayLap.Value = DateTime.Now;
            txtTimKiemSP.Clear();

            TaoBangChiTiet();

            numSoLuong.Value = 1;

            LoadSanPham();
            TinhTongTien();
        }
        //DSACHHOADON
        
        private void LoadDanhSachHoaDon()
        {
            DataTable dt = bus.LayDanhSachHoaDon();

            dgvDanhSachHoaDon.DataSource = dt;

            TinhTongDanhSachHoaDon(dt);
        }
        private void LoadHoaDonTheoNgay()
        {
            DateTime ngay = dtpNgayHoaDon.Value;

            DataTable dt = bus.LayHoaDonTheoNgay(ngay);

            dgvDanhSachHoaDon.DataSource = dt;

            TinhTongDanhSachHoaDon(dt);
        }
        private void TinhTongDanhSachHoaDon(DataTable dt)
        {
            int tongSoHoaDon = 0;
            decimal tongDoanhThu = 0;

            tongSoHoaDon = dt.Rows.Count;

            foreach (DataRow row in dt.Rows)
            {
                tongDoanhThu += Convert.ToDecimal(row["TongTien"]);
            }

            txtTongSoHoaDon.Text = tongSoHoaDon.ToString();
            txtTongDoanhThu.Text = tongDoanhThu.ToString("N0");
        }

        private void btnXemHoaDon_Click(object sender, EventArgs e)
        {
            LoadHoaDonTheoNgay();

        }

        private void btnLamMoiHoaDon_Click(object sender, EventArgs e)
        {
            dtpNgayHoaDon.Value = DateTime.Now;

            LoadDanhSachHoaDon();
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            FrmChinh frm = new FrmChinh();
            frm.Show();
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
            FrmSanPhamm frmSanPhamm = new FrmSanPhamm();
            frmSanPhamm.Show();
            this.Hide();
        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            FrmNhapHangg frmNhapHangg = new FrmNhapHangg();
            frmNhapHangg.Show();
            this.Hide();
        }

        private void btnGiaBan_Click(object sender, EventArgs e)
        {
            FrmGiaBan frmGiaBan = new FrmGiaBan();
            frmGiaBan.Show();
            this.Hide();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            FrmThongKe frmThongKe = new FrmThongKe();
            frmThongKe.Show();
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
    

