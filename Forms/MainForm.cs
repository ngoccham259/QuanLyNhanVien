using QuanLyNhanVien.Forms;
using QuanLyNhanVien.Repositories;

namespace QuanLyNhanVien
{
    public partial class MainForm : Form
    {
        HoSoNhanVien frmHoSoNhanVien;
        EmployeeInformation employeeInformation;
        public MainForm()
        {
            InitializeComponent();
        }

        private void hoSoNhanVienToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Nếu form chưa tồn tại thì khởi tạo
            if (employeeInformation == null || employeeInformation.IsDisposed)
            {
                employeeInformation = new EmployeeInformation();
                employeeInformation.MdiParent = this; //Đặt form con thuộc form cha
                employeeInformation.Dock = DockStyle.Fill;
            }
            employeeInformation.Show();
            employeeInformation.BringToFront(); //Đưa form con lên trên cùng
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            EmployeeRepository repository = new EmployeeRepository();

            var employee = repository.getEmployeeInformation("NV001");

            if (employee == null)
            {
                MessageBox.Show("Không tìm thấy nhân viên!");
                return;
            }

            MessageBox.Show(
                $"Name: {employee.FullName}\n" +
                $"Code: {employee.Code}\n" +
                $"Gender: {employee.gender}\n" +
                $"Phone: {employee.PhoneNumber}\n" +
                $"Email: {employee.Email}\n" +
                $"DOB: {employee.DateOfBirth}\n" +
                $"Department: {employee.Department}"
            );
        }
    }
}
