using System;
using System.Collections.Generic;

namespace QuanLyNhanVien.Models.Entities;

public partial class WorkSchedule
{
    public long ScheduleId { get; set; }

    public int EmployeeId { get; set; }

    public DateOnly WorkDate { get; set; }

    public int? ShiftId { get; set; }

    public string ScheduleStatus { get; set; } = null!;

    public string? Notes { get; set; }

    public virtual ICollection<AttendanceDailySummary> AttendanceDailySummaries { get; set; } = new List<AttendanceDailySummary>();

    public virtual Employee Employee { get; set; } = null!;

    public virtual Shift? Shift { get; set; }
}
