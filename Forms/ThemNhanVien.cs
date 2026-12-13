
using System;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Windows.Forms;
using QuanLyNhanVien.Data;
using QuanLyNhanVien.Models;
using QuanLyNhanVien.Models.Entities;

namespace QuanLyNhanVien
{
    public partial class ThemNhanVien : Form
    {
        private AppDbContextFactory appDbContextFactory = new AppDbContextFactory();
        public ThemNhanVien()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //Kiểm tra thông tin trống
            if (string.IsNullOrWhiteSpace(txtTenNV.Text) ||
                string.IsNullOrWhiteSpace(txtSoDienThoai.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text) ||
                string.IsNullOrWhiteSpace(cmbPostion.SelectedItem.ToString()) ||
                string.IsNullOrWhiteSpace(cmbDepartment.SelectedItem.ToString()) ||
                string.IsNullOrWhiteSpace(txtLuong.Text) ||
                string.IsNullOrWhiteSpace(txtEmpoyeeCode.Text))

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
            using (AppDbContext context = appDbContextFactory.CreateDbContext())
            {

                if (context.Employees
                        .Any(e => e.EmployeeCode ==  txtEmpoyeeCode.Text))
                {
                    MessageBox.Show("Mã nhân viên đã tồn tại!");
                    return;
                }

                Employee employee = new Employee
                {
                    EmployeeCode = txtEmpoyeeCode.Text,
                    FullName = txtTenNV.Text,
                    Email = txtEmail.Text,
                    Phone = txtSoDienThoai.Text,
                    DateOfBirth = dtpNgaySinh.Value != null
                        ? DateOnly.FromDateTime(dtpNgaySinh.Value)
                        : null,
                    Gender = cboGioiTinh.SelectedItem.ToString(),
                    DepartmentId = context.Departments
                        .Where(d => d.DepartmentName == cmbDepartment.SelectedItem.ToString())
                        .Select(d => (int)d.DepartmentId)
                        .FirstOrDefault(),
                    PositionId = context.Positions
                        .Where(p => p.PositionName == cmbPostion.SelectedItem.ToString())
                        .Select(p => (int)p.PositionId)
                        .FirstOrDefault(),
                    EmpAddress = txtDiaChi.Text,
                    EmploymentStatus = "ACTIVE"
                };

                context.EmploymentContracts.Add(
                    new EmploymentContract
                    {
                        Employee = employee,
                        MonthlySalary = Convert.ToDecimal(txtLuong.Text),
                        StandardWorkDays = 26,
                        StandardHoursPerDay = 8,
                        StartDate = DateOnly.FromDateTime(DateTime.Today),
                        EndDate = DateOnly.FromDateTime(DateTime.Today).AddYears(1),
                        IsActive = true
                    }
                );

                context.SaveChanges();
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

            using (AppDbContext context = appDbContextFactory.CreateDbContext())
            {
                 var departments = context.Departments
                    .Select(d => d.DepartmentName)
                    .ToList();

                 cmbDepartment.DataSource = departments;

                var postitions = context.Positions
                    .Select(p => p.PositionName)
                    .ToList();
 
                cmbPostion.DataSource = postitions;
            }
        }
    }
}
