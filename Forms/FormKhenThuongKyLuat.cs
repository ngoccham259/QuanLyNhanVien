using QuanLyNhanVien.Models;
using QuanLyNhanVien.Models.Entities;
using QuanLyNhanVien.Services;

namespace QuanLyNhanVien
{
    /// <summary>
    /// Màn hình DANH SÁCH quyết định khen thưởng / kỷ luật:
    /// tìm kiếm - lọc - xem; Thêm/Sửa mở hộp thoại FormChiTietKTKL.
    /// </summary>
    public partial class FormKhenThuongKyLuat : Form
    {
        // Gợi ý: private readonly KTKLService service = new KTKLService();
        private readonly KTKLService service = new KTKLService();

        public FormKhenThuongKyLuat()
        {
            InitializeComponent();
        }

        private void FormKhenThuongKyLuat_Load(object sender, EventArgs e)
        {
            cboLocPhanLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocPhongBan.DropDownStyle = ComboBoxStyle.DropDownList;

            FormLoaiKTKL.CauHinhLuoi(dgvKTKL);   
            cboLocPhanLoai.Items.AddRange(new object[] { "Tất cả", "Khen thưởng", "Kỷ luật" });
            cboLocPhanLoai.SelectedIndex = 0;
            cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", TrangThaiQD.ChoDuyet, TrangThaiQD.DaDuyet, TrangThaiQD.DaHuy });
            cboLocTrangThai.SelectedIndex = 0;

            var dsPB = new List<Department> { new Department { DepartmentId = 0, DepartmentName = "-- Tất cả --" } };
            dsPB.AddRange(service.LayDanhSachPhongBan());
            cboLocPhongBan.DisplayMember = "DepartmentName";
            cboLocPhongBan.ValueMember = "DepartmentId";
            cboLocPhongBan.DataSource = dsPB;
            TaiDuLieu();


        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void txtTuKhoa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TaiDuLieu();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // TODO: xóa ô từ khóa, đưa 3 ComboBox về index 0, rồi tải lại lưới
            txtTuKhoa.Clear();
            cboLocPhanLoai.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;
            cboLocPhongBan.SelectedIndex = 0;
            if(cboLocPhongBan.Items.Count >0)
            {
                cboLocPhongBan.SelectedIndex = 0;
            }
            TaiDuLieu();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // TODO: mở hộp thoại thêm mới:
            using var frm = new FormChiTietKTKL();
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                TaiDuLieu();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            MoFormSua();
        }

        private void dgvKTKL_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                MoFormSua();
            }
        }

        private void dgvKTKL_SelectionChanged(object sender, EventArgs e)
        {
            
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            var d = LayDongDangChon();
            if (d == null)
            {
                MessageBox.Show("Chọn một dòng để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!XacNhan($"Bạn có muốn xóa quyết định {d.SoQD} không?"))
            {
                return;
            }
            ThucHien(() => service.Xoa(d.MaQD), "Xóa quyết định thành công");
        }

        private void btnDuyet_Click(object sender, EventArgs e)
        {
            var d = LayDongDangChon();
            if (d == null)
            {
                MessageBox.Show("Chọn một dòng để duyệt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (d.TrangThai != TrangThaiQD.ChoDuyet)
            {
                MessageBox.Show("Chỉ được duyệt quyết định đang chờ duyệt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ThucHien(() => service.Duyet(d.MaQD), "Duyệt quyết định thành công");
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            var d = LayDongDangChon();
            if (d == null)
            {
                MessageBox.Show("Chọn một dòng để hủy", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (d.TrangThai == TrangThaiQD.DaHuy)
            {
                MessageBox.Show("Quyết định đã ở trạng thái đã hủy", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!XacNhan($"Bạn có muốn hủy quyết định {d.SoQD} không?"))
            {
                return;
            }
            ThucHien(() => service.Huy(d.MaQD), "Hủy quyết định thành công");
        }

        private void btnDuyetKy_Click(object sender, EventArgs e)
        {
            var d = LayDongDangChon();
            if(d == null)
            {
                return;
            }
            int thang = d.Thang;
            int nam = d.Nam;
            if (!XacNhan($"Bạn có muốn duyệt tất cả quyết định tháng {thang}/{nam} không?"))
            {
                return;
            }
            ThucHien(
                () =>
                {
                    int soLuong = service.DuyetTheoKy(thang, nam);
                    MessageBox.Show($"Đã duyệt {soLuong} quyết định", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                },
                "");
        }
        #region
        void TaiDuLieu()
        {
            try
            {
                string phanLoai = cboLocPhanLoai.SelectedIndex switch
                {
                    1 => "KT",
                    2 => "KL",
                    _ => ""
                };
                string trangThai = cboLocTrangThai.SelectedIndex > 0 ? cboLocTrangThai.Text : "";
                int maPB = cboLocPhongBan.SelectedValue is int ma ? ma : 0;
                var ketQua = service.TimKiem(txtTuKhoa.Text ?? "", phanLoai, maPB, 0, 0, trangThai);
                dgvKTKL.DataSource = ketQua;
                if (dgvKTKL.Columns.Contains("SoTien"))
                {
                    dgvKTKL.Columns["SoTien"]!.DefaultCellStyle.Format = "N0";
                }
                if (dgvKTKL.Columns.Contains("NgayQD"))
                {
                    dgvKTKL.Columns["NgayQD"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                lblKetQua.Text = $"Tìm thấy {ketQua.Count} quyết định";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không tải được dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool XacNhan(string noiDung)
        {
            return MessageBox.Show(noiDung, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void ThucHien(Action thaoTac, string thongBao)
        {
            try
            {
                thaoTac();
                if (!string.IsNullOrWhiteSpace(thongBao))
                {
                    MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                TaiDuLieu();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thực hiện được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private KTKLView? LayDongDangChon()
        {
            return dgvKTKL.CurrentRow?.DataBoundItem as KTKLView;
        }
        private void MoFormSua()
        {
            var dong = LayDongDangChon();
            if (dong == null)
            {
                MessageBox.Show("Chọn một dòng để sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dong.TrangThai != TrangThaiQD.ChoDuyet)
            {
                MessageBox.Show("Chỉ được sửa quyết định đang chờ duyệt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var frm = new FormChiTietKTKL(dong.MaQD);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                TaiDuLieu();
            }
        }

        #endregion
    }
}