using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyNhanVien.Models
{
    internal class SummaryAttendance
    {
        public int WorkDays { get; set; }
        public int LateDays { get; set; }
        public int LeaveDays { get; set; }
        public int InTimeDays { get; set; }
    }
}
