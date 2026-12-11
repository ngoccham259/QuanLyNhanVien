using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhanVien.Models
{
    /// <summary>
    /// Nhân viên — ánh xạ bảng dbo.Employees của nhóm (chỉ đọc các cột phần KT/KL cần).
    /// Thêm/sửa hồ sơ nhân viên là việc của phần Hồ sơ, phần này không ghi vào bảng Employees.
    /// </summary>
    [Table("Employees")]
    public class NhanVien
    {
        [Key]
        [Column("EmployeeID")]
        public int MaNV { get; set; }

        /// <summary>Mã nhân viên dạng chữ: NV001, NV002...</summary>
        [Column("EmployeeCode")]
        public string MaSo { get; set; } = "";

        [Column("FullName")]
        public string HoTen { get; set; } = "";

        /// <summary>Có thể NULL: nhân viên chưa xếp phòng ban</summary>
        [Column("DepartmentID")]
        public int? MaPB { get; set; }

        /// <summary>ACTIVE / ON_LEAVE / RESIGNED / TERMINATED</summary>
        [Column("EmploymentStatus")]
        public string TrangThaiLamViec { get; set; } = "ACTIVE";

        [ForeignKey(nameof(MaPB))]
        public PhongBan? PhongBan { get; set; }

        public List<KhenThuongKyLuat> KhenThuongKyLuats { get; set; } = new();
    }
}
