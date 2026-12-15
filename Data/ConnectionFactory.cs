using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace QuanLyNhanVien.Data
{
    internal class ConnectionFactory
    {
        private string connectionString =
            @"Data Source=localhost\MSSQLSERVER01;Initial Catalog=QLNV;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=120";

        public SqlConnection GetSqlConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
