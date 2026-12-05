/* SQL Server - QuanLyNhanVien
   HR + machine attendance + monthly/hourly payroll
   Run this script in SSMS. It creates a new database and its tables.
*/
use master
drop database QuanLyNhanVien

IF DB_ID(N'QuanLyNhanVien') IS NULL
    CREATE DATABASE QuanLyNhanVien;
GO
USE QuanLyNhanVien;
GO

CREATE TABLE dbo.Departments (
    DepartmentID INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentCode VARCHAR(20) NOT NULL UNIQUE,
    DepartmentName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255) NULL
);
GO

CREATE TABLE dbo.Positions (
    PositionID INT IDENTITY(1,1) PRIMARY KEY,
    PositionCode VARCHAR(20) NOT NULL UNIQUE,
    PositionName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255) NULL
);
GO

CREATE TABLE dbo.Employees (
    EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeCode VARCHAR(20) NOT NULL UNIQUE,
    FullName NVARCHAR(150) NOT NULL,
    Gender VARCHAR(10) NULL CONSTRAINT CK_Employees_Gender CHECK (Gender IN ('MALE','FEMALE','OTHER')),
    DateOfBirth DATE NULL,
    Phone VARCHAR(20) NULL,
    Email VARCHAR(150) NULL,
    EmpAddress NVARCHAR(255) NULL,
    EmpImage VARCHAR(100),
    HireDate DATE NOT NULL,
    TerminationDate DATE NULL,
    DepartmentID INT NULL,
    PositionID INT NULL,
    ManagerID INT NULL,
    EmploymentStatus VARCHAR(20) NOT NULL CONSTRAINT DF_Employees_Status DEFAULT 'ACTIVE'
        CONSTRAINT CK_Employees_Status CHECK (EmploymentStatus IN ('ACTIVE','ON_LEAVE','RESIGNED','TERMINATED')),
    CONSTRAINT FK_Employees_Departments FOREIGN KEY (DepartmentID) REFERENCES dbo.Departments(DepartmentID),
    CONSTRAINT FK_Employees_Positions FOREIGN KEY (PositionID) REFERENCES dbo.Positions(PositionID),
    CONSTRAINT FK_Employees_Manager FOREIGN KEY (ManagerID) REFERENCES dbo.Employees(EmployeeID),
    CONSTRAINT CK_Employees_TerminationDate CHECK (TerminationDate IS NULL OR TerminationDate >= HireDate)
);
GO
CREATE INDEX IX_Employees_Department ON dbo.Employees(DepartmentID);
CREATE INDEX IX_Employees_FullName ON dbo.Employees(FullName);
GO

/* Hợp đồng lưu lịch sử mức lương. Mỗi nhân viên có thể có nhiều hợp đồng theo thời gian. */
CREATE TABLE dbo.EmploymentContracts (
    ContractID INT IDENTITY(1,1) PRIMARY KEY,
    ContractNumber VARCHAR(30) NOT NULL UNIQUE,
    EmployeeID INT NOT NULL,
    SalaryType VARCHAR(10) NOT NULL CONSTRAINT CK_Contracts_SalaryType CHECK (SalaryType IN ('MONTHLY','HOURLY')),
    MonthlySalary DECIMAL(18,2) NULL,
    HourlyRate DECIMAL(18,2) NULL,
    StandardWorkDays DECIMAL(5,2) NULL,
    StandardHoursPerDay DECIMAL(5,2) NOT NULL CONSTRAINT DF_Contracts_StdHours DEFAULT 8,
    StartDate DATE NOT NULL,
    EndDate DATE NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Contracts_IsActive DEFAULT 1,
    Notes NVARCHAR(255) NULL,
    CONSTRAINT FK_Contracts_Employees FOREIGN KEY (EmployeeID) REFERENCES dbo.Employees(EmployeeID),
    CONSTRAINT CK_Contracts_Salary CHECK (
        (SalaryType = 'MONTHLY' AND MonthlySalary IS NOT NULL AND MonthlySalary >= 0 AND HourlyRate IS NULL
            AND StandardWorkDays IS NOT NULL AND StandardWorkDays > 0)
        OR
        (SalaryType = 'HOURLY' AND HourlyRate IS NOT NULL AND HourlyRate >= 0 AND MonthlySalary IS NULL)
    ),
    CONSTRAINT CK_Contracts_Dates CHECK (EndDate IS NULL OR EndDate >= StartDate),
    CONSTRAINT CK_Contracts_StdHours CHECK (StandardHoursPerDay > 0)
);
GO
CREATE INDEX IX_Contracts_Employee_Dates ON dbo.EmploymentContracts(EmployeeID, StartDate, EndDate);
GO

CREATE TABLE dbo.Shifts (
    ShiftID INT IDENTITY(1,1) PRIMARY KEY,
    ShiftCode VARCHAR(20) NOT NULL UNIQUE,
    ShiftName NVARCHAR(100) NOT NULL,
    StartTime TIME(0) NOT NULL,
    EndTime TIME(0) NOT NULL,
    BreakMinutes INT NOT NULL CONSTRAINT DF_Shifts_Break DEFAULT 0,
    LateGraceMinutes INT NOT NULL CONSTRAINT DF_Shifts_LateGrace DEFAULT 0,
    EarlyLeaveGraceMinutes INT NOT NULL CONSTRAINT DF_Shifts_EarlyGrace DEFAULT 0,
    IsActive BIT NOT NULL CONSTRAINT DF_Shifts_IsActive DEFAULT 1,
    CONSTRAINT CK_Shifts_Minutes CHECK (BreakMinutes >= 0 AND LateGraceMinutes >= 0 AND EarlyLeaveGraceMinutes >= 0)
);
GO

/* Lịch làm việc dự kiến theo từng nhân viên và ngày. */
CREATE TABLE dbo.WorkSchedules (
    ScheduleID BIGINT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NOT NULL,
    WorkDate DATE NOT NULL,
    ShiftID INT NULL,
    ScheduleStatus VARCHAR(15) NOT NULL CONSTRAINT DF_Schedules_Status DEFAULT 'WORK'
        CONSTRAINT CK_Schedules_Status CHECK (ScheduleStatus IN ('WORK','DAY_OFF','HOLIDAY','LEAVE')),
    Notes NVARCHAR(255) NULL,
    CONSTRAINT FK_Schedules_Employees FOREIGN KEY (EmployeeID) REFERENCES dbo.Employees(EmployeeID),
    CONSTRAINT FK_Schedules_Shifts FOREIGN KEY (ShiftID) REFERENCES dbo.Shifts(ShiftID),
    CONSTRAINT UQ_Schedules_Employee_Date UNIQUE (EmployeeID, WorkDate),
    CONSTRAINT CK_Schedules_Shift CHECK ((ScheduleStatus = 'WORK' AND ShiftID IS NOT NULL) OR ScheduleStatus <> 'WORK')
);
GO

/* Lưu nguyên bản từng lần quẹt từ máy; không sửa/xóa để có thể đối soát. */
CREATE TABLE dbo.AttendanceLogs (
    AttendanceLogID BIGINT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NOT NULL,
    PunchTime DATETIME2(0) NOT NULL,
    PunchType VARCHAR(10) NULL CONSTRAINT CK_AttendanceLogs_PunchType CHECK (PunchType IN ('IN','OUT')),
    CONSTRAINT FK_AttendanceLogs_Employees FOREIGN KEY (EmployeeID) REFERENCES dbo.Employees(EmployeeID)
);
GO
CREATE INDEX IX_AttendanceLogs_Employee_PunchTime ON dbo.AttendanceLogs(EmployeeID, PunchTime);
CREATE INDEX IX_AttendanceLogs_PunchTime ON dbo.AttendanceLogs(PunchTime);
GO

/* Bảng tổng hợp công theo ngày, được tính từ lịch làm + log máy + đơn nghỉ/tăng ca đã duyệt. */
CREATE TABLE dbo.AttendanceDailySummaries (
    AttendanceSummaryID BIGINT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NOT NULL,
    WorkDate DATE NOT NULL,
    ScheduleID BIGINT NULL,
    FirstIn DATETIME2(0) NULL,
    LastOut DATETIME2(0) NULL,
    RegularMinutes INT NOT NULL CONSTRAINT DF_Summary_Regular DEFAULT 0,
    OvertimeMinutes INT NOT NULL CONSTRAINT DF_Summary_Overtime DEFAULT 0,
    LateMinutes INT NOT NULL CONSTRAINT DF_Summary_Late DEFAULT 0,
    EarlyLeaveMinutes INT NOT NULL CONSTRAINT DF_Summary_Early DEFAULT 0,
    PaidLeaveMinutes INT NOT NULL CONSTRAINT DF_Summary_PaidLeave DEFAULT 0,
    AttendanceStatus VARCHAR(20) NOT NULL CONSTRAINT DF_Summary_Status DEFAULT 'PRESENT'
        CONSTRAINT CK_Summary_Status CHECK (AttendanceStatus IN ('PRESENT','ABSENT','LATE','LEAVE','DAY_OFF','MISSING_PUNCH')),
    Note NVARCHAR(255) NULL,
    CONSTRAINT FK_Summary_Employees FOREIGN KEY (EmployeeID) REFERENCES dbo.Employees(EmployeeID),
    CONSTRAINT FK_Summary_Schedules FOREIGN KEY (ScheduleID) REFERENCES dbo.WorkSchedules(ScheduleID),
    CONSTRAINT UQ_Summary_Employee_Date UNIQUE (EmployeeID, WorkDate),
    CONSTRAINT CK_Summary_Minutes CHECK (RegularMinutes >= 0 AND OvertimeMinutes >= 0 AND LateMinutes >= 0 AND EarlyLeaveMinutes >= 0 AND PaidLeaveMinutes >= 0)
);
GO
CREATE INDEX IX_Summary_WorkDate ON dbo.AttendanceDailySummaries(WorkDate, EmployeeID);
GO

CREATE TABLE dbo.LeaveTypes (
    LeaveTypeID INT IDENTITY(1,1) PRIMARY KEY,
    LeaveCode VARCHAR(20) NOT NULL UNIQUE,
    LeaveName NVARCHAR(100) NOT NULL,
    IsPaid BIT NOT NULL CONSTRAINT DF_LeaveTypes_IsPaid DEFAULT 1
);
GO

CREATE TABLE dbo.OvertimeRecords (
    OvertimeID BIGINT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NOT NULL,
    WorkDate DATE NOT NULL,
    StartTime DATETIME2(0) NOT NULL,
    EndTime DATETIME2(0) NOT NULL,
    ApprovedMinutes INT NOT NULL CONSTRAINT DF_Overtime_Minutes DEFAULT 0,
    OvertimeMultiplier DECIMAL(5,2) NOT NULL CONSTRAINT DF_Overtime_Multiplier DEFAULT 1.50,
    OvertimeStatus VARCHAR(15) NOT NULL CONSTRAINT DF_Overtime_Status DEFAULT 'PENDING'
        CONSTRAINT CK_Overtime_Status CHECK (OvertimeStatus IN ('PENDING','APPROVED','REJECTED','CANCELLED')),
    ApprovedBy INT NULL,
    ApprovedAt DATETIME2(0) NULL,
    Reason NVARCHAR(255) NULL,
    CONSTRAINT FK_Overtime_Employees FOREIGN KEY (EmployeeID) REFERENCES dbo.Employees(EmployeeID),
    CONSTRAINT FK_Overtime_Approver FOREIGN KEY (ApprovedBy) REFERENCES dbo.Employees(EmployeeID),
    CONSTRAINT CK_Overtime_Time CHECK (EndTime > StartTime),
    CONSTRAINT CK_Overtime_Values CHECK (ApprovedMinutes >= 0 AND OvertimeMultiplier > 0)
);
GO
CREATE INDEX IX_Overtime_Employee_Date ON dbo.OvertimeRecords(EmployeeID, WorkDate);
GO

CREATE TABLE dbo.PayrollPeriods (
    PayrollPeriodID INT IDENTITY(1,1) PRIMARY KEY,
    PeriodName NVARCHAR(50) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    PayDate DATE NULL,
    PeriodStatus VARCHAR(15) NOT NULL CONSTRAINT DF_PayrollPeriods_Status DEFAULT 'OPEN'
        CONSTRAINT CK_PayrollPeriods_Status CHECK (PeriodStatus IN ('OPEN','CALCULATED','APPROVED','PAID','CLOSED')),
    CONSTRAINT UQ_PayrollPeriods_Dates UNIQUE (StartDate, EndDate),
    CONSTRAINT CK_PayrollPeriods_Dates CHECK (EndDate >= StartDate)
);
GO

CREATE TABLE dbo.Payrolls (
    PayrollID BIGINT IDENTITY(1,1) PRIMARY KEY,
    PayrollPeriodID INT NOT NULL,
    EmployeeID INT NOT NULL,
    ContractID INT NOT NULL,
    SalaryType VARCHAR(10) NOT NULL CONSTRAINT CK_Payrolls_SalaryType CHECK (SalaryType IN ('MONTHLY','HOURLY')),
    BaseSalaryOrRate DECIMAL(18,2) NOT NULL,
    StandardWorkDays DECIMAL(5,2) NULL,
    PaidWorkDays DECIMAL(6,2) NOT NULL CONSTRAINT DF_Payrolls_PaidDays DEFAULT 0,
    RegularHours DECIMAL(9,2) NOT NULL CONSTRAINT DF_Payrolls_RegularHours DEFAULT 0,
    OvertimeHours DECIMAL(9,2) NOT NULL CONSTRAINT DF_Payrolls_OvertimeHours DEFAULT 0,
    BasePay DECIMAL(18,2) NOT NULL CONSTRAINT DF_Payrolls_BasePay DEFAULT 0,
    OvertimePay DECIMAL(18,2) NOT NULL CONSTRAINT DF_Payrolls_OvertimePay DEFAULT 0,
    AllowanceTotal DECIMAL(18,2) NOT NULL CONSTRAINT DF_Payrolls_Allowance DEFAULT 0,
    BonusTotal DECIMAL(18,2) NOT NULL CONSTRAINT DF_Payrolls_Bonus DEFAULT 0,
    DeductionTotal DECIMAL(18,2) NOT NULL CONSTRAINT DF_Payrolls_Deduction DEFAULT 0,
    GrossPay DECIMAL(18,2) NOT NULL CONSTRAINT DF_Payrolls_Gross DEFAULT 0,
    NetPay DECIMAL(18,2) NOT NULL CONSTRAINT DF_Payrolls_Net DEFAULT 0,
    PayrollStatus VARCHAR(15) NOT NULL CONSTRAINT DF_Payrolls_Status DEFAULT 'DRAFT'
        CONSTRAINT CK_Payrolls_Status CHECK (PayrollStatus IN ('DRAFT','APPROVED','PAID')),
    CalculatedAt DATETIME2(0) NULL,
    Note NVARCHAR(255) NULL,
    CONSTRAINT FK_Payrolls_Periods FOREIGN KEY (PayrollPeriodID) REFERENCES dbo.PayrollPeriods(PayrollPeriodID),
    CONSTRAINT FK_Payrolls_Employees FOREIGN KEY (EmployeeID) REFERENCES dbo.Employees(EmployeeID),
    CONSTRAINT FK_Payrolls_Contracts FOREIGN KEY (ContractID) REFERENCES dbo.EmploymentContracts(ContractID),
    CONSTRAINT UQ_Payrolls_Period_Employee UNIQUE (PayrollPeriodID, EmployeeID),
    CONSTRAINT CK_Payrolls_NonNegative CHECK (
        BaseSalaryOrRate >= 0 AND PaidWorkDays >= 0 AND RegularHours >= 0 AND OvertimeHours >= 0
        AND BasePay >= 0 AND OvertimePay >= 0 AND AllowanceTotal >= 0 AND BonusTotal >= 0
        AND DeductionTotal >= 0 AND GrossPay >= 0 AND NetPay >= 0
    )
);
GO

/* Các khoản cộng/trừ chi tiết gắn với một bảng lương. */
CREATE TABLE dbo.PayrollItems (
    PayrollItemID BIGINT IDENTITY(1,1) PRIMARY KEY,
    PayrollID BIGINT NOT NULL,
    ItemType VARCHAR(15) NOT NULL CONSTRAINT CK_PayrollItems_Type CHECK (ItemType IN ('ALLOWANCE','BONUS','DEDUCTION')),
    ItemName NVARCHAR(100) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Note NVARCHAR(255) NULL,
    CONSTRAINT FK_PayrollItems_Payrolls FOREIGN KEY (PayrollID) REFERENCES dbo.Payrolls(PayrollID) ON DELETE CASCADE,
    CONSTRAINT CK_PayrollItems_Amount CHECK (Amount > 0)
);
GO

/* Dữ liệu mẫu tối thiểu để có phòng ban, chức vụ, ca làm, loại nghỉ. */
INSERT INTO dbo.Departments(DepartmentCode, DepartmentName) VALUES
('HR', N'Nhân sự'), ('ACC', N'Kế toán'), ('TECH', N'Kỹ thuật');
INSERT INTO dbo.Positions(PositionCode, PositionName) VALUES
('STAFF', N'Nhân viên'), ('LEAD', N'Tổ trưởng'), ('MGR', N'Trưởng phòng');
INSERT INTO dbo.Shifts(ShiftCode, ShiftName, StartTime, EndTime, BreakMinutes, LateGraceMinutes, EarlyLeaveGraceMinutes)
VALUES ('HC', N'Hành chính', '08:00', '17:00', 60, 5, 5);
INSERT INTO dbo.LeaveTypes(LeaveCode, LeaveName, IsPaid) VALUES
('ANNUAL', N'Nghỉ phép năm', 1), ('SICK', N'Nghỉ ốm', 1), ('UNPAID', N'Nghỉ không lương', 0);
GO

/* Ghi chú tính lương:
   MONTHLY: BasePay = MonthlySalary * PaidWorkDays / StandardWorkDays.
   HOURLY : BasePay = HourlyRate * RegularHours.
   OvertimePay = hourly base rate * OvertimeHours * approved multiplier.
   GrossPay = BasePay + OvertimePay + AllowanceTotal + BonusTotal.
   NetPay = GrossPay - DeductionTotal.
   Với lương tháng, hourly base rate có thể quy đổi = MonthlySalary /
   (StandardWorkDays * StandardHoursPerDay). Các phép tính nên thực hiện trong
   transaction ở tầng Service và lưu kết quả vào Payrolls/PayrollItems.
*/




USE QuanLyNhanVien;
GO

/* =========================================
   1. EMPLOYEES
========================================= */

INSERT INTO dbo.Employees
(EmployeeCode, FullName, Gender, DateOfBirth, Phone, Email,
 EmpAddress, EmpImage, HireDate, DepartmentID, PositionID, EmploymentStatus)
VALUES
('NV001', N'Nguyễn Văn An', 'MALE', '1998-03-12', '0901000001', 'an@gmail.com', N'Hà Nội', NULL, '2023-01-01', 1, 1, 'ACTIVE'),
('NV002', N'Trần Thị Bình', 'FEMALE', '1999-05-20', '0901000002', 'binh@gmail.com', N'Hà Nội', NULL, '2023-03-01', 2, 1, 'ACTIVE'),
('NV003', N'Lê Văn Cường', 'MALE', '1995-08-15', '0901000003', 'cuong@gmail.com', N'Hà Nội', NULL, '2022-06-01', 3, 2, 'ACTIVE'),
('NV004', N'Phạm Thị Dung', 'FEMALE', '1997-11-10', '0901000004', 'dung@gmail.com', N'Hà Nội', NULL, '2024-01-01', 1, 1, 'ACTIVE'),
('NV005', N'Hoàng Văn Em', 'MALE', '1996-02-18', '0901000005', 'em@gmail.com', N'Hà Nội', NULL, '2024-05-01', 3, 1, 'ACTIVE'),
('NV006', N'Vũ Thị Giang', 'FEMALE', '2000-07-22', '0901000006', 'giang@gmail.com', N'Hà Nội', NULL, '2024-08-01', 2, 1, 'ACTIVE'),
('NV007', N'Đặng Văn Hùng', 'MALE', '1994-09-09', '0901000007', 'hung@gmail.com', N'Hà Nội', NULL, '2021-02-01', 3, 3, 'ACTIVE'),
('NV008', N'Bùi Thị Lan', 'FEMALE', '1998-12-25', '0901000008', 'lan@gmail.com', N'Hà Nội', NULL, '2025-01-01', 1, 1, 'ACTIVE'),
('NV009', N'Ngô Văn Minh', 'MALE', '1999-04-04', '0901000009', 'minh@gmail.com', N'Hà Nội', NULL, '2025-03-01', 2, 1, 'ACTIVE'),
('NV010', N'Đỗ Thị Ngọc', 'FEMALE', '2001-06-16', '0901000010', 'ngoc@gmail.com', N'Hà Nội', NULL, '2025-06-01', 1, 1, 'ACTIVE');
GO

/* =========================================
   2. EMPLOYMENT CONTRACTS
========================================= */

INSERT INTO dbo.EmploymentContracts
(ContractNumber, EmployeeID, SalaryType, MonthlySalary,
 HourlyRate, StandardWorkDays, StandardHoursPerDay,
 StartDate, EndDate, IsActive)
VALUES
('HD001', 1, 'MONTHLY', 15000000, NULL, 26, 8, '2026-01-01', NULL, 1),
('HD002', 2, 'MONTHLY', 12000000, NULL, 26, 8, '2026-01-01', NULL, 1),
('HD003', 3, 'MONTHLY', 18000000, NULL, 26, 8, '2026-01-01', NULL, 1),
('HD004', 4, 'MONTHLY', 11000000, NULL, 26, 8, '2026-01-01', NULL, 1),
('HD005', 5, 'HOURLY', NULL, 80000, NULL, 8, '2026-01-01', NULL, 1),
('HD006', 6, 'HOURLY', NULL, 60000, NULL, 8, '2026-01-01', NULL, 1),
('HD007', 7, 'MONTHLY', 25000000, NULL, 26, 8, '2026-01-01', NULL, 1),
('HD008', 8, 'HOURLY', NULL, 50000, NULL, 8, '2026-01-01', NULL, 1),
('HD009', 9, 'MONTHLY', 13000000, NULL, 26, 8, '2026-01-01', NULL, 1),
('HD010', 10, 'HOURLY', NULL, 55000, NULL, 8, '2026-01-01', NULL, 1);
GO

/* =========================================
   3. WORK SCHEDULES - DECEMBER 2026
   Monday-Friday + Saturday
========================================= */

DECLARE @StartDate DATE = '2026-12-01';
DECLARE @EndDate DATE = '2026-12-31';

;WITH Calendar AS
(
    SELECT @StartDate AS WorkDate
    UNION ALL
    SELECT DATEADD(DAY, 1, WorkDate)
    FROM Calendar
    WHERE WorkDate < @EndDate
)
INSERT INTO dbo.WorkSchedules
(EmployeeID, WorkDate, ShiftID, ScheduleStatus)
SELECT
    E.EmployeeID,
    C.WorkDate,
    CASE
        WHEN DATENAME(WEEKDAY, C.WorkDate) = 'Sunday' THEN NULL
        ELSE 1
    END,
    CASE
        WHEN DATENAME(WEEKDAY, C.WorkDate) = 'Sunday' THEN 'DAY_OFF'
        ELSE 'WORK'
    END
FROM dbo.Employees E
CROSS JOIN Calendar C
OPTION (MAXRECURSION 100);
GO

/* =========================================
   4. ATTENDANCE LOGS
   Tạo log IN/OUT cho ngày làm việc.
========================================= */

INSERT INTO dbo.AttendanceLogs(EmployeeID, PunchTime, PunchType)
SELECT
    EmployeeID,
    DATEADD(
        MINUTE,
        CASE EmployeeID % 3
            WHEN 0 THEN 0
            WHEN 1 THEN 10
            ELSE -3
        END,
        DATEADD(HOUR, 8, CAST(WorkDate AS DATETIME2(0)))
    ),
    'IN'
FROM dbo.WorkSchedules
WHERE ScheduleStatus = 'WORK';

INSERT INTO dbo.AttendanceLogs(EmployeeID, PunchTime, PunchType)
SELECT
    EmployeeID,
    DATEADD(HOUR, 17,
        CAST(WorkDate AS DATETIME2)),
    'OUT'
FROM dbo.WorkSchedules
WHERE ScheduleStatus = 'WORK';
GO

/* =========================================
   5. CUSTOM ATTENDANCE CASES
========================================= */

-- NV001 đi muộn ngày 02/12
INSERT INTO dbo.AttendanceLogs VALUES
(1, '2026-12-02 08:30:00', 'IN');

-- NV002 về sớm ngày 03/12
INSERT INTO dbo.AttendanceLogs VALUES
(2, '2026-12-03 16:00:00', 'OUT');

-- NV003 quên chấm công OUT ngày 04/12
DELETE FROM dbo.AttendanceLogs
WHERE EmployeeID = 3
AND PunchTime >= '2026-12-04 17:00:00'
AND PunchTime < '2026-12-05';

GO

/* =========================================
   6. OVERTIME
========================================= */

INSERT INTO dbo.OvertimeRecords
(EmployeeID, WorkDate, StartTime, EndTime,
 ApprovedMinutes, OvertimeMultiplier,
 OvertimeStatus, ApprovedBy, ApprovedAt, Reason)
VALUES
(1, '2026-12-02', '2026-12-02 17:00', '2026-12-02 19:00', 120, 1.50, 'APPROVED', 7, '2026-12-02 16:00', N'Hoàn thành dự án'),
(2, '2026-12-03', '2026-12-03 17:00', '2026-12-03 18:00', 60, 1.50, 'PENDING', NULL, NULL, N'Hỗ trợ kế toán'),
(5, '2026-12-04', '2026-12-04 17:00', '2026-12-04 20:00', 180, 1.50, 'APPROVED', 7, '2026-12-04 16:30', N'Tăng ca kỹ thuật'),
(7, '2026-12-05', '2026-12-05 17:00', '2026-12-05 19:00', 120, 2.00, 'APPROVED', 7, '2026-12-05 16:00', N'Tăng ca cuối tuần');
GO

/* =========================================
   7. PAYROLL PERIOD
========================================= */

INSERT INTO dbo.PayrollPeriods
(PeriodName, StartDate, EndDate, PayDate, PeriodStatus)
VALUES
(N'Lương tháng 12/2026', '2026-12-01', '2026-12-31', '2027-01-05', 'OPEN');
GO

/* =========================================
   8. SAMPLE LEAVE
========================================= */

-- Tạo lịch nghỉ phép có lương cho NV004 ngày 10/12
UPDATE dbo.WorkSchedules
SET ScheduleStatus = 'LEAVE', ShiftID = NULL
WHERE EmployeeID = 4 AND WorkDate = '2026-12-10';

-- NV006 nghỉ không lương ngày 11/12
UPDATE dbo.WorkSchedules
SET ScheduleStatus = 'LEAVE', ShiftID = NULL
WHERE EmployeeID = 6 AND WorkDate = '2026-12-11';
GO

SELECT
    E.EmployeeID,
    E.EmployeeCode,
    E.FullName,
    E.Gender,
    E.Phone,
    E.Email,
    D.DepartmentName,
    P.PositionName,
    E.HireDate,
    E.TerminationDate,
    E.EmploymentStatus,
    E.DateOfBirth
FROM dbo.Employees E
LEFT JOIN dbo.Departments D
    ON E.DepartmentID = D.DepartmentID
LEFT JOIN dbo.Positions P
    ON E.PositionID = P.PositionID
WHERE /* tìm kiếm theo empcode*/
ORDER BY E.EmployeeID;

SELECT
    E.EmployeeCode,
    E.FullName,
    W.WorkDate,
    MIN(CASE
        WHEN A.PunchType = 'IN' THEN A.PunchTime
    END) AS FirstIn,
    MAX(CASE
        WHEN A.PunchType = 'OUT' THEN A.PunchTime
    END) AS LastOut,
    W.ScheduleStatus
FROM dbo.WorkSchedules W
JOIN dbo.Employees E
    ON W.EmployeeID = E.EmployeeID
LEFT JOIN dbo.AttendanceLogs A
    ON W.EmployeeID = A.EmployeeID
    AND W.WorkDate = CAST(A.PunchTime AS DATE)
WHERE W.WorkDate >= '2026-12-01'
  AND W.WorkDate < '2027-01-01'
GROUP BY
    E.EmployeeCode,
    E.FullName,
    W.WorkDate,
    W.ScheduleStatus
ORDER BY E.EmployeeCode, W.WorkDate;


DECLARE @EmployeeName NVARCHAR(150) = N'Nguyễn Văn An';
DECLARE @Month INT = 12;
DECLARE @Year INT = 2026;

SELECT
    W.WorkDate,
    DATENAME(WEEKDAY, W.WorkDate) AS DayOfWeek,
MIN(CASE
        WHEN A.PunchType = 'IN' THEN A.PunchTime
    END) AS FirstIn,

    MAX(CASE
        WHEN A.PunchType = 'OUT' THEN A.PunchTime
    END) AS LastOut,
    W.ScheduleStatus
FROM dbo.WorkSchedules W
INNER JOIN dbo.Employees E
    ON W.EmployeeID = E.EmployeeID
LEFT JOIN dbo.AttendanceLogs A
    ON W.EmployeeID = A.EmployeeID
    AND W.WorkDate = CAST(A.PunchTime AS DATE)
WHERE
    E.FullName LIKE N'%' + @EmployeeName + N'%'
    AND MONTH(W.WorkDate) = @Month
    AND YEAR(W.WorkDate) = @Year
GROUP BY
    E.EmployeeID,
    E.EmployeeCode,
    E.FullName,
    W.WorkDate,
    W.ScheduleStatus
ORDER BY W.WorkDate;

select * from OvertimeRecords

select * from AttendanceDailySummaries

INSERT INTO dbo.AttendanceDailySummaries
(
    EmployeeID,
    WorkDate,
    ScheduleID,
    FirstIn,
    LastOut,
    RegularMinutes,
    OvertimeMinutes,
    LateMinutes,
    EarlyLeaveMinutes,
    PaidLeaveMinutes,
    AttendanceStatus,
    Note
)
SELECT
    W.EmployeeID,
    W.WorkDate,
    W.ScheduleID,

    -- Giờ vào sớm nhất
    MIN(CASE
        WHEN A.PunchType = 'IN' THEN A.PunchTime
    END) AS FirstIn,

    -- Giờ ra muộn nhất
    MAX(CASE
        WHEN A.PunchType = 'OUT' THEN A.PunchTime
    END) AS LastOut,

    -- Số phút làm việc thông thường
    CASE
        WHEN W.ScheduleStatus = 'WORK'
             AND MIN(CASE WHEN A.PunchType = 'IN' THEN A.PunchTime END) IS NOT NULL
             AND MAX(CASE WHEN A.PunchType = 'OUT' THEN A.PunchTime END) IS NOT NULL
        THEN
            CASE
                WHEN DATEDIFF(MINUTE,
                    MIN(CASE WHEN A.PunchType = 'IN' THEN A.PunchTime END),
                    MAX(CASE WHEN A.PunchType = 'OUT' THEN A.PunchTime END)
                ) - S.BreakMinutes < 0 THEN 0
                ELSE DATEDIFF(MINUTE,
                    MIN(CASE WHEN A.PunchType = 'IN' THEN A.PunchTime END),
                    MAX(CASE WHEN A.PunchType = 'OUT' THEN A.PunchTime END)
                ) - S.BreakMinutes
            END
        ELSE 0
    END AS RegularMinutes,

    -- Số phút tăng ca đã được duyệt
    ISNULL(OT.OvertimeMinutes, 0) AS OvertimeMinutes,

    -- Số phút đi muộn (quá thời gian cho phép)
    CASE
        WHEN W.ScheduleStatus = 'WORK'
             AND MIN(CASE WHEN A.PunchType = 'IN' THEN A.PunchTime END) IS NOT NULL
        THEN
            CASE
                WHEN DATEDIFF(MINUTE,
                    DATEADD(
    SECOND,
    DATEDIFF(SECOND, CAST('00:00:00' AS TIME), S.StartTime),
    CAST(W.WorkDate AS DATETIME2)
),
                    MIN(CASE WHEN A.PunchType = 'IN' THEN A.PunchTime END)
                ) > S.LateGraceMinutes
                THEN DATEDIFF(MINUTE,
                    DATEADD(
    SECOND,
    DATEDIFF(SECOND, CAST('00:00:00' AS TIME), S.StartTime),
    CAST(W.WorkDate AS DATETIME2)
),
                    MIN(CASE WHEN A.PunchType = 'IN' THEN A.PunchTime END)
                )
                ELSE 0
            END
        ELSE 0
    END AS LateMinutes,

    0 AS EarlyLeaveMinutes,

    -- Nghỉ phép có lương (ví dụ minh họa: 8 tiếng)
    CASE
        WHEN W.ScheduleStatus = 'LEAVE' AND W.EmployeeID = 4 THEN 480
        ELSE 0
    END AS PaidLeaveMinutes,

    -- Trạng thái chấm công
    CASE
        WHEN W.ScheduleStatus = 'DAY_OFF' THEN 'DAY_OFF'
        WHEN W.ScheduleStatus = 'HOLIDAY' THEN 'DAY_OFF'
        WHEN W.ScheduleStatus = 'LEAVE' THEN 'LEAVE'
        WHEN MIN(CASE WHEN A.PunchType = 'IN' THEN A.PunchTime END) IS NULL
          OR MAX(CASE WHEN A.PunchType = 'OUT' THEN A.PunchTime END) IS NULL
            THEN 'MISSING_PUNCH'
        WHEN DATEDIFF(MINUTE,
            DATEADD(
    SECOND,
    DATEDIFF(SECOND, CAST('00:00:00' AS TIME), S.StartTime),
    CAST(W.WorkDate AS DATETIME2)
),
            MIN(CASE WHEN A.PunchType = 'IN' THEN A.PunchTime END)
        ) > S.LateGraceMinutes
            THEN 'LATE'
        ELSE 'PRESENT'
    END AS AttendanceStatus,

    N'Tổng hợp từ dữ liệu chấm công mẫu' AS Note

FROM dbo.WorkSchedules W

LEFT JOIN dbo.Shifts S
    ON W.ShiftID = S.ShiftID

LEFT JOIN dbo.AttendanceLogs A
    ON W.EmployeeID = A.EmployeeID
    AND W.WorkDate = CAST(A.PunchTime AS DATE)

OUTER APPLY
(
    SELECT SUM(ApprovedMinutes) AS OvertimeMinutes
    FROM dbo.OvertimeRecords O
    WHERE O.EmployeeID = W.EmployeeID
      AND O.WorkDate = W.WorkDate
      AND O.OvertimeStatus = 'APPROVED'
) OT

WHERE W.WorkDate >= '2026-12-01'
  AND W.WorkDate < '2027-01-01'

GROUP BY
    W.EmployeeID,
    W.WorkDate,
    W.ScheduleID,
    W.ScheduleStatus,
    S.StartTime,
    S.BreakMinutes,
    S.LateGraceMinutes,
    OT.OvertimeMinutes;
GO

select * from WorkSchedules