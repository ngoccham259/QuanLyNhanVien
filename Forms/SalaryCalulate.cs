using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using QuanLyNhanVien.Models;
using QuanLyNhanVien.Services;
using System.Linq;
using QuanLyNhanVien.Data;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;

namespace QuanLyNhanVien.Forms
{
    public partial class SalaryCalulate : Form
    {
        private SalaryService salaryService = new SalaryService();
        private List<EmployeeSalary> employeeSalaries = new List<EmployeeSalary>();
        private AppDbContextFactory appDbContextFactor = new AppDbContextFactory();
        public SalaryCalulate()
        {
            InitializeComponent();
        }

        private void T_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (employeeSalaries.Count == 0 || e.RowIndex < 0) return;

            SalaryInformation salaryInformation = new SalaryInformation(employeeSalaries.Where(es => es.Code == dgvSalary.Rows[e.RowIndex].Cells["clmEmpCode"].Value)
                                                                            .FirstOrDefault());
            salaryInformation.ShowDialog();

        }

        private void cmbYear_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void SalaryCalulate_Load(object sender, EventArgs e)
        {
            for (int month = 1; month <= 12; month++)
            {
                cmbMonth.Items.Add(month);
            }
            for (int year = 2020; year <= 2035; year++)
            {
                cmbYear.Items.Add(year);
            }

            dgvSalary.AutoGenerateColumns = false;

            cmbMonth.SelectedItem = DateTime.Today.Month;
            cmbYear.SelectedItem = DateTime.Today.Year;

            dgvSalary.Columns["clmEmpCode"].DataPropertyName = "Code";
            dgvSalary.Columns["clnEmpName"].DataPropertyName = "Name";
            dgvSalary.Columns["clntotalSalary"].DataPropertyName = "NetSalary";
            dgvSalary.Columns["clnSalaryBase"].DataPropertyName = "MonthlySalary";
            dgvSalary.Columns["clnWeightHour"].DataPropertyName = "OvertimeSalary";
            dgvSalary.Columns["clnPromotion"].DataPropertyName = "Promotion";
            dgvSalary.Columns["clnDeduction"].DataPropertyName = "Deduction";

            dgvSalary.Columns["clntotalSalary"].DefaultCellStyle.Format = "N2";
            dgvSalary.Columns["clnSalaryBase"].DefaultCellStyle.Format = "N2";
            dgvSalary.Columns["clnWeightHour"].DefaultCellStyle.Format = "N2";
            dgvSalary.Columns["clnPromotion"].DefaultCellStyle.Format = "N2";
            dgvSalary.Columns["clnDeduction"].DefaultCellStyle.Format = "N2";
        }

        private void reload()
        {
            if (cmbYear.SelectedItem == null ||
                cmbMonth.SelectedItem == null)
                return;

            int year = Convert.ToInt32(cmbYear.SelectedItem);
            int month = Convert.ToInt32(cmbMonth.SelectedItem);

            DateTime date = new DateTime(year, month, 1);

            employeeSalaries = salaryService.SalariesCalculating(
                salaryService.GetEmployeeSalaries(date));

            dgvSalary.DataSource = null;
            dgvSalary.DataSource = employeeSalaries;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            reload();
        }

        private void buttonConfirm_Click(object sender, EventArgs e)
        {
            if (employeeSalaries.Count == 0)
            {
                MessageBox.Show("Không có nhân viên");
                return;
            }

            DialogResult result = MessageBox.Show(
               $"Bạn có chắc chắn muốn tạo bảng lương tháng {cmbMonth.SelectedItem}/{cmbYear.SelectedItem} không?",
               "Xác nhận tạo bảng lương",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                salaryService.SalarySave(
                    employeeSalaries,
                    Convert.ToInt32(cmbMonth.SelectedItem),
                    Convert.ToInt32(cmbYear.SelectedItem)
                );
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var searched = employeeSalaries.Where(es => es.Name.Contains(txtSearch.Text)).ToList();

            dgvSalary.DataSource = null;
            dgvSalary.DataSource = searched;
        }

        private void btnViewSalary_Click(object sender, EventArgs e)
        {
            using (var context = appDbContextFactor.CreateDbContext())
            {
                bool isPayPeriodExist =  context.PayrollPeriods
                    .Any(pp => pp.StartDate.Month == (int)cmbMonth.SelectedItem && pp.StartDate.Year == (int)cmbYear.SelectedItem);

                if (!isPayPeriodExist)
                {
                    MessageBox.Show("Bảng Lương Tháng Này Chưa Tồn Tại");
                    return;
                }

                List<EmployeeSalary> esList = context.PayrollPeriods
                    .Where(
                        pp => pp.StartDate.Month == (int)cmbMonth.SelectedItem && pp.StartDate.Year == (int)cmbYear.SelectedItem
                    ).Join(
                        context.Payrolls,
                        pp => pp.PayrollPeriodId,
                        p => p.PayrollPeriodId,
                        (pp, p) => new { pp, p }
                    ).Join(
                        context.Employees,
                        x => x.p.EmployeeId,
                        e => e.EmployeeId,
                        (x, e) => new { x, e}
                    ).Join(
                        context.EmploymentContracts,
                        z => z.e.EmployeeId,
                        ec => ec.EmployeeId,
                        (z, ec) => new { z, ec }
                    ).Select(w => new EmployeeSalary
                    {
                        EmpId = w.z.e.EmployeeId,
                        Code = w.z.e.EmployeeCode,
                        Name = w.z.e.FullName,
                        MonthlySalary = (double)w.ec.MonthlySalary,
                        StandardDays = (int)w.ec.StandardWorkDays,
                        StandardHours = (int)w.ec.StandardHoursPerDay,
                        AbsentDay = (int)w.z.x.p.TotalAbsentDays,
                        PresentDay = (int)w.z.x.p.TotalWorkDays,
                        LeaveDay = (int)w.z.x.p.TotalLeaveDays,
                        MissingPunchDay = 0,
                        OvertimeMinutes = (int)w.z.x.p.OvertimeHours,
                        WeightedOvertime = 0,
                        OvertimeSalary = (double)w.z.x.p.OvertimePay,
                        NetSalary = (double)w.z.x.p.NetPay,
                        Deduction = (double)w.z.x.p.DeductionTotal,
                        Promotion = (double)w.z.x.p.PromotionTotal,
                        Note = w.z.x.p.Note
                    }
                    ).ToList();

                employeeSalaries = esList;

                dgvSalary.DataSource = null;
                dgvSalary.DataSource = employeeSalaries;
            }
        }
    }
}
