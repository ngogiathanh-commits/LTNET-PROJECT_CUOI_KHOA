namespace QLQAN.GUI
{
    partial class frmThongKe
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
            hệThốngToolStripMenuItem = new ToolStripMenuItem();
            menuDoiMatKhau = new ToolStripMenuItem();
            menuDangXuat = new ToolStripMenuItem();
            menuThoat = new ToolStripMenuItem();
            groupBox1 = new GroupBox();
            btnXuatExcel = new Button();
            btnThongKe = new Button();
            btnThangNay = new Button();
            btnHomNay = new Button();
            label2 = new Label();
            label1 = new Label();
            dtpDenNgay = new DateTimePicker();
            dtpTuNgay = new DateTimePicker();
            groupBox2 = new GroupBox();
            lblDoanhThuThuc = new Label();
            lblTongGiamGia = new Label();
            lblTongTienHang = new Label();
            lblTongHoaDon = new Label();
            groupBox3 = new GroupBox();
            dgvDoanhThuNgay = new DataGridView();
            groupBox4 = new GroupBox();
            dgvTopMonAn = new DataGridView();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThuNgay).BeginInit();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopMonAn).BeginInit();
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
            báoCáoThốngKêToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuHoaDon });
            báoCáoThốngKêToolStripMenuItem.Margin = new Padding(0, 0, 10, 0);
            báoCáoThốngKêToolStripMenuItem.Name = "báoCáoThốngKêToolStripMenuItem";
            báoCáoThốngKêToolStripMenuItem.Size = new Size(146, 24);
            báoCáoThốngKêToolStripMenuItem.Text = "Báo cáo & Thống kê";
            // 
            // menuHoaDon
            // 
            menuHoaDon.Name = "menuHoaDon";
            menuHoaDon.Size = new Size(199, 26);
            menuHoaDon.Text = "Lịch sử Hóa đơn";
            menuHoaDon.Click += menuHoaDon_Click;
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
            menuDoiMatKhau.Size = new Size(224, 26);
            menuDoiMatKhau.Text = "Đổi mật khẩu";
            menuDoiMatKhau.Click += menuDoiMatKhau_Click;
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
            // groupBox1
            // 
            groupBox1.Controls.Add(btnXuatExcel);
            groupBox1.Controls.Add(btnThongKe);
            groupBox1.Controls.Add(btnThangNay);
            groupBox1.Controls.Add(btnHomNay);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(dtpDenNgay);
            groupBox1.Controls.Add(dtpTuNgay);
            groupBox1.Location = new Point(12, 31);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1271, 166);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "THỜI GIAN THỰC";
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Location = new Point(497, 92);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(117, 53);
            btnXuatExcel.TabIndex = 7;
            btnXuatExcel.Text = "Xuất báo cáo";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.Location = new Point(728, 94);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(117, 51);
            btnThongKe.TabIndex = 6;
            btnThongKe.Text = "Thống kê";
            btnThongKe.UseVisualStyleBackColor = true;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // btnThangNay
            // 
            btnThangNay.Location = new Point(917, 27);
            btnThangNay.Name = "btnThangNay";
            btnThangNay.Size = new Size(94, 29);
            btnThangNay.TabIndex = 5;
            btnThangNay.Text = "Tháng này";
            btnThangNay.UseVisualStyleBackColor = true;
            btnThangNay.Click += btnThangNay_Click;
            // 
            // btnHomNay
            // 
            btnHomNay.Location = new Point(1075, 27);
            btnHomNay.Name = "btnHomNay";
            btnHomNay.Size = new Size(94, 29);
            btnHomNay.TabIndex = 4;
            btnHomNay.Text = "Hôm nay";
            btnHomNay.UseVisualStyleBackColor = true;
            btnHomNay.Click += btnHomNay_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(497, 31);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 3;
            label2.Text = "Đến ngày :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 31);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 2;
            label1.Text = "Từ ngày :";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(582, 26);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(263, 27);
            dtpDenNgay.TabIndex = 1;
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(108, 26);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(263, 27);
            dtpTuNgay.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblDoanhThuThuc);
            groupBox2.Controls.Add(lblTongGiamGia);
            groupBox2.Controls.Add(lblTongTienHang);
            groupBox2.Controls.Add(lblTongHoaDon);
            groupBox2.Location = new Point(12, 203);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1271, 140);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "TỔNG QUAN BÁN HÀNG";
            // 
            // lblDoanhThuThuc
            // 
            lblDoanhThuThuc.AutoSize = true;
            lblDoanhThuThuc.Location = new Point(728, 104);
            lblDoanhThuThuc.Name = "lblDoanhThuThuc";
            lblDoanhThuThuc.Size = new Size(121, 20);
            lblDoanhThuThuc.TabIndex = 3;
            lblDoanhThuThuc.Text = "Tổng doanh thu :";
            // 
            // lblTongGiamGia
            // 
            lblTongGiamGia.AutoSize = true;
            lblTongGiamGia.Location = new Point(728, 40);
            lblTongGiamGia.Name = "lblTongGiamGia";
            lblTongGiamGia.Size = new Size(158, 20);
            lblTongGiamGia.TabIndex = 2;
            lblTongGiamGia.Text = "Tổng tiền khuyến mãi :";
            // 
            // lblTongTienHang
            // 
            lblTongTienHang.AutoSize = true;
            lblTongTienHang.Location = new Point(33, 104);
            lblTongTienHang.Name = "lblTongTienHang";
            lblTongTienHang.Size = new Size(116, 20);
            lblTongTienHang.TabIndex = 1;
            lblTongTienHang.Text = "Tổng tiền hàng :";
            // 
            // lblTongHoaDon
            // 
            lblTongHoaDon.AutoSize = true;
            lblTongHoaDon.Location = new Point(33, 40);
            lblTongHoaDon.Name = "lblTongHoaDon";
            lblTongHoaDon.Size = new Size(109, 20);
            lblTongHoaDon.TabIndex = 0;
            lblTongHoaDon.Text = "Tổng hóa đơn :";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvDoanhThuNgay);
            groupBox3.Location = new Point(12, 349);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(647, 139);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "DOANH THU THEO NGÀY";
            // 
            // dgvDoanhThuNgay
            // 
            dgvDoanhThuNgay.AllowUserToAddRows = false;
            dgvDoanhThuNgay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoanhThuNgay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoanhThuNgay.Location = new Point(6, 26);
            dgvDoanhThuNgay.Name = "dgvDoanhThuNgay";
            dgvDoanhThuNgay.ReadOnly = true;
            dgvDoanhThuNgay.RowHeadersWidth = 51;
            dgvDoanhThuNgay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoanhThuNgay.Size = new Size(635, 107);
            dgvDoanhThuNgay.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dgvTopMonAn);
            groupBox4.Location = new Point(665, 349);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(618, 139);
            groupBox4.TabIndex = 5;
            groupBox4.TabStop = false;
            groupBox4.Text = "THỐNG KÊ MÓN BÁN CHẠY";
            // 
            // dgvTopMonAn
            // 
            dgvTopMonAn.AllowUserToAddRows = false;
            dgvTopMonAn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTopMonAn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTopMonAn.Location = new Point(6, 26);
            dgvTopMonAn.Name = "dgvTopMonAn";
            dgvTopMonAn.ReadOnly = true;
            dgvTopMonAn.RowHeadersWidth = 51;
            dgvTopMonAn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTopMonAn.Size = new Size(606, 107);
            dgvTopMonAn.TabIndex = 1;
            // 
            // frmThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1295, 500);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            Name = "frmThongKe";
            Text = "frmThongKe";
            Load += frmThongKe_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThuNgay).EndInit();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTopMonAn).EndInit();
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
        private ToolStripMenuItem hệThốngToolStripMenuItem;
        private ToolStripMenuItem menuDoiMatKhau;
        private ToolStripMenuItem menuDangXuat;
        private ToolStripMenuItem menuThoat;
        private GroupBox groupBox1;
        private Button btnXuatExcel;
        private Button btnThongKe;
        private Button btnThangNay;
        private Button btnHomNay;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpDenNgay;
        private DateTimePicker dtpTuNgay;
        private GroupBox groupBox2;
        private Label lblDoanhThuThuc;
        private Label lblTongGiamGia;
        private Label lblTongTienHang;
        private Label lblTongHoaDon;
        private GroupBox groupBox3;
        private DataGridView dgvDoanhThuNgay;
        private GroupBox groupBox4;
        private DataGridView dgvTopMonAn;
    }
}