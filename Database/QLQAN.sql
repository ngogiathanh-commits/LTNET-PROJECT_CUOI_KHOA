create database QLQAN
go
USE QLQAN;
go

CREATE TABLE LoaiMon (
    MaLoai VARCHAR(10) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL
);

CREATE TABLE MonAn (
    MaMonAn VARCHAR(10) PRIMARY KEY,
    TenMonAn NVARCHAR(100) NOT NULL,
    DonGia DECIMAL(18, 0) NOT NULL CHECK (DonGia >= 0),
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Còn hàng',
    MaLoai VARCHAR(10) NOT NULL,
    CONSTRAINT FK_MonAn_LoaiMon FOREIGN KEY (MaLoai) REFERENCES LoaiMon(MaLoai)
);

CREATE TABLE Ban (
    MaBan VARCHAR(10) PRIMARY KEY,
    TenBan NVARCHAR(50) NOT NULL,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Trống' 
);

CREATE TABLE NhanVien (
    MaNhanVien VARCHAR(10) PRIMARY KEY,
    TenNhanVien NVARCHAR(100) NOT NULL,
    ChucVu NVARCHAR(50) NOT NULL DEFAULT N'Thu ngân', 
    SoDienThoai VARCHAR(15) UNIQUE,
    MatKhau VARCHAR(100) NOT NULL DEFAULT '123456'
);

CREATE TABLE KhuyenMai (
    MaKhuyenMai VARCHAR(10) PRIMARY KEY,
    TenChuongTrinh NVARCHAR(100) NOT NULL,
    GiaTriGiam FLOAT NOT NULL CHECK (GiaTriGiam >= 0 AND GiaTriGiam <= 100), 
    NgayBatDau DATETIME NOT NULL,
    NgayKetThuc DATETIME NOT NULL,
    CONSTRAINT CHK_NgayKhuyenMai CHECK (NgayKetThuc >= NgayBatDau)
);

CREATE TABLE HoaDon (
    MaHoaDon VARCHAR(10) PRIMARY KEY,
    NgayLap DATETIME NOT NULL DEFAULT GETDATE(),
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Chưa thanh toán', 
    TongTien DECIMAL(18, 0) NOT NULL DEFAULT 0,
    MaNhanVien VARCHAR(10) NOT NULL,
    MaBan VARCHAR(10) NULL,
    MaKhuyenMai VARCHAR(10) NULL,
    CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT FK_HoaDon_Ban FOREIGN KEY (MaBan) REFERENCES Ban(MaBan),
    CONSTRAINT FK_HoaDon_KhuyenMai FOREIGN KEY (MaKhuyenMai) REFERENCES KhuyenMai(MaKhuyenMai)
);

CREATE TABLE ChiTietHoaDon (
    MaChiTiet VARCHAR(15) PRIMARY KEY,
    MaHoaDon VARCHAR(10) NOT NULL,
    MaMonAn VARCHAR(10) NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGiaLuu DECIMAL(18, 0) NOT NULL,
    ThanhTien AS (SoLuong * DonGiaLuu) PERSISTED,
    CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon) ON DELETE CASCADE,
    CONSTRAINT FK_CTHD_MonAn FOREIGN KEY (MaMonAn) REFERENCES MonAn(MaMonAn)
);
go

INSERT INTO NhanVien (MaNhanVien, TenNhanVien, ChucVu, SoDienThoai, MatKhau) VALUES
('NV01', N'Ngô Gia Thành', N'Admin', '0965003267', '12345'),
('NV02', N'Tạ Minh Đạt', N'Thu ngân', '0987654321', '12345'),
('NV03', N'Nguyễn Hải Định', N'Thu ngân', '0998765432', '12345');

INSERT INTO LoaiMon (MaLoai, TenLoai) VALUES
('LM01', N'Burger'),
('LM02', N'Gà rán'),
('LM03', N'Đồ uống'),
('LM04', N'Combo tiết kiệm');

INSERT INTO MonAn (MaMonAn, TenMonAn, DonGia, TrangThai, MaLoai) VALUES
('MA01', N'Burger Bò Phô Mai', 45000, N'Còn hàng', 'LM01'),
('MA02', N'Burger Tôm Giòn', 40000, N'Còn hàng', 'LM01'),
('MA03', N'Gà Rán Giòn Cay (1 miếng)', 35000, N'Còn hàng', 'LM02'),
('MA04', N'Gà Sốt Đậu (2 miếng)', 68000, N'Còn hàng', 'LM02'),
('MA05', N'Coca-Cola Tươi (Lớn)', 18000, N'Còn hàng', 'LM03'),
('MA06', N'Trà Đào Cam Sả', 25000, N'Còn hàng', 'LM03'),
('MA07', N'Combo 1 Người (1 Gà + 1 Burger + 1 Nước)', 85000, N'Còn hàng', 'LM04');

INSERT INTO Ban (MaBan, TenBan, TrangThai) VALUES
('B01', N'Bàn 01', N'Trống'),
('B02', N'Bàn 02', N'Trống'),
('B03', N'Bàn 03', N'Trống'),
('B04', N'Bàn 04', N'Trống'),
('B05', N'Bàn 05', N'Trống');

INSERT INTO Ban VALUES ('B06', N'Bàn 06', N'Trống');

INSERT INTO KhuyenMai (MaKhuyenMai, TenChuongTrinh, GiaTriGiam, NgayBatDau, NgayKetThuc) VALUES
('KM01', N'Khai trương', 10, '2026-01-01', '2026-12-31'),
('KM02', N'Ưu đãi thành viên VIP', 20, '2026-01-01', '2026-12-31');

INSERT INTO HoaDon (MaHoaDon, NgayLap, TrangThai, MaNhanVien, MaBan, MaKhuyenMai)
VALUES ('HD001', GETDATE(), N'Chưa thanh toán', 'NV02', 'B01', 'KM01');

INSERT INTO ChiTietHoaDon (MaChiTiet, MaHoaDon, MaMonAn, SoLuong, DonGiaLuu) VALUES
('CT001', 'HD001', 'MA01', 2, 45000),
('CT002', 'HD001', 'MA05', 1, 18000);
go

CREATE TRIGGER trg_CapNhatTongTienHoaDon
ON ChiTietHoaDon
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @MaHD VARCHAR(10);
    SELECT TOP 1 @MaHD = MaHoaDon FROM inserted;
    IF @MaHD IS NULL
        SELECT TOP 1 @MaHD = MaHoaDon FROM deleted;

    DECLARE @TongTienGoc DECIMAL(18, 0);
    SELECT @TongTienGoc = ISNULL(SUM(ThanhTien), 0)
    FROM ChiTietHoaDon
    WHERE MaHoaDon = @MaHD;

    -- Kiểm tra xem hóa đơn có áp dụng khuyến mãi hợp lệ không
    DECLARE @PhanTramGiam FLOAT = 0;
    SELECT @PhanTramGiam = ISNULL(km.GiaTriGiam, 0)
    FROM HoaDon hd
    LEFT JOIN KhuyenMai km ON hd.MaKhuyenMai = km.MaKhuyenMai
    WHERE hd.MaHoaDon = @MaHD 
      AND (km.MaKhuyenMai IS NULL OR (hd.NgayLap BETWEEN km.NgayBatDau AND km.NgayKetThuc));

    -- Cập nhật lại tổng tiền sau giảm giá
    UPDATE HoaDon
    SET TongTien = @TongTienGoc * (1 - @PhanTramGiam / 100.0)
    WHERE MaHoaDon = @MaHD;
END;
go

CREATE TRIGGER trg_CapNhatTrangThaiBan
ON HoaDon
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Nếu hóa đơn mới tạo và chưa thanh toán -> Bàn chuyển sang 'Có khách'
    UPDATE Ban
    SET TrangThai = N'Có khách'
    FROM Ban b
    INNER JOIN inserted i ON b.MaBan = i.MaBan
    WHERE i.TrangThai = N'Chưa thanh toán' AND i.MaBan IS NOT NULL;

    -- Nếu hóa đơn chuyển sang 'Đã thanh toán' -> Trả bàn về 'Trống'
    UPDATE Ban
    SET TrangThai = N'Trống'
    FROM Ban b
    INNER JOIN inserted i ON b.MaBan = i.MaBan
    WHERE i.TrangThai = N'Đã thanh toán' AND i.MaBan IS NOT NULL;
END;
go

--Đăng nhập
CREATE PROCEDURE sp_DangNhap
    @MaNhanVien VARCHAR(10),
    @MatKhau VARCHAR(100)
AS
BEGIN
    SELECT MaNhanVien, TenNhanVien, ChucVu, SoDienThoai
    FROM NhanVien
    WHERE MaNhanVien = @MaNhanVien AND MatKhau = @MatKhau;
END;
go

ALTER PROCEDURE sp_DangNhap
    @SoDienThoai VARCHAR(15),
    @MatKhau VARCHAR(50)
AS
BEGIN
    SELECT MaNhanVien, TenNhanVien, ChucVu, SoDienThoai
    FROM NhanVien
    WHERE SoDienThoai = @SoDienThoai AND MatKhau = @MatKhau
END
GO

--Đổi mật khẩu
CREATE PROCEDURE sp_DoiMatKhau
    @MaNhanVien VARCHAR(10),
    @MatKhauCu VARCHAR(100),
    @MatKhauMoi VARCHAR(100)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM NhanVien WHERE MaNhanVien = @MaNhanVien AND MatKhau = @MatKhauCu)
    BEGIN
        UPDATE NhanVien SET MatKhau = @MatKhauMoi WHERE MaNhanVien = @MaNhanVien;
        SELECT 1 AS KetQua; 
    END
    ELSE
        SELECT 0 AS KetQua; 
END;
go

--Thống kê doanh thu
CREATE PROCEDURE sp_ThongKeDoanhThu
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    SELECT 
        CAST(hd.NgayLap AS DATE) AS Ngay,
        COUNT(hd.MaHoaDon) AS SoLuongHoaDon,
        SUM(hd.TongTien) AS DoanhThu
    FROM HoaDon hd
    WHERE hd.TrangThai = N'Đã thanh toán'
      AND hd.NgayLap BETWEEN @TuNgay AND @DenNgay
    GROUP BY CAST(hd.NgayLap AS DATE)
    ORDER BY Ngay ASC;
END;
go

--Số lượng tồn món ăn
ALTER TABLE MonAn ADD SoLuongTon INT NOT NULL DEFAULT 0;
GO

--Trạng thái còn hay hết khuyến mãi
ALTER TABLE KhuyenMai 
ADD TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Đang áp dụng';
GO

--Bổ sung giảm giá và thành tiền
ALTER TABLE HoaDon 
ADD GiamGia DECIMAL(18, 0) NOT NULL DEFAULT 0,
    ThanhTien DECIMAL(18, 0) NOT NULL DEFAULT 0;
GO

ALTER TABLE KhuyenMai
ADD TenKhuyenMai NVARCHAR(100) NOT NULL DEFAULT N'Chương trình khuyến mãi',
    PhanTramGiam INT NOT NULL DEFAULT 0 CHECK (PhanTramGiam BETWEEN 0 AND 100);
GO

