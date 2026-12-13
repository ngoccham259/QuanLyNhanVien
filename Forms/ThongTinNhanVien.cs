using QuanLyNhanVien.Models;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Globalization;
using QuanLyNhanVien.Data;
using QuanLyNhanVien.Models.Entities;

namespace QuanLyNhanVien
{
    public partial class ThongTinNhanVien : Form
    {
        private AppDbContextFactory appDbContextFactory = new AppDbContextFactory();
        int maNV;

        public ThongTinNhanVien(int maNhanVien)
        {
            InitializeComponent();
            maNV = maNhanVien;
        }

        private void ThongTinNhanVien_Load(object sender, EventArgs e)
        {


            using (AppDbContext context = appDbContextFactory.CreateDbContext())
            {
                var departments = context.Departments
                  .Select(d => d.DepartmentName)
                  .ToList();
                cmbDepartment.DataSource = departments;

                var postitions = context.Positions
                    .Select(p => p.PositionName)
                    .ToList();
                cmbPosition.DataSource = postitions;

                int ma = Convert.ToInt32(maNV);

                var nv = context.Employees
                    .FirstOrDefault(x => x.EmployeeId == ma);

                if (nv != null)
                {
                    txtMaNV.Text = nv.EmployeeCode.ToString();
                    txtTenNV.Text = nv.FullName;
                    txtNgaySinh.Text = nv.DateOfBirth.HasValue
                        ? nv.DateOfBirth.Value.ToString("dd/MM/yyyy")
                        : "";
                    cboGioiTinh.SelectedItem = nv.Gender;
                    txtEmail.Text = nv.Email;
                    txtSoDienThoai.Text = nv.Phone;
                    txtDiaChi.Text = nv.EmpAddress;
                    txtLuong.Text = context.EmploymentContracts
                        .Where(ec => ec.EmployeeId == ma)
                        .Select(ec => ec.MonthlySalary)
                        .FirstOrDefault()
                        .ToString();
                    cmbPosition.SelectedItem = context.Positions
                        .Where(p => p.PositionId == nv.PositionId)
                        .Select(p => p.PositionName)
                        .FirstOrDefault();
                    cmbDepartment.SelectedItem = context.Departments
                        .Where(d => d.DepartmentId == nv.DepartmentId)
                        .Select (d => d.DepartmentName)
                        .FirstOrDefault();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhân viên!");
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (AppDbContext context = appDbContextFactory.CreateDbContext())
            {
                int ma = Convert.ToInt32(maNV);

                var nv = context.Employees
                    .FirstOrDefault(x => x.EmployeeId == ma);

                if (nv != null)
                {
                    nv.FullName = txtTenNV.Text;
                    nv.DateOfBirth = DateOnly.ParseExact(
                        txtNgaySinh.Text,
                        "dd/MM/yyyy"
                    );
                    nv.Gender = cboGioiTinh.SelectedItem.ToString();
                    nv.PositionId = context.Positions
                        .Where(p => p.PositionName == cmbPosition.SelectedItem.ToString())
                        .Select(p => p.PositionId)
                        .FirstOrDefault();
                    nv.DepartmentId = context.Departments
                        .Where(d => d.DepartmentName == cmbDepartment.SelectedItem.ToString())
                        .Select(d => d.DepartmentId)
                        .FirstOrDefault();
                    nv.Email = txtEmail.Text;
                    nv.Phone = txtSoDienThoai.Text;
                    nv.EmpAddress = txtDiaChi.Text;

                    EmploymentContract contract = context.EmploymentContracts
                        .FirstOrDefault(c => c.EmployeeId == ma && c.IsActive);

                    contract.MonthlySalary = Convert.ToDecimal(txtLuong.Text);

                    context.SaveChanges();

                    MessageBox.Show("Cập nhật thông tin nhân viên thành công!");
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhân viên!");
                }
            }
        }
    }
}