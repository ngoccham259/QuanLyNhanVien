using System;
using System.Collections.Generic;

namespace QuanLyNhanVien.Models.Entities;
public partial class KhenThuongKyLuat
{
    public int MaQd { get; set; }

    public string SoQd { get; set; } = null!;

    public int MaNv { get; set; }

    public int MaLoai { get; set; }

    public DateOnly NgayQd { get; set; }

    public string LyDo { get; set; } = null!;

    public decimal SoTien { get; set; }

    public int ThangApDung { get; set; }

    public int NamApDung { get; set; }

    public string TrangThai { get; set; } = null!;

    public DateOnly? NgayDuyet { get; set; }

    public virtual LoaiKtkl MaLoaiNavigation { get; set; } = null!;

    public virtual Employee MaNvNavigation { get; set; } = null!;

    public virtual ICollection<PayrollDisciplineDetail> PayrollDisciplineDetails { get; set; } = new List<PayrollDisciplineDetail>();
}

public static class TrangThaiQD
{
    public const string ChoDuyet = "Chờ duyệt";
    public const string DaDuyet = "Đã duyệt";
    public const string DaHuy = "Đã hủy";
}
