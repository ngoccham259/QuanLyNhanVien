namespace QuanLyNhanVien.Forms
{
    partial class Summary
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
            groupBox1 = new GroupBox();
            lblTotalWorks = new Label();
            groupBox2 = new GroupBox();
            lblTotalLeave = new Label();
            groupBox3 = new GroupBox();
            lblTotalDayOff = new Label();
            dgvSchedule = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedule).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblTotalWorks);
            groupBox1.Location = new Point(32, 25);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 125);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // lblTotalWorks
            // 
            lblTotalWorks.AutoSize = true;
            lblTotalWorks.Location = new Point(19, 55);
            lblTotalWorks.Name = "lblTotalWorks";
            lblTotalWorks.Size = new Size(50, 20);
            lblTotalWorks.TabIndex = 0;
            lblTotalWorks.Text = "label1";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblTotalLeave);
            groupBox2.Location = new Point(308, 25);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(259, 135);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // lblTotalLeave
            // 
            lblTotalLeave.AutoSize = true;
            lblTotalLeave.Location = new Point(25, 55);
            lblTotalLeave.Name = "lblTotalLeave";
            lblTotalLeave.Size = new Size(50, 20);
            lblTotalLeave.TabIndex = 1;
            lblTotalLeave.Text = "label1";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblTotalDayOff);
            groupBox3.Location = new Point(601, 25);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(250, 135);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "groupBox3";
            // 
            // lblTotalDayOff
            // 
            lblTotalDayOff.AutoSize = true;
            lblTotalDayOff.Location = new Point(19, 45);
            lblTotalDayOff.Name = "lblTotalDayOff";
            lblTotalDayOff.Size = new Size(106, 20);
            lblTotalDayOff.TabIndex = 2;
            lblTotalDayOff.Text = "lblTotalDayOff";
            // 
            // dgvSchedule
            // 
            dgvSchedule.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSchedule.Location = new Point(32, 183);
            dgvSchedule.Name = "dgvSchedule";
            dgvSchedule.RowHeadersWidth = 51;
            dgvSchedule.Size = new Size(823, 272);
            dgvSchedule.TabIndex = 3;
            // 
            // Summary
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(867, 497);
            Controls.Add(dgvSchedule);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Summary";
            Text = "Summary";
            Load += Summary_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedule).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private DataGridView dgvSchedule;
        private Label lblTotalWorks;
        private Label lblTotalLeave;
        private Label lblTotalDayOff;
    }
}