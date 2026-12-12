using QuanLyNhanVien.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyNhanVien.Forms
{
    public partial class SalaryInformation : Form
    {
        private EmployeeSalary employeeSalary;
        public SalaryInformation(EmployeeSalary employeeSalary)
        {
            InitializeComponent();
            this.employeeSalary = employeeSalary;
        }

        private void SalaryInformation_Load(object sender, EventArgs e)
        {
            lblEmpCode.Text = employeeSalary.Code;
            lblEmpName.Text = employeeSalary.Name;

            lblTotalStandarWorkDays.Text = employeeSalary.StandardDays.ToString();
            lblTotalLeaveDays.Text = employeeSalary.LeaveDay.ToString();
            lblTotalPresentDays.Text = employeeSalary.PresentDay.ToString();
            lblTotalAbsentDays.Text = employeeSalary.AbsentDay.ToString();

            lblStandarSalary.Text = employeeSalary.MonthlySalary.ToString("N2");

            lblOvertimeMinutes.Text = employeeSalary.OvertimeMinutes.ToString("N2");
            lblWeightedOvertime.Text = employeeSalary.WeightedOvertime.ToString("N2");
            lblOvertimeSalary.Text = employeeSalary.OvertimeSalary.ToString("N2");

            lblPromotion.Text = employeeSalary.Promotion.ToString("N2");
            lblDeduction.Text = employeeSalary.Deduction.ToString("N2");
            lblNote.Text = employeeSalary.Note.ToString();
            lblTotalSalary.Text = employeeSalary.NetSalary.ToString("N2");
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
