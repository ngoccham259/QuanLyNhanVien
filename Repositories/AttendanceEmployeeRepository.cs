using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Data;
using QuanLyNhanVien.Models;
using QuanLyNhanVien.Models.Entities;
using System.Data;

namespace QuanLyNhanVien.Repositories
{

    
    internal class AttendanceEmployeeRepository
    {
        private AppDbContextFactory AppDbContextFactory = new AppDbContextFactory();

        public List<AttendanceDailySummary> getEmployeeAttendanceById(int employeeId, int year, int month)
        {
            List<AttendanceDailySummary> attendanceDailySummaries = new List<AttendanceDailySummary>();

            DateOnly startDate = new DateOnly(year, month, 1);
            DateOnly endDate = startDate.AddMonths(1);

            using (var context = AppDbContextFactory.CreateDbContext()) {
                List<AttendanceDailySummary> attendances = context.AttendanceDailySummaries
                .Where(a =>
                    a.EmployeeId == employeeId &&
                    a.WorkDate >= startDate &&
                    a.WorkDate < endDate)
                .Select(a => new AttendanceDailySummary
                {
                    WorkDate = a.WorkDate,
                    FirstIn = a.FirstIn,
                    LastOut = a.LastOut,
                    AttendanceStatus = a.AttendanceStatus
                })
                .ToList();
                attendanceDailySummaries = attendances;
            };
            return attendanceDailySummaries;
        }

        public SummaryAttendance getSummaryAttendance(int employeeId, DateTime workDate)
        {
      

            using (var context = AppDbContextFactory.CreateDbContext())
            {
                var result = context.AttendanceDailySummaries
                .Where(a =>
                    a.EmployeeId == employeeId &&
                    a.WorkDate.Month == workDate.Month &&
                    a.WorkDate.Year == workDate.Year)
                .GroupBy(a => 1)
                .Select(g => new
                {
                    TotalWorkDays = g.Count(a => a.AttendanceStatus != "DAY_OFF"),
                    TotalLateDays = g.Count(a => a.AttendanceStatus == "LATE"),
                    TotalLeaveDays = g.Count(a => a.AttendanceStatus == "LEAVE"),
                    TotalInTimeDays = g.Count(a => a.AttendanceStatus == "PRESENT")
                })
                .FirstOrDefault();

                return new SummaryAttendance
                {
                    WorkDays = result?.TotalWorkDays ?? 0,
                    LateDays = result?.TotalLateDays ?? 0,
                    LeaveDays = result?.TotalLeaveDays ?? 0,
                    InTimeDays = result?.TotalInTimeDays ?? 0
                };
            }
        }

    }
}
