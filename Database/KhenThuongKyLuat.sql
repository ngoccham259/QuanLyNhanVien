/* =====================================================================
   PHÂN HỆ KHEN THƯỞNG / KỶ LUẬT  —  thêm vào CSDL chung QuanLyNhanVien
   CHẠY SAU file QuanLyNhanVien.sql của nhóm (cần có dbo.Employees).
   Chạy lại được nhiều lần: mỗi lần chạy sẽ xóa và tạo lại 2 bảng dưới đây
   (chỉ 2 bảng này, không đụng bảng của các bạn khác).
   ===================================================================== */
USE QuanLyNhanVien;
GO

IF OBJECT_ID(N'dbo.KhenThuongKyLuat', N'U') IS NOT NULL DROP TABLE dbo.KhenThuongKyLuat;
IF OBJECT_ID(N'dbo.LoaiKTKL', N'U') IS NOT NULL DROP TABLE dbo.LoaiKTKL;
GO

/* ---------------------------------------------------------------------
   1. LOẠI KHEN THƯỞNG / KỶ LUẬT (danh mục)
      PhanLoai: 'KT' = Khen thưởng, 'KL' = Kỷ luật
      MucTien : số tiền thưởng/phạt mặc định của loại này
   --------------------------------------------------------------------- */
CREATE TABLE dbo.LoaiKTKL (
    MaLoai    INT IDENTITY(1,1) NOT NULL,
    TenLoai   NVARCHAR(100)     NOT NULL,
    PhanLoai  VARCHAR(2)        NOT NULL,
    MucTien   DECIMAL(18,0)     NOT NULL CONSTRAINT DF_LoaiKTKL_MucTien DEFAULT 0,
    CONSTRAINT PK_LoaiKTKL PRIMARY KEY (MaLoai),
    CONSTRAINT UQ_LoaiKTKL_TenLoai UNIQUE (TenLoai),
    CONSTRAINT CK_LoaiKTKL_PhanLoai CHECK (PhanLoai IN ('KT', 'KL')),
    CONSTRAINT CK_LoaiKTKL_MucTien CHECK (MucTien >= 0)
);
GO

/* ---------------------------------------------------------------------
   2. QUYẾT ĐỊNH KHEN THƯỞNG / KỶ LUẬT (nghiệp vụ)
      MaNV -> dbo.Employees(EmployeeID) của nhóm
      TrangThai: Chờ duyệt -> Đã duyệt (được tính vào lương) / Đã hủy
      ThangApDung, NamApDung: kỳ lương sẽ cộng thưởng / trừ phạt
   --------------------------------------------------------------------- */
CREATE TABLE dbo.KhenThuongKyLuat (
    MaQD         INT IDENTITY(1,1) NOT NULL,
    SoQD         NVARCHAR(20)      NOT NULL,
    MaNV         INT               NOT NULL,
    MaLoai       INT               NOT NULL,
    NgayQD       DATE              NOT NULL,
    LyDo         NVARCHAR(500)     NOT NULL,
    SoTien       DECIMAL(18,0)     NOT NULL CONSTRAINT DF_KTKL_SoTien DEFAULT 0,
    ThangApDung  INT               NOT NULL,
    NamApDung    INT               NOT NULL,
    TrangThai    NVARCHAR(20)      NOT NULL CONSTRAINT DF_KTKL_TrangThai DEFAULT N'Chờ duyệt',
    NgayDuyet    DATE              NULL,
    CONSTRAINT PK_KhenThuongKyLuat PRIMARY KEY (MaQD),
    CONSTRAINT UQ_KTKL_SoQD UNIQUE (SoQD),
    CONSTRAINT FK_KTKL_Employees FOREIGN KEY (MaNV)   REFERENCES dbo.Employees(EmployeeID),
    CONSTRAINT FK_KTKL_LoaiKTKL  FOREIGN KEY (MaLoai) REFERENCES dbo.LoaiKTKL(MaLoai),
    CONSTRAINT CK_KTKL_SoTien    CHECK (SoTien >= 0),
    CONSTRAINT CK_KTKL_Thang     CHECK (ThangApDung BETWEEN 1 AND 12),
    CONSTRAINT CK_KTKL_Nam       CHECK (NamApDung BETWEEN 2000 AND 2100),
    CONSTRAINT CK_KTKL_TrangThai CHECK (TrangThai IN (N'Chờ duyệt', N'Đã duyệt', N'Đã hủy'))
);
GO
CREATE INDEX IX_KTKL_NhanVien_Ky ON dbo.KhenThuongKyLuat(MaNV, NamApDung, ThangApDung);
GO

/* =====================================================================
   DỮ LIỆU MẪU  (MaNV 1..10 = NV001..NV010 trong file của nhóm)
   ===================================================================== */
INSERT INTO dbo.LoaiKTKL (TenLoai, PhanLoai, MucTien) VALUES
(N'Nhân viên xuất sắc tháng', 'KT', 1000000), -- 1
(N'Hoàn thành vượt KPI',      'KT', 2000000), -- 2
(N'Sáng kiến cải tiến',       'KT', 3000000), -- 3
(N'Thưởng lễ, Tết',           'KT',  500000), -- 4
(N'Đi làm muộn',              'KL',  100000), -- 5
(N'Nghỉ không phép',          'KL',  300000), -- 6
(N'Vi phạm nội quy',          'KL',  500000), -- 7
(N'Khiển trách',              'KL',       0); -- 8
GO

INSERT INTO dbo.KhenThuongKyLuat (SoQD, MaNV, MaLoai, NgayQD, LyDo, SoTien, ThangApDung, NamApDung, TrangThai, NgayDuyet) VALUES
(N'QD016/2025',  2, 4, '2025-12-30', N'Thưởng Tết Dương lịch',                 500000, 12, 2025, N'Đã duyệt', '2025-12-31'),
(N'QD001/2026',  1, 1, '2026-01-28', N'Nhân viên xuất sắc tháng 1',           1000000,  1, 2026, N'Đã duyệt', '2026-01-30'),
(N'QD002/2026',  3, 2, '2026-02-25', N'Đạt 120% KPI',                         2000000,  2, 2026, N'Đã duyệt', '2026-02-27'),
(N'QD003/2026',  5, 5, '2026-03-10', N'Đi muộn 4 lần trong tháng',             100000,  3, 2026, N'Đã duyệt', '2026-03-12'),
(N'QD004/2026',  2, 3, '2026-04-15', N'Đề xuất cải tiến quy trình kế toán',   3000000,  4, 2026, N'Đã duyệt', '2026-04-18'),
(N'QD005/2026',  6, 6, '2026-05-05', N'Nghỉ không phép 2 ngày',                300000,  5, 2026, N'Đã duyệt', '2026-05-06'),
(N'QD006/2026',  4, 4, '2026-04-28', N'Thưởng lễ 30/4 - 1/5',                  500000,  4, 2026, N'Đã duyệt', '2026-04-29'),
(N'QD007/2026',  7, 2, '2026-06-30', N'Hoàn thành dự án trước hạn',           2000000,  6, 2026, N'Đã duyệt', '2026-07-01'),
(N'QD008/2026',  8, 7, '2026-07-12', N'Hút thuốc trong khu vực cấm',           500000,  7, 2026, N'Đã duyệt', '2026-07-14'),
(N'QD009/2026',  9, 1, '2026-08-29', N'Nhân viên xuất sắc tháng 8',           1000000,  8, 2026, N'Đã duyệt', '2026-08-31'),
(N'QD010/2026', 10, 8, '2026-09-08', N'Thái độ không đúng mực với khách hàng',       0,  9, 2026, N'Đã duyệt', '2026-09-09'),
(N'QD011/2026',  3, 1, '2026-10-30', N'Nhân viên xuất sắc tháng 10',          1000000, 10, 2026, N'Đã hủy',   NULL),
(N'QD012/2026',  1, 2, '2026-11-27', N'Vượt KPI quý 4',                       2000000, 11, 2026, N'Đã duyệt', '2026-11-29'),
(N'QD013/2026',  5, 5, '2026-11-20', N'Đi muộn 5 lần trong tháng',             100000, 11, 2026, N'Đã duyệt', '2026-11-22'),
(N'QD014/2026',  7, 3, '2026-12-01', N'Sáng kiến tự động hóa báo cáo',        3000000, 12, 2026, N'Chờ duyệt', NULL),
(N'QD015/2026',  6, 6, '2026-12-02', N'Nghỉ không phép 1 ngày',                300000, 12, 2026, N'Chờ duyệt', NULL);
GO

-- Kiểm tra nhanh: quyết định kèm tên nhân viên và phòng ban của nhóm
SELECT Q.SoQD, E.EmployeeCode, E.FullName, D.DepartmentName, L.TenLoai, Q.SoTien, Q.TrangThai
FROM dbo.KhenThuongKyLuat Q
JOIN dbo.Employees E ON E.EmployeeID = Q.MaNV
LEFT JOIN dbo.Departments D ON D.DepartmentID = E.DepartmentID
JOIN dbo.LoaiKTKL L ON L.MaLoai = Q.MaLoai
ORDER BY Q.NgayQD DESC;
