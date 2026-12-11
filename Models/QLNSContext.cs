using Microsoft.EntityFrameworkCore;

namespace QuanLyNhanVien.Models
{
    /// <summary>DbContext: cầu nối giữa chương trình và CSDL SQL Server</summary>
    public class QLNSContext : DbContext
    {
        public DbSet<PhongBan> PhongBans { get; set; }
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<LoaiKTKL> LoaiKTKLs { get; set; }
        public DbSet<KhenThuongKyLuat> KhenThuongKyLuats { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // ĐỔI "Data Source" thành Server name bạn thấy ở cửa sổ Connect của SSMS
            optionsBuilder.UseSqlServer(
                @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyNhanVien;Integrated Security=True;TrustServerCertificate=True");
        }
    }
}
