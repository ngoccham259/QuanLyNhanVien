using QuanLyNhanVien.Forms.Controls;
using QuanLyNhanVien.Models;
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
        public EmployeeInformation()
        {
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

            reload(1);
        }

        private void loadAttendanceSummary(int EmployeeId)
        {
            SummaryAttendance summaryAttendance = attendanceEmployeeRepository.getSummaryAttendance(EmployeeId);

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
            List<EmployeeAttendance> attendances =
                attendanceEmployeeRepository.getEmployeeAttendanceById(EmployeeId);

            // 2. Chuyển List thành Dictionary để tìm dữ liệu theo ngày nhanh hơn
            Dictionary<DateOnly, EmployeeAttendance> attendanceDict =
                attendances.ToDictionary(x => x.Date);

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

                if (column == 5 || column == 6)
                {
                    attendanceControl.setLblDayColor();
                }

                if (attendanceDict.TryGetValue(currentDate, out EmployeeAttendance attendance))
                {
                    attendanceControl.SetData(attendance.CheckInTime, attendance.CheckOutTime, day, attendance.Status);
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
                reload(1);
            }
        }

        private void cboYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMonth.SelectedItem != null &&
                cboYear.SelectedItem != null)
            {
                reload(1);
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
    }
}
