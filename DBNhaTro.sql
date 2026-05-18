USE QuanLyNhaTro;
GO

CREATE TABLE TaiKhoan
(
    MaTaiKhoan INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    MatKhau NVARCHAR(100) NOT NULL,
    VaiTro NVARCHAR(30) NOT NULL DEFAULT N'NguoiDung',
    TrangThai BIT NOT NULL DEFAULT 1,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE()
);
GO

INSERT INTO TaiKhoan (TenDangNhap, Email, MatKhau, VaiTro, TrangThai, NgayTao)
VALUES (N'chunha', N'chunha@gmail.com', N'ChuNha123', N'Chủ nhà', 1, GETDATE());
INSERT INTO TaiKhoan (TenDangNhap, Email, MatKhau, VaiTro, TrangThai, NgayTao)
VALUES (N'nhanvien', N'nhanvien@gmail.com', N'NhanVien123', N'Nhân viên', 1, GETDATE());



ALTER TABLE PhongTro
DROP CONSTRAINT UQ_PhongTro_ViTriPhong;
GO

UPDATE PhongTro SET Tang = 1, SoPhong = 101 WHERE MaPhongTro = N'PT001';
UPDATE PhongTro SET Tang = 1, SoPhong = 102 WHERE MaPhongTro = N'PT002';
UPDATE PhongTro SET Tang = 1, SoPhong = 103 WHERE MaPhongTro = N'PT003';
UPDATE PhongTro SET Tang = 1, SoPhong = 104 WHERE MaPhongTro = N'PT004';
UPDATE PhongTro SET Tang = 1, SoPhong = 105 WHERE MaPhongTro = N'PT005';

UPDATE PhongTro SET Tang = 2, SoPhong = 201 WHERE MaPhongTro = N'PT006';
UPDATE PhongTro SET Tang = 2, SoPhong = 202 WHERE MaPhongTro = N'PT007';
UPDATE PhongTro SET Tang = 2, SoPhong = 203 WHERE MaPhongTro = N'PT008';
UPDATE PhongTro SET Tang = 2, SoPhong = 204 WHERE MaPhongTro = N'PT009';
UPDATE PhongTro SET Tang = 2, SoPhong = 205 WHERE MaPhongTro = N'PT010';

UPDATE PhongTro SET Tang = 3, SoPhong = 301 WHERE MaPhongTro = N'PT011';
UPDATE PhongTro SET Tang = 3, SoPhong = 302 WHERE MaPhongTro = N'PT012';
UPDATE PhongTro SET Tang = 3, SoPhong = 303 WHERE MaPhongTro = N'PT013';
UPDATE PhongTro SET Tang = 3, SoPhong = 304 WHERE MaPhongTro = N'PT014';
UPDATE PhongTro SET Tang = 3, SoPhong = 305 WHERE MaPhongTro = N'PT015';

UPDATE PhongTro SET Tang = 4, SoPhong = 401 WHERE MaPhongTro = N'PT016';
UPDATE PhongTro SET Tang = 4, SoPhong = 402 WHERE MaPhongTro = N'PT017';
UPDATE PhongTro SET Tang = 4, SoPhong = 403 WHERE MaPhongTro = N'PT018';
UPDATE PhongTro SET Tang = 4, SoPhong = 404 WHERE MaPhongTro = N'PT019';
UPDATE PhongTro SET Tang = 4, SoPhong = 405 WHERE MaPhongTro = N'PT020';
GO

ALTER TABLE PhongTro
DROP COLUMN ToaNha;
GO

ALTER TABLE PhongTro
ADD CONSTRAINT UQ_PhongTro_ViTriPhong UNIQUE (Tang, SoPhong);
GO
SELECT *
FROM PhongTro;
CREATE TABLE PhongTro
(
    MaPhongTro NVARCHAR(20) NOT NULL PRIMARY KEY,

    ToaNha NVARCHAR(100) NOT NULL,
    Tang INT NOT NULL,
    SoPhong INT NOT NULL,
    GiaThue DECIMAL(18, 0) NOT NULL,
    TrangThaiPhong NVARCHAR(50) NOT NULL,
    SoNguoiToiDa INT NOT NULL,
    TenThanhVienPhong NVARCHAR(500),
    MoTa NVARCHAR(500),
    NgayTao DATETIME DEFAULT GETDATE(),

    CONSTRAINT CK_PhongTro_Tang CHECK (Tang > 0),
    CONSTRAINT CK_PhongTro_SoPhong CHECK (SoPhong > 0),
    CONSTRAINT CK_PhongTro_GiaThue CHECK (GiaThue > 0),
    CONSTRAINT CK_PhongTro_SoNguoiToiDa CHECK (SoNguoiToiDa > 0),

    CONSTRAINT CK_PhongTro_TrangThai CHECK (
        TrangThaiPhong IN 
        (
            N'Trống',
            N'Đang cho thuê',
            N'Đang sửa chữa',
            N'Ngừng sử dụng'
        )
    ),

    CONSTRAINT UQ_PhongTro_ViTriPhong UNIQUE (ToaNha, Tang, SoPhong)
);
GO

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT001', N'Tòa A', 2, 201, 4600000, N'Đang cho thuê', 4, N'Phạm Minh Việt', N'Phòng có máy giặt(1), giường(1), tủ quần áo(1), ổ điện(5)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT002', N'Tòa A', 2, 202, 4200000, N'Trống', 3, NULL, N'Phòng có giường(1), tủ quần áo(1), máy lạnh(1), ổ điện(4)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT003', N'Tòa A', 1, 101, 3500000, N'Trống', 3, NULL, N'Phòng có giường(1), tủ quần áo(1), quạt(1), ổ điện(4)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT004', N'Tòa A', 1, 102, 3600000, N'Trống', 3, NULL, N'Phòng có giường(1), tủ quần áo(1), bàn học(1), ổ điện(4)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT005', N'Tòa A', 1, 103, 3800000, N'Trống', 4, NULL, N'Phòng có giường(1), tủ quần áo(1), máy lạnh(1), ổ điện(5)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT006', N'Tòa A', 1, 104, 3700000, N'Trống', 3, NULL, N'Phòng có giường(1), bàn học(1), kệ đồ(1), ổ điện(4)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT007', N'Tòa A', 1, 105, 4000000, N'Trống', 4, NULL, N'Phòng có giường(1), tủ quần áo(1), máy lạnh(1), ổ điện(5)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT008', N'Tòa A', 2, 203, 4300000, N'Trống', 4, NULL, N'Phòng có giường(1), tủ quần áo(1), máy lạnh(1), ổ điện(5)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT009', N'Tòa A', 2, 204, 4400000, N'Trống', 4, NULL, N'Phòng có giường(1), tủ quần áo(1), bàn học(1), ổ điện(5)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT010', N'Tòa A', 2, 205, 4500000, N'Trống', 4, NULL, N'Phòng có giường(1), tủ quần áo(1), máy lạnh(1), ổ điện(6)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT011', N'Tòa B', 1, 101, 3300000, N'Trống', 3, NULL, N'Phòng có giường(1), tủ quần áo(1), quạt(1), ổ điện(4)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT012', N'Tòa B', 1, 102, 3400000, N'Trống', 3, NULL, N'Phòng có giường(1), bàn học(1), kệ đồ(1), ổ điện(4)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT013', N'Tòa B', 1, 103, 3600000, N'Trống', 3, NULL, N'Phòng có giường(1), tủ quần áo(1), máy lạnh(1), ổ điện(5)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT014', N'Tòa B', 1, 104, 3700000, N'Trống', 4, NULL, N'Phòng có giường(1), tủ quần áo(1), bàn học(1), ổ điện(5)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT015', N'Tòa B', 1, 105, 3900000, N'Trống', 4, NULL, N'Phòng có giường(1), tủ quần áo(1), máy lạnh(1), ổ điện(5)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT016', N'Tòa B', 2, 201, 4100000, N'Trống', 4, NULL, N'Phòng có giường(1), tủ quần áo(1), máy lạnh(1), ổ điện(5)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT017', N'Tòa B', 2, 202, 4200000, N'Trống', 4, NULL, N'Phòng có giường(1), bàn học(1), máy lạnh(1), ổ điện(5)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT018', N'Tòa B', 2, 203, 4300000, N'Trống', 4, NULL, N'Phòng có giường(1), tủ quần áo(1), máy lạnh(1), ổ điện(6)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT019', N'Tòa B', 2, 204, 4400000, N'Trống', 4, NULL, N'Phòng có giường(1), tủ quần áo(1), bàn học(1), ổ điện(6)');

INSERT INTO PhongTro (MaPhongTro, ToaNha, Tang, SoPhong, GiaThue, TrangThaiPhong, SoNguoiToiDa, TenThanhVienPhong, MoTa)
VALUES (N'PT020', N'Tòa B', 2, 205, 4500000, N'Trống', 4, NULL, N'Phòng có giường(1), tủ quần áo(1), máy lạnh(1), ổ điện(6)');

CREATE TABLE KhachThue
(
    MaKhachThue NVARCHAR(20) NOT NULL PRIMARY KEY,

    MaPhongTro NVARCHAR(20) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai NVARCHAR(15) NOT NULL,
    CMNDCCCD NVARCHAR(20) NOT NULL,
    NgaySinh DATE NOT NULL,
    GioiTinh NVARCHAR(10) NOT NULL,
    QueQuan NVARCHAR(255) NULL,

    CONSTRAINT FK_KhachThue_PhongTro 
        FOREIGN KEY (MaPhongTro) REFERENCES PhongTro(MaPhongTro),

    CONSTRAINT UQ_KhachThue_SoDienThoai UNIQUE (SoDienThoai),
    CONSTRAINT UQ_KhachThue_CMNDCCCD UNIQUE (CMNDCCCD),

    CONSTRAINT CK_KhachThue_GioiTinh CHECK 
    (
        GioiTinh IN (N'Nam', N'Nữ', N'Khác')
    ),

    CONSTRAINT CK_KhachThue_SoDienThoai CHECK 
    (
        LEN(SoDienThoai) BETWEEN 10 AND 11 
        AND SoDienThoai NOT LIKE '%[^0-9]%'
    ),

    CONSTRAINT CK_KhachThue_CMNDCCCD CHECK 
    (
        LEN(CMNDCCCD) IN (9, 12) 
        AND CMNDCCCD NOT LIKE '%[^0-9]%'
    )
);
GO

INSERT INTO KhachThue VALUES (N'KT001', N'PT001', N'Nguyễn Văn An',  N'0901000001', N'001200000001', '2004-03-12', N'Nam', N'Hà Nội');
INSERT INTO KhachThue VALUES (N'KT002', N'PT001', N'Trần Thị Bình', N'0901000002', N'001200000002', '2005-07-25', N'Nữ',  N'Hải Phòng');
INSERT INTO KhachThue VALUES (N'KT003', N'PT001', N'Lê Minh Châu',  N'0901000003', N'001200000003', '2003-11-08', N'Nam', N'Nam Định');
INSERT INTO KhachThue VALUES (N'KT004', N'PT001', N'Phạm Thu Dung', N'0901000004', N'001200000004', '2006-01-19', N'Nữ',  N'Thái Bình');
INSERT INTO KhachThue VALUES (N'KT005', N'PT002', N'Hoàng Văn Huy',  N'0901000005', N'001200000005', '2004-09-14', N'Nam', N'Bắc Ninh');
INSERT INTO KhachThue VALUES (N'KT006', N'PT002', N'Đỗ Ngọc Lan',   N'0901000006', N'001200000006', '2005-05-30', N'Nữ',  N'Hưng Yên');
INSERT INTO KhachThue VALUES (N'KT007', N'PT002', N'Bùi Anh Khoa',  N'0901000007', N'001200000007', '2002-12-02', N'Nam', N'Ninh Bình');


CREATE TABLE DienNuoc
(
    MaDienNuoc NVARCHAR(20) NOT NULL PRIMARY KEY,
    MaPhongTro NVARCHAR(20) NOT NULL,
    ThangNam DATE NOT NULL,

    SoDienCu INT NOT NULL,
    SoDienMoi INT NOT NULL,
    TieuThuDien INT NOT NULL,
    TienDien DECIMAL(18, 2) NOT NULL,

    SoNuocCu INT NOT NULL,
    SoNuocMoi INT NOT NULL,
    TieuThuNuoc INT NOT NULL,
    TienNuoc DECIMAL(18, 2) NOT NULL,

    DonGiaDien DECIMAL(18, 2) NOT NULL,
    DonGiaNuoc DECIMAL(18, 2) NOT NULL,

    CONSTRAINT FK_tblDienNuoc_PhongTro
        FOREIGN KEY (MaPhongTro)
        REFERENCES PhongTro(MaPhongTro),

    CONSTRAINT CK_tblDienNuoc_SoDien
        CHECK (SoDienMoi >= SoDienCu),

    CONSTRAINT CK_tblDienNuoc_SoNuoc
        CHECK (SoNuocMoi >= SoNuocCu),

    CONSTRAINT CK_tblDienNuoc_DonGia
        CHECK (DonGiaDien > 0 AND DonGiaNuoc > 0),

    CONSTRAINT UQ_tblDienNuoc_Phong_Thang
        UNIQUE (MaPhongTro, ThangNam)
);
INSERT INTO DienNuoc VALUES (N'DN001', N'PT001', '2026-05-01', 120, 180, 60, 210000, 35, 45, 10, 80000, 3500, 8000);
INSERT INTO DienNuoc VALUES (N'DN002', N'PT002', '2026-05-01', 200, 275, 75, 262500, 50, 63, 13, 104000, 3500, 8000);

CREATE TABLE HopDong
(
    MaHopDong NVARCHAR(20) NOT NULL PRIMARY KEY,
    MaPhongTro NVARCHAR(20) NOT NULL,
    MaKhachThue NVARCHAR(20) NOT NULL,

    TienCoc DECIMAL(18, 0) NOT NULL DEFAULT 0,
    NgayKy DATE NOT NULL,
    NgayHetHan DATE NOT NULL,

    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Còn hiệu lực',
    GhiChu NVARCHAR(500) NULL,

    NgayKetThucThucTe DATE NULL,
    TienKhauTruCoc DECIMAL(18, 0) NOT NULL DEFAULT 0,
    TienCocCanTru DECIMAL(18, 0) NOT NULL DEFAULT 0,
    TrangThaiCoc NVARCHAR(50) NOT NULL DEFAULT N'Chưa xử lý',
    LyDoKhauTruCoc NVARCHAR(500) NULL,

    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_HopDong_PhongTro
        FOREIGN KEY (MaPhongTro)
        REFERENCES PhongTro(MaPhongTro),

    CONSTRAINT FK_HopDong_KhachThue
        FOREIGN KEY (MaKhachThue)
        REFERENCES KhachThue(MaKhachThue),

    CONSTRAINT CK_HopDong_TienCoc
        CHECK (TienCoc >= 0),

    CONSTRAINT CK_HopDong_Ngay
        CHECK (NgayHetHan > NgayKy),

    CONSTRAINT CK_HopDong_TrangThai
        CHECK (TrangThai IN 
        (
            N'Còn hiệu lực',
            N'Hết hạn',
            N'Đã kết thúc',
            N'Đã hủy'
        )),

    CONSTRAINT CK_HopDong_TrangThaiCoc
        CHECK (TrangThaiCoc IN 
        (
            N'Chưa xử lý',
            N'Đã xử lý',
            N'Đã cấn trừ',
            N'Không hoàn cọc'
        ))
);
INSERT INTO HopDong (MaHopDong, MaPhongTro, MaKhachThue, TienCoc, NgayKy, NgayHetHan, TrangThai, GhiChu) VALUES (N'HD001', N'PT001', N'KT001', 600000, '2026-05-13', '2027-05-13', N'Còn hiệu lực', N'Đại diện ký hợp đồng: Nguyễn Văn A');
INSERT INTO HopDong (MaHopDong, MaPhongTro, MaKhachThue, TienCoc, NgayKy, NgayHetHan, TrangThai, GhiChu) VALUES (N'HD002', N'PT002', N'KT002', 800000, '2026-05-13', '2027-05-13', N'Còn hiệu lực', N'Đại diện ký hợp đồng: Trần Thị B');

SELECT *FROM KhachThue;
IF COL_LENGTH('HopDong', 'TienBoiThuongThem') IS NULL
BEGIN
    ALTER TABLE HopDong
    ADD TienBoiThuongThem DECIMAL(18, 0) NOT NULL DEFAULT 0;
END
GO

USE QuanLyNhaTro;
GO

 CREATE TABLE HoaDon
    (
        MaHoaDon NVARCHAR(20) NOT NULL PRIMARY KEY,
        MaPhongTro NVARCHAR(20) NOT NULL,
        ThangNam DATE NOT NULL,
        NgayLap DATE NOT NULL,

        TienPhong DECIMAL(18, 0) NOT NULL DEFAULT 0,
        TienDien DECIMAL(18, 0) NOT NULL DEFAULT 0,
        TienNuoc DECIMAL(18, 0) NOT NULL DEFAULT 0,
        TienVeSinh DECIMAL(18, 0) NOT NULL DEFAULT 0,
        TienInternet DECIMAL(18, 0) NOT NULL DEFAULT 0,
        TienDichVuKhac DECIMAL(18, 0) NOT NULL DEFAULT 0,

        TienHoanCoc DECIMAL(18, 0) NOT NULL DEFAULT 0,
        TienBoiThuongThem DECIMAL(18, 0) NOT NULL DEFAULT 0,

        TongTien DECIMAL(18, 0) NOT NULL DEFAULT 0,
        TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Chưa thanh toán',
        GhiChu NVARCHAR(MAX) NULL,
        NgayTao DATETIME NOT NULL DEFAULT GETDATE(),

        CONSTRAINT FK_HoaDon_PhongTro
            FOREIGN KEY (MaPhongTro) REFERENCES PhongTro(MaPhongTro),

        CONSTRAINT UQ_HoaDon_Phong_Thang
            UNIQUE (MaPhongTro, ThangNam),

        CONSTRAINT CK_HoaDon_TrangThai
            CHECK (TrangThai IN (N'Chưa thanh toán', N'Đã thanh toán', N'Đã hủy')),

        CONSTRAINT CK_HoaDon_Tien
            CHECK (
                TienPhong >= 0
                AND TienDien >= 0
                AND TienNuoc >= 0
                AND TienVeSinh >= 0
                AND TienInternet >= 0
                AND TienDichVuKhac >= 0
                AND TienHoanCoc >= 0
                AND TienBoiThuongThem >= 0
                AND TongTien >= 0
            )
    );


    IF COL_LENGTH('KhachThue', 'GhiChu') IS NULL
BEGIN
    ALTER TABLE KhachThue
    ADD GhiChu NVARCHAR(500) NULL;
END

ALTER TABLE KhachThue
ADD TrangThaiKhachThue NVARCHAR(50) NOT NULL
CONSTRAINT DF_KhachThue_TrangThaiKhachThue DEFAULT N'Đang ở';

ALTER TABLE KhachThue
ADD NgayRoiPhong DATE NULL;

ALTER TABLE KhachThue
ALTER COLUMN MaPhongTro NVARCHAR(20) NULL;

UPDATE KhachThue
SET TrangThaiKhachThue = N'Đang ở'
WHERE TrangThaiKhachThue IS NULL;

select * from KhachThue









USE QuanLyNhaTro;
GO

/* =========================================================
   0. CHUẨN HÓA CẤU TRÚC THEO CODE HIỆN TẠI
   ========================================================= */

-- Nếu còn cột ToaNha cũ thì xóa
IF OBJECT_ID(N'UQ_PhongTro_ViTriPhong', N'UQ') IS NOT NULL
BEGIN
    ALTER TABLE PhongTro DROP CONSTRAINT UQ_PhongTro_ViTriPhong;
END
GO

IF COL_LENGTH('PhongTro', 'ToaNha') IS NOT NULL
BEGIN
    ALTER TABLE PhongTro DROP COLUMN ToaNha;
END
GO

IF OBJECT_ID(N'UQ_PhongTro_ViTriPhong', N'UQ') IS NULL
BEGIN
    ALTER TABLE PhongTro
    ADD CONSTRAINT UQ_PhongTro_ViTriPhong UNIQUE (Tang, SoPhong);
END
GO

-- Bổ sung GhiChu cho KhachThue nếu chưa có
IF COL_LENGTH('KhachThue', 'GhiChu') IS NULL
BEGIN
    ALTER TABLE KhachThue
    ADD GhiChu NVARCHAR(500) NULL;
END
GO

-- Bổ sung trạng thái khách thuê nếu chưa có
IF COL_LENGTH('KhachThue', 'TrangThaiKhachThue') IS NULL
BEGIN
    ALTER TABLE KhachThue
    ADD TrangThaiKhachThue NVARCHAR(50) NOT NULL
    CONSTRAINT DF_KhachThue_TrangThaiKhachThue DEFAULT N'Đang ở';
END
GO

-- Bổ sung ngày rời phòng nếu chưa có
IF COL_LENGTH('KhachThue', 'NgayRoiPhong') IS NULL
BEGIN
    ALTER TABLE KhachThue
    ADD NgayRoiPhong DATE NULL;
END
GO

-- Cho phép khách đã rời phòng có MaPhongTro = NULL
ALTER TABLE KhachThue
ALTER COLUMN MaPhongTro NVARCHAR(20) NULL;
GO

-- Bổ sung tiền bồi thường thêm trong HopDong nếu chưa có
IF COL_LENGTH('HopDong', 'TienBoiThuongThem') IS NULL
BEGIN
    ALTER TABLE HopDong
    ADD TienBoiThuongThem DECIMAL(18, 0) NOT NULL
    CONSTRAINT DF_HopDong_TienBoiThuongThem DEFAULT 0;
END
GO


/* =========================================================
   1. XÓA DỮ LIỆU CŨ, GIỮ NGUYÊN TÀI KHOẢN
   ========================================================= */

DELETE FROM HoaDon;
DELETE FROM DienNuoc;
DELETE FROM HopDong;
DELETE FROM KhachThue;
DELETE FROM PhongTro;
GO


/* =========================================================
   2. THÊM 20 PHÒNG TRỌ
   ========================================================= */

DECLARE @MoTaPhong NVARCHAR(500);

SET @MoTaPhong = N'Phòng có giường (1), tủ lạnh (1), điều hòa (1), máy giặt (1), chổi (1), cây lau sàn (1), tủ quần áo (1), vòi hoa sen (1), ổ điện (5), bóng đèn (3).';

INSERT INTO PhongTro
(
    MaPhongTro,
    Tang,
    SoPhong,
    GiaThue,
    TrangThaiPhong,
    SoNguoiToiDa,
    MoTa
)
VALUES
(N'PT001', 1, 101, 3500000, N'Đang cho thuê', 4, @MoTaPhong),
(N'PT002', 1, 102, 3600000, N'Đang cho thuê', 3, @MoTaPhong),
(N'PT003', 1, 103, 3800000, N'Đang cho thuê', 4, @MoTaPhong),
(N'PT004', 1, 104, 3900000, N'Đang cho thuê', 3, @MoTaPhong),
(N'PT005', 1, 105, 4000000, N'Đang cho thuê', 4, @MoTaPhong),

(N'PT006', 2, 201, 4100000, N'Đang cho thuê', 4, @MoTaPhong),
(N'PT007', 2, 202, 4200000, N'Đang cho thuê', 4, @MoTaPhong),
(N'PT008', 2, 203, 4300000, N'Đang cho thuê', 4, @MoTaPhong),

(N'PT009', 2, 204, 4400000, N'Trống', 4, @MoTaPhong),
(N'PT010', 2, 205, 4500000, N'Trống', 4, @MoTaPhong),
(N'PT011', 3, 301, 4600000, N'Trống', 4, @MoTaPhong),
(N'PT012', 3, 302, 4700000, N'Trống', 4, @MoTaPhong),

(N'PT013', 3, 303, 3800000, N'Đang sửa chữa', 3, @MoTaPhong),
(N'PT014', 3, 304, 3900000, N'Đang sửa chữa', 3, @MoTaPhong),
(N'PT015', 3, 305, 4000000, N'Đang sửa chữa', 4, @MoTaPhong),
(N'PT016', 4, 401, 4100000, N'Đang sửa chữa', 4, @MoTaPhong),

(N'PT017', 4, 402, 4200000, N'Ngừng sử dụng', 4, @MoTaPhong),
(N'PT018', 4, 403, 4300000, N'Ngừng sử dụng', 4, @MoTaPhong),
(N'PT019', 4, 404, 4400000, N'Ngừng sử dụng', 4, @MoTaPhong),
(N'PT020', 4, 405, 4500000, N'Ngừng sử dụng', 4, @MoTaPhong);
GO


/* =========================================================
   3. THÊM 20 KHÁCH THUÊ
   ========================================================= */

INSERT INTO KhachThue
(
    MaKhachThue,
    MaPhongTro,
    HoTen,
    SoDienThoai,
    CMNDCCCD,
    NgaySinh,
    GioiTinh,
    QueQuan,
    GhiChu,
    TrangThaiKhachThue,
    NgayRoiPhong
)
VALUES
(N'KT001', N'PT001', N'Nguyễn Văn An', N'0901000001', N'001200000001', '2000-01-12', N'Nam', N'Hà Nội', N'Khách đang ở phòng PT001.', N'Đang ở', NULL),
(N'KT002', N'PT001', N'Trần Thị Bình', N'0901000002', N'001200000002', '2001-02-18', N'Nữ', N'Hải Phòng', N'Khách đang ở phòng PT001.', N'Đang ở', NULL),
(N'KT003', N'PT002', N'Lê Minh Châu', N'0901000003', N'001200000003', '1999-03-22', N'Nam', N'Nam Định', N'Khách đang ở phòng PT002.', N'Đang ở', NULL),
(N'KT004', N'PT003', N'Phạm Thu Dung', N'0901000004', N'001200000004', '2002-04-10', N'Nữ', N'Thái Bình', N'Khách đang ở phòng PT003.', N'Đang ở', NULL),
(N'KT005', N'PT004', N'Hoàng Văn Huy', N'0901000005', N'001200000005', '2000-05-25', N'Nam', N'Bắc Ninh', N'Khách đang ở phòng PT004.', N'Đang ở', NULL),
(N'KT006', N'PT005', N'Đỗ Ngọc Lan', N'0901000006', N'001200000006', '2001-06-30', N'Nữ', N'Hưng Yên', N'Khách đang ở phòng PT005.', N'Đang ở', NULL),
(N'KT007', N'PT006', N'Bùi Anh Khoa', N'0901000007', N'001200000007', '1998-07-15', N'Nam', N'Ninh Bình', N'Khách đang ở phòng PT006.', N'Đang ở', NULL),
(N'KT008', N'PT007', N'Vũ Thị Mai', N'0901000008', N'001200000008', '2003-08-19', N'Nữ', N'Thanh Hóa', N'Khách đang ở phòng PT007.', N'Đang ở', NULL),
(N'KT009', N'PT008', N'Ngô Quốc Nam', N'0901000009', N'001200000009', '1997-09-09', N'Nam', N'Nghệ An', N'Khách đang ở phòng PT008.', N'Đang ở', NULL),

(N'KT010', NULL, N'Đặng Thị Oanh', N'0901000010', N'001200000010', '1999-10-01', N'Nữ', N'Hà Nam', N'Đã rời phòng khi kết thúc hợp đồng HD010.', N'Đã rời', '2026-01-31'),
(N'KT011', NULL, N'Mai Văn Phúc', N'0901000011', N'001200000011', '2000-11-05', N'Nam', N'Hà Tĩnh', N'Đã rời phòng khi kết thúc hợp đồng HD011.', N'Đã rời', '2026-02-28'),
(N'KT012', NULL, N'Nguyễn Thị Quỳnh', N'0901000012', N'001200000012', '2001-12-20', N'Nữ', N'Quảng Bình', N'Đã rời phòng khi kết thúc hợp đồng HD012.', N'Đã rời', '2026-03-31'),
(N'KT013', NULL, N'Trịnh Văn Sơn', N'0901000013', N'001200000013', '1998-01-17', N'Nam', N'Quảng Trị', N'Đã rời phòng khi kết thúc hợp đồng HD013.', N'Đã rời', '2026-04-15'),
(N'KT014', NULL, N'Phan Thị Thảo', N'0901000014', N'001200000014', '1999-02-26', N'Nữ', N'Huế', N'Đã rời phòng khi kết thúc hợp đồng HD014.', N'Đã rời', '2026-04-20'),
(N'KT015', NULL, N'Đinh Minh Tuấn', N'0901000015', N'001200000015', '2000-03-08', N'Nam', N'Đà Nẵng', N'Đã rời phòng khi kết thúc hợp đồng HD015.', N'Đã rời', '2026-04-25'),
(N'KT016', NULL, N'Lý Thanh Vân', N'0901000016', N'001200000016', '2002-04-11', N'Nữ', N'Quảng Nam', N'Đã rời phòng do hợp đồng bị hủy HD016.', N'Đã rời', '2026-02-05'),
(N'KT017', NULL, N'Cao Văn Xuân', N'0901000017', N'001200000017', '1997-05-13', N'Nam', N'Quảng Ngãi', N'Đã rời phòng do hợp đồng bị hủy HD017.', N'Đã rời', '2026-02-15'),
(N'KT018', NULL, N'Đào Thị Yến', N'0901000018', N'001200000018', '2001-06-21', N'Nữ', N'Bình Định', N'Đã rời phòng do hợp đồng bị hủy HD018.', N'Đã rời', '2026-03-10'),
(N'KT019', NULL, N'La Minh Khánh', N'0901000019', N'001200000019', '1998-07-29', N'Nam', N'Phú Yên', N'Đã rời phòng do hợp đồng bị hủy HD019.', N'Đã rời', '2026-03-22'),
(N'KT020', NULL, N'Hồ Gia Hân', N'0901000020', N'001200000020', '2003-08-14', N'Nữ', N'Khánh Hòa', N'Đã rời phòng do hợp đồng bị hủy HD020.', N'Đã rời', '2026-04-02');
GO


/* =========================================================
   4. THÊM 20 HỢP ĐỒNG
   ========================================================= */

INSERT INTO HopDong
(
    MaHopDong,
    MaPhongTro,
    MaKhachThue,
    TienCoc,
    NgayKy,
    NgayHetHan,
    TrangThai,
    GhiChu,
    NgayKetThucThucTe,
    TienKhauTruCoc,
    TienCocCanTru,
    TienBoiThuongThem,
    TrangThaiCoc,
    LyDoKhauTruCoc
)
VALUES
(N'HD001', N'PT001', N'KT001', 1000000, '2026-01-01', '2027-01-01', N'Còn hiệu lực', N'Đại diện ký hợp đồng: Nguyễn Văn An', NULL, 0, 0, 0, N'Chưa xử lý', NULL),
(N'HD002', N'PT002', N'KT003', 1000000, '2026-01-15', '2027-01-15', N'Còn hiệu lực', N'Đại diện ký hợp đồng: Lê Minh Châu', NULL, 0, 0, 0, N'Chưa xử lý', NULL),
(N'HD003', N'PT003', N'KT004', 1200000, '2026-02-01', '2027-02-01', N'Còn hiệu lực', N'Đại diện ký hợp đồng: Phạm Thu Dung', NULL, 0, 0, 0, N'Chưa xử lý', NULL),
(N'HD004', N'PT004', N'KT005', 1200000, '2026-02-10', '2027-02-10', N'Còn hiệu lực', N'Đại diện ký hợp đồng: Hoàng Văn Huy', NULL, 0, 0, 0, N'Chưa xử lý', NULL),
(N'HD005', N'PT005', N'KT006', 1500000, '2026-03-01', '2027-03-01', N'Còn hiệu lực', N'Đại diện ký hợp đồng: Đỗ Ngọc Lan', NULL, 0, 0, 0, N'Chưa xử lý', NULL),
(N'HD006', N'PT008', N'KT009', 1500000, '2026-04-01', '2027-04-01', N'Còn hiệu lực', N'Đại diện ký hợp đồng: Ngô Quốc Nam', NULL, 0, 0, 0, N'Chưa xử lý', NULL),

(N'HD007', N'PT006', N'KT007', 1000000, '2026-01-01', '2026-02-28', N'Hết hạn', N'Hợp đồng hết hạn, khách chưa lập hợp đồng mới.', NULL, 0, 0, 0, N'Chưa xử lý', NULL),
(N'HD008', N'PT007', N'KT008', 1000000, '2026-02-01', '2026-03-31', N'Hết hạn', N'Hợp đồng hết hạn, khách chưa lập hợp đồng mới.', NULL, 0, 0, 0, N'Chưa xử lý', NULL),
(N'HD009', N'PT009', N'KT010', 800000, '2026-01-01', '2026-04-30', N'Hết hạn', N'Hợp đồng cũ đã hết hạn.', NULL, 0, 0, 0, N'Chưa xử lý', NULL),

(N'HD010', N'PT010', N'KT010', 1000000, '2026-01-01', '2026-12-31', N'Đã kết thúc', N'Kết thúc hợp đồng tháng 01/2026.', '2026-01-31', 300000, 700000, 0, N'Đã cấn trừ', N'Trừ tiền vệ sinh và sửa khóa.'),
(N'HD011', N'PT011', N'KT011', 1000000, '2026-01-10', '2026-12-31', N'Đã kết thúc', N'Kết thúc hợp đồng tháng 02/2026.', '2026-02-28', 1000000, 0, 0, N'Không hoàn cọc', N'Trừ toàn bộ tiền cọc do hư hỏng tài sản.'),
(N'HD012', N'PT012', N'KT012', 1200000, '2026-02-01', '2027-02-01', N'Đã kết thúc', N'Kết thúc hợp đồng tháng 03/2026.', '2026-03-31', 500000, 700000, 0, N'Đã cấn trừ', N'Trừ chi phí dọn phòng.'),
(N'HD013', N'PT013', N'KT013', 1200000, '2026-02-15', '2027-02-15', N'Đã kết thúc', N'Kết thúc hợp đồng tháng 04/2026.', '2026-04-15', 1200000, 0, 300000, N'Không hoàn cọc', N'Chi phí sửa chữa vượt tiền cọc.'),
(N'HD014', N'PT014', N'KT014', 1500000, '2026-03-01', '2027-03-01', N'Đã kết thúc', N'Kết thúc hợp đồng tháng 04/2026.', '2026-04-20', 500000, 1000000, 0, N'Đã cấn trừ', N'Trừ tiền điện nước còn thiếu.'),
(N'HD015', N'PT015', N'KT015', 1500000, '2026-03-15', '2027-03-15', N'Đã kết thúc', N'Kết thúc hợp đồng tháng 04/2026.', '2026-04-25', 1500000, 0, 500000, N'Không hoàn cọc', N'Hư hỏng tài sản vượt tiền cọc.'),

(N'HD016', N'PT016', N'KT016', 800000, '2026-01-05', '2027-01-05', N'Đã hủy', N'Hủy hợp đồng do khách không nhận phòng.', NULL, 0, 0, 0, N'Chưa xử lý', NULL),
(N'HD017', N'PT017', N'KT017', 800000, '2026-02-05', '2027-02-05', N'Đã hủy', N'Hủy hợp đồng do đổi kế hoạch thuê.', NULL, 0, 0, 0, N'Chưa xử lý', NULL),
(N'HD018', N'PT018', N'KT018', 1000000, '2026-03-01', '2027-03-01', N'Đã hủy', N'Hủy hợp đồng trước ngày vào ở.', NULL, 0, 0, 0, N'Chưa xử lý', NULL),
(N'HD019', N'PT019', N'KT019', 1000000, '2026-03-20', '2027-03-20', N'Đã hủy', N'Hủy hợp đồng do phòng ngừng sử dụng.', NULL, 0, 0, 0, N'Chưa xử lý', NULL),
(N'HD020', N'PT020', N'KT020', 1200000, '2026-04-01', '2027-04-01', N'Đã hủy', N'Hủy hợp đồng do khách đổi phòng khác.', NULL, 0, 0, 0, N'Chưa xử lý', NULL);
GO


/* =========================================================
   5. THÊM 20 BẢN GHI ĐIỆN NƯỚC
   ========================================================= */

INSERT INTO DienNuoc
(
    MaDienNuoc,
    MaPhongTro,
    ThangNam,
    SoDienCu,
    SoDienMoi,
    TieuThuDien,
    TienDien,
    SoNuocCu,
    SoNuocMoi,
    TieuThuNuoc,
    TienNuoc,
    DonGiaDien,
    DonGiaNuoc
)
VALUES
(N'DN001', N'PT001', '2026-01-01', 100, 160, 60, 210000, 30, 40, 10, 80000, 3500, 8000),
(N'DN002', N'PT002', '2026-01-01', 120, 185, 65, 227500, 32, 43, 11, 88000, 3500, 8000),
(N'DN003', N'PT003', '2026-01-01', 140, 210, 70, 245000, 35, 47, 12, 96000, 3500, 8000),
(N'DN004', N'PT004', '2026-01-01', 160, 235, 75, 262500, 38, 51, 13, 104000, 3500, 8000),
(N'DN005', N'PT005', '2026-01-01', 180, 260, 80, 280000, 40, 54, 14, 112000, 3500, 8000),

(N'DN006', N'PT001', '2026-02-01', 160, 225, 65, 227500, 40, 51, 11, 88000, 3500, 8000),
(N'DN007', N'PT002', '2026-02-01', 185, 255, 70, 245000, 43, 55, 12, 96000, 3500, 8000),
(N'DN008', N'PT003', '2026-02-01', 210, 285, 75, 262500, 47, 60, 13, 104000, 3500, 8000),
(N'DN009', N'PT004', '2026-02-01', 235, 315, 80, 280000, 51, 65, 14, 112000, 3500, 8000),
(N'DN010', N'PT005', '2026-02-01', 260, 345, 85, 297500, 54, 69, 15, 120000, 3500, 8000),

(N'DN011', N'PT001', '2026-03-01', 225, 295, 70, 245000, 51, 63, 12, 96000, 3500, 8000),
(N'DN012', N'PT002', '2026-03-01', 255, 330, 75, 262500, 55, 68, 13, 104000, 3500, 8000),
(N'DN013', N'PT003', '2026-03-01', 285, 365, 80, 280000, 60, 74, 14, 112000, 3500, 8000),
(N'DN014', N'PT004', '2026-03-01', 315, 400, 85, 297500, 65, 80, 15, 120000, 3500, 8000),
(N'DN015', N'PT005', '2026-03-01', 345, 435, 90, 315000, 69, 85, 16, 128000, 3500, 8000),

(N'DN016', N'PT001', '2026-04-01', 295, 370, 75, 262500, 63, 76, 13, 104000, 3500, 8000),
(N'DN017', N'PT002', '2026-04-01', 330, 410, 80, 280000, 68, 82, 14, 112000, 3500, 8000),
(N'DN018', N'PT003', '2026-04-01', 365, 450, 85, 297500, 74, 89, 15, 120000, 3500, 8000),
(N'DN019', N'PT004', '2026-04-01', 400, 490, 90, 315000, 80, 96, 16, 128000, 3500, 8000),
(N'DN020', N'PT005', '2026-04-01', 435, 530, 95, 332500, 85, 102, 17, 136000, 3500, 8000);
GO


/* =========================================================
   6. THÊM 20 HÓA ĐƠN
   ========================================================= */

INSERT INTO HoaDon
(
    MaHoaDon,
    MaPhongTro,
    ThangNam,
    NgayLap,
    TienPhong,
    TienDien,
    TienNuoc,
    TienVeSinh,
    TienInternet,
    TienDichVuKhac,
    TienHoanCoc,
    TienBoiThuongThem,
    TongTien,
    TrangThai,
    GhiChu
)
VALUES
(N'HDO001', N'PT001', '2026-01-01', '2026-01-31', 3500000, 210000, 80000, 50000, 100000, 0, 0, 0, 3940000, N'Đã thanh toán', N'Hóa đơn tháng 01/2026.'),
(N'HDO002', N'PT002', '2026-01-01', '2026-01-31', 3600000, 227500, 88000, 50000, 100000, 0, 0, 0, 4065500, N'Đã thanh toán', N'Hóa đơn tháng 01/2026.'),
(N'HDO003', N'PT003', '2026-01-01', '2026-01-31', 3800000, 245000, 96000, 50000, 100000, 0, 0, 0, 4291000, N'Đã thanh toán', N'Hóa đơn tháng 01/2026.'),
(N'HDO004', N'PT004', '2026-01-01', '2026-01-31', 3900000, 262500, 104000, 50000, 100000, 0, 0, 0, 4416500, N'Đã thanh toán', N'Hóa đơn tháng 01/2026.'),
(N'HDO005', N'PT005', '2026-01-01', '2026-01-31', 4000000, 280000, 112000, 50000, 100000, 0, 0, 0, 4542000, N'Đã thanh toán', N'Hóa đơn tháng 01/2026.'),

(N'HDO006', N'PT001', '2026-02-01', '2026-02-28', 3500000, 227500, 88000, 50000, 100000, 30000, 0, 0, 3995500, N'Đã thanh toán', N'Hóa đơn tháng 02/2026.'),
(N'HDO007', N'PT002', '2026-02-01', '2026-02-28', 3600000, 245000, 96000, 50000, 100000, 30000, 0, 0, 4121000, N'Chưa thanh toán', N'Hóa đơn tháng 02/2026.'),
(N'HDO008', N'PT003', '2026-02-01', '2026-02-28', 3800000, 262500, 104000, 50000, 100000, 30000, 0, 0, 4346500, N'Chưa thanh toán', N'Hóa đơn tháng 02/2026.'),
(N'HDO009', N'PT004', '2026-02-01', '2026-02-28', 3900000, 280000, 112000, 50000, 100000, 30000, 0, 0, 4472000, N'Đã hủy', N'Hóa đơn hủy do lập sai tháng.'),
(N'HDO010', N'PT005', '2026-02-01', '2026-02-28', 4000000, 297500, 120000, 50000, 100000, 30000, 0, 0, 4597500, N'Đã thanh toán', N'Hóa đơn tháng 02/2026.'),

(N'HDO011', N'PT001', '2026-03-01', '2026-03-31', 3500000, 245000, 96000, 50000, 100000, 0, 0, 0, 3991000, N'Chưa thanh toán', N'Hóa đơn tháng 03/2026.'),
(N'HDO012', N'PT002', '2026-03-01', '2026-03-31', 3600000, 262500, 104000, 50000, 100000, 0, 0, 0, 4116500, N'Đã thanh toán', N'Hóa đơn tháng 03/2026.'),
(N'HDO013', N'PT003', '2026-03-01', '2026-03-31', 3800000, 280000, 112000, 50000, 100000, 0, 0, 0, 4342000, N'Đã hủy', N'Hóa đơn hủy do khách đổi kỳ thanh toán.'),
(N'HDO014', N'PT004', '2026-03-01', '2026-03-31', 3900000, 297500, 120000, 50000, 100000, 0, 0, 0, 4467500, N'Chưa thanh toán', N'Hóa đơn tháng 03/2026.'),
(N'HDO015', N'PT005', '2026-03-01', '2026-03-31', 4000000, 315000, 128000, 50000, 100000, 0, 0, 0, 4593000, N'Đã thanh toán', N'Hóa đơn tháng 03/2026.'),

(N'HDO016', N'PT001', '2026-04-01', '2026-04-30', 3500000, 262500, 104000, 50000, 100000, 20000, 0, 0, 4036500, N'Chưa thanh toán', N'Hóa đơn tháng 04/2026.'),
(N'HDO017', N'PT002', '2026-04-01', '2026-04-30', 3600000, 280000, 112000, 50000, 100000, 20000, 0, 0, 4162000, N'Chưa thanh toán', N'Hóa đơn tháng 04/2026.'),
(N'HDO018', N'PT003', '2026-04-01', '2026-04-30', 3800000, 297500, 120000, 50000, 100000, 20000, 0, 0, 4387500, N'Đã thanh toán', N'Hóa đơn tháng 04/2026.'),
(N'HDO019', N'PT004', '2026-04-01', '2026-04-30', 3900000, 315000, 128000, 50000, 100000, 20000, 0, 0, 4513000, N'Đã hủy', N'Hóa đơn hủy do lập trùng dữ liệu.'),
(N'HDO020', N'PT005', '2026-04-01', '2026-04-30', 4000000, 332500, 136000, 50000, 100000, 20000, 0, 0, 4638500, N'Chưa thanh toán', N'Hóa đơn tháng 04/2026.');
GO


/* =========================================================
   7. KIỂM TRA NHANH
   ========================================================= */

SELECT N'PhongTro' AS TenBang, COUNT(*) AS SoBanGhi FROM PhongTro
UNION ALL
SELECT N'KhachThue', COUNT(*) FROM KhachThue
UNION ALL
SELECT N'HopDong', COUNT(*) FROM HopDong
UNION ALL
SELECT N'DienNuoc', COUNT(*) FROM DienNuoc
UNION ALL
SELECT N'HoaDon', COUNT(*) FROM HoaDon
UNION ALL
SELECT N'TaiKhoan', COUNT(*) FROM TaiKhoan;
GO

SELECT * FROM PhongTro ORDER BY MaPhongTro;
SELECT * FROM KhachThue ORDER BY MaKhachThue;
SELECT * FROM HopDong ORDER BY MaHopDong;
SELECT * FROM DienNuoc ORDER BY MaDienNuoc;
SELECT * FROM HoaDon ORDER BY MaHoaDon;
GO