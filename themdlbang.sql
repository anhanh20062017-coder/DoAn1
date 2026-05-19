DELETE FROM ChiTietHoaDon;
DELETE FROM HoaDon;

DELETE FROM ChiTietPhieuNhap;
DELETE FROM PhieuNhap;


DELETE FROM SanPham;
DELETE FROM LoaiSanPham;


DELETE FROM TaiKhoan;

INSERT INTO TaiKhoan
(MaTK, TenDangNhap, MatKhau, HoTen, VaiTro, TrangThai)
VALUES
('TK001', 'admin', '123', N'Nguyễn Văn A', N'Quản lý', N'Hoạt động'),
('TK002', 'nhanvien1', '456', N'Trần Thị B', N'Nhân viên', N'Hoạt động'),
('TK003', 'nhanvien2', '111', N'Lê Văn C', N'Nhân viên', N'Hoạt động'),
('TK004', 'nhanvien3', '789', N'Phạm Văn D', N'Nhân viên', N'Hoạt động'),
('TK005', 'nhanvien4', '333', N'Hoàng Thị E', N'Nhân viên', N'Ngừng hoạt động');
GO

INSERT INTO LoaiSanPham
(MaLoai, TenLoai, TrangThai)
VALUES
('L001', N'Áo ', N'Hoạt động'),
('L002', N'Váy ', N'Hoạt động'),
('L003', N'Quần ', N'Hoạt động');
GO

INSERT INTO SanPham
(MaSP, TenSP, MaLoai, DonGia, SoLuongTon, MauSac, KichThuoc, TrangThai, HinhAnh)
VALUES
('SP001', N'Áo thun basic', 'L001', 180000, 50, N'Trắng', 'M', N'Đang bán', NULL),
('SP002', N'Áo sơ mi nam', 'L001', 320000, 30, N'Be', 'L', N'Đang bán', NULL),
('SP003', N'Quần jean nữ', 'L003', 450000, 25, N'Đen', 'S', N'Đang bán', NULL),
('SP004', N'Váy hoa', 'L002', 500000, 15, N'Hồng', 'M', N'Đang bán', NULL),
('SP005', N'Váy liền', 'L002', 150000, 40, N'Trắng', 'S', N'Ngừng kinh doanh', NULL);
GO

INSERT INTO PhieuNhap
(MaPN, MaTK, NgayNhap, TongSoLuong)
VALUES
('PN001', 'TK002', '2026-05-13', 20),
('PN002', 'TK002', '2026-05-13', 15),
('PN003', 'TK004', '2026-05-13', 10),
('PN004', 'TK004', '2026-05-13', 12),
('PN005', 'TK002', '2026-05-13', 25);
GO


INSERT INTO ChiTietPhieuNhap
(MaPN, MaSP, SoLuong)
VALUES
('PN001', 'SP001', 20),
('PN002', 'SP002', 15),
('PN003', 'SP003', 10),
('PN004', 'SP004', 12),
('PN005', 'SP005', 25);
GO


INSERT INTO HoaDon
(MaTK, NgayLap, TongSoLuong, TamTinh, GiamGia, TongTien)
VALUES
('TK003', '2026-05-13', 2, 360000, 0, 360000),
('TK003', '2026-05-13', 1, 320000, 20000, 300000),
('TK003', '2026-05-13', 1, 450000, 0, 450000),
('TK003', '2026-05-13', 2, 1000000, 50000, 950000),
('TK003', '2026-05-13', 3, 450000, 0, 450000);
GO

INSERT INTO ChiTietHoaDon
(MaHD, MaSP, SoLuong, DonGia, ThanhTien)
VALUES
(1, 'SP001', 2, 180000, 360000),
(2, 'SP002', 1, 320000, 320000),
(3, 'SP003', 1, 450000, 450000),
(4, 'SP004', 2, 500000, 1000000),
(5, 'SP005', 3, 150000, 450000);
GO