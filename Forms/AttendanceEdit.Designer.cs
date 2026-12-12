namespace QuanLyNhanVien.Forms
{
    partial class AttendanceEdit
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
            label1 = new Label();
            label2 = new Label();
            cmbStatus = new ComboBox();
            btnConfirm = new Button();
            label3 = new Label();
            tpkIn = new DateTimePicker();
            tpkOut = new DateTimePicker();
            btnCancer = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 22);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 0;
            label1.Text = "Giờ Vào";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 64);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 1;
            label2.Text = "Giờ ra";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "PRESENT", "LEAVE", "LATE", "ABSENT", "DAY_OFF", "MISSING_PUNCH" });
            cmbStatus.Location = new Point(304, 64);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(157, 28);
            cmbStatus.TabIndex = 2;
            // 
            // btnConfirm
            // 
            btnConfirm.Location = new Point(464, 109);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(94, 29);
            btnConfirm.TabIndex = 3;
            btnConfirm.Text = "Xác Nhận";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(304, 41);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 6;
            label3.Text = "Trạng Thái";
            // 
            // tpkIn
            // 
            tpkIn.CustomFormat = "HH:mm:ss";
            tpkIn.Format = DateTimePickerFormat.Time;
            tpkIn.Location = new Point(129, 20);
            tpkIn.Name = "tpkIn";
            tpkIn.ShowUpDown = true;
            tpkIn.Size = new Size(121, 27);
            tpkIn.TabIndex = 7;
            // 
            // tpkOut
            // 
            tpkOut.CustomFormat = "HH:mm:ss";
            tpkOut.Format = DateTimePickerFormat.Time;
            tpkOut.Location = new Point(129, 64);
            tpkOut.Name = "tpkOut";
            tpkOut.ShowUpDown = true;
            tpkOut.Size = new Size(121, 27);
            tpkOut.TabIndex = 8;
            // 
            // btnCancer
            // 
            btnCancer.Location = new Point(364, 109);
            btnCancer.Name = "btnCancer";
            btnCancer.Size = new Size(94, 29);
            btnCancer.TabIndex = 9;
            btnCancer.Text = "Hủy";
            btnCancer.UseVisualStyleBackColor = true;
            btnCancer.Click += btnCancer_Click;
            // 
            // AttendanceEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(570, 150);
            Controls.Add(btnCancer);
            Controls.Add(tpkOut);
            Controls.Add(tpkIn);
            Controls.Add(label3);
            Controls.Add(btnConfirm);
            Controls.Add(cmbStatus);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AttendanceEdit";
            Text = "Thay Đổi Dữ Liệu Chấm Công";
            Load += AttendanceEdit_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox cmbStatus;
        private Button btnConfirm;
        private Label label3;
        private DateTimePicker tpkIn;
        private DateTimePicker tpkOut;
        private Button btnCancer;
    }
}