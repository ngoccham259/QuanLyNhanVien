using System;
using System.Collections.Generic;

namespace QuanLyNhanVien.Models.Entities;

public partial class PayrollPeriod
{
    public int PayrollPeriodId { get; set; }

    public string PeriodName { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public DateOnly? PayDate { get; set; }

    public string PeriodStatus { get; set; } = null!;

    public virtual ICollection<Payroll> Payrolls { get; set; } = new List<Payroll>();
}
