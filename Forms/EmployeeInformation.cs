using QuanLyNhanVien.Forms.Controls;
using QuanLyNhanVien.Models;
using QuanLyNhanVien.Models.Entities;
using QuanLyNhanVien.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyNhanVien.Forms
{
    public partial class EmployeeInformation : Form
    {
        private AttendanceEmployeeRepository attendanceEmployeeRepository = new AttendanceEmployeeRepository();
        private DateTime currentTime = DateTime.Today;

        private int EmpId;
        public EmployeeInformation(int EmployeeId)
        {
            EmpId = EmployeeId;
            InitializeComponent();
            SetupCalendar();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblEmployeeStatus_Click(object sender, EventArgs e)
        {

        }

        private void EmployeeInformation_Load(object sender, EventArgs e)
        {
            // Tháng
            for (int month = 1; month <= 12; month++)
            {
                cboMonth.Items.Add(month);
            }

            // Năm
            for (int year = 2020; year <= 2035; year++)
            {
                cboYear.Items.Add(year);
            }

            cboMonth.SelectedItem = DateTime.Today.Month;
            cboYear.SelectedItem = DateTime.Today.Year;

            reload(EmpId);
        }

        private void loadAttendanceSummary(int EmployeeId)
        {
            DateTime tmpDate = new DateTime((int)cboYear.SelectedItem, (int)cboMonth.SelectedItem, 1);

            SummaryAttendance summaryAttendance = attendanceEmployeeRepository.getSummaryAttendance(EmployeeId, tmpDate);

            lblAttendanceTotalInTimeDays.Text = "Đúng giờ: " + summaryAttendance.InTimeDays;
            lblAttendanceTotalLateDays.Text = "Đi muộn: " + summaryAttendance.LateDays;
            lblAttendanceTotalLeaveDays.Text = "Không Phép: " + summaryAttendance.LeaveDays;
            lblAttendanceTotaWorkDays.Text = "Ngày Làm Việc: " + summaryAttendance.WorkDays;
        }
        private void loadCalendar(int EmployeeId)
        {
            while (tlpCelendar.Controls.Count > 7)
            {
                Control control = tlpCelendar.Controls[7];
                tlpCelendar.Controls.RemoveAt(7);
                control.Dispose();
            }

            int month = (int)cboMonth.SelectedItem;
            int year = (int)cboYear.SelectedItem;

            // 1. Truy vấn dữ liệu chấm công
            List<AttendanceDailySummary> attendances =
                attendanceEmployeeRepository.getEmployeeAttendanceById(EmployeeId, year, month);

            // 2. Chuyển List thành Dictionary để tìm dữ liệu theo ngày nhanh hơn
            Dictionary<DateOnly, AttendanceDailySummary> attendanceDict =
                attendances.ToDictionary(x => x.WorkDate);

            DateTime firstDay = new DateTime(year, month, 1);

            // Chuyển Sunday = 0 thành Monday = 0
            int startDay = ((int)firstDay.DayOfWeek + 6) % 7;

            int daysInMonth = DateTime.DaysInMonth(year, month);

            for (int day = 1; day <= daysInMonth; day++)
            {
                int index = startDay + day - 1;

                int column = index % 7;
                int row = index / 7 + 1;

                DateOnly currentDate = new DateOnly(year, month, day);

                AttendanceControl attendanceControl = new AttendanceControl();
                attendanceControl.Dock = DockStyle.Fill;

                // Lưu thông tin để sử dụng khi click
                attendanceControl.EmployeeId = EmployeeId;
                attendanceControl.AttendanceDate = currentDate;
                attendanceControl.Click += AttendanceControl_Click;
                attendanceControl.AttendanceClicked += AttendanceControl_Click;

                if (column == 5 || column == 6)
                {
                    attendanceControl.setLblDayColor();
                }

                if (attendanceDict.TryGetValue(currentDate, out AttendanceDailySummary attendance))
                {
                    attendanceControl.SetData(
                        attendance.FirstIn.HasValue
                            ? TimeOnly.FromDateTime(attendance.FirstIn.Value)
                            : null,

                        attendance.LastOut.HasValue
                            ? TimeOnly.FromDateTime(attendance.LastOut.Value)
                            : null,

                        day,
                        attendance.AttendanceStatus
                    );
                }

                else
                {
                    attendanceControl.SetData(null, null, day, null);
                }

                tlpCelendar.Controls.Add(attendanceControl, column, row);
            }

        }

        private void cboMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMonth.SelectedItem != null &&
                cboYear.SelectedItem != null)
            {
                reload(EmpId);
            }
        }

        private void cboYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMonth.SelectedItem != null &&
                cboYear.SelectedItem != null)
            {
                reload(EmpId);
            }
        }

        private void SetupCalendar()
        {
            tlpCelendar.ColumnStyles.Clear();
            tlpCelendar.RowStyles.Clear();

            // Chia đều 7 cột
            for (int i = 0; i < 7; i++)
            {
                tlpCelendar.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 100f / 7)
                );
            }

            // Chia đều 7 hàng
            for (int i = 0; i < 7; i++)
            {
                tlpCelendar.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 100f / 7)
                );
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void reload(int employeeId)
        {
            loadCalendar(employeeId);
            loadAttendanceSummary(employeeId);
        }

        private void tlpCelendar_DoubleClick(object sender, EventArgs e)
        {
            //TableLayoutPanelCellPosition cell =
            //tlpCelendar.GetCellPosition(e.Location);

            //int column = cell.Column;
            //int row = cell.Row;
        }

        private void tlpCelendar_Click(object sender, EventArgs e)
        {

        }

        private void AttendanceControl_Click(object sender, EventArgs e)
        {
            if (sender is not AttendanceControl control)
                return;

            using (AttendanceEdit form = new AttendanceEdit(
                control.EmployeeId,
                control.AttendanceDate))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    loadCalendar(control.EmployeeId);
                    loadAttendanceSummary(control.EmployeeId);
                }
            }
        }
    }
}
