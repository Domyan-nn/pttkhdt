/* =====================================================================
   S2_Nhom10 - PHẦN MỀM QUẢN LÝ CỬA HÀNG TRÀ SỮA
   Script tạo cơ sở dữ liệu theo mô hình dữ liệu quan hệ (Chương V, mục 5.4)
   - 21 bảng, 26 khóa ngoại, ràng buộc CHECK/UNIQUE theo Bảng 57–79
   - Dữ liệu mẫu phục vụ chức năng Quản lý nhân viên (UC04–UC07) và đăng nhập (UC01)
   Hệ quản trị: SQL Server 2019+ / LocalDB
   ===================================================================== */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;   -- bắt buộc cho chỉ mục duy nhất có điều kiện (filtered index)
GO
USE master;
GO
IF DB_ID(N'S2_Nhom10_QLCuaHangTraSua') IS NOT NULL
BEGIN
    ALTER DATABASE S2_Nhom10_QLCuaHangTraSua SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE S2_Nhom10_QLCuaHangTraSua;
END
GO
CREATE DATABASE S2_Nhom10_QLCuaHangTraSua;
GO
USE S2_Nhom10_QLCuaHangTraSua;
GO

/* ---------------- Nhóm 1 – Tài khoản và nhân sự ---------------- */
CREATE TABLE NhanVien (
    MaNhanVien  VARCHAR(20)   NOT NULL CONSTRAINT PK_NhanVien PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    ChucVu      NVARCHAR(30)  NOT NULL,
    LienHe      NVARCHAR(100) NULL,
    TrangThai   NVARCHAR(20)  NOT NULL CONSTRAINT DF_NhanVien_TrangThai DEFAULT N'HoatDong'
                CONSTRAINT CK_NhanVien_TrangThai CHECK (TrangThai IN (N'HoatDong', N'NgungHoatDong'))
);

CREATE TABLE TaiKhoan (
    MaTaiKhoan  INT IDENTITY(1,1) CONSTRAINT PK_TaiKhoan PRIMARY KEY,
    MaNhanVien  VARCHAR(20)  NOT NULL CONSTRAINT UQ_TaiKhoan_MaNhanVien UNIQUE
                CONSTRAINT FK_TaiKhoan_NhanVien REFERENCES NhanVien(MaNhanVien),
    TenDangNhap VARCHAR(50)  NOT NULL CONSTRAINT UQ_TaiKhoan_TenDangNhap UNIQUE,
    MatKhauBam  VARCHAR(255) NOT NULL,
    Salt        VARCHAR(64)  NOT NULL,
    VaiTro      NVARCHAR(20) NOT NULL CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro IN (N'Admin', N'NhanVien')),
    TrangThai   NVARCHAR(20) NOT NULL CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT N'HoatDong'
                CONSTRAINT CK_TaiKhoan_TrangThai CHECK (TrangThai IN (N'HoatDong', N'BiKhoa'))
);

CREATE TABLE PhienDangNhap (
    MaPhien        VARCHAR(64)  NOT NULL CONSTRAINT PK_PhienDangNhap PRIMARY KEY,
    MaTaiKhoan     INT          NOT NULL CONSTRAINT FK_PhienDangNhap_TaiKhoan REFERENCES TaiKhoan(MaTaiKhoan),
    ThoiDiemTao    DATETIME     NOT NULL,
    ThoiDiemHetHan DATETIME     NOT NULL,
    TrangThai      NVARCHAR(20) NOT NULL CONSTRAINT CK_PhienDangNhap_TrangThai CHECK (TrangThai IN (N'HieuLuc', N'VoHieu'))
);

CREATE TABLE NhatKyThaoTac (
    MaNhatKy   INT IDENTITY(1,1) CONSTRAINT PK_NhatKyThaoTac PRIMARY KEY,
    MaTaiKhoan INT           NOT NULL CONSTRAINT FK_NhatKyThaoTac_TaiKhoan REFERENCES TaiKhoan(MaTaiKhoan),
    HanhDong   NVARCHAR(100) NOT NULL,
    DoiTuong   NVARCHAR(100) NOT NULL,
    NoiDung    NVARCHAR(500) NULL,
    ThoiDiem   DATETIME      NOT NULL
);

CREATE TABLE DonGiaLuong (
    MaDonGia     INT IDENTITY(1,1) CONSTRAINT PK_DonGiaLuong PRIMARY KEY,
    MaNhanVien   VARCHAR(20)   NOT NULL CONSTRAINT FK_DonGiaLuong_NhanVien REFERENCES NhanVien(MaNhanVien),
    ThangHieuLuc DATE          NOT NULL CONSTRAINT CK_DonGiaLuong_DauThang CHECK (DAY(ThangHieuLuc) = 1),
    DonGiaGio    DECIMAL(18,2) NOT NULL CONSTRAINT CK_DonGiaLuong_DonGia CHECK (DonGiaGio >= 0),
    CONSTRAINT UQ_DonGiaLuong_Thang UNIQUE (MaNhanVien, ThangHieuLuc)
);

/* ---------------- Nhóm 2 – Ca làm, chấm công, lương và công việc ---------------- */
CREATE TABLE CaLam (
    MaCa       INT IDENTITY(1,1) CONSTRAINT PK_CaLam PRIMARY KEY,
    MaNhanVien VARCHAR(20)   NOT NULL CONSTRAINT FK_CaLam_NhanVien REFERENCES NhanVien(MaNhanVien),
    NgayLam    DATE          NOT NULL,
    GioBatDau  TIME          NOT NULL,
    GioKetThuc TIME          NOT NULL,
    TrangThai  NVARCHAR(20)  NOT NULL CONSTRAINT CK_CaLam_TrangThai CHECK (TrangThai IN (N'DaPhan', N'DaHuy', N'VangMat')),
    LyDoVang   NVARCHAR(200) NULL,
    CONSTRAINT CK_CaLam_Gio CHECK (GioKetThuc > GioBatDau),
    CONSTRAINT CK_CaLam_LyDoVang CHECK (TrangThai <> N'VangMat' OR LyDoVang IS NOT NULL)
);
CREATE UNIQUE INDEX UX_CaLam_MotCaMotNgay ON CaLam(MaNhanVien, NgayLam) WHERE TrangThai <> N'DaHuy';

CREATE TABLE ChamCong (
    MaChamCong    INT IDENTITY(1,1) CONSTRAINT PK_ChamCong PRIMARY KEY,
    MaCa          INT           NOT NULL CONSTRAINT UQ_ChamCong_MaCa UNIQUE
                  CONSTRAINT FK_ChamCong_CaLam REFERENCES CaLam(MaCa),
    GioVao        DATETIME      NULL,
    GioRa         DATETIME      NULL,
    NgoaiCa       BIT           NOT NULL CONSTRAINT DF_ChamCong_NgoaiCa DEFAULT 0,
    TrangThai     NVARCHAR(20)  NOT NULL CONSTRAINT CK_ChamCong_TrangThai CHECK (TrangThai IN (N'DangGhi', N'ChoDuyet', N'DaDuyet')),
    LyDoDieuChinh NVARCHAR(200) NULL,
    MaNguoiDuyet  VARCHAR(20)   NULL CONSTRAINT FK_ChamCong_NguoiDuyet REFERENCES NhanVien(MaNhanVien),
    ThoiDiemDuyet DATETIME      NULL,
    DaChot        BIT           NOT NULL CONSTRAINT DF_ChamCong_DaChot DEFAULT 0,
    CONSTRAINT CK_ChamCong_Gio CHECK (GioRa IS NULL OR GioVao IS NULL OR GioRa > GioVao)
);

CREATE TABLE BangLuong (
    MaBangLuong    INT IDENTITY(1,1) CONSTRAINT PK_BangLuong PRIMARY KEY,
    MaNhanVien     VARCHAR(20)   NOT NULL CONSTRAINT FK_BangLuong_NhanVien REFERENCES NhanVien(MaNhanVien),
    ThangLuong     DATE          NOT NULL,
    TongGioCong    DECIMAL(9,2)  NOT NULL,
    DonGiaApDung   DECIMAL(18,2) NOT NULL,
    KhoanDieuChinh DECIMAL(18,2) NOT NULL CONSTRAINT DF_BangLuong_DieuChinh DEFAULT 0,
    LyDoDieuChinh  NVARCHAR(200) NULL,
    TongLuong      DECIMAL(18,2) NOT NULL CONSTRAINT CK_BangLuong_TongLuong CHECK (TongLuong >= 0),
    TrangThai      NVARCHAR(20)  NOT NULL CONSTRAINT CK_BangLuong_TrangThai CHECK (TrangThai IN (N'Nhap', N'DaCongBo', N'DaHuy')),
    ThoiDiemTao    DATETIME      NOT NULL,
    ThoiDiemCongBo DATETIME      NULL,
    CONSTRAINT CK_BangLuong_LyDo CHECK (KhoanDieuChinh = 0 OR LyDoDieuChinh IS NOT NULL)
);
CREATE UNIQUE INDEX UX_BangLuong_MotBangMotThang ON BangLuong(MaNhanVien, ThangLuong) WHERE TrangThai <> N'DaHuy';

CREATE TABLE CongViec (
    MaCongViec   INT IDENTITY(1,1) CONSTRAINT PK_CongViec PRIMARY KEY,
    NoiDung      NVARCHAR(500) NOT NULL,
    HanHoanThanh DATE          NOT NULL,
    TrangThai    NVARCHAR(20)  NOT NULL CONSTRAINT CK_CongViec_TrangThai CHECK (TrangThai IN (N'DuocGiao', N'DangThucHien', N'HoanThanh')),
    ThoiDiemTao  DATETIME      NOT NULL,
    MaNguoiGiao  VARCHAR(20)   NOT NULL CONSTRAINT FK_CongViec_NguoiGiao REFERENCES NhanVien(MaNhanVien),
    MaNguoiNhan  VARCHAR(20)   NOT NULL CONSTRAINT FK_CongViec_NguoiNhan REFERENCES NhanVien(MaNhanVien)
);

/* ---------------- Nhóm 3 – Thực đơn, nguyên liệu và kho ---------------- */
CREATE TABLE Mon (
    MaMon     VARCHAR(20)   NOT NULL CONSTRAINT PK_Mon PRIMARY KEY,
    TenMon    NVARCHAR(100) NOT NULL,
    GiaBan    DECIMAL(18,2) NOT NULL CONSTRAINT CK_Mon_GiaBan CHECK (GiaBan > 0),
    TrangThai NVARCHAR(20)  NOT NULL CONSTRAINT DF_Mon_TrangThai DEFAULT N'NgungBan'
              CONSTRAINT CK_Mon_TrangThai CHECK (TrangThai IN (N'DangBan', N'NgungBan'))
);

CREATE TABLE NguyenLieu (
    MaNguyenLieu  INT IDENTITY(1,1) CONSTRAINT PK_NguyenLieu PRIMARY KEY,
    TenNguyenLieu NVARCHAR(100) NOT NULL,
    DonVi         NVARCHAR(20)  NOT NULL,
    TrangThai     NVARCHAR(20)  NOT NULL CONSTRAINT CK_NguyenLieu_TrangThai CHECK (TrangThai IN (N'HoatDong', N'NgungSuDung'))
);

CREATE TABLE DinhLuongMon (
    MaMon        VARCHAR(20)   NOT NULL CONSTRAINT FK_DinhLuongMon_Mon REFERENCES Mon(MaMon),
    MaNguyenLieu INT           NOT NULL CONSTRAINT FK_DinhLuongMon_NguyenLieu REFERENCES NguyenLieu(MaNguyenLieu),
    LuongDung    DECIMAL(18,3) NOT NULL CONSTRAINT CK_DinhLuongMon_Luong CHECK (LuongDung > 0),
    CONSTRAINT PK_DinhLuongMon PRIMARY KEY (MaMon, MaNguyenLieu)
);

CREATE TABLE TonKho (
    MaNguyenLieu    INT           NOT NULL CONSTRAINT PK_TonKho PRIMARY KEY
                    CONSTRAINT FK_TonKho_NguyenLieu REFERENCES NguyenLieu(MaNguyenLieu),
    SoLuongTon      DECIMAL(18,3) NOT NULL CONSTRAINT CK_TonKho_SoLuong CHECK (SoLuongTon >= 0),
    ThoiDiemCapNhat DATETIME      NOT NULL
);

CREATE TABLE PhieuNhapKho (
    MaPhieuNhap  INT IDENTITY(1,1) CONSTRAINT PK_PhieuNhapKho PRIMARY KEY,
    ThoiDiemNhap DATETIME      NOT NULL,
    GhiChu       NVARCHAR(300) NULL,
    MaNguoiNhap  VARCHAR(20)   NOT NULL CONSTRAINT FK_PhieuNhapKho_NguoiNhap REFERENCES NhanVien(MaNhanVien)
);

CREATE TABLE ChiTietPhieuNhap (
    MaPhieuNhap  INT           NOT NULL CONSTRAINT FK_ChiTietPhieuNhap_Phieu REFERENCES PhieuNhapKho(MaPhieuNhap),
    MaNguyenLieu INT           NOT NULL CONSTRAINT FK_ChiTietPhieuNhap_NguyenLieu REFERENCES NguyenLieu(MaNguyenLieu),
    SoLuongNhap  DECIMAL(18,3) NOT NULL CONSTRAINT CK_ChiTietPhieuNhap_SoLuong CHECK (SoLuongNhap > 0),
    CONSTRAINT PK_ChiTietPhieuNhap PRIMARY KEY (MaPhieuNhap, MaNguyenLieu)
);

CREATE TABLE PhieuDieuChinhKho (
    MaPhieuDieuChinh  INT IDENTITY(1,1) CONSTRAINT PK_PhieuDieuChinhKho PRIMARY KEY,
    MaNguyenLieu      INT           NOT NULL CONSTRAINT FK_PhieuDieuChinhKho_NguyenLieu REFERENCES NguyenLieu(MaNguyenLieu),
    SoLuongDieuChinh  DECIMAL(18,3) NOT NULL CONSTRAINT CK_PhieuDieuChinhKho_SoLuong CHECK (SoLuongDieuChinh <> 0),
    TonTruoc          DECIMAL(18,3) NOT NULL,
    TonSau            DECIMAL(18,3) NOT NULL CONSTRAINT CK_PhieuDieuChinhKho_TonSau CHECK (TonSau >= 0),
    LyDo              NVARCHAR(300) NOT NULL,
    ThoiDiemDieuChinh DATETIME      NOT NULL,
    MaNguoiDieuChinh  VARCHAR(20)   NOT NULL CONSTRAINT FK_PhieuDieuChinhKho_NguoiDieuChinh REFERENCES NhanVien(MaNhanVien)
);

/* ---------------- Nhóm 4 – Đơn hàng và thanh toán ---------------- */
CREATE TABLE DonHang (
    MaDonHang   INT IDENTITY(1,1) CONSTRAINT PK_DonHang PRIMARY KEY,
    ThoiDiemLap DATETIME      NOT NULL,
    TrangThai   NVARCHAR(20)  NOT NULL CONSTRAINT CK_DonHang_TrangThai CHECK (TrangThai IN (N'ChuaThanhToan', N'DaThanhToan', N'DaHuy')),
    TongTien    DECIMAL(18,2) NOT NULL CONSTRAINT CK_DonHang_TongTien CHECK (TongTien >= 0),
    MaNguoiLap  VARCHAR(20)   NOT NULL CONSTRAINT FK_DonHang_NguoiLap REFERENCES NhanVien(MaNhanVien)
);

CREATE TABLE DongDonHang (
    MaDong     INT IDENTITY(1,1) CONSTRAINT PK_DongDonHang PRIMARY KEY,
    MaDonHang  INT           NOT NULL CONSTRAINT FK_DongDonHang_DonHang REFERENCES DonHang(MaDonHang),
    MaMon      VARCHAR(20)   NOT NULL CONSTRAINT FK_DongDonHang_Mon REFERENCES Mon(MaMon),
    SoLuong    INT           NOT NULL CONSTRAINT CK_DongDonHang_SoLuong CHECK (SoLuong > 0),
    DonGiaChot DECIMAL(18,2) NOT NULL
);

CREATE TABLE DinhLuongChot (
    MaDong       INT           NOT NULL CONSTRAINT FK_DinhLuongChot_Dong REFERENCES DongDonHang(MaDong),
    MaNguyenLieu INT           NOT NULL CONSTRAINT FK_DinhLuongChot_NguyenLieu REFERENCES NguyenLieu(MaNguyenLieu),
    LuongChot    DECIMAL(18,3) NOT NULL CONSTRAINT CK_DinhLuongChot_Luong CHECK (LuongChot > 0),
    CONSTRAINT PK_DinhLuongChot PRIMARY KEY (MaDong, MaNguyenLieu)
);

CREATE TABLE PhieuThanhToan (
    MaPhieuThanhToan INT IDENTITY(1,1) CONSTRAINT PK_PhieuThanhToan PRIMARY KEY,
    MaDonHang        INT           NOT NULL CONSTRAINT UQ_PhieuThanhToan_DonHang UNIQUE
                     CONSTRAINT FK_PhieuThanhToan_DonHang REFERENCES DonHang(MaDonHang),
    PhuongThuc       NVARCHAR(20)  NOT NULL CONSTRAINT CK_PhieuThanhToan_PhuongThuc CHECK (PhuongThuc IN (N'TienMat', N'ChuyenKhoan')),
    SoTienNhan       DECIMAL(18,2) NOT NULL,
    SoTienThoi       DECIMAL(18,2) NOT NULL CONSTRAINT DF_PhieuThanhToan_TienThoi DEFAULT 0,
    ThoiDiemThu      DATETIME      NOT NULL,
    MaNguoiThu       VARCHAR(20)   NOT NULL CONSTRAINT FK_PhieuThanhToan_NguoiThu REFERENCES NhanVien(MaNhanVien)
);

CREATE TABLE KhoanDoiSoat (
    MaKhoanDoiSoat  INT IDENTITY(1,1) CONSTRAINT PK_KhoanDoiSoat PRIMARY KEY,
    MaDonHang       INT           NOT NULL CONSTRAINT FK_KhoanDoiSoat_DonHang REFERENCES DonHang(MaDonHang),
    SoTienDaNhan    DECIMAL(18,2) NOT NULL,
    PhuongThuc      NVARCHAR(20)  NOT NULL CONSTRAINT CK_KhoanDoiSoat_PhuongThuc CHECK (PhuongThuc IN (N'TienMat', N'ChuyenKhoan')),
    TrangThai       NVARCHAR(20)  NOT NULL CONSTRAINT CK_KhoanDoiSoat_TrangThai CHECK (TrangThai IN (N'ChoDoiSoat', N'DaDongDau')),
    GhiChu          NVARCHAR(300) NULL,
    KetQuaXuLy      NVARCHAR(300) NULL,
    ThoiDiemGhiNhan DATETIME      NOT NULL,
    ThoiDiemDongDau DATETIME      NULL
);
GO

/* =====================================================================
   DỮ LIỆU MẪU (phục vụ Quản lý nhân viên)
   Tài khoản thử nghiệm (mật khẩu lưu dạng PBKDF2-SHA256, 100 000 vòng, có salt – BR01):
     admin   / Admin@123  (Admin, NV001)
     quanly2 / Admin@123  (Admin, NV007)
     nv002   / Nv@12345   (NhanVien, NV002 – không có quyền quản lý nhân viên)
   ===================================================================== */
INSERT INTO NhanVien (MaNhanVien, HoTen, ChucVu, LienHe, TrangThai) VALUES
 ('NV001', N'Trần Minh Khoa',   N'Quản lý',  N'0901 234 567', N'HoatDong'),
 ('NV002', N'Lê Thị Hồng Nhung', N'Thu ngân', N'0912 345 678', N'HoatDong'),
 ('NV003', N'Phạm Gia Bảo',     N'Pha chế',  N'0933 456 789', N'HoatDong'),
 ('NV004', N'Võ Ngọc Anh',      N'Pha chế',  N'ngocanh@example.com', N'HoatDong'),
 ('NV005', N'Đỗ Quang Huy',     N'Phục vụ',  N'0977 888 111', N'HoatDong'),
 ('NV006', N'Ngô Thanh Tâm',    N'Phục vụ',  N'0988 222 333', N'NgungHoatDong'),
 ('NV007', N'Huỳnh Bảo Ngọc',   N'Quản lý',  N'0909 111 222', N'HoatDong');

INSERT INTO DonGiaLuong (MaNhanVien, ThangHieuLuc, DonGiaGio) VALUES
 ('NV001', '2026-01-01', 45000), ('NV002', '2026-01-01', 25000), ('NV002', '2026-09-01', 27000),
 ('NV003', '2026-01-01', 28000), ('NV004', '2026-03-01', 26000), ('NV005', '2026-01-01', 23000),
 ('NV006', '2026-01-01', 23000), ('NV007', '2026-06-01', 42000);

INSERT INTO TaiKhoan (MaNhanVien, TenDangNhap, MatKhauBam, Salt, VaiTro, TrangThai) VALUES
 ('NV001', 'admin',   'ABvPObFE4Ph4v4gvLucLutlxFYq2xyTtm8ocAdWio+s=', 'sW6LTA5HrsaQkzNaB+p/Lg==', N'Admin',    N'HoatDong'),
 ('NV002', 'nv002',   'TOsUkx/a6ModUgb0uieMMX8Ym0FdhARcrRXQQA8zb+4=', '28DRvnoleiURi7/eVG+Utg==', N'NhanVien', N'HoatDong'),
 ('NV007', 'quanly2', 'LGtzrsDHYWG3Yw4Bk26XmAcIbXheqmXcyXT3WXwOFIw=', 'DgdDBAIILLZLBoMBPqGbdQ==', N'Admin',    N'HoatDong');

/* Bảng lương đã công bố tháng 10/2026 của NV002: đơn giá tháng 10 đã chốt (dùng để thử UC06 – E1) */
INSERT INTO BangLuong (MaNhanVien, ThangLuong, TongGioCong, DonGiaApDung, KhoanDieuChinh, TongLuong, TrangThai, ThoiDiemTao, ThoiDiemCongBo) VALUES
 ('NV002', '2026-10-01', 160, 27000, 0, 4320000, N'DaCongBo', '2026-11-02 09:00', '2026-11-03 09:00');
GO
