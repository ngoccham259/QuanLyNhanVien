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
            label1 = new Label();
            label2 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblAttendanceTotaWorkDays = new Label();
            lblAttendanceTotalInTimeDays = new Label();
            lblAttendanceTotalLateDays = new Label();
            lblAttendanceTotalLeaveDays = new Label();
            tlpCelendar.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // cboMonth
            // 
            cboMonth.FormattingEnabled = true;
            cboMonth.Location = new Point(84, 12);
            cboMonth.Name = "cboMonth";
            cboMonth.Size = new Size(151, 28);
            cboMonth.TabIndex = 11;
            cboMonth.SelectedIndexChanged += cboMonth_SelectedIndexChanged;
            // 
            // cboYear
            // 
            cboYear.FormattingEnabled = true;
            cboYear.Location = new Point(314, 12);
            cboYear.Name = "cboYear";
            cboYear.Size = new Size(151, 28);
            cboYear.TabIndex = 12;
            cboYear.SelectedIndexChanged += cboYear_SelectedIndexChanged;
            // 
            // tlpCelendar
            // 
            tlpCelendar.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tlpCelendar.ColumnCount = 7;
            tlpCelendar.ColumnStyles.Add(new ColumnStyle());
            tlpCelendar.ColumnStyles.Add(new ColumnStyle());
            tlpCelendar.ColumnStyles.Add(new ColumnStyle());
            tlpCelendar.ColumnStyles.Add(new ColumnStyle());
            tlpCelendar.ColumnStyles.Add(new ColumnStyle());
            tlpCelendar.ColumnStyles.Add(new ColumnStyle());
            tlpCelendar.ColumnStyles.Add(new ColumnStyle());
            tlpCelendar.Controls.Add(lblSunday, 6, 0);
            tlpCelendar.Controls.Add(lblSaturday, 5, 0);
            tlpCelendar.Controls.Add(lblFriday, 4, 0);
            tlpCelendar.Controls.Add(lblThursday, 3, 0);
            tlpCelendar.Controls.Add(lblWednesday, 2, 0);
            tlpCelendar.Controls.Add(lblTuesday, 1, 0);
            tlpCelendar.Controls.Add(lblMonday, 0, 0);
            tlpCelendar.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpCelendar.Location = new Point(12, 73);
            tlpCelendar.Name = "tlpCelendar";
            tlpCelendar.RowCount = 7;
            tlpCelendar.RowStyles.Add(new RowStyle());
            tlpCelendar.RowStyles.Add(new RowStyle());
            tlpCelendar.RowStyles.Add(new RowStyle());
            tlpCelendar.RowStyles.Add(new RowStyle());
            tlpCelendar.RowStyles.Add(new RowStyle());
            tlpCelendar.RowStyles.Add(new RowStyle());
            tlpCelendar.RowStyles.Add(new RowStyle());
            tlpCelendar.Size = new Size(1126, 531);
            tlpCelendar.TabIndex = 13;
            tlpCelendar.Click += tlpCelendar_Click;
            tlpCelendar.DoubleClick += tlpCelendar_DoubleClick;
            // 
            // lblSunday
            // 
            lblSunday.AutoSize = true;
            lblSunday.BackColor = SystemColors.ActiveCaption;
            lblSunday.Dock = DockStyle.Fill;
            lblSunday.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSunday.Location = new Point(490, 1);
            lblSunday.Margin = new Padding(0);
            lblSunday.Name = "lblSunday";
            lblSunday.Size = new Size(635, 25);
            lblSunday.TabIndex = 6;
            lblSunday.Text = "Chủ Nhật";
            lblSunday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSaturday
            // 
            lblSaturday.AutoSize = true;
            lblSaturday.BackColor = SystemColors.ActiveCaption;
            lblSaturday.Dock = DockStyle.Fill;
            lblSaturday.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSaturday.Location = new Point(406, 1);
            lblSaturday.Margin = new Padding(0);
            lblSaturday.Name = "lblSaturday";
            lblSaturday.Size = new Size(83, 25);
            lblSaturday.TabIndex = 5;
            lblSaturday.Text = "Thứ Bảy";
            lblSaturday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFriday
            // 
            lblFriday.AutoSize = true;
            lblFriday.BackColor = SystemColors.ActiveCaption;
            lblFriday.Dock = DockStyle.Fill;
            lblFriday.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFriday.Location = new Point(323, 1);
            lblFriday.Margin = new Padding(0);
            lblFriday.Name = "lblFriday";
            lblFriday.Size = new Size(82, 25);
            lblFriday.TabIndex = 4;
            lblFriday.Text = "Thứ Sáu";
            lblFriday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblThursday
            // 
            lblThursday.AutoSize = true;
            lblThursday.BackColor = SystemColors.ActiveCaption;
            lblThursday.Dock = DockStyle.Fill;
            lblThursday.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThursday.Location = new Point(231, 1);
            lblThursday.Margin = new Padding(0);
            lblThursday.Name = "lblThursday";
            lblThursday.Size = new Size(91, 25);
            lblThursday.TabIndex = 3;
            lblThursday.Text = "Thứ Năm";
            lblThursday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWednesday
            // 
            lblWednesday.AutoSize = true;
            lblWednesday.BackColor = SystemColors.ActiveCaption;
            lblWednesday.Dock = DockStyle.Fill;
            lblWednesday.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWednesday.Location = new Point(156, 1);
            lblWednesday.Margin = new Padding(0);
            lblWednesday.Name = "lblWednesday";
            lblWednesday.Size = new Size(74, 25);
            lblWednesday.TabIndex = 2;
            lblWednesday.Text = "Thứ Tư";
            lblWednesday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTuesday
            // 
            lblTuesday.AutoSize = true;
            lblTuesday.BackColor = SystemColors.ActiveCaption;
            lblTuesday.Dock = DockStyle.Fill;
            lblTuesday.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTuesday.Location = new Point(82, 1);
            lblTuesday.Margin = new Padding(0);
            lblTuesday.Name = "lblTuesday";
            lblTuesday.Size = new Size(73, 25);
            lblTuesday.TabIndex = 1;
            lblTuesday.Text = "Thứ Ba";
            lblTuesday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMonday
            // 
            lblMonday.AutoSize = true;
            lblMonday.BackColor = SystemColors.ActiveCaption;
            lblMonday.Dock = DockStyle.Fill;
            lblMonday.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMonday.Location = new Point(1, 1);
            lblMonday.Margin = new Padding(0);
            lblMonday.Name = "lblMonday";
            lblMonday.Size = new Size(80, 25);
            lblMonday.TabIndex = 0;
            lblMonday.Text = "Thứ Hai";
            lblMonday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(16, 12);
            label1.Name = "label1";
            label1.Size = new Size(62, 25);
            label1.TabIndex = 14;
            label1.Text = "Tháng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Control;
            label2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(256, 12);
            label2.Name = "label2";
            label2.Size = new Size(52, 25);
            label2.TabIndex = 15;
            label2.Text = "Năm";
            label2.Click += label2_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(lblAttendanceTotaWorkDays, 0, 0);
            tableLayoutPanel1.Controls.Add(lblAttendanceTotalInTimeDays, 1, 0);
            tableLayoutPanel1.Controls.Add(lblAttendanceTotalLateDays, 0, 1);
            tableLayoutPanel1.Controls.Add(lblAttendanceTotalLeaveDays, 2, 0);
            tableLayoutPanel1.Location = new Point(548, 12);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(419, 55);
            tableLayoutPanel1.TabIndex = 16;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // lblAttendanceTotaWorkDays
            // 
            lblAttendanceTotaWorkDays.AutoSize = true;
            lblAttendanceTotaWorkDays.BackColor = SystemColors.AppWorkspace;
            lblAttendanceTotaWorkDays.Dock = DockStyle.Fill;
            lblAttendanceTotaWorkDays.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAttendanceTotaWorkDays.Location = new Point(3, 0);
            lblAttendanceTotaWorkDays.Name = "lblAttendanceTotaWorkDays";
            lblAttendanceTotaWorkDays.Size = new Size(203, 27);
            lblAttendanceTotaWorkDays.TabIndex = 0;
            lblAttendanceTotaWorkDays.Text = "lblAttendanceTotaWorkDay";
            // 
            // lblAttendanceTotalInTimeDays
            // 
            lblAttendanceTotalInTimeDays.AutoSize = true;
            lblAttendanceTotalInTimeDays.BackColor = SystemColors.AppWorkspace;
            lblAttendanceTotalInTimeDays.Dock = DockStyle.Fill;
            lblAttendanceTotalInTimeDays.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAttendanceTotalInTimeDays.Location = new Point(212, 0);
            lblAttendanceTotalInTimeDays.Name = "lblAttendanceTotalInTimeDays";
            lblAttendanceTotalInTimeDays.Size = new Size(204, 27);
            lblAttendanceTotalInTimeDays.TabIndex = 1;
            lblAttendanceTotalInTimeDays.Text = "label3";
            // 
            // lblAttendanceTotalLateDays
            // 
            lblAttendanceTotalLateDays.AutoSize = true;
            lblAttendanceTotalLateDays.BackColor = SystemColors.AppWorkspace;
            lblAttendanceTotalLateDays.Dock = DockStyle.Fill;
            lblAttendanceTotalLateDays.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAttendanceTotalLateDays.Location = new Point(212, 27);
            lblAttendanceTotalLateDays.Name = "lblAttendanceTotalLateDays";
            lblAttendanceTotalLateDays.Size = new Size(204, 28);
            lblAttendanceTotalLateDays.TabIndex = 2;
            lblAttendanceTotalLateDays.Text = "label3";
            // 
            // lblAttendanceTotalLeaveDays
            // 
            lblAttendanceTotalLeaveDays.AutoSize = true;
            lblAttendanceTotalLeaveDays.BackColor = SystemColors.ButtonShadow;
            lblAttendanceTotalLeaveDays.Dock = DockStyle.Fill;
            lblAttendanceTotalLeaveDays.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAttendanceTotalLeaveDays.Location = new Point(3, 27);
            lblAttendanceTotalLeaveDays.Name = "lblAttendanceTotalLeaveDays";
            lblAttendanceTotalLeaveDays.Size = new Size(203, 28);
            lblAttendanceTotalLeaveDays.TabIndex = 4;
            lblAttendanceTotalLeaveDays.Text = "label3";
            // 
            // EmployeeInformation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1144, 569);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(tlpCelendar);
            Controls.Add(cboYear);
            Controls.Add(cboMonth);
            Name = "EmployeeInformation";
            Text = "Lịch Chấm Công";
            Load += EmployeeInformation_Load;
            tlpCelendar.ResumeLayout(false);
            tlpCelendar.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cboMonth;
        private ComboBox cboYear;
        private TableLayoutPanel tlpCelendar;
        private Label lblSunday;
        private Label lblSaturday;
        private Label lblFriday;
        private Label lblThursday;
        private Label lblTuesday;
        private Label lblMonday;
        private Label label1;
        private Label label2;
        internal Label lblWednesday;
        private TableLayoutPanel tableLayoutPanel1;
        private Label lblAttendanceTotaWorkDays;
        private Label lblAttendanceTotalInTimeDays;
        private Label lblAttendanceTotalLateDays;
        private Label lblAttendanceTotalLeaveDays;
    }
}