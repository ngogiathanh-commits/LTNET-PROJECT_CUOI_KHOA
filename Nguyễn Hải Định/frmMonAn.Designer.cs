namespace QLQAN.GUI
{
    partial class frmMonAn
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
            grpThongTin = new GroupBox();
            nudSoLuongTon = new NumericUpDown();
            lblSoLuongTon = new Label();
            txtDonGia = new TextBox();
            lblDonGia = new Label();
            cboDanhMuc = new ComboBox();
            lblDanhMuc = new Label();
            txtTenMon = new TextBox();
            lblTenMon = new Label();
            txtMaMon = new TextBox();
            lblMaMon = new Label();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnCapNhatGia = new Button();
            btnLamMoi = new Button();
            grpDanhSach = new GroupBox();
            dgvMonAn = new DataGridView();
            colMaMon = new DataGridViewTextBoxColumn();
            colTenMon = new DataGridViewTextBoxColumn();
            colDanhMuc = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colSoLuongTon = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            menuStrip1 = new MenuStrip();
            menuMain = new ToolStripMenuItem();
            menuBanHang = new ToolStripMenuItem();
            menuQuanLy = new ToolStripMenuItem();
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
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuongTon).BeginInit();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMonAn).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(nudSoLuongTon);
            grpThongTin.Controls.Add(lblSoLuongTon);
            grpThongTin.Controls.Add(txtDonGia);
            grpThongTin.Controls.Add(lblDonGia);
            grpThongTin.Controls.Add(cboDanhMuc);
            grpThongTin.Controls.Add(lblDanhMuc);
            grpThongTin.Controls.Add(txtTenMon);
            grpThongTin.Controls.Add(lblTenMon);
            grpThongTin.Controls.Add(txtMaMon);
            grpThongTin.Controls.Add(lblMaMon);
            grpThongTin.Location = new Point(30, 85);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1253, 205);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "THÔNG TIN MÓN ĂN";
            // 
            // nudSoLuongTon
            // 
            nudSoLuongTon.Location = new Point(153, 158);
            nudSoLuongTon.Name = "nudSoLuongTon";
            nudSoLuongTon.Size = new Size(180, 30);
            nudSoLuongTon.TabIndex = 9;
            // 
            // lblSoLuongTon
            // 
            lblSoLuongTon.AutoSize = true;
            lblSoLuongTon.Location = new Point(11, 160);
            lblSoLuongTon.Name = "lblSoLuongTon";
            lblSoLuongTon.Size = new Size(109, 23);
            lblSoLuongTon.TabIndex = 8;
            lblSoLuongTon.Text = "Số lượng tồn";
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(707, 93);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(150, 30);
            txtDonGia.TabIndex = 7;
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(589, 96);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(70, 23);
            lblDonGia.TabIndex = 6;
            lblDonGia.Text = "Đơn giá";
            // 
            // cboDanhMuc
            // 
            cboDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDanhMuc.FormattingEnabled = true;
            cboDanhMuc.Location = new Point(153, 93);
            cboDanhMuc.Name = "cboDanhMuc";
            cboDanhMuc.Size = new Size(182, 31);
            cboDanhMuc.TabIndex = 5;
            // 
            // lblDanhMuc
            // 
            lblDanhMuc.AutoSize = true;
            lblDanhMuc.Location = new Point(11, 96);
            lblDanhMuc.Name = "lblDanhMuc";
            lblDanhMuc.Size = new Size(89, 23);
            lblDanhMuc.TabIndex = 4;
            lblDanhMuc.Text = "Danh mục";
            // 
            // txtTenMon
            // 
            txtTenMon.Location = new Point(707, 34);
            txtTenMon.Name = "txtTenMon";
            txtTenMon.Size = new Size(150, 30);
            txtTenMon.TabIndex = 3;
            // 
            // lblTenMon
            // 
            lblTenMon.AutoSize = true;
            lblTenMon.Location = new Point(589, 34);
            lblTenMon.Name = "lblTenMon";
            lblTenMon.Size = new Size(100, 23);
            lblTenMon.TabIndex = 2;
            lblTenMon.Text = "Tên món ăn";
            // 
            // txtMaMon
            // 
            txtMaMon.Location = new Point(153, 33);
            txtMaMon.Name = "txtMaMon";
            txtMaMon.Size = new Size(150, 30);
            txtMaMon.TabIndex = 1;
            // 
            // lblMaMon
            // 
            lblMaMon.AutoSize = true;
            lblMaMon.Location = new Point(11, 34);
            lblMaMon.Name = "lblMaMon";
            lblMaMon.Size = new Size(98, 23);
            lblMaMon.TabIndex = 0;
            lblMaMon.Text = "Mã món ăn";
            // 
            // btnThem
            // 
            btnThem.Location = new Point(60, 310);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(150, 40);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(247, 310);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(150, 40);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(440, 310);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(150, 40);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnCapNhatGia
            // 
            btnCapNhatGia.Location = new Point(630, 310);
            btnCapNhatGia.Name = "btnCapNhatGia";
            btnCapNhatGia.Size = new Size(150, 40);
            btnCapNhatGia.TabIndex = 5;
            btnCapNhatGia.Text = "Cập nhật giá";
            btnCapNhatGia.UseVisualStyleBackColor = true;
            btnCapNhatGia.Click += btnCapNhatGia_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(836, 310);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(150, 40);
            btnLamMoi.TabIndex = 6;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Controls.Add(dgvMonAn);
            grpDanhSach.Location = new Point(30, 375);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(1253, 260);
            grpDanhSach.TabIndex = 7;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "DANH SÁCH MÓN ĂN";
            // 
            // dgvMonAn
            // 
            dgvMonAn.AllowUserToAddRows = false;
            dgvMonAn.AllowUserToDeleteRows = false;
            dgvMonAn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonAn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMonAn.Columns.AddRange(new DataGridViewColumn[] { colMaMon, colTenMon, colDanhMuc, colDonGia, colSoLuongTon, colTrangThai });
            dgvMonAn.Location = new Point(15, 30);
            dgvMonAn.MultiSelect = false;
            dgvMonAn.Name = "dgvMonAn";
            dgvMonAn.ReadOnly = true;
            dgvMonAn.RowHeadersVisible = false;
            dgvMonAn.RowHeadersWidth = 62;
            dgvMonAn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonAn.Size = new Size(985, 210);
            dgvMonAn.TabIndex = 0;
            dgvMonAn.CellContentClick += dgvMonAn_CellContentClick;
            // 
            // colMaMon
            // 
            colMaMon.HeaderText = "Mã món";
            colMaMon.MinimumWidth = 8;
            colMaMon.Name = "colMaMon";
            colMaMon.ReadOnly = true;
            // 
            // colTenMon
            // 
            colTenMon.HeaderText = "Tên món";
            colTenMon.MinimumWidth = 8;
            colTenMon.Name = "colTenMon";
            colTenMon.ReadOnly = true;
            // 
            // colDanhMuc
            // 
            colDanhMuc.HeaderText = "Danh mục";
            colDanhMuc.MinimumWidth = 8;
            colDanhMuc.Name = "colDanhMuc";
            colDanhMuc.ReadOnly = true;
            // 
            // colDonGia
            // 
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.MinimumWidth = 8;
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            // 
            // colSoLuongTon
            // 
            colSoLuongTon.HeaderText = "Số lượng tồn";
            colSoLuongTon.MinimumWidth = 8;
            colSoLuongTon.Name = "colSoLuongTon";
            colSoLuongTon.ReadOnly = true;
            // 
            // colTrangThai
            // 
            colTrangThai.DataPropertyName = "TrangThai";
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.MinimumWidth = 8;
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.GradientActiveCaption;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuMain, menuBanHang, menuQuanLy, báoCáoThốngKêToolStripMenuItem, hệThốngToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1295, 28);
            menuStrip1.TabIndex = 8;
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
            menuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { menuLoaiMon, menuBan, menuKhuyenMai, menuNhanVien });
            menuQuanLy.Margin = new Padding(0, 0, 10, 0);
            menuQuanLy.Name = "menuQuanLy";
            menuQuanLy.Padding = new Padding(40, 0, 40, 0);
            menuQuanLy.Size = new Size(145, 24);
            menuQuanLy.Text = "Quản Lý";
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
            // frmMonAn
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1295, 721);
            Controls.Add(menuStrip1);
            Controls.Add(grpDanhSach);
            Controls.Add(btnLamMoi);
            Controls.Add(btnCapNhatGia);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(grpThongTin);
            Font = new Font("Segoe UI", 10F);
            Name = "frmMonAn";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý danh mục món ăn";
            Load += frmMonAn_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuongTon).EndInit();
            grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMonAn).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox grpThongTin;
        private TextBox txtMaMon;
        private Label lblMaMon;
        private NumericUpDown nudSoLuongTon;
        private Label lblSoLuongTon;
        private TextBox txtDonGia;
        private Label lblDonGia;
        private ComboBox cboDanhMuc;
        private Label lblDanhMuc;
        private TextBox txtTenMon;
        private Label lblTenMon;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnCapNhatGia;
        private Button btnLamMoi;
        private GroupBox grpDanhSach;
        private DataGridView dgvMonAn;
        private DataGridViewTextBoxColumn colMaMon;
        private DataGridViewTextBoxColumn colTenMon;
        private DataGridViewTextBoxColumn colDanhMuc;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colSoLuongTon;
        private DataGridViewTextBoxColumn colTrangThai;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuBanHang;
        private ToolStripMenuItem menuQuanLy;
        private ToolStripMenuItem menuLoaiMon;
        private ToolStripMenuItem menuBan;
        private ToolStripMenuItem menuKhuyenMai;
        private ToolStripMenuItem menuNhanVien;
        private ToolStripMenuItem báoCáoThốngKêToolStripMenuItem;
        private ToolStripMenuItem menuHoaDon;
        private ToolStripMenuItem menuThongKe;
        private ToolStripMenuItem hệThốngToolStripMenuItem;
        private ToolStripMenuItem menuDoiMatKhau;
        private ToolStripMenuItem menuDangXuat;
        private ToolStripMenuItem menuThoat;
        private ToolStripMenuItem menuMain;
    }
}
