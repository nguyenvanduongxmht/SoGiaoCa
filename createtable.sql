-- Kiem tra va xoa cac bang neu chung ton tai (de tranh loi khi chay lai script)
-- Thu tu xoa phai dao nguoc voi thu tu tao de tranh vi pham rang buoc khoa ngoai
IF OBJECT_ID('dbo.ChucDanh_PhanQuyen', 'U') IS NOT NULL DROP TABLE dbo.ChucDanh_PhanQuyen;
IF OBJECT_ID('dbo.PhanQuyen', 'U') IS NOT NULL DROP TABLE dbo.PhanQuyen;
IF OBJECT_ID('dbo.DinhKemCongViec', 'U') IS NOT NULL DROP TABLE dbo.DinhKemCongViec;
IF OBJECT_ID('dbo.CongViec', 'U') IS NOT NULL DROP TABLE dbo.CongViec;
IF OBJECT_ID('dbo.LoaiCongViec', 'U') IS NOT NULL DROP TABLE dbo.LoaiCongViec;
IF OBJECT_ID('dbo.DinhKemSoGiaoCa', 'U') IS NOT NULL DROP TABLE dbo.DinhKemSoGiaoCa;
IF OBJECT_ID('dbo.SoGiaoCa', 'U') IS NOT NULL DROP TABLE dbo.SoGiaoCa;
IF OBJECT_ID('dbo.PhanCongCa', 'U') IS NOT NULL DROP TABLE dbo.PhanCongCa;
IF OBJECT_ID('dbo.ChamCong', 'U') IS NOT NULL DROP TABLE dbo.ChamCong;
IF OBJECT_ID('dbo.CaLamViec', 'U') IS NOT NULL DROP TABLE dbo.CaLamViec;
IF OBJECT_ID('dbo.LoaiCaLamViec', 'U') IS NOT NULL DROP TABLE dbo.LoaiCaLamViec;
IF OBJECT_ID('dbo.NguoiDung_ToChuc_ChucDanh', 'U') IS NOT NULL DROP TABLE dbo.NguoiDung_ToChuc_ChucDanh;
IF OBJECT_ID('dbo.ChucDanh', 'U') IS NOT NULL DROP TABLE dbo.ChucDanh;
IF OBJECT_ID('dbo.ToChuc', 'U') IS NOT NULL DROP TABLE dbo.ToChuc;
IF OBJECT_ID('dbo.NguoiDung', 'U') IS NOT NULL DROP TABLE dbo.NguoiDung;
GO

-- 1. Table NguoiDung
CREATE TABLE NguoiDung (
  id INT IDENTITY(1,1) PRIMARY KEY,
  ten_dang_nhap VARCHAR(50) UNIQUE NOT NULL,
  mat_khau_hash VARCHAR(255) NOT NULL,
  ho_ten NVARCHAR(100) NOT NULL,
  ma_nhan_vien VARCHAR(20) UNIQUE NOT NULL,
  email VARCHAR(100),
  dien_thoai VARCHAR(20),
  hoat_dong BIT DEFAULT 1,
  thoi_gian_tao DATETIME DEFAULT GETDATE(),
  thoi_gian_cap_nhat DATETIME DEFAULT GETDATE()
);

-- 2. Table ToChuc
CREATE TABLE ToChuc (
  id INT IDENTITY(1,1) PRIMARY KEY,
  id_to_chuc_cha INT,
  ten_to_chuc NVARCHAR(100) UNIQUE NOT NULL,
  mo_ta NVARCHAR(MAX),
  co_nghiep_vu_giao_ca BIT DEFAULT 0,
  thoi_gian_tao DATETIME DEFAULT GETDATE(),
  thoi_gian_cap_nhat DATETIME DEFAULT GETDATE(),
  FOREIGN KEY (id_to_chuc_cha) REFERENCES ToChuc(id)
);

-- 3. Table ChucDanh
CREATE TABLE ChucDanh (
  id INT IDENTITY(1,1) PRIMARY KEY,
  ten_chuc_danh NVARCHAR(50) UNIQUE NOT NULL,
  mo_ta NVARCHAR(MAX),
  thoi_gian_tao DATETIME DEFAULT GETDATE(),
  thoi_gian_cap_nhat DATETIME DEFAULT GETDATE()
);

-- 4. Table NguoiDung_ToChuc_ChucDanh
CREATE TABLE NguoiDung_ToChuc_ChucDanh (
  id_nguoi_dung INT NOT NULL,
  id_to_chuc INT NOT NULL,
  id_chuc_danh INT NOT NULL,
  la_chuc_danh_chinh BIT DEFAULT 0,
  hieu_luc_tu DATE DEFAULT GETDATE(),
  hieu_luc_den DATE,
  thoi_gian_tao DATETIME DEFAULT GETDATE(),
  PRIMARY KEY (id_nguoi_dung, id_to_chuc, id_chuc_danh),
  FOREIGN KEY (id_nguoi_dung) REFERENCES NguoiDung(id),
  FOREIGN KEY (id_to_chuc) REFERENCES ToChuc(id),
  FOREIGN KEY (id_chuc_danh) REFERENCES ChucDanh(id)
);

-- 5. Table LoaiCaLamViec
CREATE TABLE LoaiCaLamViec (
  id INT IDENTITY(1,1) PRIMARY KEY,
  ten_loai_ca NVARCHAR(50) UNIQUE NOT NULL,
  gio_bat_dau TIME NOT NULL,
  gio_ket_thuc TIME NOT NULL,
  thoi_luong_gio DECIMAL(4,2) NOT NULL,
  mo_ta NVARCHAR(MAX),
  thoi_gian_tao DATETIME DEFAULT GETDATE(),
  thoi_gian_cap_nhat DATETIME DEFAULT GETDATE()
);

-- 6. Table CaLamViec
CREATE TABLE CaLamViec (
  id INT IDENTITY(1,1) PRIMARY KEY,
  id_to_chuc INT NOT NULL,
  id_loai_ca_lam_viec INT NOT NULL,
  ngay_lam_viec DATE NOT NULL,
  id_truong_ca_phan_cong INT,
  trang_thai VARCHAR(20) DEFAULT 'Scheduled', -- Scheduled, InProgress, Completed
  thoi_gian_tao DATETIME DEFAULT GETDATE(),
  thoi_gian_cap_nhat DATETIME DEFAULT GETDATE(),
  FOREIGN KEY (id_to_chuc) REFERENCES ToChuc(id),
  FOREIGN KEY (id_loai_ca_lam_viec) REFERENCES LoaiCaLamViec(id),
  FOREIGN KEY (id_truong_ca_phan_cong) REFERENCES NguoiDung(id)
);

-- 7. Table ChamCong
CREATE TABLE ChamCong (
  id INT IDENTITY(1,1) PRIMARY KEY,
  id_nguoi_dung INT NOT NULL,
  thoi_gian_cham_cong DATETIME NOT NULL,
  loai_cham_cong VARCHAR(20) NOT NULL, -- Check-in, Check-out, Break-in, Break-out
  vi_tri NVARCHAR(255),
  id_ca_lam_viec INT,
  thoi_gian_tao DATETIME DEFAULT GETDATE(),
  FOREIGN KEY (id_nguoi_dung) REFERENCES NguoiDung(id),
  FOREIGN KEY (id_ca_lam_viec) REFERENCES CaLamViec(id)
);

-- 8. Table PhanCongCa
CREATE TABLE PhanCongCa (
  id INT IDENTITY(1,1) PRIMARY KEY,
  id_ca_lam_viec INT NOT NULL,
  id_nguoi_dung INT NOT NULL,
  id_chuc_danh INT NOT NULL, -- Chức danh đảm nhiệm trong ca này
  la_truong_ca BIT DEFAULT 0, -- Là trưởng ca/tổ trưởng trong ca này
  thoi_gian_tao DATETIME DEFAULT GETDATE(),
  FOREIGN KEY (id_ca_lam_viec) REFERENCES CaLamViec(id),
  FOREIGN KEY (id_nguoi_dung) REFERENCES NguoiDung(id),
  FOREIGN KEY (id_chuc_danh) REFERENCES ChucDanh(id)
);

-- 9. Table SoGiaoCa
CREATE TABLE SoGiaoCa (
  id INT IDENTITY(1,1) PRIMARY KEY,
  id_ca_lam_viec INT NOT NULL,
  id_to_chuc INT NOT NULL,
  id_nguoi_giao_ca INT NOT NULL,
  id_chuc_danh_giao_ca INT NOT NULL,
  id_nguoi_nhan_ca INT,
  id_chuc_danh_nhan_ca INT,
  noi_dung_giao_ca NVARCHAR(MAX) NOT NULL,
  van_de_ton_dong NVARCHAR(MAX),
  trang_thai_giao_ca VARCHAR(30) DEFAULT 'Draft', -- Draft, Submitted, Received, Handover_Modified
  thoi_gian_giao_ca DATETIME, -- Thời điểm người giao ca xác nhận
  thoi_gian_nhan_ca DATETIME,  -- Thời điểm người nhận ca xác nhận
  thoi_gian_sua_cuoi_cung DATETIME DEFAULT GETDATE(), -- Thời điểm chỉnh sửa gần nhất của người giao ca
  ghi_chu_cho_nguoi_nhan NVARCHAR(MAX),
  thoi_gian_tao DATETIME DEFAULT GETDATE(),
  thoi_gian_cap_nhat DATETIME DEFAULT GETDATE(),
  FOREIGN KEY (id_ca_lam_viec) REFERENCES CaLamViec(id),
  FOREIGN KEY (id_to_chuc) REFERENCES ToChuc(id),
  FOREIGN KEY (id_nguoi_giao_ca) REFERENCES NguoiDung(id),
  FOREIGN KEY (id_chuc_danh_giao_ca) REFERENCES ChucDanh(id),
  FOREIGN KEY (id_nguoi_nhan_ca) REFERENCES NguoiDung(id),
  FOREIGN KEY (id_chuc_danh_nhan_ca) REFERENCES ChucDanh(id)
);

-- 10. Table DinhKemSoGiaoCa
CREATE TABLE DinhKemSoGiaoCa (
  id INT IDENTITY(1,1) PRIMARY KEY,
  id_so_giao_ca INT NOT NULL,
  duong_dan_tep VARCHAR(255) NOT NULL,
  ten_tep NVARCHAR(100),
  loai_tep VARCHAR(50),
  mo_ta NVARCHAR(MAX),
  id_nguoi_tai_len INT NOT NULL,
  thoi_gian_tai_len DATETIME DEFAULT GETDATE(),
  FOREIGN KEY (id_so_giao_ca) REFERENCES SoGiaoCa(id),
  FOREIGN KEY (id_nguoi_tai_len) REFERENCES NguoiDung(id)
);

-- 11. Table LoaiCongViec
CREATE TABLE LoaiCongViec (
  id INT IDENTITY(1,1) PRIMARY KEY,
  ten_loai_cong_viec NVARCHAR(100) UNIQUE NOT NULL,
  mo_ta NVARCHAR(MAX),
  thoi_gian_tao DATETIME DEFAULT GETDATE()
);

-- 12. Table CongViec
CREATE TABLE CongViec (
  id INT IDENTITY(1,1) PRIMARY KEY,
  id_ca_lam_viec INT NOT NULL,
  id_to_chuc INT NOT NULL,
  id_nguoi_giao_viec INT NOT NULL,
  id_nguoi_duoc_giao INT NOT NULL,
  id_chuc_danh_duoc_giao INT NOT NULL,
  id_loai_cong_viec INT,
  tieu_de NVARCHAR(255) NOT NULL,
  mo_ta NVARCHAR(MAX),
  han_chot_ngay DATE,
  han_chot_gio TIME,
  trang_thai VARCHAR(20) DEFAULT 'Pending', -- Pending, In Progress, Completed, Overdue
  thoi_gian_hoan_thanh_thuc_te DATETIME,
  ghi_chu_nguoi_thuc_hien NVARCHAR(MAX),
  thoi_gian_tao DATETIME DEFAULT GETDATE(),
  thoi_gian_cap_nhat DATETIME DEFAULT GETDATE(),
  FOREIGN KEY (id_ca_lam_viec) REFERENCES CaLamViec(id),
  FOREIGN KEY (id_to_chuc) REFERENCES ToChuc(id),
  FOREIGN KEY (id_nguoi_giao_viec) REFERENCES NguoiDung(id),
  FOREIGN KEY (id_nguoi_duoc_giao) REFERENCES NguoiDung(id),
  FOREIGN KEY (id_chuc_danh_duoc_giao) REFERENCES ChucDanh(id),
  FOREIGN KEY (id_loai_cong_viec) REFERENCES LoaiCongViec(id)
);

-- 13. Table DinhKemCongViec
CREATE TABLE DinhKemCongViec (
  id INT IDENTITY(1,1) PRIMARY KEY,
  id_cong_viec INT NOT NULL,
  duong_dan_tep VARCHAR(255) NOT NULL,
  ten_tep NVARCHAR(100),
  loai_tep VARCHAR(50),
  mo_ta NVARCHAR(MAX),
  id_nguoi_tai_len INT NOT NULL,
  thoi_gian_tai_len DATETIME DEFAULT GETDATE(),
  FOREIGN KEY (id_cong_viec) REFERENCES CongViec(id),
  FOREIGN KEY (id_nguoi_tai_len) REFERENCES NguoiDung(id)
);

-- 14. Table PhanQuyen
CREATE TABLE PhanQuyen (
  id INT IDENTITY(1,1) PRIMARY KEY,
  ten_quyen VARCHAR(50) UNIQUE NOT NULL,
  mo_ta NVARCHAR(MAX),
  thoi_gian_tao DATETIME DEFAULT GETDATE()
);

-- 15. Table ChucDanh_PhanQuyen
CREATE TABLE ChucDanh_PhanQuyen (
  id_chuc_danh INT NOT NULL,
  id_phan_quyen INT NOT NULL,
  thoi_gian_tao DATETIME DEFAULT GETDATE(),
  PRIMARY KEY (id_chuc_danh, id_phan_quyen),
  FOREIGN KEY (id_chuc_danh) REFERENCES ChucDanh(id),
  FOREIGN KEY (id_phan_quyen) REFERENCES PhanQuyen(id)
);
GO

-- Cập nhật thoi_gian_cap_nhat tự động khi có UPDATE
CREATE TRIGGER trg_UpdateNguoiDungUpdatedAt
ON NguoiDung
AFTER UPDATE
AS
BEGIN
    UPDATE NguoiDung
    SET thoi_gian_cap_nhat = GETDATE()
    FROM inserted i
    WHERE NguoiDung.id = i.id;
END;
GO

CREATE TRIGGER trg_UpdateToChucUpdatedAt
ON ToChuc
AFTER UPDATE
AS
BEGIN
    UPDATE ToChuc
    SET thoi_gian_cap_nhat = GETDATE()
    FROM inserted i
    WHERE ToChuc.id = i.id;
END;
GO

CREATE TRIGGER trg_UpdateChucDanhUpdatedAt
ON ChucDanh
AFTER UPDATE
AS
BEGIN
    UPDATE ChucDanh
    SET thoi_gian_cap_nhat = GETDATE()
    FROM inserted i
    WHERE ChucDanh.id = i.id;
END;
GO

CREATE TRIGGER trg_UpdateLoaiCaLamViecUpdatedAt
ON LoaiCaLamViec
AFTER UPDATE
AS
BEGIN
    UPDATE LoaiCaLamViec
    SET thoi_gian_cap_nhat = GETDATE()
    FROM inserted i
    WHERE LoaiCaLamViec.id = i.id;
END;
GO

CREATE TRIGGER trg_UpdateCaLamViecUpdatedAt
ON CaLamViec
AFTER UPDATE
AS
BEGIN
    UPDATE CaLamViec
    SET thoi_gian_cap_nhat = GETDATE()
    FROM inserted i
    WHERE CaLamViec.id = i.id;
END;
GO

CREATE TRIGGER trg_UpdateSoGiaoCaUpdatedAt
ON SoGiaoCa
AFTER UPDATE
AS
BEGIN
    UPDATE SoGiaoCa
    SET thoi_gian_cap_nhat = GETDATE()
    FROM inserted i
    WHERE SoGiaoCa.id = i.id;
END;
GO

CREATE TRIGGER trg_UpdateCongViecUpdatedAt
ON CongViec
AFTER UPDATE
AS
BEGIN
    UPDATE CongViec
    SET thoi_gian_cap_nhat = GETDATE()
    FROM inserted i
    WHERE CongViec.id = i.id;
END;
GO

---------------------------------------------------------------------
-- Dữ liệu Test cho tháng 9/2025
---------------------------------------------------------------------
