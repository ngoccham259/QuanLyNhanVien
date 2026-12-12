using System;
using System.Collections.Generic;

namespace QuanLyNhanVien.Models.Entities;

public partial class LoaiKtkl
{
    public int MaLoai { get; set; }

    public string TenLoai { get; set; } = null!;

    public string PhanLoai { get; set; } = null!;

    public decimal MucTien { get; set; }

    public virtual ICollection<KhenThuongKyLuat> KhenThuongKyLuats { get; set; } = new List<KhenThuongKyLuat>();
}
