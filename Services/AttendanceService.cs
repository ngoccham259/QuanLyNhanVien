using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Data;
using QuanLyNhanVien.Models.Entities;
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
                var ecs = context.EmploymentContracts
                    .Where(ec => ec.EmployeeId == EmployeeId)
                    .Select(ec => new
                    {
                        ec.StartDate,
                        ec.EndDate
                    })
                    .ToList();

                if (ecs.Count <= 0)
                {
                    MessageBox.Show("Nhân Viên Không Có Hợp Đồng");
                    return;
                }

                bool contractActive = ecs.Any(ec =>
                    Date >= ec.StartDate &&
                    (ec.EndDate == null || Date <= ec.EndDate)
                );

                if (!contractActive)
                {
                    MessageBox.Show("Nhân sự không có hợp đồng làm việc vào ngày này");
                    return;
                }

                var attendance = context.AttendanceDailySummaries
                    .FirstOrDefault(a =>
                        a.EmployeeId == EmployeeId &&
                        a.WorkDate == Date);

                if (attendance == null)
                {
                    context.AttendanceDailySummaries.Add(
                        new AttendanceDailySummary
                        {
                            EmployeeId = EmployeeId,
                            WorkDate = Date,
                            FirstIn = FirstIn,
                            LastOut = LastOut,
                            AttendanceStatus = Status
                        }
                    );
                }
                else
                {
                    attendance.FirstIn = FirstIn;
                    attendance.LastOut = LastOut;
                    attendance.AttendanceStatus = Status;

                }
                context.SaveChanges();
                MessageBox.Show("Thay Đổi Thành Công");
                return;
            }
        }
    }
}
