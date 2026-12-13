namespace QuanLyNhanVien.Forms
{
    partial class SalaryCalulate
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
            cmbMonth = new ComboBox();
            cmbYear = new ComboBox();
            dgvSalary = new DataGridView();
            clmEmpCode = new DataGridViewTextBoxColumn();
            clnEmpName = new DataGridViewTextBoxColumn();
            clnTotalSalary = new DataGridViewTextBoxColumn();
            clnSalaryBase = new DataGridViewTextBoxColumn();
            clnWeightHour = new DataGridViewTextBoxColumn();
            clnPromotion = new DataGridViewTextBoxColumn();
            clnDeduction = new DataGridViewTextBoxColumn();
            clnMore = new DataGridViewButtonColumn();
            btnCalculate = new Button();
            label1 = new Label();
            label2 = new Label();
            btnConfirm = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            label3 = new Label();
            btnViewSalary = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSalary).BeginInit();
            SuspendLayout();
            // 
            // cmbMonth
            // 
            cmbMonth.FormattingEnabled = true;
            cmbMonth.Location = new Point(100, 30);
            cmbMonth.Name = "cmbMonth";
            cmbMonth.Size = new Size(151, 28);
            cmbMonth.TabIndex = 0;
            cmbMonth.SelectedIndexChanged += cmbMonth_SelectedIndexChanged;
            // 
            // cmbYear
            // 
            cmbYear.FormattingEnabled = true;
            cmbYear.Location = new Point(333, 30);
            cmbYear.Name = "cmbYear";
            cmbYear.Size = new Size(151, 28);
            cmbYear.TabIndex = 1;
            cmbYear.SelectedIndexChanged += cmbYear_SelectedIndexChanged;
            // 
            // dgvSalary
            // 
            dgvSalary.BackgroundColor = SystemColors.ButtonFace;
            dgvSalary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSalary.Columns.AddRange(new DataGridViewColumn[] { clmEmpCode, clnEmpName, clnTotalSalary, clnSalaryBase, clnWeightHour, clnPromotion, clnDeduction, clnMore });
            dgvSalary.Location = new Point(12, 124);
            dgvSalary.Name = "dgvSalary";
            dgvSalary.RowHeadersWidth = 51;
            dgvSalary.Size = new Size(1051, 339);
            dgvSalary.TabIndex = 2;
            dgvSalary.CellContentClick += T_CellContentClick;
            // 
            // clmEmpCode
            // 
            clmEmpCode.HeaderText = "Mã Nhân Viên";
            clmEmpCode.MinimumWidth = 6;
            clmEmpCode.Name = "clmEmpCode";
            clmEmpCode.Width = 125;
            // 
            // clnEmpName
            // 
            clnEmpName.HeaderText = "Tên Nhân Viên";
            clnEmpName.MinimumWidth = 6;
            clnEmpName.Name = "clnEmpName";
            clnEmpName.Width = 125;
            // 
            // clnTotalSalary
            // 
            clnTotalSalary.HeaderText = "Lương Tháng";
            clnTotalSalary.MinimumWidth = 6;
            clnTotalSalary.Name = "clnTotalSalary";
            clnTotalSalary.Width = 125;
            // 
            // clnSalaryBase
            // 
            clnSalaryBase.HeaderText = "Lương Cơ Bản";
            clnSalaryBase.MinimumWidth = 6;
            clnSalaryBase.Name = "clnSalaryBase";
            clnSalaryBase.Width = 125;
            // 
            // clnWeightHour
            // 
            clnWeightHour.HeaderText = "Lương Tăng Ca";
            clnWeightHour.MinimumWidth = 6;
            clnWeightHour.Name = "clnWeightHour";
            clnWeightHour.Width = 125;
            // 
            // clnPromotion
            // 
            clnPromotion.HeaderText = "Thưởng";
            clnPromotion.MinimumWidth = 6;
            clnPromotion.Name = "clnPromotion";
            clnPromotion.Width = 125;
            // 
            // clnDeduction
            // 
            clnDeduction.HeaderText = "Phạt";
            clnDeduction.MinimumWidth = 6;
            clnDeduction.Name = "clnDeduction";
            clnDeduction.Width = 125;
            // 
            // clnMore
            // 
            clnMore.HeaderText = "Chi Tiết";
            clnMore.MinimumWidth = 6;
            clnMore.Name = "clnMore";
            clnMore.Text = "Chi Tiết";
            clnMore.UseColumnTextForButtonValue = true;
            clnMore.Width = 125;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(522, 30);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(94, 28);
            btnCalculate.TabIndex = 3;
            btnCalculate.Text = "Tính Lương";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 30);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 4;
            label1.Text = "Tháng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(272, 30);
            label2.Name = "label2";
            label2.Size = new Size(41, 20);
            label2.TabIndex = 5;
            label2.Text = "Năm";
            // 
            // btnConfirm
            // 
            btnConfirm.Location = new Point(847, 30);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(216, 37);
            btnConfirm.TabIndex = 6;
            btnConfirm.Text = "Lưu Bảng Lương";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += buttonConfirm_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(100, 74);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(384, 27);
            txtSearch.TabIndex = 7;
            txtSearch.TextChanged += textBox1_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(522, 74);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "Tìm Kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 74);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 9;
            label3.Text = "Tìm Kiếm";
            // 
            // btnViewSalary
            // 
            btnViewSalary.Location = new Point(640, 30);
            btnViewSalary.Name = "btnViewSalary";
            btnViewSalary.Size = new Size(94, 29);
            btnViewSalary.TabIndex = 10;
            btnViewSalary.Text = "Xem Lương";
            btnViewSalary.UseVisualStyleBackColor = true;
            btnViewSalary.Click += btnViewSalary_Click;
            // 
            // SalaryCalulate
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1085, 496);
            Controls.Add(btnViewSalary);
            Controls.Add(label3);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnConfirm);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCalculate);
            Controls.Add(dgvSalary);
            Controls.Add(cmbYear);
            Controls.Add(cmbMonth);
            Name = "SalaryCalulate";
            Text = "Lương Tháng";
            Load += SalaryCalulate_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSalary).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cmbMonth;
        private ComboBox cmbYear;
        private DataGridView dgvSalary;
        private Button btnCalculate;
        private Label label1;
        private Label label2;
        private Button btnConfirm;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label label3;
        private DataGridViewTextBoxColumn clmEmpCode;
        private DataGridViewTextBoxColumn clnEmpName;
        private DataGridViewTextBoxColumn clnTotalSalary;
        private DataGridViewTextBoxColumn clnSalaryBase;
        private DataGridViewTextBoxColumn clnWeightHour;
        private DataGridViewTextBoxColumn clnPromotion;
        private DataGridViewTextBoxColumn clnDeduction;
        private DataGridViewButtonColumn clnMore;
        private Button btnViewSalary;
    }
}