using QuanLyNhanVien.Forms.Controls;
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
        private DateTime currentTime = DateTime.Today;
        public EmployeeInformation()
        {
            InitializeComponent();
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

            loadCalendar();
        }

        private void loadCalendar()
        {
            while (tlpCelendar.Controls.Count > 7)
            {
                Control control = tlpCelendar.Controls[7];
                tlpCelendar.Controls.RemoveAt(7);
                control.Dispose();
            }

            int month = (int)cboMonth.SelectedItem;
            int year = (int)cboYear.SelectedItem;

            DateTime firstDay = new DateTime(year, month, 1);

            // Chuyển Sunday = 0 thành Monday = 0
            int startDay = ((int)firstDay.DayOfWeek + 6) % 7;

            int daysInMonth = DateTime.DaysInMonth(year, month);

            for (int day = 1; day <= daysInMonth; day++)
            {
                int index = startDay + day - 1;

                int column = index % 7;
                int row = index / 7 + 1;

                AttendanceControl attendanceControl = new AttendanceControl();
                attendanceControl.Dock = DockStyle.Fill;


                tlpCelendar.Controls.Add(attendanceControl, column, row);
            }

        }

        private void cboMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMonth.SelectedItem != null &&
                cboYear.SelectedItem != null)
            {
                loadCalendar();
            }
        }

        private void cboYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMonth.SelectedItem != null &&
                cboYear.SelectedItem != null)
            {
                loadCalendar();
            }
        }
    }
}
