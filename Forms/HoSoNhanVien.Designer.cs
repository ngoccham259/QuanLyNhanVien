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
            btnUpdate = new Button();
            btnDelete = new Button();
            btnView = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHoSoNhanVien).BeginInit();
            SuspendLayout();
            // 
            // dgvHoSoNhanVien
            // 
            dgvHoSoNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoSoNhanVien.Columns.AddRange(new DataGridViewColumn[] { MaNhanVien, TenNhanVien, ChucDanh, PhongBan, Email, SoDienThoai, DiaChi });
            dgvHoSoNhanVien.Location = new Point(23, 31);
            dgvHoSoNhanVien.Name = "dgvHoSoNhanVien";
            dgvHoSoNhanVien.RowHeadersWidth = 51;
            dgvHoSoNhanVien.Size = new Size(928, 384);
            dgvHoSoNhanVien.TabIndex = 0;
            // 
            // MaNhanVien
            // 
            MaNhanVien.HeaderText = "Mã nhân viên";
            MaNhanVien.MinimumWidth = 6;
            MaNhanVien.Name = "MaNhanVien";
            MaNhanVien.Width = 125;
            // 
            // TenNhanVien
            // 
            TenNhanVien.HeaderText = "Tên nhân viên";
            TenNhanVien.MinimumWidth = 6;
            TenNhanVien.Name = "TenNhanVien";
            TenNhanVien.Width = 125;
            // 
            // ChucDanh
            // 
            ChucDanh.HeaderText = "Chức danh";
            ChucDanh.MinimumWidth = 6;
            ChucDanh.Name = "ChucDanh";
            ChucDanh.Width = 125;
            // 
            // PhongBan
            // 
            PhongBan.HeaderText = "Phòng ban";
            PhongBan.MinimumWidth = 6;
            PhongBan.Name = "PhongBan";
            PhongBan.Width = 125;
            // 
            // Email
            // 
            Email.HeaderText = "Email";
            Email.MinimumWidth = 6;
            Email.Name = "Email";
            Email.Width = 125;
            // 
            // SoDienThoai
            // 
            SoDienThoai.HeaderText = "Số điện thoại";
            SoDienThoai.MinimumWidth = 6;
            SoDienThoai.Name = "SoDienThoai";
            SoDienThoai.Width = 125;
            // 
            // DiaChi
            // 
            DiaChi.HeaderText = "Địa chỉ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            DiaChi.Width = 125;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(973, 104);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(124, 29);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Thêm nhân viên";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(973, 149);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(124, 53);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Sửa thông tin nhân viên";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(973, 219);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(124, 29);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Xóa nhân viên";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnView
            // 
            btnView.Location = new Point(973, 31);
            btnView.Name = "btnView";
            btnView.Size = new Size(124, 56);
            btnView.TabIndex = 4;
            btnView.Text = "Xem thông tin nhân viên";
            btnView.UseVisualStyleBackColor = true;
            // 
            // HoSoNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1150, 450);
            Controls.Add(btnView);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dgvHoSoNhanVien);
            Name = "HoSoNhanVien";
            Text = "HoSoNhanVien";
            ((System.ComponentModel.ISupportInitialize)dgvHoSoNhanVien).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvHoSoNhanVien;
        private DataGridViewTextBoxColumn MaNhanVien;
        private DataGridViewTextBoxColumn TenNhanVien;
        private DataGridViewTextBoxColumn ChucDanh;
        private DataGridViewTextBoxColumn PhongBan;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn SoDienThoai;
        private DataGridViewTextBoxColumn DiaChi;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnView;
    }
}