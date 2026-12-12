namespace QuanLyNhanVien
{
    partial class HoSoNhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvHoSoNhanVien = new DataGridView();
            MaNhanVien = new DataGridViewTextBoxColumn();
            TenNhanVien = new DataGridViewTextBoxColumn();
            ChucDanh = new DataGridViewTextBoxColumn();
            PhongBan = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            SoDienThoai = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            btnAdd = new Button();
            btnDelete = new Button();
            btnView = new Button();
            groupBox1 = new GroupBox();
            btnReload = new Button();
            button1 = new Button();
            groupBox2 = new GroupBox();
            rdoZA = new RadioButton();
            rdoAZ = new RadioButton();
            radioButton1 = new RadioButton();
            label3 = new Label();
            cboLocPhongBan = new ComboBox();
            txtTimKiem = new TextBox();
            label1 = new Label();
            btnAttendanceInformation = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHoSoNhanVien).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // dgvHoSoNhanVien
            // 
            dgvHoSoNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoSoNhanVien.Columns.AddRange(new DataGridViewColumn[] { MaNhanVien, TenNhanVien, ChucDanh, PhongBan, Email, SoDienThoai, DiaChi });
            dgvHoSoNhanVien.Location = new Point(30, 265);
            dgvHoSoNhanVien.Name = "dgvHoSoNhanVien";
            dgvHoSoNhanVien.RowHeadersWidth = 51;
            dgvHoSoNhanVien.Size = new Size(928, 384);
            dgvHoSoNhanVien.TabIndex = 0;
            // 
            // MaNhanVien
            // 
            MaNhanVien.DataPropertyName = "Code";
            MaNhanVien.HeaderText = "Mã nhân viên";
            MaNhanVien.MinimumWidth = 6;
            MaNhanVien.Name = "MaNhanVien";
            MaNhanVien.Width = 125;
            // 
            // TenNhanVien
            // 
            TenNhanVien.DataPropertyName = "FullName";
            TenNhanVien.HeaderText = "Tên nhân viên";
            TenNhanVien.MinimumWidth = 6;
            TenNhanVien.Name = "TenNhanVien";
            TenNhanVien.Width = 125;
            // 
            // ChucDanh
            // 
            ChucDanh.DataPropertyName = "PositionName";
            ChucDanh.HeaderText = "Chức danh";
            ChucDanh.MinimumWidth = 6;
            ChucDanh.Name = "ChucDanh";
            ChucDanh.Width = 125;
            // 
            // PhongBan
            // 
            PhongBan.DataPropertyName = "DepartmentName";
            PhongBan.HeaderText = "Phòng ban";
            PhongBan.MinimumWidth = 6;
            PhongBan.Name = "PhongBan";
            PhongBan.Width = 125;
            // 
            // Email
            // 
            Email.DataPropertyName = "Email";
            Email.HeaderText = "Email";
            Email.MinimumWidth = 6;
            Email.Name = "Email";
            Email.Width = 125;
            // 
            // SoDienThoai
            // 
            SoDienThoai.DataPropertyName = "Phone";
            SoDienThoai.HeaderText = "Số điện thoại";
            SoDienThoai.MinimumWidth = 6;
            SoDienThoai.Name = "SoDienThoai";
            SoDienThoai.Width = 125;
            // 
            // DiaChi
            // 
            DiaChi.DataPropertyName = "Address";
            DiaChi.HeaderText = "Địa chỉ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            DiaChi.Width = 125;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(980, 338);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(124, 29);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Thêm nhân viên";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(980, 387);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(124, 29);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Xóa nhân viên";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnView
            // 
            btnView.Location = new Point(980, 265);
            btnView.Name = "btnView";
            btnView.Size = new Size(124, 56);
            btnView.TabIndex = 4;
            btnView.Text = "Xem thông tin nhân viên";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnReload);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(30, 29);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1074, 196);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "TÌM KIẾM";
            // 
            // btnReload
            // 
            btnReload.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReload.Location = new Point(541, 160);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(94, 29);
            btnReload.TabIndex = 6;
            btnReload.Text = "Làm mới";
            btnReload.UseVisualStyleBackColor = true;
            btnReload.Click += btnReload_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(406, 161);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 5;
            button1.Text = "Xác nhận";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(rdoZA);
            groupBox2.Controls.Add(rdoAZ);
            groupBox2.Controls.Add(radioButton1);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(cboLocPhongBan);
            groupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(20, 71);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1019, 84);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Bộ lọc";
            // 
            // rdoZA
            // 
            rdoZA.AutoSize = true;
            rdoZA.Location = new Point(870, 35);
            rdoZA.Name = "rdoZA";
            rdoZA.Size = new Size(130, 24);
            rdoZA.TabIndex = 7;
            rdoZA.TabStop = true;
            rdoZA.Text = "Sắp xếp từ Z-A";
            rdoZA.UseVisualStyleBackColor = true;
            // 
            // rdoAZ
            // 
            rdoAZ.AutoSize = true;
            rdoAZ.Location = new Point(715, 35);
            rdoAZ.Name = "rdoAZ";
            rdoAZ.Size = new Size(130, 24);
            rdoAZ.TabIndex = 6;
            rdoAZ.TabStop = true;
            rdoAZ.Text = "Sắp xếp từ A-Z";
            rdoAZ.UseVisualStyleBackColor = true;
            rdoAZ.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(23, 34);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(165, 24);
            radioButton1.TabIndex = 5;
            radioButton1.TabStop = true;
            radioButton1.Text = "Lọc theo Phòng ban:";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 34);
            label3.Name = "label3";
            label3.Size = new Size(0, 20);
            label3.TabIndex = 4;
            // 
            // cboLocPhongBan
            // 
            cboLocPhongBan.FormattingEnabled = true;
            cboLocPhongBan.Items.AddRange(new object[] { "IT", "Nhân sự", "Kế toán", "Marketing", "Kinh doanh", "Ban Giám đốc" });
            cboLocPhongBan.Location = new Point(194, 31);
            cboLocPhongBan.Name = "cboLocPhongBan";
            cboLocPhongBan.Size = new Size(266, 28);
            cboLocPhongBan.TabIndex = 3;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 9F);
            txtTimKiem.Location = new Point(117, 38);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(363, 27);
            txtTimKiem.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F);
            label1.Location = new Point(20, 41);
            label1.Name = "label1";
            label1.Size = new Size(73, 20);
            label1.TabIndex = 0;
            label1.Text = "Tìm kiếm:";
            // 
            // btnAttendanceInformation
            // 
            btnAttendanceInformation.Location = new Point(980, 433);
            btnAttendanceInformation.Name = "btnAttendanceInformation";
            btnAttendanceInformation.Size = new Size(124, 51);
            btnAttendanceInformation.TabIndex = 6;
            btnAttendanceInformation.Text = "Xem Chấm Công";
            btnAttendanceInformation.UseVisualStyleBackColor = true;
            btnAttendanceInformation.Click += btnAttendanceInformation_Click;
            // 
            // HoSoNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1131, 684);
            Controls.Add(btnAttendanceInformation);
            Controls.Add(groupBox1);
            Controls.Add(btnView);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(dgvHoSoNhanVien);
            Name = "HoSoNhanVien";
            Text = "Hồ sơ Nhân viên";
            Load += HoSoNhanVien_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHoSoNhanVien).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvHoSoNhanVien;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnView;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private ComboBox cboLocPhongBan;
        private TextBox txtTimKiem;
        private Label label1;
        private Label label3;
        private RadioButton radioButton1;
        private Button button1;
        private RadioButton rdoZA;
        private RadioButton rdoAZ;
        private Button btnReload;
        private DataGridViewTextBoxColumn MaNhanVien;
        private DataGridViewTextBoxColumn TenNhanVien;
        private DataGridViewTextBoxColumn ChucDanh;
        private DataGridViewTextBoxColumn PhongBan;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn SoDienThoai;
        private DataGridViewTextBoxColumn DiaChi;
        private Button btnAttendanceInformation;
    }
}