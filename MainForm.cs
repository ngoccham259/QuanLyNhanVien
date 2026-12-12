namespace QuanLyNhanVien
{
    public partial class MainForm : Form
    {
        HoSoNhanVien frmHoSoNhanVien;
        public MainForm()
        {
            InitializeComponent();
            this.BackColor = Color.LightBlue;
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
    }
}
