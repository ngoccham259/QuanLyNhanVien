using QuanLyNhanVien.Forms;
using System;
using System.Collections.Generic;
using System.Text;
using QuanLyNhanVien.Models;
using QuanLyNhanVien.Repositories;
using System.Reflection.PortableExecutable;
using QuanLyNhanVien.Models.Entities;
using QuanLyNhanVien.Data;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace QuanLyNhanVien.Services
{
    internal class SalaryService
    {
        private AppDbContextFactory AppDbContextFactory = new AppDbContextFactory();
        private SalaryEmployeeRepository salaryEmployeeRepository = new SalaryEmployeeRepository();
        public List<EmployeeSalary> GetEmployeeSalaries(DateTime date)
        {
            return salaryEmployeeRepository.GetEmployeeSalaries(date);
        }
        public EmployeeSalary SalaryCalculating(EmployeeSalary es)
        {
            double overtimeSalary = es.WeightedOvertime / 60.0 * (es.MonthlySalary / (es.StandardDays * es.StandardHours));
            int workdays = es.LeaveDay + es.PresentDay;
            es.OvertimeSalary = overtimeSalary;
            double netSalary = es.MonthlySalary * ((double)workdays / es.StandardDays) + es.Promotion - es.Deduction + overtimeSalary;
            es.NetSalary = netSalary;
            return es;
        }

        public List<EmployeeSalary> SalariesCalculating(List<EmployeeSalary> ess)
        {
            for (int i = 0; i < ess.Count; i++)
            {
                ess[i] = SalaryCalculating(ess[i]);
            }
            return ess;
        }

        public void SalarySave(List<EmployeeSalary> employeeSalaries, int month, int year)
        {
            using (var context = AppDbContextFactory.CreateDbContext())
            {
                if (new DateOnly(year, month, DateTime.DaysInMonth(year, month))
                    > DateOnly.FromDateTime(DateTime.Today))
                {
                    MessageBox.Show("Không thể tạo bảng lương cho kỳ chưa kết thúc!");
                    return;
                }

                if (context.PayrollPeriods.Any(p =>
                    p.StartDate.Year == year &&
                    p.StartDate.Month == month
                )) {
                   MessageBox.Show("Kỳ lương tháng này đã tồn tại!");
                    return;
                }

                List<Payroll> payrolls = new List<Payroll>();

                foreach (EmployeeSalary es in employeeSalaries)
                {
                    List<PayrollDisciplineDetail> payrollDisciplineDetails = new List<PayrollDisciplineDetail>();

                    foreach (int i in es.DeductionDisciplines)
                    {
                        payrollDisciplineDetails.Add(new PayrollDisciplineDetail
                        {
                            MaQd = i
                        });
                    }


                    foreach (int i in es.PromotionDisciplines)
                    {
                        payrollDisciplineDetails.Add(new PayrollDisciplineDetail
                        {
                            MaQd = i
                        });
                    }

                    payrolls.Add(new Payroll
                    {
                        EmployeeId = es.EmpId,
                        ContractId = es.ContractId,
                        MonthlySalary = (decimal)es.MonthlySalary,
                        StandardWorkDays = es.StandardDays,
                        TotalWorkDays = es.PresentDay,
                        TotalLeaveDays = es.LeaveDay,
                        TotalAbsentDays = es.AbsentDay,
                        OvertimeHours = (decimal)es.WeightedOvertime,
                        OvertimePay = (decimal)es.OvertimeSalary,
                        PromotionTotal = (decimal)es.Promotion,
                        DeductionTotal = (decimal)es.Deduction,
                        CalculatedAt = DateTime.Now,
                        NetPay = (decimal)es.NetSalary,
                        PayrollDisciplineDetails = payrollDisciplineDetails,
                        Note = es.Note,
                    });
                }

                context.PayrollPeriods.Add(new PayrollPeriod
                {
                    PeriodName = "Trả lương tháng " + month + "/" + year,
                    StartDate = new DateOnly(year, month, 1),
                    EndDate = new DateOnly(year, month, DateTime.DaysInMonth(year, month)),
                    PayDate = new DateOnly(year, month, 1).AddMonths(1).AddDays(4),
                    PeriodStatus = "CALCULATED",
                    Payrolls = payrolls
                });
                context.SaveChanges();
                MessageBox.Show("Tạo Bảng Lương Thành Công");
            }
        }
    }
}
