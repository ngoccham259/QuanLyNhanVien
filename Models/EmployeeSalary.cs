using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace QuanLyNhanVien.Models
{
    public class EmployeeSalary
    {
        public int EmpId {  get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public double MonthlySalary { get; set; }
        public int StandardDays { get; set; }

        public int StandardHours { get; set; } = 8;
        public int AbsentDay { get; set; }
        public int PresentDay {  get; set; }
        public int LeaveDay {  get; set; }
        public int MissingPunchDay {  get; set; }
        public int OvertimeMinutes { get; set; }
        public double WeightedOvertime { get; set;  }

        public double NetSalary { get; set; }

        public double Deduction { get; set; } = 0;

        public double Promotion { get; set; } = 0;

        public string Note { get; set; } = "";

        public double OvertimeSalary {  get; set; }

        public double TotalPaidLeaveHours { get; set; }

        public List<int> PromotionDisciplines { get; set; }

        public List<int> DeductionDisciplines { get; set; }

        public int ContractId { get; set; }

        public void setData(double promotion, double deduc, string note) {
            this.Deduction = deduc;
            this.Note = note;
            this.Promotion = promotion;
        }
    }
}
