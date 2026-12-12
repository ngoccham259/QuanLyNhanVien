
using Microsoft.EntityFrameworkCore;

namespace QuanLyNhanVien.Data
{
    public class AppDbContextFactory
    {
        private readonly string connectionString = "Data Source=localhost\\MSSQLSERVER01;Initial Catalog=master;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0";

        public AppDbContextFactory() { }
        public AppDbContextFactory(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public AppDbContext CreateDbContext()
{
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new AppDbContext(options);
        }
    }
}
