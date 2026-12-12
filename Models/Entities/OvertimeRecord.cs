using System;
using System.Collections.Generic;

namespace QuanLyNhanVien.Models.Entities;

public partial class OvertimeRecord
{
    public long OvertimeId { get; set; }

    public int EmployeeId { get; set; }

    public DateOnly WorkDate { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public int ApprovedMinutes { get; set; }

    public decimal OvertimeMultiplier { get; set; }

    public string OvertimeStatus { get; set; } = null!;

    public int? ApprovedBy { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public string? Reason { get; set; }

    public virtual Employee? ApprovedByNavigation { get; set; }

    public virtual Employee Employee { get; set; } = null!;
}
