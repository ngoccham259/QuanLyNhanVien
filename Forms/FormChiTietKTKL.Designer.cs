namespace QuanLyNhanVien
{
    partial class FormChiTietKTKL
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
            lblTrangThai = new Label();
            label2 = new Label();
            txtSoQD = new TextBox();
            label3 = new Label();
            cboNhanVien = new ComboBox();
            cboLoai = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            dtpNgayQD = new DateTimePicker();
            label6 = new Label();
            numSoTien = new NumericUpDown();
            numThang = new NumericUpDown();
            label7 = new Label();
            label8 = new Label();
            numNam = new NumericUpDown();
            label9 = new Label();
            txtLyDo = new TextBox();
            label10 = new Label();
            btnLuu = new Button();
            btnDong = new Button();
            ((System.ComponentModel.ISupportInitialize)numSoTien).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numThang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNam).BeginInit();
            SuspendLayout();
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTrangThai.Location = new Point(57, 487);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(91, 23);
            lblTrangThai.TabIndex = 0;
            lblTrangThai.Text = "Trạng thái:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label2.Location = new Point(57, 42);
            label2.Name = "label2";
            label2.Size = new Size(126, 23);
            label2.TabIndex = 13;
            label2.Text = "Số quyết định: ";
            // 
            // txtSoQD
            // 
            txtSoQD.Location = new Point(203, 42);
            txtSoQD.Name = "txtSoQD";
            txtSoQD.Size = new Size(211, 27);
            txtSoQD.TabIndex = 14;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label3.Location = new Point(57, 97);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.No;
            label3.Size = new Size(98, 23);
            label3.TabIndex = 15;
            label3.Text = "Nhân viên: ";
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(203, 97);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(394, 28);
            cboNhanVien.TabIndex = 16;
            // 
            // cboLoai
            // 
            cboLoai.FormattingEnabled = true;
            cboLoai.Location = new Point(203, 153);
            cboLoai.Name = "cboLoai";
            cboLoai.Size = new Size(394, 28);
            cboLoai.TabIndex = 18;
            cboLoai.SelectedIndexChanged += cboLoai_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label4.Location = new Point(57, 153);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.No;
            label4.Size = new Size(50, 23);
            label4.TabIndex = 17;
            label4.Text = "Loại: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label5.Location = new Point(57, 204);
            label5.Name = "label5";
            label5.RightToLeft = RightToLeft.No;
            label5.Size = new Size(90, 23);
            label5.TabIndex = 19;
            label5.Text = "Ngày QĐ: ";
            // 
            // dtpNgayQD
            // 
            dtpNgayQD.Location = new Point(203, 204);
            dtpNgayQD.Name = "dtpNgayQD";
            dtpNgayQD.Size = new Size(250, 27);
            dtpNgayQD.TabIndex = 20;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label6.Location = new Point(57, 253);
            label6.Name = "label6";
            label6.Size = new Size(72, 23);
            label6.TabIndex = 21;
            label6.Text = "Số tiền: ";
            // 
            // numSoTien
            // 
            numSoTien.Location = new Point(203, 253);
            numSoTien.Name = "numSoTien";
            numSoTien.Size = new Size(211, 27);
            numSoTien.TabIndex = 23;
            // 
            // numThang
            // 
            numThang.Location = new Point(276, 309);
            numThang.Name = "numThang";
            numThang.Size = new Size(85, 27);
            numThang.TabIndex = 25;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label7.Location = new Point(203, 309);
            label7.Name = "label7";
            label7.Size = new Size(67, 23);
            label7.TabIndex = 24;
            label7.Text = "Tháng: ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label8.Location = new Point(57, 309);
            label8.Name = "label8";
            label8.Size = new Size(85, 23);
            label8.TabIndex = 26;
            label8.Text = "Áp dụng: ";
            // 
            // numNam
            // 
            numNam.Location = new Point(474, 309);
            numNam.Name = "numNam";
            numNam.Size = new Size(85, 27);
            numNam.TabIndex = 28;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label9.Location = new Point(399, 309);
            label9.Name = "label9";
            label9.Size = new Size(56, 23);
            label9.TabIndex = 27;
            label9.Text = "Năm: ";
            // 
            // txtLyDo
            // 
            txtLyDo.Location = new Point(203, 367);
            txtLyDo.Multiline = true;
            txtLyDo.Name = "txtLyDo";
            txtLyDo.Size = new Size(394, 86);
            txtLyDo.TabIndex = 30;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label10.Location = new Point(57, 367);
            label10.Name = "label10";
            label10.Size = new Size(60, 23);
            label10.TabIndex = 29;
            label10.Text = "Lý do: ";
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnLuu.Location = new Point(267, 533);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 31;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnDong
            // 
            btnDong.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnDong.Location = new Point(399, 533);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(94, 29);
            btnDong.TabIndex = 32;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = true;
            btnDong.Click += btnDong_Click;
            // 
            // FormChiTietKTKL
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 609);
            Controls.Add(btnDong);
            Controls.Add(btnLuu);
            Controls.Add(txtLyDo);
            Controls.Add(label10);
            Controls.Add(numNam);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(numThang);
            Controls.Add(label7);
            Controls.Add(numSoTien);
            Controls.Add(label6);
            Controls.Add(dtpNgayQD);
            Controls.Add(label5);
            Controls.Add(cboLoai);
            Controls.Add(label4);
            Controls.Add(cboNhanVien);
            Controls.Add(label3);
            Controls.Add(txtSoQD);
            Controls.Add(label2);
            Controls.Add(lblTrangThai);
            Name = "FormChiTietKTKL";
            Text = "Chi Tiết Khen Thưởng Kỉ Luật";
            Load += FormChiTietKTKL_Load;
            ((System.ComponentModel.ISupportInitialize)numSoTien).EndInit();
            ((System.ComponentModel.ISupportInitialize)numThang).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNam).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTrangThai;
        private Label label2;
        private TextBox txtSoQD;
        private Label label3;
        private ComboBox cboNhanVien;
        private ComboBox cboLoai;
        private Label label4;
        private Label label5;
        private DateTimePicker dtpNgayQD;
        private Label label6;
        private NumericUpDown numSoTien;
        private NumericUpDown numThang;
        private Label label7;
        private Label label8;
        private NumericUpDown numNam;
        private Label label9;
        private TextBox txtLyDo;
        private Label label10;
        private Button btnLuu;
        private Button btnDong;
    }
}