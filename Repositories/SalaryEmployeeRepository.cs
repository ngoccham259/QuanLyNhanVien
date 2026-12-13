using Microsoft.Data.SqlClient;
using QuanLyNhanVien.Data;
using QuanLyNhanVien.Forms;
using QuanLyNhanVien.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace QuanLyNhanVien.Repositories
{
    internal class SalaryEmployeeRepository
    {
        #region Query
        const string query = @"WITH Attendance AS
            (
                SELECT
                    A.EmployeeID,

                    COUNT(CASE
                        WHEN A.AttendanceStatus IN ('PRESENT', 'LATE')
                        THEN 1
                    END) AS TotalPresentDays,

                    COUNT(CASE
                        WHEN A.AttendanceStatus = 'ABSENT'
                        THEN 1
                    END) AS TotalAbsentDays,

                    COUNT(CASE
                        WHEN A.AttendanceStatus = 'LEAVE'
                        THEN 1
                    END) AS TotalLeaveDays,

                    COUNT(CASE
                        WHEN A.AttendanceStatus = 'MISSING_PUNCH'
                        THEN 1
                    END) AS TotalMissingPunchDays

                FROM dbo.AttendanceDailySummaries A

                WHERE A.WorkDate >= @StartDate
                  AND A.WorkDate < DATEADD(DAY, 1, @EndDate)

                GROUP BY A.EmployeeID
            ),

            -- 2. Tổng hợp dữ liệu tăng ca
            Overtime AS
            (
                SELECT
                    O.EmployeeID,

                    SUM(O.ApprovedMinutes) AS TotalOvertimeMinutes,

                    SUM(
                        O.ApprovedMinutes * O.OvertimeMultiplier
                    ) AS WeightedOvertimeMinutes

                FROM dbo.OvertimeRecords O

                WHERE O.WorkDate >= @StartDate
                  AND O.WorkDate < DATEADD(DAY, 1, @EndDate)
                  AND O.OvertimeStatus = 'APPROVED'

                GROUP BY O.EmployeeID
            ),

            -- 3. Tổng hợp quyết định khen thưởng / kỷ luật
            Discipline AS
            (
                SELECT
                    K.MaNV AS EmployeeID,

                    STRING_AGG(
                        CASE
                            WHEN L.PhanLoai = 'KT'
                            THEN CAST(K.MaQD AS NVARCHAR(MAX))
                        END,
                        ','
                    ) AS BonusIDs,

                    STRING_AGG(
                        CASE
                            WHEN L.PhanLoai = 'KL'
                            THEN CAST(K.MaQD AS NVARCHAR(MAX))
                        END,
                        ','
                    ) AS DisciplineIDs,

                    STRING_AGG(
                        CONCAT(
                            K.SoQD,
                            ' - ',
                            L.TenLoai,
                            ' - ',
                            K.LyDo,
                            ' - ',
                            FORMAT(K.SoTien, 'N0'),
                            ' VND'
                        ),
                        CHAR(10)
                    ) AS DisciplineDetails,

                    SUM(
                        CASE
                            WHEN L.PhanLoai = 'KT' THEN K.SoTien
                            ELSE 0
                        END
                    ) AS TotalBonus,

                    SUM(
                        CASE
                            WHEN L.PhanLoai = 'KL' THEN K.SoTien
                            ELSE 0
                        END
                    ) AS TotalDisciplineDeduction

                FROM dbo.KhenThuongKyLuat K

                INNER JOIN dbo.LoaiKTKL L
                    ON L.MaLoai = K.MaLoai

                WHERE K.ThangApDung = MONTH(@StartDate)
                  AND K.NamApDung = YEAR(@StartDate)
                  AND K.TrangThai = N'Đã duyệt'

                GROUP BY K.MaNV
            )

            -- 4. Truy vấn dữ liệu lương nhân viên
            SELECT
                E.EmployeeID,
                E.EmployeeCode,
                E.FullName,

                C.ContractID,
                C.MonthlySalary,
                C.StandardWorkDays,
                C.StandardHoursPerDay,

                -- Chấm công
                ISNULL(A.TotalPresentDays, 0) AS TotalPresentDays,
                ISNULL(A.TotalAbsentDays, 0) AS TotalAbsentDays,
                ISNULL(A.TotalLeaveDays, 0) AS TotalLeaveDays,
                ISNULL(A.TotalMissingPunchDays, 0) AS TotalMissingPunchDays,

                -- Tăng ca
                ISNULL(O.TotalOvertimeMinutes, 0) AS TotalOvertimeMinutes,
                ISNULL(O.WeightedOvertimeMinutes, 0) AS WeightedOvertimeMinutes,

                -- Khen thưởng / kỷ luật
                ISNULL(D.BonusIDs, N'') AS BonusIDs,
                ISNULL(D.DisciplineIDs, N'') AS DisciplineIDs,

                ISNULL(D.TotalBonus, 0) AS TotalBonus,
                ISNULL(D.TotalDisciplineDeduction, 0) AS TotalDisciplineDeduction,

                ISNULL(D.DisciplineDetails, N'') AS DisciplineDetails

            FROM dbo.Employees E
            INNER JOIN dbo.EmploymentContracts C
                ON C.EmployeeID = E.EmployeeID
                AND C.StartDate <= @StartDate
                AND (C.EndDate IS NULL OR C.EndDate >= @EndDate)
                AND C.IsActive = 1

            LEFT JOIN Attendance A
                ON A.EmployeeID = E.EmployeeID

            LEFT JOIN Overtime O
                ON O.EmployeeID = E.EmployeeID

            LEFT JOIN Discipline D
                ON D.EmployeeID = E.EmployeeID
            WHERE E.EmploymentStatus <> 'TERMINATED'
            ORDER BY E.EmployeeCode;";
        #endregion
        private ConnectionFactory connectionFactory = new ConnectionFactory();

        public List<EmployeeSalary> GetEmployeeSalaries(DateTime date) {
            List<EmployeeSalary> employeeSalaries = new List<EmployeeSalary>();
            using (SqlConnection conn = connectionFactory.GetSqlConnection())
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.Add("@StartDate", SqlDbType.Date).Value = new DateTime(date.Year, date.Month, 1);
                    command.Parameters.Add("@EndDate", SqlDbType.Date).Value = new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));
                    conn.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read()) {
                            EmployeeSalary employeeSalary = new EmployeeSalary
                            {
                                Code = reader["EmployeeCode"].ToString(),
                                Name = reader["FullName"].ToString(),
                                EmpId = Convert.ToInt32(reader["EmployeeID"]),
                                //MonthlySalary = Convert.ToDouble(reader["MonthlySalary"]),
                                MonthlySalary = Convert.ToDouble(reader["MonthlySalary"]),
                                //StandardDays = Convert.ToInt32(reader["StandardWorkDays"]),
                                StandardDays = Convert.ToInt32(reader["StandardWorkDays"]),
                                StandardHours = Convert.ToInt32(reader["StandardHoursPerDay"]),
                                PresentDay = Convert.ToInt32(reader["TotalPresentDays"]),
                                AbsentDay = Convert.ToInt32(reader["TotalAbsentDays"]),
                                LeaveDay = Convert.ToInt32(reader["TotalLeaveDays"]),
                                MissingPunchDay = Convert.ToInt32(reader["TotalMissingPunchDays"]),
                                Promotion = Convert.ToDouble(reader["TotalBonus"]),
                                Deduction = Convert.ToDouble(reader["TotalDisciplineDeduction"]),
                                Note = reader["DisciplineDetails"].ToString(),
                                ContractId = Convert.ToInt32(reader["ContractID"]),
                                OvertimeMinutes = Convert.ToInt32(reader["TotalOvertimeMinutes"]),
                                WeightedOvertime = Convert.ToDouble(reader["WeightedOvertimeMinutes"]),
                                PromotionDisciplines = reader["BonusIDs"] == DBNull.Value
                                || string.IsNullOrWhiteSpace(reader["BonusIDs"].ToString())
                                    ? new List<int>()
                                    : reader["BonusIDs"].ToString()
                                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(x => int.Parse(x.Trim()))
                                        .ToList(),
                                DeductionDisciplines = reader["DisciplineIDs"] == DBNull.Value
                                || string.IsNullOrWhiteSpace(reader["DisciplineIDs"].ToString())
                                    ? new List<int>()
                                    : reader["DisciplineIDs"].ToString()
                                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(x => int.Parse(x.Trim()))
                                        .ToList()
                            };

                            employeeSalaries.Add(employeeSalary);
                        }
                    }
                }
            }
            return employeeSalaries;
        }
    }
}
