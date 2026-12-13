namespace QuanLyNhanVien
{
    partial class FormLoaiKTKL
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
            dgvLoai = new DataGridView();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            numMucTien = new NumericUpDown();
            label3 = new Label();
            cboPhanLoai = new ComboBox();
            label2 = new Label();
            txtTenLoai = new TextBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvLoai).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMucTien).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvLoai
            // 
            dgvLoai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoai.Location = new Point(104, 296);
            dgvLoai.Name = "dgvLoai";
            dgvLoai.RowHeadersWidth = 51;
            dgvLoai.Size = new Size(836, 222);
            dgvLoai.TabIndex = 21;
            dgvLoai.CellClick += dgvLoai_CellClick;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(844, 243);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(92, 27);
            btnLamMoi.TabIndex = 20;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(730, 243);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(92, 27);
            btnXoa.TabIndex = 19;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(611, 243);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(92, 27);
            btnSua.TabIndex = 18;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(491, 243);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(92, 27);
            btnThem.TabIndex = 17;
            btnThem.Text = "Thêm mới";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // numMucTien
            // 
            numMucTien.Location = new Point(635, 97);
            numMucTien.Name = "numMucTien";
            numMucTien.Size = new Size(171, 27);
            numMucTien.TabIndex = 16;
            numMucTien.ValueChanged += numMucTien_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label3.Location = new Point(506, 99);
            label3.Name = "label3";
            label3.Size = new Size(87, 23);
            label3.TabIndex = 15;
            label3.Text = "Mục tiền: ";
            // 
            // cboPhanLoai
            // 
            cboPhanLoai.FormattingEnabled = true;
            cboPhanLoai.Location = new Point(150, 96);
            cboPhanLoai.Name = "cboPhanLoai";
            cboPhanLoai.Size = new Size(329, 28);
            cboPhanLoai.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label2.Location = new Point(21, 91);
            label2.Name = "label2";
            label2.Size = new Size(90, 23);
            label2.TabIndex = 13;
            label2.Text = "Phân loại: ";
            // 
            // txtTenLoai
            // 
            txtTenLoai.Location = new Point(150, 37);
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.Size = new Size(656, 27);
            txtTenLoai.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.Location = new Point(21, 39);
            label1.Name = "label1";
            label1.Size = new Size(77, 23);
            label1.TabIndex = 11;
            label1.Text = "Tên loại: ";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(numMucTien);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cboPhanLoai);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtTenLoai);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(104, 55);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(836, 150);
            groupBox1.TabIndex = 22;
            groupBox1.TabStop = false;
            groupBox1.Text = "Khen Thưởng Kỉ Luật";
            // 
            // FormLoaiKTKL
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1037, 592);
            Controls.Add(groupBox1);
            Controls.Add(dgvLoai);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Name = "FormLoaiKTKL";
            Text = "Loại Khen Thưởng Kỉ Luật";
            Load += FormLoaiKTKL_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLoai).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMucTien).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvLoai;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private NumericUpDown numMucTien;
        private Label label3;
        private ComboBox cboPhanLoai;
        private Label label2;
        private TextBox txtTenLoai;
        private Label label1;
        private GroupBox groupBox1;
    }
}