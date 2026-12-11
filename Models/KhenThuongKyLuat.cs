using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhanVien.Models
{
    /// <summary>Ánh xạ bảng KhenThuongKyLuat (quyết định khen thưởng / kỷ luật)</summary>
    [Table("KhenThuongKyLuat")]
    public class KhenThuongKyLuat
    {
        [Key]
        public int MaQD { get; set; }
        public string SoQD { get; set; } = "";

        public int MaNV { get; set; }
        public int MaLoai { get; set; }

        public DateTime NgayQD { get; set; }
        public string LyDo { get; set; } = "";

        [Column(TypeName = "decimal(18,0)")]
        public decimal SoTien { get; set; }

        public int ThangApDung { get; set; }
        public int NamApDung { get; set; }

        public string TrangThai { get; set; } = TrangThaiQD.ChoDuyet;
        public DateTime? NgayDuyet { get; set; }

        // Thuộc tính điều hướng (navigation) tới bảng cha
        [ForeignKey(nameof(MaNV))]
        public NhanVien? NhanVien { get; set; }

        [ForeignKey(nameof(MaLoai))]
        public LoaiKTKL? LoaiKTKL { get; set; }
    }

    /// <summary>Các trạng thái của một quyết định (khớp với CHECK trong SQL)</summary>
    public static class TrangThaiQD
    {
        public const string ChoDuyet = "Chờ duyệt";
        public const string DaDuyet = "Đã duyệt";
        public const string DaHuy = "Đã hủy";
    }
}
