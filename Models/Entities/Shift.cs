using System;
using System.Collections.Generic;

namespace QuanLyNhanVien.Models.Entities;

public partial class Shift
{
    public int ShiftId { get; set; }

    public string ShiftCode { get; set; } = null!;

    public string ShiftName { get; set; } = null!;

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int BreakMinutes { get; set; }

    public int LateGraceMinutes { get; set; }

    public int EarlyLeaveGraceMinutes { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<WorkSchedule> WorkSchedules { get; set; } = new List<WorkSchedule>();
}
