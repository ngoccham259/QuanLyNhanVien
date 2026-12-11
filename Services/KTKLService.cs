using QuanLyNhanVien.Models;

namespace QuanLyNhanVien.Services
{
    /// <summary>Nghiệp vụ quyết định khen thưởng / kỷ luật</summary>
    public class KTKLService
    {
        #region Dữ liệu cho ComboBox
        public List<NhanVien> LayDanhSachNhanVien()
        {
            using var db = new QLNSContext();
            return db.NhanViens.OrderBy(nv => nv.HoTen).ToList();
        }

        public List<PhongBan> LayDanhSachPhongBan()
        {
            using var db = new QLNSContext();
            return db.PhongBans.OrderBy(pb => pb.TenPB).ToList();
        }
        #endregion

        #region Tìm kiếm - lọc - sắp xếp
        /// <summary>
        /// Tìm kiếm quyết định theo nhiều tiêu chí.
        /// LINQ: JOIN 4 bảng + lọc (where) + sắp xếp (orderby) + chuyển đổi dữ liệu (select new KTKLView).
        /// Tham số rỗng / bằng 0 nghĩa là "không lọc theo tiêu chí đó".
        /// </summary>
        public List<KTKLView> TimKiem(string tuKhoa, string phanLoai, int maPB,
                                      int thang, int nam, string trangThai)
        {
            using var db = new QLNSContext();
            tuKhoa = tuKhoa.Trim();

            var query = from qd in db.KhenThuongKyLuats
                        join nv in db.NhanViens on qd.MaNV equals nv.MaNV
                        // LEFT JOIN: nhân viên chưa có phòng ban (DepartmentID NULL) vẫn hiện
                        join pb in db.PhongBans on nv.MaPB equals (int?)pb.MaPB into dsPB
                        from pb in dsPB.DefaultIfEmpty()
                        join l in db.LoaiKTKLs on qd.MaLoai equals l.MaLoai
                        where (tuKhoa == "" || nv.HoTen.Contains(tuKhoa) || nv.MaSo.Contains(tuKhoa)
                               || qd.SoQD.Contains(tuKhoa) || qd.LyDo.Contains(tuKhoa))
                           && (phanLoai == "" || l.PhanLoai == phanLoai)
                           && (maPB == 0 || nv.MaPB == maPB)
                           && (thang == 0 || qd.ThangApDung == thang)
                           && (nam == 0 || qd.NamApDung == nam)
                           && (trangThai == "" || qd.TrangThai == trangThai)
                        orderby qd.NgayQD descending, nv.HoTen
                        select new KTKLView
                        {
                            MaQD = qd.MaQD,
                            SoQD = qd.SoQD,
                            HoTen = nv.HoTen,
                            TenPB = pb == null ? "(Chưa có phòng ban)" : pb.TenPB,
                            PhanLoai = l.PhanLoai == "KT" ? "Khen thưởng" : "Kỷ luật",
                            TenLoai = l.TenLoai,
                            NgayQD = qd.NgayQD,
                            SoTien = qd.SoTien,
                            Thang = qd.ThangApDung,
                            Nam = qd.NamApDung,
                            TrangThai = qd.TrangThai
                        };

            return query.ToList();
        }

        public KhenThuongKyLuat? LayTheoMa(int maQD)
        {
            using var db = new QLNSContext();
            return db.KhenThuongKyLuats.FirstOrDefault(q => q.MaQD == maQD);
        }
        #endregion

        #region Thêm - Sửa - Xóa
        /// <summary>Kiểm tra dữ liệu đầu vào và ràng buộc nghiệp vụ</summary>
        private void KiemTra(QLNSContext db, KhenThuongKyLuat qd)
        {
            if (string.IsNullOrWhiteSpace(qd.SoQD))
                throw new ArgumentException("Số quyết định không được để trống.");
            if (qd.SoQD.Length > 20)
                throw new ArgumentException("Số quyết định tối đa 20 ký tự.");
            if (string.IsNullOrWhiteSpace(qd.LyDo))
                throw new ArgumentException("Lý do không được để trống.");
            if (qd.SoTien < 0)
                throw new ArgumentException("Số tiền không được âm.");
            if (qd.NgayQD.Date > DateTime.Today)
                throw new ArgumentException("Ngày quyết định không được lớn hơn ngày hiện tại.");
            if (qd.ThangApDung < 1 || qd.ThangApDung > 12)
                throw new ArgumentException("Tháng áp dụng phải từ 1 đến 12.");
            if (qd.NamApDung < 2000 || qd.NamApDung > 2100)
                throw new ArgumentException("Năm áp dụng phải từ 2000 đến 2100.");

            // Kỳ áp dụng không được trước tháng ra quyết định
            if (qd.NamApDung * 12 + qd.ThangApDung < qd.NgayQD.Year * 12 + qd.NgayQD.Month)
                throw new ArgumentException("Kỳ áp dụng (tháng/năm) không được trước tháng ra quyết định.");

            // LINQ: kiểm tra trùng số quyết định
            if (db.KhenThuongKyLuats.Any(q => q.SoQD == qd.SoQD && q.MaQD != qd.MaQD))
                throw new ArgumentException($"Số quyết định \"{qd.SoQD}\" đã tồn tại.");
            if (!db.NhanViens.Any(nv => nv.MaNV == qd.MaNV))
                throw new ArgumentException("Nhân viên không tồn tại.");
            if (!db.LoaiKTKLs.Any(l => l.MaLoai == qd.MaLoai))
                throw new ArgumentException("Loại khen thưởng/kỷ luật không tồn tại.");
        }

        /// <summary>Thêm quyết định mới, luôn ở trạng thái "Chờ duyệt"</summary>
        public void Them(KhenThuongKyLuat qd)
        {
            using var db = new QLNSContext();
            qd.SoQD = qd.SoQD.Trim();
            qd.LyDo = qd.LyDo.Trim();
            KiemTra(db, qd);

            qd.TrangThai = TrangThaiQD.ChoDuyet;
            qd.NgayDuyet = null;
            db.KhenThuongKyLuats.Add(qd);
            db.SaveChanges();
        }

        /// <summary>Chỉ cho sửa khi quyết định còn "Chờ duyệt"</summary>
        public void Sua(KhenThuongKyLuat moi)
        {
            using var db = new QLNSContext();
            var cu = db.KhenThuongKyLuats.FirstOrDefault(q => q.MaQD == moi.MaQD)
                     ?? throw new InvalidOperationException("Không tìm thấy quyết định cần sửa.");
            if (cu.TrangThai != TrangThaiQD.ChoDuyet)
                throw new InvalidOperationException($"Quyết định đang ở trạng thái \"{cu.TrangThai}\", chỉ được sửa khi \"Chờ duyệt\".");

            moi.SoQD = moi.SoQD.Trim();
            moi.LyDo = moi.LyDo.Trim();
            KiemTra(db, moi);

            cu.SoQD = moi.SoQD;
            cu.MaNV = moi.MaNV;
            cu.MaLoai = moi.MaLoai;
            cu.NgayQD = moi.NgayQD;
            cu.LyDo = moi.LyDo;
            cu.SoTien = moi.SoTien;
            cu.ThangApDung = moi.ThangApDung;
            cu.NamApDung = moi.NamApDung;
            db.SaveChanges();
        }

        /// <summary>Không cho xóa quyết định đã duyệt (vì đã được tính vào lương)</summary>
        public void Xoa(int maQD)
        {
            using var db = new QLNSContext();
            var qd = db.KhenThuongKyLuats.FirstOrDefault(q => q.MaQD == maQD)
                     ?? throw new InvalidOperationException("Không tìm thấy quyết định cần xóa.");
            if (qd.TrangThai == TrangThaiQD.DaDuyet)
                throw new InvalidOperationException("Quyết định đã duyệt không được xóa, chỉ có thể hủy.");

            db.KhenThuongKyLuats.Remove(qd);
            db.SaveChanges();
        }
        #endregion

        #region Nghiệp vụ: Duyệt / Hủy
        /// <summary>Chờ duyệt -> Đã duyệt (ghi nhận ngày duyệt)</summary>
        public void Duyet(int maQD)
        {
            using var db = new QLNSContext();
            var qd = db.KhenThuongKyLuats.FirstOrDefault(q => q.MaQD == maQD)
                     ?? throw new InvalidOperationException("Không tìm thấy quyết định.");
            if (qd.TrangThai != TrangThaiQD.ChoDuyet)
                throw new InvalidOperationException($"Chỉ duyệt được quyết định \"Chờ duyệt\" (hiện tại: \"{qd.TrangThai}\").");

            qd.TrangThai = TrangThaiQD.DaDuyet;
            qd.NgayDuyet = DateTime.Today;
            db.SaveChanges();
        }

        /// <summary>Chờ duyệt / Đã duyệt -> Đã hủy</summary>
        public void Huy(int maQD)
        {
            using var db = new QLNSContext();
            var qd = db.KhenThuongKyLuats.FirstOrDefault(q => q.MaQD == maQD)
                     ?? throw new InvalidOperationException("Không tìm thấy quyết định.");
            if (qd.TrangThai == TrangThaiQD.DaHuy)
                throw new InvalidOperationException("Quyết định này đã bị hủy trước đó.");

            qd.TrangThai = TrangThaiQD.DaHuy;
            qd.NgayDuyet = null;
            db.SaveChanges();
        }

        /// <summary>
        /// Duyệt tất cả quyết định "Chờ duyệt" của 1 kỳ trong 1 TRANSACTION:
        /// hoặc duyệt hết, hoặc không duyệt cái nào (đảm bảo nhất quán dữ liệu).
        /// </summary>
        public int DuyetTheoKy(int thang, int nam)
        {
            using var db = new QLNSContext();
            using var tran = db.Database.BeginTransaction();
            try
            {
                var ds = db.KhenThuongKyLuats
                           .Where(q => q.ThangApDung == thang && q.NamApDung == nam
                                    && q.TrangThai == TrangThaiQD.ChoDuyet)
                           .ToList();
                foreach (var qd in ds)
                {
                    qd.TrangThai = TrangThaiQD.DaDuyet;
                    qd.NgayDuyet = DateTime.Today;
                }
                db.SaveChanges();
                tran.Commit();
                return ds.Count;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
        #endregion

        #region Liên kết với phân hệ TÍNH LƯƠNG
        /// <summary>
        /// Tổng tiền thưởng và tiền phạt (đã duyệt) của 1 nhân viên trong 1 kỳ lương.
        /// Bạn làm phần tính lương gọi hàm này: Lương = ... + TongThuong - TongPhat.
        /// </summary>
        public (decimal TongThuong, decimal TongPhat) TinhThuongPhat(int maNV, int thang, int nam)
        {
            using var db = new QLNSContext();
            var ds = (from qd in db.KhenThuongKyLuats
                      join l in db.LoaiKTKLs on qd.MaLoai equals l.MaLoai
                      where qd.MaNV == maNV && qd.ThangApDung == thang && qd.NamApDung == nam
                         && qd.TrangThai == TrangThaiQD.DaDuyet
                      select new { l.PhanLoai, qd.SoTien }).ToList();

            decimal tongThuong = ds.Where(x => x.PhanLoai == "KT").Sum(x => x.SoTien);
            decimal tongPhat = ds.Where(x => x.PhanLoai == "KL").Sum(x => x.SoTien);
            return (tongThuong, tongPhat);
        }
        #endregion

    }
}
