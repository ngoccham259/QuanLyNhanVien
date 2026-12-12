using QuanLyNhanVien.Data;
using QuanLyNhanVien.Models.Entities;

namespace QuanLyNhanVien.Services
{
    /// <summary>Nghiệp vụ cho danh mục Loại khen thưởng / kỷ luật</summary>
    public class LoaiKTKLService
    {
        private AppDbContextFactory appDbContextFactory = new AppDbContextFactory();
        /// <summary>Lấy tất cả loại, sắp xếp theo phân loại rồi theo tên (LINQ: sắp xếp)</summary>
        public List<LoaiKtkl> LayTatCa()
        {
            using var db = appDbContextFactory.CreateDbContext();
            return db.LoaiKtkls
                     .OrderBy(l => l.PhanLoai)
                     .ThenBy(l => l.TenLoai)
                     .ToList();
        }

        /// <summary>Kiểm tra dữ liệu đầu vào trước khi lưu</summary>
        private void KiemTra(LoaiKtkl loai)
        {
            if (string.IsNullOrWhiteSpace(loai.TenLoai))
                throw new ArgumentException("Tên loại không được để trống.");
            if (loai.PhanLoai != "KT" && loai.PhanLoai != "KL")
                throw new ArgumentException("Phân loại chỉ được là Khen thưởng hoặc Kỷ luật.");
            if (loai.MucTien < 0)
                throw new ArgumentException("Mức tiền không được âm.");

            // LINQ: kiểm tra trùng tên (bỏ qua chính bản ghi đang sửa)
            using var db = appDbContextFactory.CreateDbContext();
            bool trung = db.LoaiKtkls.Any(l => l.TenLoai == loai.TenLoai && l.MaLoai != loai.MaLoai);
            if (trung)
                throw new ArgumentException($"Tên loại \"{loai.TenLoai}\" đã tồn tại.");
        }

        public void Them(LoaiKtkl loai)
        {
            using var db = appDbContextFactory.CreateDbContext();
            loai.TenLoai = loai.TenLoai.Trim();
            KiemTra(loai);
            db.LoaiKtkls.Add(loai);
            db.SaveChanges();
        }

        public void Sua(LoaiKtkl loai)
        {
            using var db = appDbContextFactory.CreateDbContext();
            var cu = db.LoaiKtkls.FirstOrDefault(l => l.MaLoai == loai.MaLoai)
                     ?? throw new InvalidOperationException("Không tìm thấy loại cần sửa.");
            loai.TenLoai = loai.TenLoai.Trim();
            KiemTra(loai);

            cu.TenLoai = loai.TenLoai;
            cu.PhanLoai = loai.PhanLoai;
            cu.MucTien = loai.MucTien;
            db.SaveChanges();
        }

        public void Xoa(int maLoai)
        {
            using var db = appDbContextFactory.CreateDbContext();
            var loai = db.LoaiKtkls.FirstOrDefault(l => l.MaLoai == maLoai)
                       ?? throw new InvalidOperationException("Không tìm thấy loại cần xóa.");

            // Ràng buộc nghiệp vụ: loại đã được dùng trong quyết định thì không cho xóa
            if (db.KhenThuongKyLuats.Any(q => q.MaLoai == maLoai))
                throw new InvalidOperationException("Loại này đã được dùng trong quyết định, không thể xóa.");

            db.LoaiKtkls.Remove(loai);
            db.SaveChanges();
        }
    }
}
