using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhanVien.Models
{
    [Table("HoSoNhanVien")]

    internal class ItemHoSo
    {
        [Key]
        public int MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
        public DateOnly NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string ChucDanh { get; set; }
        public string PhongBan { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }

        public string DiaChi { get; set; }
        public int ThoiGian { get; set; }
        public string CanCuocCongDan { get; set; }
        public string Luong { get; set; }

    }
}
