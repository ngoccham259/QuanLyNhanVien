namespace QuanLyNhanVien
{
    public partial class MainForm : Form
    {
        HoSoNhanVien frmHoSoNhanVien;
        public MainForm()
        {
            InitializeComponent();
        }

        private void hoSoNhanVienToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Nếu form chưa tồn tại thì khởi tạo
            if (frmHoSoNhanVien == null || frmHoSoNhanVien.IsDisposed)
            {
                frmHoSoNhanVien = new HoSoNhanVien();
                frmHoSoNhanVien.MdiParent = this; //Đặt form con thuộc form cha
                frmHoSoNhanVien.Dock = DockStyle.Fill;
            }
            frmHoSoNhanVien.Show();
            frmHoSoNhanVien.BringToFront(); //Đưa form con lên trên cùng
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void mnuLoaiKTKL_Click(object sender, EventArgs e)
        {
            MoFormCon(new FormLoaiKTKL());
        }

        private void mnuKTKL_Click(object sender, EventArgs e)
        {
            MoFormCon(new FormKhenThuongKyLuat());
        }
        private void MoFormCon(Form frm)
        {
            foreach (Form f in this.MdiChildren)
                if (f.GetType() == frm.GetType()) f.Close();

            frm.MdiParent = this;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            frm.Show();
            frm.BringToFront();
        }
    }
}
