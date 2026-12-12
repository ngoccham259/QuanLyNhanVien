using System;
using System.Collections.Generic;

namespace QuanLyNhanVien.Models.Entities;

public partial class PayrollDisciplineDetail
{
    public int PayrollDisciplineDetailId { get; set; }

    public int PayrollId { get; set; }

    public int MaQd { get; set; }

    public virtual KhenThuongKyLuat MaQdNavigation { get; set; } = null!;

    public virtual Payroll Payroll { get; set; } = null!;
}
