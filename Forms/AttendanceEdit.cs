using QuanLyNhanVien.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyNhanVien.Forms
{
    public partial class AttendanceEdit : Form
    {
        private AttendanceService attendanceService = new AttendanceService();
        private int EmployeeId;
        private DateOnly Date;

        public AttendanceEdit(int employeeId, DateOnly date)
        {
            EmployeeId = employeeId;
            Date = date;
            InitializeComponent();
        }

        private void btnCancer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn trạng thái chấm công!");
                return;
            }

            if (tpkIn.Value > tpkOut.Value)
            {
                MessageBox.Show("Giờ vào không được lớn hơn giờ ra!");
                return;
            }


            attendanceService.updateAttendance(
                EmployeeId, Date, tpkIn.Value, tpkOut.Value, cmbStatus.SelectedItem.ToString()
            );
        }

        private void AttendanceEdit_Load(object sender, EventArgs e)
        {
            
        }
    }
}
