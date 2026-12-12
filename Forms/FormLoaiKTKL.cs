using QuanLyNhanVien.Models;
using QuanLyNhanVien.Models.Entities;
using QuanLyNhanVien.Services;

namespace QuanLyNhanVien
{
    public partial class FormLoaiKTKL : Form
    {
        private LoaiKTKLService service = new LoaiKTKLService();
        private List<LoaiKtkl> dsLoai = new List<LoaiKtkl>();
        private int maLoaiDangChon = 0;

        public FormLoaiKTKL()
        {
            InitializeComponent();
        }

        public static void CauHinhLuoi(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
        }

        private void FormLoaiKTKL_Load(object sender, EventArgs e)
        {
            cboPhanLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhanLoai.Items.AddRange(new object[] { "Khen thưởng", "Kỷ luật" });
            numMucTien.Maximum = 1_000_000_000;
            numMucTien.Increment = 100_000;
            CauHinhLuoi(dgvLoai);
            TaiDuLieu();

        }

        private void dgvLoai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex <0)
            {
                return;
            }    
            int ma = Convert.ToInt32(dgvLoai.Rows[e.RowIndex].Cells["MaLoai"].Value);
            var loai = dsLoai.First(l=>l.MaLoai == ma);

            maLoaiDangChon = loai.MaLoai;
            txtTenLoai.Text = loai.TenLoai;
            cboPhanLoai.SelectedIndex = loai.PhanLoai == "KT" ? 0 : 1;
            numMucTien.Value = loai.MucTien;

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ThucHien(() => service.Them(DocTuForm()), "Them loai thanh cong");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maLoaiDangChon==0)
            {
                MessageBox.Show("Chọn một dòng để sửa","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ThucHien(() => service.Sua(DocTuForm()), "Cập nhập thành công");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maLoaiDangChon == 0)
            {
                MessageBox.Show("Chọn một dòng để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(MessageBox.Show("Bạn có chắc muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            ThucHien(() => service.Xoa(maLoaiDangChon), "Xóa thành công");
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void numMucTien_ValueChanged(object sender, EventArgs e)
        {

        }
        #region
        private void TaiDuLieu()
        {
            try
            {
                 dsLoai = service.LayTatCa();
                dgvLoai.DataSource= dsLoai.Select(l=> new
                {
                    l.MaLoai,
                    l.TenLoai,
                    PhanLoai = l.PhanLoai == "KT" ? "Khen thưởng" : "Kỷ luật",
                    l.MucTien
                }).ToList();
                dgvLoai.Columns["MaLoai"].HeaderText = "Mã loại";
                dgvLoai.Columns["TenLoai"].HeaderText = "Tên loại";
                dgvLoai.Columns["PhanLoai"].HeaderText = "Phân loại";
                dgvLoai.Columns["MucTien"].HeaderText = "Mức tiền";
                dgvLoai.Columns["MucTien"].DefaultCellStyle.Format = "N0";
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "KHông tải được dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            

        }
        private void LamMoi()
        {
            maLoaiDangChon = 0;
            txtTenLoai.Text = "";
            cboPhanLoai.SelectedIndex = 0;
            numMucTien.Value = 0;
        }
        private void ThucHien(Action thaotac, string ThongBao)
        {
            try
            {
                thaotac();
                MessageBox.Show(ThongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDuLieu();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private LoaiKtkl DocTuForm()
        {
            if (cboPhanLoai.SelectedItem == null)
            {
                throw new ArgumentException("Vui lòng chọn phân loại.");
            }

            return new LoaiKtkl
            {
                MaLoai = maLoaiDangChon,
                TenLoai = txtTenLoai.Text,
                PhanLoai = cboPhanLoai.SelectedItem.ToString() == "Khen thưởng" ? "KT" : "KL",
                MucTien = numMucTien.Value
            };
        }
        #endregion
    }
}
