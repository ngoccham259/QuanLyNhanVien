using QuanLyNhanVien.Data;
using QuanLyNhanVien.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace QuanLyNhanVien.Repositories
{

    
    internal class AttendanceEmployeeRepository
    {
        private ConnectionFactory connectionFactory = new ConnectionFactory();

        public List<EmployeeAttendance> getEmployeeAttendanceById(int employeeId)
        {
            List<EmployeeAttendance> employeeAttendances = new List<EmployeeAttendance>();

            string query = @"
                SELECT
                A.WorkDate,
                A.FirstIn,
                A.LastOut,
                A.RegularMinutes,
                A.LateMinutes,
                A.AttendanceStatus,
                A.OvertimeMinutes
                FROM AttendanceDailySummaries A
                WHERE A.EmployeeID = @EmployeeId;
            ";

            using (SqlConnection conn = connectionFactory.GetSqlConnection())
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@EmployeeId", employeeId);

                    conn.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            EmployeeAttendance employeeAttendance = new EmployeeAttendance
                            {
                                Date = DateOnly.FromDateTime((DateTime)reader["WorkDate"]),
                                CheckInTime = reader["FirstIn"] == DBNull.Value
                                    ? null
                                    : TimeOnly.FromDateTime((DateTime)reader["FirstIn"]),

                                                                CheckOutTime = reader["LastOut"] == DBNull.Value
                                    ? null
                                    : TimeOnly.FromDateTime((DateTime)reader["LastOut"]),
                                RegularMinute = (int)reader["RegularMinutes"],
                                LateMinute = (int)reader["LateMinutes"],
                                OvertimeMinute = (int)reader["OvertimeMinutes"],
                                Status = reader["AttendanceStatus"].ToString()
                            };

                            employeeAttendances.Add(employeeAttendance);
                        }
           
                    }

                }
                return employeeAttendances;
            }
        }

        public SummaryAttendance getSummaryAttendance(int employeeId)
        {
            SummaryAttendance summaryAttendance;

            string query = @"
            SELECT
                COUNT(
                    CASE
                        WHEN A.AttendanceStatus <> 'DAY_OFF' THEN 1
                    END
                ) AS TotalWorkDays,
                COUNT(
                    CASE
                        WHEN A.AttendanceStatus = 'LATE' THEN 1
                    END
                ) AS TotalLateDays,
                COUNT(
                    CASE
                        WHEN A.AttendanceStatus = 'LEAVE' THEN 1
                    END
                ) AS TotalLeaveDays,
                COUNT(
                    CASE
                        WHEN A.AttendanceStatus = 'PRESENT' THEN 1
                    END
                ) AS TotalInTimeDays
            FROM AttendanceDailySummaries A WHERE A.EmployeeId = @EmployeeId;";

            using (SqlConnection conn = connectionFactory.GetSqlConnection())
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@EmployeeId", employeeId);
                    conn.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        reader.Read();
                        summaryAttendance = new SummaryAttendance
                        {
                            InTimeDays = (int)reader["TotalInTimeDays"],
                            WorkDays = (int)reader["TotalWorkDays"],
                            LateDays = (int)reader["TotalLateDays"],
                            LeaveDays = (int)reader["TotalLeaveDays"]
                        };
                    }
                }
            }
            return summaryAttendance;
        }

    }
}
