using Microsoft.Data.SqlClient;
using QuanLyNhanVien.Data;
using QuanLyNhanVien.Models;

namespace QuanLyNhanVien.Repositories
{
    internal class EmployeeRepository
    {
        private ConnectionFactory connectionFactory = new ConnectionFactory();

        public EmployeeInformation getEmployeeInformation(string employeeCode)
        {
            EmployeeInformation employeeInformation;

            string query = @"
                SELECT
                    E.EmployeeID,
                    E.EmployeeCode,
                    E.FullName,
                    E.Gender,
                    E.Phone,
                    E.Email,
                    D.DepartmentName,
                    P.PositionName,
                    E.HireDate,
                    E.TerminationDate,
                    E.EmploymentStatus,
                    E.DateOfBirth
                FROM dbo.Employees E
                LEFT JOIN dbo.Departments D
                    ON E.DepartmentID = D.DepartmentID
                LEFT JOIN dbo.Positions P
                    ON E.PositionID = P.PositionID
                WHERE E.EmployeeCode LIKE @EmployeeCode;
            ";

            using (SqlConnection conn = connectionFactory.GetSqlConnection())
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@EmployeeCode", "%" +  employeeCode + "%");

                    conn.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        reader.Read();
                        employeeInformation = new EmployeeInformation
                        {
                            FullName = reader["FullName"].ToString(),
                            Code = reader["EmployeeCode"].ToString(),
                            gender = reader["Gender"].ToString(),
                            PhoneNumber = reader["Phone"].ToString(),
                            Email = reader["Email"].ToString(),
                            DateOfBirth = reader["DateOfBirth"].ToString(),
                            Department = reader["DepartmentName"].ToString(),
                        };
                    }
                }
            }
            return employeeInformation;
        }
    }
}
