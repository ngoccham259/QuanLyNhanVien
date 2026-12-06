namespace QuanLyNhanVien.Forms.Controls
{
    partial class AttendanceControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            lblCheckIn = new Label();
            lblDay = new Label();
            lblCheckOut = new Label();
            lblStatus = new Label();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(lblCheckIn, 0, 1);
            tableLayoutPanel1.Controls.Add(lblDay, 0, 0);
            tableLayoutPanel1.Controls.Add(lblCheckOut, 0, 2);
            tableLayoutPanel1.Controls.Add(lblStatus, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Size = new Size(420, 267);
            tableLayoutPanel1.TabIndex = 0;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.Dock = DockStyle.Fill;
            lblCheckIn.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblCheckIn.Location = new Point(3, 89);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(204, 89);
            lblCheckIn.TabIndex = 2;
            lblCheckIn.Text = "label1";
            lblCheckIn.Click += lblCheckIn_Click;
            // 
            // lblDay
            // 
            lblDay.AutoSize = true;
            lblDay.Dock = DockStyle.Fill;
            lblDay.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDay.Location = new Point(3, 0);
            lblDay.Name = "lblDay";
            lblDay.Size = new Size(204, 89);
            lblDay.TabIndex = 3;
            lblDay.Text = "label1";
            lblDay.Click += lblDay_Click;
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblCheckOut.Location = new Point(3, 178);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(51, 20);
            lblCheckOut.TabIndex = 6;
            lblCheckOut.Text = "label2";
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.LightGray;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(363, 5);
            lblStatus.Margin = new Padding(3, 5, 7, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(1);
            lblStatus.Size = new Size(50, 22);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "label1";
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            lblStatus.Click += lblStatus_Click;
            // 
            // AttendanceControl
            // 
            AccessibleRole = AccessibleRole.SplitButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(0);
            Name = "AttendanceControl";
            Size = new Size(420, 267);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblControlDateTime;
        private Label lblControlStatus;
        private Label lblControlCheckIn;
        private Label lblControlCheckOut;
        private Label lblControlCheckInTime;
        private Label lblControlCheckOutTime;
        private TableLayoutPanel tableLayoutPanel1;
        private Label lblCheckIn;
        private Label lblDay;
        private Label lblStatus;
        private Label lblCheckOut;
    }
}
