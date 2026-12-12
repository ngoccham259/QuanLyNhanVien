using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyNhanVien.Services
{
    internal class AttendanceService
    {
        private AppDbContextFactory AppDbContextFactory = new AppDbContextFactory();

        public void updateAttendance(int EmployeeId, DateOnly Date, DateTime FirstIn, DateTime LastOut, string Status)
        {
            using (var context = AppDbContextFactory.CreateDbContext())
            {
                var attendance = context.AttendanceDailySummaries
                    .FirstOrDefault(a =>
                        a.EmployeeId == EmployeeId &&
                        a.WorkDate == Date);

                attendance.FirstIn = FirstIn;
                attendance.LastOut = LastOut;
                attendance.AttendanceStatus = Status;

                context.SaveChanges();

                MessageBox.Show("Thay Đổi Thành Công");
                return;
            }
        }
    }
}
