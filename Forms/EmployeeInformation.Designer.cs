namespace QuanLyNhanVien.Forms
{
    partial class EmployeeInformation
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
            pbxEmployee = new PictureBox();
            lblEmployeeName = new Label();
            lblEmployeeCode = new Label();
            lblEmployeeTitle = new Label();
            lblEmployeeStatus = new Label();
            lblEmployeeDepartment = new Label();
            lblEmployeePhoneNumber = new Label();
            lblEmploeeEmail = new Label();
            lblEmployeeHiredate = new Label();
            lblEmployeeSalaryType = new Label();
            lblEmployeeEndDate = new Label();
            cboMonth = new ComboBox();
            cboYear = new ComboBox();
            tlpCelendar = new TableLayoutPanel();
            lblSunday = new Label();
            lblSaturday = new Label();
            lblFriday = new Label();
            lblThursday = new Label();
            lblWednesday = new Label();
            lblTuesday = new Label();
            lblMonday = new Label();
            ((System.ComponentModel.ISupportInitialize)pbxEmployee).BeginInit();
            tlpCelendar.SuspendLayout();
            SuspendLayout();
            // 
            // pbxEmployee
            // 
            pbxEmployee.Location = new Point(27, 23);
            pbxEmployee.Name = "pbxEmployee";
            pbxEmployee.Size = new Size(182, 254);
            pbxEmployee.TabIndex = 0;
            pbxEmployee.TabStop = false;
            pbxEmployee.Click += pictureBox1_Click;
            // 
            // lblEmployeeName
            // 
            lblEmployeeName.AutoSize = true;
            lblEmployeeName.Location = new Point(242, 23);
            lblEmployeeName.Name = "lblEmployeeName";
            lblEmployeeName.Size = new Size(51, 20);
            lblEmployeeName.TabIndex = 1;
            lblEmployeeName.Text = "NAME";
            // 
            // lblEmployeeCode
            // 
            lblEmployeeCode.AutoSize = true;
            lblEmployeeCode.Location = new Point(242, 63);
            lblEmployeeCode.Name = "lblEmployeeCode";
            lblEmployeeCode.Size = new Size(48, 20);
            lblEmployeeCode.TabIndex = 2;
            lblEmployeeCode.Text = "CODE";
            lblEmployeeCode.Click += label1_Click;
            // 
            // lblEmployeeTitle
            // 
            lblEmployeeTitle.AutoSize = true;
            lblEmployeeTitle.Location = new Point(319, 63);
            lblEmployeeTitle.Name = "lblEmployeeTitle";
            lblEmployeeTitle.Size = new Size(38, 20);
            lblEmployeeTitle.TabIndex = 3;
            lblEmployeeTitle.Text = "Title";
            // 
            // lblEmployeeStatus
            // 
            lblEmployeeStatus.AutoSize = true;
            lblEmployeeStatus.Location = new Point(243, 108);
            lblEmployeeStatus.Name = "lblEmployeeStatus";
            lblEmployeeStatus.Size = new Size(49, 20);
            lblEmployeeStatus.TabIndex = 4;
            lblEmployeeStatus.Text = "Status";
            lblEmployeeStatus.Click += lblEmployeeStatus_Click;
            // 
            // lblEmployeeDepartment
            // 
            lblEmployeeDepartment.AutoSize = true;
            lblEmployeeDepartment.Location = new Point(243, 153);
            lblEmployeeDepartment.Name = "lblEmployeeDepartment";
            lblEmployeeDepartment.Size = new Size(50, 20);
            lblEmployeeDepartment.TabIndex = 5;
            lblEmployeeDepartment.Text = "label1";
            // 
            // lblEmployeePhoneNumber
            // 
            lblEmployeePhoneNumber.AutoSize = true;
            lblEmployeePhoneNumber.Location = new Point(243, 196);
            lblEmployeePhoneNumber.Name = "lblEmployeePhoneNumber";
            lblEmployeePhoneNumber.Size = new Size(50, 20);
            lblEmployeePhoneNumber.TabIndex = 6;
            lblEmployeePhoneNumber.Text = "label1";
            // 
            // lblEmploeeEmail
            // 
            lblEmploeeEmail.AutoSize = true;
            lblEmploeeEmail.Location = new Point(243, 240);
            lblEmploeeEmail.Name = "lblEmploeeEmail";
            lblEmploeeEmail.Size = new Size(50, 20);
            lblEmploeeEmail.TabIndex = 7;
            lblEmploeeEmail.Text = "label1";
            // 
            // lblEmployeeHiredate
            // 
            lblEmployeeHiredate.AutoSize = true;
            lblEmployeeHiredate.Location = new Point(509, 23);
            lblEmployeeHiredate.Name = "lblEmployeeHiredate";
            lblEmployeeHiredate.Size = new Size(50, 20);
            lblEmployeeHiredate.TabIndex = 8;
            lblEmployeeHiredate.Text = "label1";
            // 
            // lblEmployeeSalaryType
            // 
            lblEmployeeSalaryType.AutoSize = true;
            lblEmployeeSalaryType.Location = new Point(509, 125);
            lblEmployeeSalaryType.Name = "lblEmployeeSalaryType";
            lblEmployeeSalaryType.Size = new Size(50, 20);
            lblEmployeeSalaryType.TabIndex = 9;
            lblEmployeeSalaryType.Text = "label1";
            // 
            // lblEmployeeEndDate
            // 
            lblEmployeeEndDate.AutoSize = true;
            lblEmployeeEndDate.Location = new Point(509, 76);
            lblEmployeeEndDate.Name = "lblEmployeeEndDate";
            lblEmployeeEndDate.Size = new Size(50, 20);
            lblEmployeeEndDate.TabIndex = 10;
            lblEmployeeEndDate.Text = "label1";
            // 
            // cboMonth
            // 
            cboMonth.FormattingEnabled = true;
            cboMonth.Location = new Point(27, 328);
            cboMonth.Name = "cboMonth";
            cboMonth.Size = new Size(151, 28);
            cboMonth.TabIndex = 11;
            // 
            // cboYear
            // 
            cboYear.FormattingEnabled = true;
            cboYear.Location = new Point(206, 328);
            cboYear.Name = "cboYear";
            cboYear.Size = new Size(151, 28);
            cboYear.TabIndex = 12;
            // 
            // tlpCelendar
            // 
            tlpCelendar.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tlpCelendar.ColumnCount = 7;
            tlpCelendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tlpCelendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tlpCelendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tlpCelendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tlpCelendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tlpCelendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tlpCelendar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tlpCelendar.Controls.Add(lblSunday, 6, 0);
            tlpCelendar.Controls.Add(lblSaturday, 5, 0);
            tlpCelendar.Controls.Add(lblFriday, 4, 0);
            tlpCelendar.Controls.Add(lblThursday, 3, 0);
            tlpCelendar.Controls.Add(lblWednesday, 2, 0);
            tlpCelendar.Controls.Add(lblTuesday, 1, 0);
            tlpCelendar.Controls.Add(lblMonday, 0, 0);
            tlpCelendar.Location = new Point(27, 386);
            tlpCelendar.Name = "tlpCelendar";
            tlpCelendar.RowCount = 7;
            tlpCelendar.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tlpCelendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tlpCelendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tlpCelendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tlpCelendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tlpCelendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tlpCelendar.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tlpCelendar.Size = new Size(1281, 304);
            tlpCelendar.TabIndex = 13;
            // 
            // lblSunday
            // 
            lblSunday.AutoSize = true;
            lblSunday.Location = new Point(1096, 1);
            lblSunday.Name = "lblSunday";
            lblSunday.Size = new Size(70, 20);
            lblSunday.TabIndex = 6;
            lblSunday.Text = "Chủ Nhật";
            // 
            // lblSaturday
            // 
            lblSaturday.AutoSize = true;
            lblSaturday.Location = new Point(914, 1);
            lblSaturday.Name = "lblSaturday";
            lblSaturday.Size = new Size(62, 20);
            lblSaturday.TabIndex = 5;
            lblSaturday.Text = "Thứ Bảy";
            // 
            // lblFriday
            // 
            lblFriday.AutoSize = true;
            lblFriday.Location = new Point(732, 1);
            lblFriday.Name = "lblFriday";
            lblFriday.Size = new Size(62, 20);
            lblFriday.TabIndex = 4;
            lblFriday.Text = "Thứ Sáu";
            // 
            // lblThursday
            // 
            lblThursday.AutoSize = true;
            lblThursday.Location = new Point(550, 1);
            lblThursday.Name = "lblThursday";
            lblThursday.Size = new Size(70, 20);
            lblThursday.TabIndex = 3;
            lblThursday.Text = "Thứ Năm";
            // 
            // lblWednesday
            // 
            lblWednesday.AutoSize = true;
            lblWednesday.Location = new Point(368, 1);
            lblWednesday.Name = "lblWednesday";
            lblWednesday.Size = new Size(55, 20);
            lblWednesday.TabIndex = 2;
            lblWednesday.Text = "Thứ Tư";
            // 
            // lblTuesday
            // 
            lblTuesday.AutoSize = true;
            lblTuesday.Location = new Point(186, 1);
            lblTuesday.Name = "lblTuesday";
            lblTuesday.Size = new Size(55, 20);
            lblTuesday.TabIndex = 1;
            lblTuesday.Text = "Thứ Ba";
            // 
            // lblMonday
            // 
            lblMonday.AutoSize = true;
            lblMonday.Location = new Point(4, 1);
            lblMonday.Name = "lblMonday";
            lblMonday.Size = new Size(61, 20);
            lblMonday.TabIndex = 0;
            lblMonday.Text = "Thứ Hai";
            // 
            // EmployeeInformation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1345, 702);
            Controls.Add(tlpCelendar);
            Controls.Add(cboYear);
            Controls.Add(cboMonth);
            Controls.Add(lblEmployeeEndDate);
            Controls.Add(lblEmployeeSalaryType);
            Controls.Add(lblEmployeeHiredate);
            Controls.Add(lblEmploeeEmail);
            Controls.Add(lblEmployeePhoneNumber);
            Controls.Add(lblEmployeeDepartment);
            Controls.Add(lblEmployeeStatus);
            Controls.Add(lblEmployeeTitle);
            Controls.Add(lblEmployeeCode);
            Controls.Add(lblEmployeeName);
            Controls.Add(pbxEmployee);
            Name = "EmployeeInformation";
            Text = "EmployeeSchedule";
            Load += EmployeeInformation_Load;
            cboMonth.SelectedIndexChanged += cboMonth_SelectedIndexChanged;
            cboYear.SelectedIndexChanged += cboYear_SelectedIndexChanged;
            ((System.ComponentModel.ISupportInitialize)pbxEmployee).EndInit();
            tlpCelendar.ResumeLayout(false);
            tlpCelendar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbxEmployee;
        private Label lblEmployeeName;
        private Label lblEmployeeCode;
        private Label lblEmployeeTitle;
        private Label lblEmployeeStatus;
        private Label lblEmployeeDepartment;
        private Label lblEmployeePhoneNumber;
        private Label lblEmploeeEmail;
        private Label lblEmployeeHiredate;
        private Label lblEmployeeSalaryType;
        private Label lblEmployeeEndDate;
        private ComboBox cboMonth;
        private ComboBox cboYear;
        private TableLayoutPanel tlpCelendar;
        private Label lblSunday;
        private Label lblSaturday;
        private Label lblFriday;
        private Label lblThursday;
        private Label lblWednesday;
        private Label lblTuesday;
        private Label lblMonday;
    }
}