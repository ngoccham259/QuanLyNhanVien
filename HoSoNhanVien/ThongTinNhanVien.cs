using QuanLyNhanVien.Models;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Globalization;

namespace QuanLyNhanVien
{
    public partial class ThongTinNhanVien : Form
    {
        string maNV;

        public ThongTinNhanVien(string maNhanVien)
        {
            InitializeComponent();
            maNV = maNhanVien;
        }

        private void ThongTinNhanVien_Load(object sender, EventArgs e)
        {
            using (MyDbContext db = new MyDbContext())
            {
                int ma = Convert.ToInt32(maNV);

                var nv = db.HoSoNhanVien
                    .FirstOrDefault(x => x.MaNhanVien == ma);

                if (nv != null)
                {
                    txtMaNV.Text = nv.MaNhanVien.ToString();
                    txtTenNV.Text = nv.TenNhanVien;
                    txtNgaySinh.Text = nv.NgaySinh.ToString("dd/MM/yyyy");
                    txtGioiTinh.Text = nv.GioiTinh;
                    txtChucDanh.Text = nv.ChucDanh;
                    txtPhongBan.Text = nv.PhongBan;
                    txtEmail.Text = nv.Email;
                    txtSoDienThoai.Text = nv.SoDienThoai;
                    txtDiaChi.Text = nv.DiaChi;
                    txtCCCD.Text = nv.CanCuocCongDan;
                    txtThoiGian.Text = nv.ThoiGian.ToString();
                    txtLuong.Text = nv.Luong;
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
            using (MyDbContext db = new MyDbContext())
            {
                int ma = Convert.ToInt32(maNV);

                var nv = db.HoSoNhanVien
                    .FirstOrDefault(x => x.MaNhanVien == ma);

                if (nv != null)
                {
                    nv.TenNhanVien = txtTenNV.Text;
                    nv.NgaySinh = DateOnly.ParseExact(
                        txtNgaySinh.Text,
                        "dd/MM/yyyy"
                    );
                    nv.GioiTinh = txtGioiTinh.Text;
                    nv.ChucDanh = txtChucDanh.Text;
                    nv.PhongBan = txtPhongBan.Text;
                    nv.Email = txtEmail.Text;
                    nv.SoDienThoai = txtSoDienThoai.Text;
                    nv.DiaChi = txtDiaChi.Text;
                    nv.CanCuocCongDan = txtCCCD.Text;
                    nv.Luong = txtLuong.Text;

                    db.SaveChanges();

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