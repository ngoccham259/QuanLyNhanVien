
using Microsoft.Data.SqlClient;
using QuanLyNhanVien.Data;

namespace QuanLyNhanVien
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                ConnectionFactory factory =
                    new ConnectionFactory();

                using (SqlConnection conn = factory.GetSqlConnection())
                {
                    conn.Open();
                    MessageBox.Show("Connected successfully!");
                }

                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database connection failed: " + ex.Message
                );
            }
        }
    }
}
