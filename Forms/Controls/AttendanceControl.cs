using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using QuanLyNhanVien.Forms;

namespace QuanLyNhanVien.Forms.Controls
{
    public partial class AttendanceControl : UserControl
    {
        public event EventHandler AttendanceClicked;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int EmployeeId { get; set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateOnly AttendanceDate { get; set; }

        public AttendanceControl()
        {
            InitializeComponent();
            tlpTable.SetColumnSpan(lblCheckIn, 2);
            tlpTable.SetColumnSpan(lblCheckOut, 2);
            foreach (Control control in tlpTable.Controls)
            {
                control.Click += (s, e) =>
                    AttendanceClicked?.Invoke(this, EventArgs.Empty);
            }
        }


        public void setLblDayColor()
        {
            lblDay.ForeColor = Color.Red;
        }

        private void lblControlDateTime_Click(object sender, EventArgs e)
        {

        }

        private void lblControlCheckOut_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblControlCheckOutTime_Click(object sender, EventArgs e)
        {

        }

        public void SetData(TimeOnly? checkIn, TimeOnly? checkOut, int day, string status)
        {
            lblDay.Text = day.ToString();

            lblCheckIn.Text = checkIn.HasValue
                ? $"C-in: {checkIn.Value:HH:mm}"
                : "C-in: --";

            lblCheckOut.Text = checkOut.HasValue
                ? $"C-out: {checkOut.Value:HH:mm}"
                : "C-out: --";

            lblStatus.Text = status != null ? status : "";
        }

        private void lblControlCheckIn_Click(object sender, EventArgs e)
        {

        }

        private void lblCheckIn_Click(object sender, EventArgs e)
        {

        }

        private void lblDay_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }
    }
}
