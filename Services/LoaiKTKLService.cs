using QuanLyNhanVien.Models;

namespace QuanLyNhanVien.Services
{
    /// <summary>Nghiệp vụ cho danh mục Loại khen thưởng / kỷ luật</summary>
    public class LoaiKTKLService
    {
        /// <summary>Lấy tất cả loại, sắp xếp theo phân loại rồi theo tên (LINQ: sắp xếp)</summary>
        public List<LoaiKTKL> LayTatCa()
        {
            using var db = new QLNSContext();
            return db.LoaiKTKLs
                     .OrderBy(l => l.PhanLoai)
                     .ThenBy(l => l.TenLoai)
                     .ToList();
        }

        /// <summary>Kiểm tra dữ liệu đầu vào trước khi lưu</summary>
        private void KiemTra(QLNSContext db, LoaiKTKL loai)
        {
            if (string.IsNullOrWhiteSpace(loai.TenLoai))
                throw new ArgumentException("Tên loại không được để trống.");
            if (loai.PhanLoai != "KT" && loai.PhanLoai != "KL")
                throw new ArgumentException("Phân loại chỉ được là Khen thưởng hoặc Kỷ luật.");
            if (loai.MucTien < 0)
                throw new ArgumentException("Mức tiền không được âm.");

            // LINQ: kiểm tra trùng tên (bỏ qua chính bản ghi đang sửa)
            bool trung = db.LoaiKTKLs.Any(l => l.TenLoai == loai.TenLoai && l.MaLoai != loai.MaLoai);
            if (trung)
                throw new ArgumentException($"Tên loại \"{loai.TenLoai}\" đã tồn tại.");
        }

        public void Them(LoaiKTKL loai)
        {
            using var db = new QLNSContext();
            loai.TenLoai = loai.TenLoai.Trim();
            KiemTra(db, loai);
            db.LoaiKTKLs.Add(loai);
            db.SaveChanges();
        }

        public void Sua(LoaiKTKL loai)
        {
            using var db = new QLNSContext();
            var cu = db.LoaiKTKLs.FirstOrDefault(l => l.MaLoai == loai.MaLoai)
                     ?? throw new InvalidOperationException("Không tìm thấy loại cần sửa.");
            loai.TenLoai = loai.TenLoai.Trim();
            KiemTra(db, loai);

            cu.TenLoai = loai.TenLoai;
            cu.PhanLoai = loai.PhanLoai;
            cu.MucTien = loai.MucTien;
            db.SaveChanges();
        }

        public void Xoa(int maLoai)
        {
            using var db = new QLNSContext();
            var loai = db.LoaiKTKLs.FirstOrDefault(l => l.MaLoai == maLoai)
                       ?? throw new InvalidOperationException("Không tìm thấy loại cần xóa.");

            // Ràng buộc nghiệp vụ: loại đã được dùng trong quyết định thì không cho xóa
            if (db.KhenThuongKyLuats.Any(q => q.MaLoai == maLoai))
                throw new InvalidOperationException("Loại này đã được dùng trong quyết định, không thể xóa.");

            db.LoaiKTKLs.Remove(loai);
            db.SaveChanges();
        }
    }
}
