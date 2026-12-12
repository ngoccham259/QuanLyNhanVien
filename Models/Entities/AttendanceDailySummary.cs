using System;
using System.Collections.Generic;

namespace QuanLyNhanVien.Models.Entities;

public partial class AttendanceDailySummary
{
    public long AttendanceSummaryId { get; set; }

    public int EmployeeId { get; set; }

    public DateOnly WorkDate { get; set; }

    public long? ScheduleId { get; set; }

    public DateTime? FirstIn { get; set; }

    public DateTime? LastOut { get; set; }

    public string AttendanceStatus { get; set; } = null!;

    public string? Note { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual WorkSchedule? Schedule { get; set; }
}
