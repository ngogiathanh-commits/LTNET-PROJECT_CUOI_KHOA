namespace QLQAN.GUI
{
    partial class frmMain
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
            menuDoiMatKhau = new ToolStripMenuItem();
            menuDangXuat = new ToolStripMenuItem();
            menuThoat = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblNguoiDung = new ToolStripStatusLabel();
            groupBox1 = new GroupBox();
            lblBanCoKhach = new Label();
            groupBox2 = new GroupBox();
            lblHoaDonHomNay = new Label();
            groupBox3 = new GroupBox();
            lblDoanhThuHomNay = new Label();
            btnLamMoi = new Button();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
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
            menuStrip1.TabIndex = 0;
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
            hệThốngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuDoiMatKhau, menuDangXuat, menuThoat });
            hệThốngToolStripMenuItem.Margin = new Padding(0, 0, 10, 0);
            hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            hệThốngToolStripMenuItem.Padding = new Padding(40, 0, 40, 0);
            hệThốngToolStripMenuItem.Size = new Size(158, 24);
            hệThốngToolStripMenuItem.Text = "Hệ Thống";
            // 
            // menuDoiMatKhau
            // 
            menuDoiMatKhau.Name = "menuDoiMatKhau";
            menuDoiMatKhau.Size = new Size(181, 26);
            menuDoiMatKhau.Text = "Đổi mật khẩu";
            menuDoiMatKhau.Click += menuDoiMatKhau_Click;
            // 
            // menuDangXuat
            // 
            menuDangXuat.Name = "menuDangXuat";
            menuDangXuat.Size = new Size(181, 26);
            menuDangXuat.Text = "Đăng xuất";
            menuDangXuat.Click += menuDangXuat_Click;
            // 
            // menuThoat
            // 
            menuThoat.Name = "menuThoat";
            menuThoat.Size = new Size(181, 26);
            menuThoat.Text = "Thoát";
            menuThoat.Click += menuThoat_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblNguoiDung });
            statusStrip1.Location = new Point(0, 403);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1295, 47);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblNguoiDung
            // 
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Size = new Size(218, 41);
            lblNguoiDung.Text = "Nhân viên trực:";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ButtonFace;
            groupBox1.Controls.Add(lblBanCoKhach);
            groupBox1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 70);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1271, 50);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tình trạng bàn : ";
            // 
            // lblBanCoKhach
            // 
            lblBanCoKhach.Location = new Point(399, 0);
            lblBanCoKhach.Name = "lblBanCoKhach";
            lblBanCoKhach.Size = new Size(156, 47);
            lblBanCoKhach.TabIndex = 5;
            lblBanCoKhach.Text = "0 / 0 bàn";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblHoaDonHomNay);
            groupBox2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(12, 152);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1271, 43);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Hóa đơn hôm nay : ";
            // 
            // lblHoaDonHomNay
            // 
            lblHoaDonHomNay.AutoSize = true;
            lblHoaDonHomNay.Location = new Point(399, 1);
            lblHoaDonHomNay.Name = "lblHoaDonHomNay";
            lblHoaDonHomNay.Size = new Size(106, 46);
            lblHoaDonHomNay.TabIndex = 0;
            lblHoaDonHomNay.Text = "0 đơn";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblDoanhThuHomNay);
            groupBox3.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(12, 232);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1271, 51);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Doanh thu hôm nay :";
            // 
            // lblDoanhThuHomNay
            // 
            lblDoanhThuHomNay.AutoSize = true;
            lblDoanhThuHomNay.Location = new Point(399, 0);
            lblDoanhThuHomNay.Name = "lblDoanhThuHomNay";
            lblDoanhThuHomNay.Size = new Size(117, 46);
            lblDoanhThuHomNay.TabIndex = 0;
            lblDoanhThuHomNay.Text = "0 VNĐ";
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = SystemColors.ControlLightLight;
            btnLamMoi.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLamMoi.Location = new Point(12, 309);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(297, 59);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = "Cập nhật số liệu";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1295, 450);
            Controls.Add(btnLamMoi);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmMain";
            Text = "frmMain";
            Load += frmMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuBanHang;
        private ToolStripMenuItem menuQuanLy;
        private ToolStripMenuItem báoCáoThốngKêToolStripMenuItem;
        private ToolStripMenuItem hệThốngToolStripMenuItem;
        private ToolStripMenuItem menuMonAn;
        private ToolStripMenuItem menuLoaiMon;
        private ToolStripMenuItem menuBan;
        private ToolStripMenuItem menuKhuyenMai;
        private ToolStripMenuItem menuNhanVien;
        private ToolStripMenuItem menuHoaDon;
        private ToolStripMenuItem menuThongKe;
        private ToolStripMenuItem menuDoiMatKhau;
        private ToolStripMenuItem menuDangXuat;
        private ToolStripMenuItem menuThoat;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblNguoiDung;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label lblBanCoKhach;
        private GroupBox groupBox3;
        private Label lblHoaDonHomNay;
        private Label lblDoanhThuHomNay;
        private Button btnLamMoi;
        private ToolStripMenuItem menuMain;
    }
}