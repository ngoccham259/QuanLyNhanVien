namespace QuanLyNhanVien
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            hoSoNhanVienToolStripMenuItem = new ToolStripMenuItem();
            khenThưởngKỷLuậtToolStripMenuItem = new ToolStripMenuItem();
            mnuLoaiKTKL = new ToolStripMenuItem();
            mnuKTKL = new ToolStripMenuItem();
            lươngNhânViênToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { hoSoNhanVienToolStripMenuItem, khenThưởngKỷLuậtToolStripMenuItem, lươngNhânViênToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1199, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // hoSoNhanVienToolStripMenuItem
            // 
            hoSoNhanVienToolStripMenuItem.Name = "hoSoNhanVienToolStripMenuItem";
            hoSoNhanVienToolStripMenuItem.Size = new Size(129, 24);
            hoSoNhanVienToolStripMenuItem.Text = "Hồ sơ nhân viên";
            hoSoNhanVienToolStripMenuItem.Click += hoSoNhanVienToolStripMenuItem_Click;
            // 
            // khenThưởngKỷLuậtToolStripMenuItem
            // 
            khenThưởngKỷLuậtToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuLoaiKTKL, mnuKTKL });
            khenThưởngKỷLuậtToolStripMenuItem.Name = "khenThưởngKỷLuậtToolStripMenuItem";
            khenThưởngKỷLuậtToolStripMenuItem.Size = new Size(163, 24);
            khenThưởngKỷLuậtToolStripMenuItem.Text = "Khen Thưởng Kỷ Luật";
            khenThưởngKỷLuậtToolStripMenuItem.Click += khenThuongKyLuatToolStripMenuItem_Click;
            // 
            // mnuLoaiKTKL
            // 
            mnuLoaiKTKL.Name = "mnuLoaiKTKL";
            mnuLoaiKTKL.Size = new Size(310, 26);
            mnuLoaiKTKL.Text = "Loại Khen Thưởng/ Kỷ Luật";
            mnuLoaiKTKL.Click += mnuLoaiKTKL_Click;
            // 
            // mnuKTKL
            // 
            mnuKTKL.Name = "mnuKTKL";
            mnuKTKL.Size = new Size(310, 26);
            mnuKTKL.Text = "Quyết Định Khen Thưởng Kỷ Luật";
            mnuKTKL.Click += mnuKTKL_Click;
            // 
            // lươngNhânViênToolStripMenuItem
            // 
            lươngNhânViênToolStripMenuItem.Name = "lươngNhânViênToolStripMenuItem";
            lươngNhânViênToolStripMenuItem.Size = new Size(137, 24);
            lươngNhânViênToolStripMenuItem.Text = "Lương Nhân Viên";
            lươngNhânViênToolStripMenuItem.Click += luongNhanVienToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1199, 623);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "Quản lý Nhân viên";
            Load += MainForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem hoSoNhanVienToolStripMenuItem;
        private ToolStripMenuItem khenThưởngKỷLuậtToolStripMenuItem;
        private ToolStripMenuItem lươngNhânViênToolStripMenuItem;
        private ToolStripMenuItem mnuLoaiKTKL;
        private ToolStripMenuItem mnuKTKL;
    }
}
