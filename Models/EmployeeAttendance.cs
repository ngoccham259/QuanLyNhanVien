using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyNhanVien.Models
{
    internal class EmployeeAttendance
    {
        public DateOnly Date {  get; set; }
        public TimeOnly? CheckInTime { get; set; }
        public TimeOnly? CheckOutTime { get; set; }

        public int RegularMinute { get; set; }
        public int OvertimeMinute { get; set; }
        public int LateMinute { get; set; }

        public string Status { get; set; }
    }
}
