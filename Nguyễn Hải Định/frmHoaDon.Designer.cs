namespace QLQAN.GUI
{
    partial class frmHoaDon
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
            menuThongKe = new ToolStripMenuItem();
            hệThốngToolStripMenuItem = new ToolStripMenuItem();
            menuDoiMatKhau = new ToolStripMenuItem();
            menuDangXuat = new ToolStripMenuItem();
            menuThoat = new ToolStripMenuItem();
            groupBox1 = new GroupBox();
            btnXoaHoaDon = new Button();
            btnLamMoi = new Button();
            btnTimKiem = new Button();
            btnInHoaDon = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            cboTrangThai = new ComboBox();
            txtTimKiem = new TextBox();
            dtpDenNgay = new DateTimePicker();
            dtpTuNgay = new DateTimePicker();
            groupBox2 = new GroupBox();
            lblThongKeNhanh = new Label();
            dgvHoaDon = new DataGridView();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            groupBox3 = new GroupBox();
            dgvChiTietHD = new DataGridView();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHD).BeginInit();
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
            báoCáoThốngKêToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuThongKe });
            báoCáoThốngKêToolStripMenuItem.Margin = new Padding(0, 0, 10, 0);
            báoCáoThốngKêToolStripMenuItem.Name = "báoCáoThốngKêToolStripMenuItem";
            báoCáoThốngKêToolStripMenuItem.Size = new Size(146, 24);
            báoCáoThốngKêToolStripMenuItem.Text = "Báo cáo & Thống kê";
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
            groupBox1.Controls.Add(btnXoaHoaDon);
            groupBox1.Controls.Add(btnLamMoi);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(btnInHoaDon);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cboTrangThai);
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Controls.Add(dtpDenNgay);
            groupBox1.Controls.Add(dtpTuNgay);
            groupBox1.Location = new Point(12, 31);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1271, 236);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "TÌM KIẾM VÀ LỌC HÓA ĐƠN";
            // 
            // btnXoaHoaDon
            // 
            btnXoaHoaDon.Location = new Point(645, 171);
            btnXoaHoaDon.Name = "btnXoaHoaDon";
            btnXoaHoaDon.Size = new Size(100, 52);
            btnXoaHoaDon.TabIndex = 11;
            btnXoaHoaDon.Text = "Xóa hóa đơn";
            btnXoaHoaDon.UseVisualStyleBackColor = true;
            btnXoaHoaDon.Click += btnXoaHoaDon_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(820, 76);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(100, 30);
            btnLamMoi.TabIndex = 9;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(1167, 29);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(98, 30);
            btnTimKiem.TabIndex = 8;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.Location = new Point(496, 171);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(100, 52);
            btnInHoaDon.TabIndex = 10;
            btnInHoaDon.Text = "In hóa đơn";
            btnInHoaDon.UseVisualStyleBackColor = true;
            btnInHoaDon.Click += btnInHoaDon_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 32);
            label4.Name = "label4";
            label4.Size = new Size(77, 20);
            label4.TabIndex = 7;
            label4.Text = "Tìm kiếm :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(496, 79);
            label3.Name = "label3";
            label3.Size = new Size(82, 20);
            label3.TabIndex = 6;
            label3.Text = "Trạng thái :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 136);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 5;
            label2.Text = "Đến ngày :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 79);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 4;
            label1.Text = "Từ ngày :";
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(584, 76);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(161, 28);
            cboTrangThai.TabIndex = 3;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(105, 29);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(1056, 27);
            txtTimKiem.TabIndex = 2;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(107, 131);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(263, 27);
            dtpDenNgay.TabIndex = 1;
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(107, 79);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(263, 27);
            dtpTuNgay.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblThongKeNhanh);
            groupBox2.Location = new Point(12, 273);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1271, 232);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "DANH SÁCH HÓA ĐƠN";
            // 
            // lblThongKeNhanh
            // 
            lblThongKeNhanh.AutoSize = true;
            lblThongKeNhanh.Location = new Point(17, 199);
            lblThongKeNhanh.Name = "lblThongKeNhanh";
            lblThongKeNhanh.Size = new Size(256, 20);
            lblThongKeNhanh.TabIndex = 0;
            lblThongKeNhanh.Text = "Tổng số hóa đơn và Tổng doanh thu :";
            // 
            // dgvHoaDon
            // 
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDon.Location = new Point(18, 299);
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.ReadOnly = true;
            dgvHoaDon.RowHeadersWidth = 51;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.Size = new Size(1259, 170);
            dgvHoaDon.TabIndex = 0;
            dgvHoaDon.CellContentClick += dgvHoaDon_CellContentClick;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvChiTietHD);
            groupBox3.Location = new Point(12, 511);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1265, 174);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "CHI TIẾT HÓA ĐƠN";
            // 
            // dgvChiTietHD
            // 
            dgvChiTietHD.AllowUserToAddRows = false;
            dgvChiTietHD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietHD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTietHD.Location = new Point(6, 26);
            dgvChiTietHD.Name = "dgvChiTietHD";
            dgvChiTietHD.ReadOnly = true;
            dgvChiTietHD.RowHeadersWidth = 51;
            dgvChiTietHD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietHD.Size = new Size(1253, 142);
            dgvChiTietHD.TabIndex = 0;
            // 
            // frmHoaDon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1295, 697);
            Controls.Add(groupBox3);
            Controls.Add(dgvHoaDon);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            Name = "frmHoaDon";
            Text = "frmHoaDon";
            Load += frmHoaDon_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHD).EndInit();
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
        private ToolStripMenuItem menuThongKe;
        private ToolStripMenuItem hệThốngToolStripMenuItem;
        private ToolStripMenuItem menuDoiMatKhau;
        private ToolStripMenuItem menuDangXuat;
        private ToolStripMenuItem menuThoat;
        private GroupBox groupBox1;
        private ComboBox cboTrangThai;
        private TextBox txtTimKiem;
        private DateTimePicker dtpDenNgay;
        private DateTimePicker dtpTuNgay;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnXoaHoaDon;
        private Button btnInHoaDon;
        private Button btnLamMoi;
        private Button btnTimKiem;
        private GroupBox groupBox2;
        private DataGridView dgvHoaDon;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private GroupBox groupBox3;
        private DataGridView dgvChiTietHD;
        private Label lblThongKeNhanh;
    }
}