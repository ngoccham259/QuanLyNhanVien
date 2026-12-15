using QuanLyNhanVien.Models.Entities;
using QuanLyNhanVien.Services;

namespace QuanLyNhanVien
{
    public partial class FormChiTietKTKL : Form
    {
        KTKLService service = new KTKLService();
        LoaiKTKLService loaiService = new LoaiKTKLService();
        List<LoaiKtkl> dsLoai = new List<LoaiKtkl>();
        private readonly int maQD;

        public FormChiTietKTKL(int maQD = 0)
        {
            InitializeComponent();
            this.maQD = maQD;
        }

        private void FormChiTietKTKL_Load(object sender, EventArgs e)
        {
            Text = maQD == 0 ? "Thêm quyết định khen thưởng / kỷ luật" : "Sửa quyết định khen thưởng / kỷ luật";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            CancelButton = btnDong;

            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            dtpNgayQD.Format = DateTimePickerFormat.Custom;
            dtpNgayQD.CustomFormat = "dd/MM/yyyy";
            dtpNgayQD.MaxDate = DateTime.Today;
            numSoTien.Maximum = 1_000_000_000;
            numSoTien.Increment = 100_000;
            numSoTien.ThousandsSeparator = true;
            numThang.Minimum = 1; numThang.Maximum = 12;
            numNam.Minimum = 2000; numNam.Maximum = 2100;

            try
            {
               
                    cboNhanVien.DisplayMember = "HienThi";
                    cboNhanVien.ValueMember = "EmployeeId";
                    cboNhanVien.DataSource = service.LayDanhSachNhanVien()
                        .Select(nv => new { nv.EmployeeId, HienThi = $"{nv.EmployeeId} - {nv.FullName}" })
                        .ToList();

                    dsLoai = loaiService.LayTatCa();
                    cboLoai.DisplayMember = "HienThi";
                    cboLoai.ValueMember = "MaLoai";
                    cboLoai.DataSource = dsLoai
                        .Select(l => new { l.MaLoai, HienThi = (l.PhanLoai == "KT" ? "[Thưởng] " : "[Phạt] ") + l.TenLoai })
                        .ToList();

                    if (maQD == 0)
                        HienThiMacDinh();
                    else
                        HienThiQuyetDinh();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không tải được dữ liệu: " + (ex.InnerException?.Message ?? ex.Message),
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                }
            }
            

        private void cboLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLoai.SelectedValue is int maLoai)
            {
                var loai = dsLoai.FirstOrDefault(l => l.MaLoai == maLoai);
                if (loai != null) numSoTien.Value = loai.MucTien;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                var qd = DocTuForm();
                if (maQD == 0)
                {
                    service.Them(qd);
                    MessageBox.Show("Thêm quyết định thành công (trạng thái: Chờ duyệt).", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    service.Sua(qd);
                    MessageBox.Show("Cập nhật quyết định thành công.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi CSDL: " + (ex.InnerException?.Message ?? ex.Message),
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
        #region Hàm hỗ trợ
        private void HienThiMacDinh()
        {
            dtpNgayQD.Value = DateTime.Today;
            numThang.Value = DateTime.Today.Month;
            numNam.Value = DateTime.Today.Year;
            lblTrangThai.Text = "Trạng thái: Chờ duyệt (quyết định mới)";
            cboLoai_SelectedIndexChanged(cboLoai, EventArgs.Empty);
            ActiveControl = txtSoQD;
            cboNhanVien.SelectedIndex = -1;
            cboLoai.SelectedIndex = -1;
            txtSoQD.Clear();
            txtLyDo.Clear();
            numSoTien.Value = 0;
            ActiveControl = txtSoQD;
        }

        private void HienThiQuyetDinh()
        {
            var qd = service.LayTheoMa(maQD)
                     ?? throw new InvalidOperationException("Không tìm thấy quyết định.");

            txtSoQD.Text = qd.SoQd;
            cboNhanVien.SelectedValue = qd.MaNv;
            cboLoai.SelectedValue = qd.MaLoai; 
            numSoTien.Value = qd.SoTien; 
            dtpNgayQD.Value = new DateTime(qd.NgayQd.Year, qd.NgayQd.Month, qd.NgayQd.Day);
            numThang.Value = qd.ThangApDung;
            numNam.Value = qd.NamApDung;
            txtLyDo.Text = qd.LyDo;
            lblTrangThai.Text = "Trạng thái: " + qd.TrangThai;
        }

        private KhenThuongKyLuat DocTuForm()
        {
            if (cboNhanVien.SelectedValue is not int maNV)
                throw new ArgumentException("Hãy chọn nhân viên.");
            if (cboLoai.SelectedValue is not int maLoai)
                throw new ArgumentException("Hãy chọn loại khen thưởng/kỷ luật.");

            return new KhenThuongKyLuat
            {
                MaQd = maQD,
                SoQd = txtSoQD.Text,
                MaNv = maNV,
                MaLoai = maLoai,
                NgayQd = DateOnly.FromDateTime(dtpNgayQD.Value),
                LyDo = txtLyDo.Text,
                SoTien = numSoTien.Value,
                ThangApDung = (int)numThang.Value,
                NamApDung = (int)numNam.Value
            };
        }
        #endregion
    }
}
