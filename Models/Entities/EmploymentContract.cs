using System;
using System.Collections.Generic;

namespace QuanLyNhanVien.Models.Entities;

public partial class EmploymentContract
{
    public int ContractId { get; set; }

    public int EmployeeId { get; set; }

    public decimal? MonthlySalary { get; set; }

    public decimal? StandardWorkDays { get; set; }

    public decimal StandardHoursPerDay { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public bool IsActive { get; set; }

    public string? Notes { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<Payroll> Payrolls { get; set; } = new List<Payroll>();
}
