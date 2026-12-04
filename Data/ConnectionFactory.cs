using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace QuanLyNhanVien.Data
{
    internal class ConnectionFactory
    {
        private string connectionString =
            @"Data Source=localhost\MSSQLSERVER01;
              Initial Catalog=QuanLyNhanVien;
              Integrated Security=True;
              Encrypt=True;
              TrustServerCertificate=True;";

        public SqlConnection GetSqlConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
