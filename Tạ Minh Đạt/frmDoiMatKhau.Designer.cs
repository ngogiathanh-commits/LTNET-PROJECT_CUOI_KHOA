namespace QLQAN.GUI
{
    partial class frmDoiMatKhau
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
            menuStrip1 = new MenuStrip();
            menuMain = new ToolStripMenuItem();
            menuBanHang = new ToolStripMenuItem();
            menuQuanLy = new ToolStripMenuItem();
            menuMonAn = new ToolStripMenuItem();
            menuLoaiMon = new ToolStripMenuItem();
            menuBan = new ToolStripMenuItem();
            menuKhuyenMai = new ToolStripMenuItem();
            menuNhanVien = new ToolStripMenuItem();
            báoCáoThốngKêToolStripMenuItem = new ToolStripMenuItem();
            menuHoaDon = new ToolStripMenuItem();
            menuThongKe = new ToolStripMenuItem();
            hệThốngToolStripMenuItem = new ToolStripMenuItem();
            menuDangXuat = new ToolStripMenuItem();
            menuThoat = new ToolStripMenuItem();
            label1 = new Label();
            txtMaNV = new TextBox();
            txtMatKhauCu = new TextBox();
            txtMatKhauMoi = new TextBox();
            txtXacNhanMK = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            chkHienMatKhau = new CheckBox();
            btnXacNhan = new Button();
            btnHuy = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.GradientActiveCaption;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuMain, menuBanHang, menuQuanLy, báoCáoThốngKêToolStripMenuItem, hệThốngToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1295, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuMain
            // 
            menuMain.BackColor = SystemColors.Control;
            menuMain.Margin = new Padding(0, 0, 10, 0);
            menuMain.Name = "menuMain";
            menuMain.Padding = new Padding(40, 0, 40, 0);
            menuMain.Size = new Size(157, 24);
            menuMain.Text = "Trang chủ";
            menuMain.Click += menuMain_Click;
            // 
            // menuBanHang
            // 
            menuBanHang.BackColor = SystemColors.Control;
            menuBanHang.Margin = new Padding(0, 0, 10, 0);
            menuBanHang.Name = "menuBanHang";
            menuBanHang.Padding = new Padding(35, 0, 35, 0);
            menuBanHang.Size = new Size(148, 24);
            menuBanHang.Text = "Bán Hàng";
            menuBanHang.Click += menuBanHang_Click;
            // 
            // menuQuanLy
            // 
            menuQuanLy.BackColor = SystemColors.Control;
            menuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { menuMonAn, menuLoaiMon, menuBan, menuKhuyenMai, menuNhanVien });
            menuQuanLy.Margin = new Padding(0, 0, 10, 0);
            menuQuanLy.Name = "menuQuanLy";
            menuQuanLy.Padding = new Padding(40, 0, 40, 0);
            menuQuanLy.Size = new Size(145, 24);
            menuQuanLy.Text = "Quản Lý";
            // 
            // menuMonAn
            // 
            menuMonAn.Name = "menuMonAn";
            menuMonAn.Size = new Size(169, 26);
            menuMonAn.Text = "Món ăn";
            menuMonAn.Click += menuMonAn_Click;
            // 
            // menuLoaiMon
            // 
            menuLoaiMon.Name = "menuLoaiMon";
            menuLoaiMon.Size = new Size(169, 26);
            menuLoaiMon.Text = "Loại món";
            menuLoaiMon.Click += menuLoaiMon_Click;
            // 
            // menuBan
            // 
            menuBan.Name = "menuBan";
            menuBan.Size = new Size(169, 26);
            menuBan.Text = "Bàn";
            menuBan.Click += menuBan_Click;
            // 
            // menuKhuyenMai
            // 
            menuKhuyenMai.Name = "menuKhuyenMai";
            menuKhuyenMai.Size = new Size(169, 26);
            menuKhuyenMai.Text = "Khuyến mãi";
            menuKhuyenMai.Click += menuKhuyenMai_Click;
            // 
            // menuNhanVien
            // 
            menuNhanVien.Name = "menuNhanVien";
            menuNhanVien.Size = new Size(169, 26);
            menuNhanVien.Text = "Nhân viên";
            menuNhanVien.Click += menuNhanVien_Click;
            // 
            // báoCáoThốngKêToolStripMenuItem
            // 
            báoCáoThốngKêToolStripMenuItem.BackColor = SystemColors.Control;
            báoCáoThốngKêToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuHoaDon, menuThongKe });
            báoCáoThốngKêToolStripMenuItem.Margin = new Padding(0, 0, 10, 0);
            báoCáoThốngKêToolStripMenuItem.Name = "báoCáoThốngKêToolStripMenuItem";
            báoCáoThốngKêToolStripMenuItem.Size = new Size(146, 24);
            báoCáoThốngKêToolStripMenuItem.Text = "Báo cáo & Thống kê";
            // 
            // menuHoaDon
            // 
            menuHoaDon.Name = "menuHoaDon";
            menuHoaDon.Size = new Size(226, 26);
            menuHoaDon.Text = "Lịch sử Hóa đơn";
            menuHoaDon.Click += menuHoaDon_Click;
            // 
            // menuThongKe
            // 
            menuThongKe.Name = "menuThongKe";
            menuThongKe.Size = new Size(226, 26);
            menuThongKe.Text = "Thống kê Doanh thu";
            menuThongKe.Click += menuThongKe_Click;
            // 
            // hệThốngToolStripMenuItem
            // 
            hệThốngToolStripMenuItem.BackColor = SystemColors.Control;
            hệThốngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuDangXuat, menuThoat });
            hệThốngToolStripMenuItem.Margin = new Padding(0, 0, 10, 0);
            hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            hệThốngToolStripMenuItem.Padding = new Padding(40, 0, 40, 0);
            hệThốngToolStripMenuItem.Size = new Size(158, 24);
            hệThốngToolStripMenuItem.Text = "Hệ Thống";
            // 
            // menuDangXuat
            // 
            menuDangXuat.Name = "menuDangXuat";
            menuDangXuat.Size = new Size(224, 26);
            menuDangXuat.Text = "Đăng xuất";
            menuDangXuat.Click += menuDangXuat_Click;
            // 
            // menuThoat
            // 
            menuThoat.Name = "menuThoat";
            menuThoat.Size = new Size(224, 26);
            menuThoat.Text = "Thoát";
            menuThoat.Click += menuThoat_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 63);
            label1.Name = "label1";
            label1.Size = new Size(153, 20);
            label1.TabIndex = 2;
            label1.Text = "Mã nhân viên trực ca :";
            // 
            // txtMaNV
            // 
            txtMaNV.Location = new Point(189, 60);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.ReadOnly = true;
            txtMaNV.Size = new Size(215, 27);
            txtMaNV.TabIndex = 3;
            // 
            // txtMatKhauCu
            // 
            txtMatKhauCu.Location = new Point(189, 113);
            txtMatKhauCu.Name = "txtMatKhauCu";
            txtMatKhauCu.Size = new Size(215, 27);
            txtMatKhauCu.TabIndex = 4;
            // 
            // txtMatKhauMoi
            // 
            txtMatKhauMoi.Location = new Point(189, 172);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.Size = new Size(215, 27);
            txtMatKhauMoi.TabIndex = 5;
            // 
            // txtXacNhanMK
            // 
            txtXacNhanMK.Location = new Point(189, 229);
            txtXacNhanMK.Name = "txtXacNhanMK";
            txtXacNhanMK.Size = new Size(215, 27);
            txtXacNhanMK.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 116);
            label2.Name = "label2";
            label2.Size = new Size(96, 20);
            label2.TabIndex = 7;
            label2.Text = "Mật khẩu cũ :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 175);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 8;
            label3.Text = "Mật khẩu mới :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 232);
            label4.Name = "label4";
            label4.Size = new Size(171, 20);
            label4.TabIndex = 9;
            label4.Text = "Xác nhận mật khẩu mới :";
            // 
            // chkHienMatKhau
            // 
            chkHienMatKhau.AutoSize = true;
            chkHienMatKhau.Location = new Point(189, 262);
            chkHienMatKhau.Name = "chkHienMatKhau";
            chkHienMatKhau.Size = new Size(127, 24);
            chkHienMatKhau.TabIndex = 10;
            chkHienMatKhau.Text = "Hiện mật khẩu";
            chkHienMatKhau.UseVisualStyleBackColor = true;
            chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;
            // 
            // btnXacNhan
            // 
            btnXacNhan.Location = new Point(71, 310);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(94, 29);
            btnXacNhan.TabIndex = 11;
            btnXacNhan.Text = "Lưu ";
            btnXacNhan.UseVisualStyleBackColor = true;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(189, 310);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 12;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // frmDoiMatKhau
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1295, 450);
            Controls.Add(btnHuy);
            Controls.Add(btnXacNhan);
            Controls.Add(chkHienMatKhau);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtXacNhanMK);
            Controls.Add(txtMatKhauMoi);
            Controls.Add(txtMatKhauCu);
            Controls.Add(txtMaNV);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Name = "frmDoiMatKhau";
            Text = "frmDoiMatKhau";
            Load += frmDoiMatKhau_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuMain;
        private ToolStripMenuItem menuBanHang;
        private ToolStripMenuItem menuQuanLy;
        private ToolStripMenuItem menuMonAn;
        private ToolStripMenuItem menuLoaiMon;
        private ToolStripMenuItem menuBan;
        private ToolStripMenuItem menuKhuyenMai;
        private ToolStripMenuItem menuNhanVien;
        private ToolStripMenuItem báoCáoThốngKêToolStripMenuItem;
        private ToolStripMenuItem menuHoaDon;
        private ToolStripMenuItem menuThongKe;
        private ToolStripMenuItem hệThốngToolStripMenuItem;
        private ToolStripMenuItem menuDangXuat;
        private ToolStripMenuItem menuThoat;
        private Label label1;
        private TextBox txtMaNV;
        private TextBox txtMatKhauCu;
        private TextBox txtMatKhauMoi;
        private TextBox txtXacNhanMK;
        private Label label2;
        private Label label3;
        private Label label4;
        private CheckBox chkHienMatKhau;
        private Button btnXacNhan;
        private Button btnHuy;
    }
}