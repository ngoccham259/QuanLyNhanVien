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
            lblControlDateTime = new Label();
            lblControlStatus = new Label();
            lblControlCheckIn = new Label();
            lblControlCheckOut = new Label();
            lblControlCheckInTime = new Label();
            lblControlCheckOutTime = new Label();
            SuspendLayout();
            // 
            // lblControlDateTime
            // 
            lblControlDateTime.AutoSize = true;
            lblControlDateTime.Location = new Point(22, 17);
            lblControlDateTime.Name = "lblControlDateTime";
            lblControlDateTime.Size = new Size(45, 20);
            lblControlDateTime.TabIndex = 0;
            lblControlDateTime.Text = "DATE";
            lblControlDateTime.Click += lblControlDateTime_Click;
            // 
            // lblControlStatus
            // 
            lblControlStatus.AutoSize = true;
            lblControlStatus.Location = new Point(220, 17);
            lblControlStatus.Name = "lblControlStatus";
            lblControlStatus.Size = new Size(59, 20);
            lblControlStatus.TabIndex = 1;
            lblControlStatus.Text = "STATUS";
            // 
            // lblControlCheckIn
            // 
            lblControlCheckIn.AutoSize = true;
            lblControlCheckIn.Location = new Point(22, 96);
            lblControlCheckIn.Name = "lblControlCheckIn";
            lblControlCheckIn.Size = new Size(50, 20);
            lblControlCheckIn.TabIndex = 2;
            lblControlCheckIn.Text = "label1";
            // 
            // lblControlCheckOut
            // 
            lblControlCheckOut.AutoSize = true;
            lblControlCheckOut.Location = new Point(22, 156);
            lblControlCheckOut.Name = "lblControlCheckOut";
            lblControlCheckOut.Size = new Size(50, 20);
            lblControlCheckOut.TabIndex = 3;
            lblControlCheckOut.Text = "label1";
            lblControlCheckOut.Click += lblControlCheckOut_Click;
            // 
            // lblControlCheckInTime
            // 
            lblControlCheckInTime.AutoSize = true;
            lblControlCheckInTime.Location = new Point(220, 96);
            lblControlCheckInTime.Name = "lblControlCheckInTime";
            lblControlCheckInTime.Size = new Size(50, 20);
            lblControlCheckInTime.TabIndex = 4;
            lblControlCheckInTime.Text = "label1";
            lblControlCheckInTime.Click += label1_Click;
            // 
            // lblControlCheckOutTime
            // 
            lblControlCheckOutTime.AutoSize = true;
            lblControlCheckOutTime.Location = new Point(220, 156);
            lblControlCheckOutTime.Name = "lblControlCheckOutTime";
            lblControlCheckOutTime.Size = new Size(50, 20);
            lblControlCheckOutTime.TabIndex = 5;
            lblControlCheckOutTime.Text = "label1";
            lblControlCheckOutTime.Click += lblControlCheckOutTime_Click;
            // 
            // AttendanceControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblControlCheckOutTime);
            Controls.Add(lblControlCheckInTime);
            Controls.Add(lblControlCheckOut);
            Controls.Add(lblControlCheckIn);
            Controls.Add(lblControlStatus);
            Controls.Add(lblControlDateTime);
            Name = "AttendanceControl";
            Size = new Size(345, 267);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblControlDateTime;
        private Label lblControlStatus;
        private Label lblControlCheckIn;
        private Label lblControlCheckOut;
        private Label lblControlCheckInTime;
        private Label lblControlCheckOutTime;
    }
}
