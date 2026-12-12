using System;
using System.Collections.Generic;

namespace QuanLyNhanVien.Models.Entities;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string EmployeeCode { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string? Gender { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? EmpAddress { get; set; }

    public int? DepartmentId { get; set; }

    public int? PositionId { get; set; }

    public string EmploymentStatus { get; set; } = null!;

    public virtual ICollection<AttendanceDailySummary> AttendanceDailySummaries { get; set; } = new List<AttendanceDailySummary>();

    public virtual ICollection<AttendanceLog> AttendanceLogs { get; set; } = new List<AttendanceLog>();

    public virtual Department? Department { get; set; }

    public virtual ICollection<EmploymentContract> EmploymentContracts { get; set; } = new List<EmploymentContract>();

    public virtual ICollection<KhenThuongKyLuat> KhenThuongKyLuats { get; set; } = new List<KhenThuongKyLuat>();

    public virtual ICollection<OvertimeRecord> OvertimeRecordApprovedByNavigations { get; set; } = new List<OvertimeRecord>();

    public virtual ICollection<OvertimeRecord> OvertimeRecordEmployees { get; set; } = new List<OvertimeRecord>();

    public virtual ICollection<Payroll> Payrolls { get; set; } = new List<Payroll>();

    public virtual Position? Position { get; set; }

    public virtual ICollection<WorkSchedule> WorkSchedules { get; set; } = new List<WorkSchedule>();
}
