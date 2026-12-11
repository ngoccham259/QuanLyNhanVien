using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhanVien.Models
{
    /// <summary>Ánh xạ bảng LoaiKTKL (danh mục loại khen thưởng / kỷ luật)</summary>
    [Table("LoaiKTKL")]
    public class LoaiKTKL
    {
        [Key]
        public int MaLoai { get; set; }
        public string TenLoai { get; set; } = "";

        /// <summary>"KT" = Khen thưởng, "KL" = Kỷ luật</summary>
        public string PhanLoai { get; set; } = "KT";

        /// <summary>Số tiền thưởng/phạt mặc định</summary>
        [Column(TypeName = "decimal(18,0)")]
        public decimal MucTien { get; set; }

        public List<KhenThuongKyLuat> KhenThuongKyLuats { get; set; } = new();
    }
}
