using QuanLyNhanVien.Forms;
using QuanLyNhanVien.Repositories;

namespace QuanLyNhanVien
{
    public partial class MainForm : Form
    {
        HoSoNhanVien hoSoNhanVien;
        SalaryCalulate salaryCalulate;

        public MainForm()
        {
            InitializeComponent();

            this.IsMdiContainer = true;
        }

        private void hoSoNhanVienToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormCon(ref hoSoNhanVien);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            MoFormCon(ref hoSoNhanVien);
        }

        private void khenThuongKyLuatToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void luongNhanVienToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormCon(ref salaryCalulate);
        }

        private void mnuLoaiKTKL_Click(object sender, EventArgs e)
        {
            MoFormCon(new FormLoaiKTKL());
        }

        private void mnuKTKL_Click(object sender, EventArgs e)
        {
            MoFormCon(new FormKhenThuongKyLuat());
        }

        private void MoFormCon<T>(ref T form) where T : Form, new()
        {
            if (form == null || form.IsDisposed)
            {
                form = new T();
            }

            form.MdiParent = this;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            form.Show();
            form.BringToFront();
        }

        private void MoFormCon(Form frm)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.GetType() == frm.GetType())
                {
                    frm.Dispose();
                    f.BringToFront();
                    return;
                }
            }

            frm.MdiParent = this;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            frm.Show();
            frm.BringToFront();
        }
    }
}
