using System;
using System.Collections.Generic;

namespace QuanLyNhanVien.Models.Entities;

public partial class AttendanceLog
{
    public long AttendanceLogId { get; set; }

    public int EmployeeId { get; set; }

    public DateTime PunchTime { get; set; }

    public string? PunchType { get; set; }

    public virtual Employee Employee { get; set; } = null!;
}
