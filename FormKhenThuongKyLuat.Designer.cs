namespace QuanLyNhanVien
{
    partial class FormKhenThuongKyLuat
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
            groupBox2 = new GroupBox();
            label2 = new Label();
            txtTuKhoa = new TextBox();
            label3 = new Label();
            cboLocPhanLoai = new ComboBox();
            cboLocPhongBan = new ComboBox();
            label4 = new Label();
            cboLocTrangThai = new ComboBox();
            label5 = new Label();
            btnTim = new Button();
            btnLamMoi = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnDuyet = new Button();
            btnThem = new Button();
            dgvKTKL = new DataGridView();
            btnHuy = new Button();
            btnDuyetKy = new Button();
            lblKetQua = new Label();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKTKL).BeginInit();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnLamMoi);
            groupBox2.Controls.Add(btnTim);
            groupBox2.Controls.Add(cboLocTrangThai);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(cboLocPhongBan);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(cboLocPhanLoai);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(txtTuKhoa);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(36, 47);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1059, 192);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Tìm kiếm";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label2.Location = new Point(26, 40);
            label2.Name = "label2";
            label2.Size = new Size(82, 23);
            label2.TabIndex = 12;
            label2.Text = "Từ khóa: ";
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.Location = new Point(134, 40);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.KeyDown += txtTuKhoa_KeyDown;
            txtTuKhoa.Size = new Size(870, 27);
            txtTuKhoa.TabIndex = 13;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label3.Location = new Point(26, 93);
            label3.Name = "label3";
            label3.Size = new Size(90, 23);
            label3.TabIndex = 14;
            label3.Text = "Phân loại: ";
            // 
            // cboLocPhanLoai
            // 
            cboLocPhanLoai.FormattingEnabled = true;
            cboLocPhanLoai.Location = new Point(134, 93);
            cboLocPhanLoai.Name = "cboLocPhanLoai";
            cboLocPhanLoai.Size = new Size(181, 28);
            cboLocPhanLoai.TabIndex = 15;
            // 
            // cboLocPhongBan
            // 
            cboLocPhongBan.FormattingEnabled = true;
            cboLocPhongBan.Location = new Point(491, 92);
            cboLocPhongBan.Name = "cboLocPhongBan";
            cboLocPhongBan.Size = new Size(181, 28);
            cboLocPhongBan.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label4.Location = new Point(383, 92);
            label4.Name = "label4";
            label4.Size = new Size(103, 23);
            label4.TabIndex = 16;
            label4.Text = "Phòng ban: ";
            // 
            // cboLocTrangThai
            // 
            cboLocTrangThai.FormattingEnabled = true;
            cboLocTrangThai.Location = new Point(823, 88);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(181, 28);
            cboLocTrangThai.TabIndex = 19;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label5.Location = new Point(715, 88);
            label5.Name = "label5";
            label5.Size = new Size(96, 23);
            label5.TabIndex = 18;
            label5.Text = "Trạng thái: ";
            // 
            // btnTim
            // 
            btnTim.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnTim.Location = new Point(759, 141);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(124, 29);
            btnTim.TabIndex = 20;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnLamMoi.Location = new Point(910, 141);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 21;
            btnLamMoi.Text = "Xóa bộ lọc";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnSua.Location = new Point(560, 264);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(83, 29);
            btnSua.TabIndex = 22;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnXoa.Location = new Point(650, 264);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(83, 29);
            btnXoa.TabIndex = 23;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnDuyet
            // 
            btnDuyet.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnDuyet.Location = new Point(740, 264);
            btnDuyet.Name = "btnDuyet";
            btnDuyet.Size = new Size(83, 29);
            btnDuyet.TabIndex = 24;
            btnDuyet.Text = "Duyệt";
            btnDuyet.UseVisualStyleBackColor = true;
            btnDuyet.Click += btnDuyet_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnThem.Location = new Point(470, 264);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(83, 29);
            btnThem.TabIndex = 25;
            btnThem.Text = "Thêm ";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnHuy
            // 
            btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnHuy.Location = new Point(830, 264);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(120, 29);
            btnHuy.TabIndex = 27;
            btnHuy.Text = "Hủy quyết định";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnDuyetKy
            // 
            btnDuyetKy.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnDuyetKy.Location = new Point(958, 264);
            btnDuyetKy.Name = "btnDuyetKy";
            btnDuyetKy.Size = new Size(137, 29);
            btnDuyetKy.TabIndex = 28;
            btnDuyetKy.Text = "Duyệt cả kỳ";
            btnDuyetKy.UseVisualStyleBackColor = true;
            btnDuyetKy.Click += btnDuyetKy_Click;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Location = new Point(36, 268);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(0, 20);
            lblKetQua.TabIndex = 29;
            // 
            // dgvKTKL
            // 
            dgvKTKL.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKTKL.Location = new Point(36, 318);
            dgvKTKL.Name = "dgvKTKL";
            dgvKTKL.CellDoubleClick += dgvKTKL_CellDoubleClick;
            dgvKTKL.SelectionChanged += dgvKTKL_SelectionChanged;
            dgvKTKL.RowHeadersWidth = 51;
            dgvKTKL.Size = new Size(1059, 264);
            dgvKTKL.TabIndex = 26;
            // 
            // FormKhenThuongKyLuat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1171, 587);
            Controls.Add(lblKetQua);
            Controls.Add(btnDuyetKy);
            Controls.Add(btnHuy);
            Controls.Add(dgvKTKL);
            Controls.Add(btnThem);
            Controls.Add(btnDuyet);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(groupBox2);
            Name = "FormKhenThuongKyLuat";
            Load += FormKhenThuongKyLuat_Load;
            Text = "FormKhenThuongKyLuat";
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKTKL).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox2;
        private Label label3;
        private TextBox txtTuKhoa;
        private Label label2;
        private ComboBox cboLocTrangThai;
        private Label label5;
        private ComboBox cboLocPhongBan;
        private Label label4;
        private ComboBox cboLocPhanLoai;
        private Button btnTim;
        private Button btnLamMoi;
        private Button btnSua;
        private Button btnXoa;
        private Button btnDuyet;
        private Button btnThem;
        private DataGridView dgvKTKL;
        private Button btnHuy;
        private Button btnDuyetKy;
        private Label lblKetQua;
    }
}