using Microsoft.EntityFrameworkCore;

namespace QuanLyNhanVien.Models
{
    internal class MyDbContext : DbContext
    {
        //Khai báo các bảng cho csdl
        public DbSet<ItemHoSo> HoSoNhanVien { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=LAPTOP-4KIU4J3V\\SQLEXPRESS;Initial Catalog=QuanLyNhanVien;Integrated Security=True;TrustServerCertificate=True");
        }
    }
}
