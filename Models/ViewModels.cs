using System.ComponentModel;

namespace QuanLyNhanVien.Models
{
    /// <summary>
    /// Dữ liệu 1 dòng hiển thị trên lưới quyết định KT/KL
    /// (ghép từ 4 bảng: KhenThuongKyLuat, NhanVien, PhongBan, LoaiKTKL).
    /// [DisplayName] = tiêu đề cột trên DataGridView, [Browsable(false)] = ẩn cột.
    /// </summary>
    public class KTKLView
    {
        [Browsable(false)]
        public int MaQD { get; set; }

        [DisplayName("Số QĐ")]
        public string SoQD { get; set; } = "";

        [DisplayName("Nhân viên")]
        public string HoTen { get; set; } = "";

        [DisplayName("Phòng ban")]
        public string TenPB { get; set; } = "";

        [DisplayName("Phân loại")]
        public string PhanLoai { get; set; } = "";

        [DisplayName("Loại")]
        public string TenLoai { get; set; } = "";

        [DisplayName("Ngày QĐ")]
        public DateTime NgayQD { get; set; }

        [DisplayName("Số tiền")]
        public decimal SoTien { get; set; }

        [DisplayName("Tháng")]
        public int Thang { get; set; }

        [DisplayName("Năm")]
        public int Nam { get; set; }

        [DisplayName("Trạng thái")]
        public string TrangThai { get; set; } = "";
    }

    /// <summary>Một dòng kết quả thống kê theo phòng ban</summary>
    public class ThongKeKTKLView
    {
        [DisplayName("Phòng ban")]
        public string TenPB { get; set; } = "";

        [DisplayName("Số lần KT")]
        public int SoLanKhenThuong { get; set; }

        [DisplayName("Tổng tiền thưởng")]
        public decimal TongTienThuong { get; set; }

        [DisplayName("Số lần KL")]
        public int SoLanKyLuat { get; set; }

        [DisplayName("Tổng tiền phạt")]
        public decimal TongTienPhat { get; set; }

        [DisplayName("Chênh lệch")]
        public decimal ChenhLech => TongTienThuong - TongTienPhat;
    }
}
