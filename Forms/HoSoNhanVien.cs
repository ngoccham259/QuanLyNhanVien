using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Data;
using QuanLyNhanVien.Forms;
using QuanLyNhanVien.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLyNhanVien
{
    public partial class HoSoNhanVien : Form
    {
        private AppDbContextFactory appDbContextFactory = new AppDbContextFactory();
        public HoSoNhanVien()
        {
            InitializeComponent();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            int maNV;
            if (dgvHoSoNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!");
                return;
            }
            using (AppDbContext context = appDbContextFactory.CreateDbContext())
            {
                maNV = context.Employees
                    .Where(e => e.EmployeeCode == dgvHoSoNhanVien.CurrentRow.Cells["MaNhanVien"].Value.ToString())
                    .Select(e => e.EmployeeId)
                    .FirstOrDefault();
            }

            ThongTinNhanVien frm = new ThongTinNhanVien(maNV);
            frm.ShowDialog();
        }

        private void LoadDanhSachNhanVien()
        {
            using (AppDbContext context = appDbContextFactory.CreateDbContext())
            {
                dgvHoSoNhanVien.AutoGenerateColumns = false;

                List<EmployeeDTO> employeeDTOs =
                    (from e in context.Employees
                     where e.EmploymentStatus != "TERMINATED"
                     join d in context.Departments
                        on e.DepartmentId equals d.DepartmentId
                     join p in context.Positions
                        on e.PositionId equals p.PositionId
                     select new EmployeeDTO
                     {
                         Code = e.EmployeeCode,
                         FullName = e.FullName,
                         DepartmentName = d.DepartmentName,
                         PositionName = p.PositionName,
                         Email = e.Email,
                         Address = e.EmpAddress,
                         Phone = e.Phone
                     }).ToList();

                dgvHoSoNhanVien.DataSource = employeeDTOs;
            }
        }

        private void HoSoNhanVien_Load(object sender, EventArgs e)
        {

            LoadBoLoc();
            LoadDanhSachNhanVien();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ThemNhanVien frm = new ThemNhanVien();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadDanhSachNhanVien();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvHoSoNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }
            int maNV;
            using (AppDbContext context = appDbContextFactory.CreateDbContext())
            {
                maNV = context.Employees
                    .Where(e => e.EmployeeCode == dgvHoSoNhanVien.CurrentRow.Cells["MaNhanVien"].Value.ToString())
                    .Select(e => e.EmployeeId)
                    .FirstOrDefault();
            }


            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhân viên này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                using (AppDbContext db = appDbContextFactory.CreateDbContext())
                {
                    int ma = Convert.ToInt32(maNV);

                    var nv = db.Employees.FirstOrDefault(x => x.EmployeeId == ma);

                    if (nv != null)
                    {
                        nv.EmploymentStatus = "TERMINATED";
                        db.SaveChanges();

                        MessageBox.Show("Xóa nhân viên thành công!");

                        LoadDanhSachNhanVien();
                    }
                }
            }
        }

        private void LoadBoLoc()
        {
            using (AppDbContext db = appDbContextFactory.CreateDbContext())
            {
                cboLocPhongBan.Items.Clear();
                cboLocPhongBan.Items.Add("Tất cả");

                var danhSachPhongBan = db.Departments
                    .Select(x => x.DepartmentName)
                    .ToList();

                foreach (var phongBan in danhSachPhongBan)
                {
                    if (!string.IsNullOrWhiteSpace(phongBan))
                    {
                        cboLocPhongBan.Items.Add(phongBan.Trim());
                    }
                }

                cboLocPhongBan.SelectedIndex = 0;
            }

            rdoAZ.Checked = true;
        }

        private void TimKiemVaLoc()
        {
            using (AppDbContext context = appDbContextFactory.CreateDbContext())
            {
                IQueryable<EmployeeDTO> query =
                    from e in context.Employees
                    where e.EmploymentStatus != "TERMINATED"
                    join d in context.Departments
                        on e.DepartmentId equals d.DepartmentId
                    join p in context.Positions
                        on e.PositionId equals p.PositionId
                    select new EmployeeDTO
                    {
                        Code = e.EmployeeCode,
                        FullName = e.FullName,
                        PositionName = p.PositionName,
                        DepartmentName = d.DepartmentName,
                        Email = e.Email,
                        Phone = e.Phone,
                        Address = e.EmpAddress
                    };

                // Tìm kiếm theo mã, tên, số điện thoại, email
                string tuKhoa = txtTimKiem.Text.Trim();

                if (!string.IsNullOrEmpty(tuKhoa))
                {

                    query = query.Where(x =>
                        x.FullName.Contains(tuKhoa) ||
                        x.Phone.Contains(tuKhoa) ||
                        x.Email.Contains(tuKhoa) ||
                        x.Code == tuKhoa
                    );
                }

                // Lọc theo phòng ban
                string phongBan = cboLocPhongBan.Text;

                if (phongBan != "Tất cả")
                {
                    query = query.Where(x => x.DepartmentName.Equals(phongBan));
                }

                // Sắp xếp theo tên
                if (rdoAZ.Checked)
                {
                    query = query.OrderBy(x => x.FullName);
                }
                else if (rdoZA.Checked)
                {
                    query = query.OrderByDescending(x => x.FullName);
                }

                // Hiển thị kết quả
                dgvHoSoNhanVien.AutoGenerateColumns = false;

                dgvHoSoNhanVien.DataSource = query.ToList();
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            TimKiemVaLoc();
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();

            cboLocPhongBan.SelectedIndex = 0;

            rdoAZ.Checked = true;

            LoadDanhSachNhanVien();
        }

        private void btnAttendanceInformation_Click(object sender, EventArgs e)
        {
            if (dgvHoSoNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }
            int maNV;
            using (AppDbContext context = appDbContextFactory.CreateDbContext())
            {
                maNV = context.Employees
                    .Where(e => e.EmployeeCode == dgvHoSoNhanVien.CurrentRow.Cells["MaNhanVien"].Value.ToString())
                    .Select(e => e.EmployeeId)
                    .FirstOrDefault();
            }

            EmployeeInformation employeeInformation = new EmployeeInformation(maNV);
            employeeInformation.ShowDialog();
        }
    }
}
