using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhanVien.Models
{
    /// <summary>
    /// Phòng ban — ánh xạ bảng dbo.Departments của nhóm (chỉ đọc các cột cần dùng).
    /// Tên thuộc tính tiếng Việt, [Column] chỉ ra tên cột thật trong CSDL.
    /// </summary>
    [Table("Departments")]
    public class PhongBan
    {
        [Key]
        [Column("DepartmentID")]
        public int MaPB { get; set; }

        [Column("DepartmentName")]
        public string TenPB { get; set; } = "";

        public List<NhanVien> NhanViens { get; set; } = new();
    }
}
