using System;
using System.Collections.Generic;

namespace QuanLyNhanVien.Models.Entities;

public partial class Payroll
{
    public int PayrollId { get; set; }

    public int PayrollPeriodId { get; set; }

    public int EmployeeId { get; set; }

    public int ContractId { get; set; }

    public decimal MonthlySalary { get; set; }

    public decimal? StandardWorkDays { get; set; }

    public int? TotalWorkDays { get; set; }

    public int? TotalLeaveDays { get; set; }

    public int? TotalAbsentDays { get; set; }

    public decimal OvertimeHours { get; set; }

    public decimal OvertimePay { get; set; }

    public decimal PromotionTotal { get; set; }

    public decimal DeductionTotal { get; set; }

    public decimal NetPay { get; set; }

    public string PayrollStatus { get; set; } = null!;

    public DateTime? CalculatedAt { get; set; }

    public string? Note { get; set; }

    public virtual EmploymentContract Contract { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<PayrollDisciplineDetail> PayrollDisciplineDetails { get; set; } = new List<PayrollDisciplineDetail>();

    public virtual PayrollPeriod PayrollPeriod { get; set; } = null!;
}
