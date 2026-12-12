using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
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
        public HoSoNhanVien()
        {
            InitializeComponent();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (dgvHoSoNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!");
                return;
            }

            string maNV = dgvHoSoNhanVien.CurrentRow.Cells["MaNhanVien"].Value.ToString();

            ThongTinNhanVien frm = new ThongTinNhanVien(maNV);

            frm.ShowDialog();
        }

        private void LoadDanhSachNhanVien()
        {
            using (MyDbContext db = new MyDbContext())
            {
                dgvHoSoNhanVien.AutoGenerateColumns = false;

                dgvHoSoNhanVien.DataSource = db.HoSoNhanVien
                    .Select(x => new
                    {
                        x.MaNhanVien,
                        x.TenNhanVien,
                        x.ChucDanh,
                        x.PhongBan,
                        x.Email,
                        x.SoDienThoai,
                        x.DiaChi
                    }).ToList();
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

            string maNV = dgvHoSoNhanVien.CurrentRow.Cells["MaNhanVien"].Value.ToString();

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhân viên này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                using (MyDbContext db = new MyDbContext())
                {
                    int ma = Convert.ToInt32(maNV);

                    var nv = db.HoSoNhanVien.FirstOrDefault(x => x.MaNhanVien == ma);

                    if (nv != null)
                    {
                        db.HoSoNhanVien.Remove(nv);
                        db.SaveChanges();

                        MessageBox.Show("Xóa nhân viên thành công!");

                        LoadDanhSachNhanVien();
                    }
                }
            }
        }

        private void LoadBoLoc()
        {
            using (MyDbContext db = new MyDbContext())
            {
                cboLocPhongBan.Items.Clear();
                cboLocPhongBan.Items.Add("Tất cả");

                var danhSachPhongBan = db.HoSoNhanVien
                    .Select(x => x.PhongBan)
                    .Distinct()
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
            using (MyDbContext db = new MyDbContext())
            {
                var query = db.HoSoNhanVien.AsQueryable();

                // Tìm kiếm theo mã, tên, số điện thoại, email
                string tuKhoa = txtTimKiem.Text.Trim();

                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    bool laMaNV = int.TryParse(tuKhoa, out int maNV);

                    query = query.Where(x =>
                        x.TenNhanVien.Contains(tuKhoa) ||
                        x.SoDienThoai.Contains(tuKhoa) ||
                        x.Email.Contains(tuKhoa) ||
                        (laMaNV && x.MaNhanVien == maNV)
                    );
                }

                // Lọc theo phòng ban
                string phongBan = cboLocPhongBan.Text;

                if (phongBan != "Tất cả")
                {
                    query = query.Where(x => x.PhongBan == phongBan);
                }

                // Sắp xếp theo tên
                if (rdoAZ.Checked)
                {
                    query = query.OrderBy(x => x.TenNhanVien);
                }
                else if (rdoZA.Checked)
                {
                    query = query.OrderByDescending(x => x.TenNhanVien);
                }

                // Hiển thị kết quả
                dgvHoSoNhanVien.AutoGenerateColumns = false;

                dgvHoSoNhanVien.DataSource = query.Select(x => new
                {
                    x.MaNhanVien,
                    x.TenNhanVien,
                    x.ChucDanh,
                    x.PhongBan,
                    x.Email,
                    x.SoDienThoai,
                    x.DiaChi
                }).ToList();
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
    }
}
