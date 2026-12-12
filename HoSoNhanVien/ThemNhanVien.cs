
using System;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Windows.Forms;
using QuanLyNhanVien.Models;

namespace QuanLyNhanVien
{
    public partial class ThemNhanVien : Form
    {
        public ThemNhanVien()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //Kiểm tra thông tin trống
            if (string.IsNullOrWhiteSpace(txtTenNV.Text) ||
                string.IsNullOrWhiteSpace(txtSoDienThoai.Text) ||
                string.IsNullOrWhiteSpace(txtCCCD.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text) ||
                string.IsNullOrWhiteSpace(txtChucDanh.Text) ||
                string.IsNullOrWhiteSpace(txtPhongBan.Text) ||
                string.IsNullOrWhiteSpace(txtThoiGian.Text) ||
                string.IsNullOrWhiteSpace(txtLuong.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            //Kiểm tra giới tính
            if (cboGioiTinh.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn giới tính!");
                return;
            }

            //Kiểm tra ngày sinh
            DateOnly ngaySinh = DateOnly.FromDateTime(dtpNgaySinh.Value);

            if (ngaySinh >= DateOnly.FromDateTime(DateTime.Today))
            {
                MessageBox.Show("Ngày sinh phải nhỏ hơn ngày hiện tại!");
                dtpNgaySinh.Focus();
                return;
            }

            //Kiểm tra số điện thoại
            if (txtSoDienThoai.Text.Length != 10 ||
                !txtSoDienThoai.Text.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại phải gồm đúng 10 chữ số!");
                txtSoDienThoai.Focus();
                return;
            }

            //Kiểm tra CCCD
            if (txtCCCD.Text.Length != 12 ||
                !txtCCCD.Text.All(char.IsDigit))
            {
                MessageBox.Show("Căn cước công dân phải gồm 12 chữ số!");
                txtCCCD.Focus();
                return;
            }

            //Kiểm tra Email
            try
            {
                MailAddress email = new MailAddress(txtEmail.Text);

                if (email.Address != txtEmail.Text.Trim())
                {
                    MessageBox.Show("Email không hợp lệ!");
                    txtEmail.Focus();
                    return;
                }
            }
            catch
            {
                MessageBox.Show("Email không đúng định dạng!");
                txtEmail.Focus();
                return;
            }

            //Kiểm tra thời gian làm việc
            int thoiGian;

            if (!int.TryParse(txtThoiGian.Text, out thoiGian) ||
                thoiGian < 0)
            {
                MessageBox.Show("Thời gian làm việc phải là số nguyên không âm!");
                txtThoiGian.Focus();
                return;
            }

            //Kiểm tra lương
            decimal luong;

            if (!decimal.TryParse(txtLuong.Text, out luong) ||
                luong < 0)
            {
                MessageBox.Show("Lương phải là số không âm!");
                txtLuong.Focus();
                return;
            }

            //Thêm nhân viên vào database
            using (MyDbContext db = new MyDbContext())
            {
                ItemHoSo nv = new ItemHoSo();

                nv.TenNhanVien = txtTenNV.Text.Trim();
                nv.NgaySinh = ngaySinh;
                nv.GioiTinh = cboGioiTinh.SelectedItem.ToString();
                nv.SoDienThoai = txtSoDienThoai.Text.Trim();
                nv.CanCuocCongDan = txtCCCD.Text.Trim();
                nv.Email = txtEmail.Text.Trim();
                nv.DiaChi = txtDiaChi.Text.Trim();
                nv.ChucDanh = txtChucDanh.Text.Trim();
                nv.PhongBan = txtPhongBan.Text.Trim();
                nv.ThoiGian = thoiGian;
                nv.Luong = txtLuong.Text.Trim();

                db.HoSoNhanVien.Add(nv);
                db.SaveChanges();

                MessageBox.Show("Thêm nhân viên thành công!");

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void ThemNhanVien_Load(object sender, EventArgs e)
        {
            cboGioiTinh.SelectedIndex = -1;

            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.MaxDate = DateTime.Today;
        }
    }
}
