namespace QLQAN.GUI
{
    partial class frmBanHang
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
            groupBox1 = new GroupBox();
            btnBan6 = new Button();
            btnBan5 = new Button();
            btnBan4 = new Button();
            btnBan3 = new Button();
            btnBan2 = new Button();
            btnBan1 = new Button();
            lblBanDangChon = new Label();
            groupBox2 = new GroupBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnXoaMon = new Button();
            btnThemMon = new Button();
            nudSoLuong = new NumericUpDown();
            cboMonAn = new ComboBox();
            cboLoaiMon = new ComboBox();
            groupBox3 = new GroupBox();
            dgvChiTietHD = new DataGridView();
            statusStrip1 = new StatusStrip();
            lblNguoiDung = new ToolStripStatusLabel();
            groupBox4 = new GroupBox();
            btnThanhToan = new Button();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            txtThanhTien = new TextBox();
            txtGiamGia = new TextBox();
            txtTongTien = new TextBox();
            cboKhuyenMai = new ComboBox();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHD).BeginInit();
            statusStrip1.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.GradientActiveCaption;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuMain, menuBanHang, menuQuanLy, báoCáoThốngKêToolStripMenuItem, hệThốngToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1149, 28);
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
            menuQuanLy.Click += menuQuanLy_Click;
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
            groupBox1.Controls.Add(btnBan6);
            groupBox1.Controls.Add(btnBan5);
            groupBox1.Controls.Add(btnBan4);
            groupBox1.Controls.Add(btnBan3);
            groupBox1.Controls.Add(btnBan2);
            groupBox1.Controls.Add(btnBan1);
            groupBox1.Controls.Add(lblBanDangChon);
            groupBox1.Location = new Point(12, 31);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(465, 371);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "SƠ ĐỒ BÀN ĂN";
            // 
            // btnBan6
            // 
            btnBan6.Location = new Point(329, 252);
            btnBan6.Name = "btnBan6";
            btnBan6.Size = new Size(130, 95);
            btnBan6.TabIndex = 6;
            btnBan6.Text = "Bàn 6";
            btnBan6.UseVisualStyleBackColor = true;
            // 
            // btnBan5
            // 
            btnBan5.Location = new Point(169, 252);
            btnBan5.Name = "btnBan5";
            btnBan5.Size = new Size(130, 95);
            btnBan5.TabIndex = 5;
            btnBan5.Text = "Bàn 5";
            btnBan5.UseVisualStyleBackColor = true;
            // 
            // btnBan4
            // 
            btnBan4.Location = new Point(6, 252);
            btnBan4.Name = "btnBan4";
            btnBan4.Size = new Size(130, 95);
            btnBan4.TabIndex = 4;
            btnBan4.Text = "Bàn 4";
            btnBan4.UseVisualStyleBackColor = true;
            // 
            // btnBan3
            // 
            btnBan3.Location = new Point(329, 89);
            btnBan3.Name = "btnBan3";
            btnBan3.Size = new Size(130, 95);
            btnBan3.TabIndex = 3;
            btnBan3.Text = "Bàn 3";
            btnBan3.UseVisualStyleBackColor = true;
            // 
            // btnBan2
            // 
            btnBan2.Location = new Point(169, 89);
            btnBan2.Name = "btnBan2";
            btnBan2.Size = new Size(130, 95);
            btnBan2.TabIndex = 2;
            btnBan2.Text = "Bàn 2";
            btnBan2.UseVisualStyleBackColor = true;
            // 
            // btnBan1
            // 
            btnBan1.Location = new Point(6, 89);
            btnBan1.Name = "btnBan1";
            btnBan1.Size = new Size(130, 95);
            btnBan1.TabIndex = 1;
            btnBan1.Text = "Bàn 1";
            btnBan1.UseVisualStyleBackColor = true;
            // 
            // lblBanDangChon
            // 
            lblBanDangChon.AutoSize = true;
            lblBanDangChon.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBanDangChon.Location = new Point(6, 35);
            lblBanDangChon.Name = "lblBanDangChon";
            lblBanDangChon.Size = new Size(140, 25);
            lblBanDangChon.TabIndex = 0;
            lblBanDangChon.Text = "Chưa chọn bàn";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(btnXoaMon);
            groupBox2.Controls.Add(btnThemMon);
            groupBox2.Controls.Add(nudSoLuong);
            groupBox2.Controls.Add(cboMonAn);
            groupBox2.Controls.Add(cboLoaiMon);
            groupBox2.Location = new Point(483, 31);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(656, 184);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "CHỌN MÓN";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(405, 39);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 7;
            label3.Text = "Số lượng :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 99);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 6;
            label2.Text = "Món ăn :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 39);
            label1.Name = "label1";
            label1.Size = new Size(78, 20);
            label1.TabIndex = 5;
            label1.Text = "Loại món :";
            // 
            // btnXoaMon
            // 
            btnXoaMon.Location = new Point(536, 99);
            btnXoaMon.Name = "btnXoaMon";
            btnXoaMon.Size = new Size(85, 46);
            btnXoaMon.TabIndex = 4;
            btnXoaMon.Text = "Xóa ";
            btnXoaMon.UseVisualStyleBackColor = true;
            btnXoaMon.Click += btnXoaMon_Click;
            // 
            // btnThemMon
            // 
            btnThemMon.BackColor = SystemColors.Control;
            btnThemMon.ForeColor = SystemColors.ControlText;
            btnThemMon.Location = new Point(405, 99);
            btnThemMon.Name = "btnThemMon";
            btnThemMon.Size = new Size(89, 46);
            btnThemMon.TabIndex = 3;
            btnThemMon.Text = "Thêm ";
            btnThemMon.UseVisualStyleBackColor = true;
            btnThemMon.Click += btnThemMon_Click;
            // 
            // nudSoLuong
            // 
            nudSoLuong.Location = new Point(487, 35);
            nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(134, 27);
            nudSoLuong.TabIndex = 2;
            nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cboMonAn
            // 
            cboMonAn.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMonAn.FormattingEnabled = true;
            cboMonAn.Location = new Point(123, 96);
            cboMonAn.Name = "cboMonAn";
            cboMonAn.Size = new Size(209, 28);
            cboMonAn.TabIndex = 1;
            // 
            // cboLoaiMon
            // 
            cboLoaiMon.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiMon.FormattingEnabled = true;
            cboLoaiMon.Location = new Point(123, 35);
            cboLoaiMon.Name = "cboLoaiMon";
            cboLoaiMon.Size = new Size(209, 28);
            cboLoaiMon.TabIndex = 0;
            cboLoaiMon.SelectedIndexChanged += cboLoaiMon_SelectedIndexChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvChiTietHD);
            groupBox3.Location = new Point(483, 221);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(656, 181);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "CHI TIẾT MÓN ĐÃ GỌI";
            groupBox3.Enter += groupBox3_Enter;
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
            dgvChiTietHD.Size = new Size(788, 149);
            dgvChiTietHD.TabIndex = 0;
            // 
            // statusStrip1
            // 
            statusStrip1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblNguoiDung });
            statusStrip1.Location = new Point(0, 603);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1149, 26);
            statusStrip1.TabIndex = 5;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblNguoiDung
            // 
            lblNguoiDung.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Size = new Size(112, 20);
            lblNguoiDung.Text = "Nhân viên trực :";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnThanhToan);
            groupBox4.Controls.Add(label7);
            groupBox4.Controls.Add(label6);
            groupBox4.Controls.Add(label5);
            groupBox4.Controls.Add(label4);
            groupBox4.Controls.Add(txtThanhTien);
            groupBox4.Controls.Add(txtGiamGia);
            groupBox4.Controls.Add(txtTongTien);
            groupBox4.Controls.Add(cboKhuyenMai);
            groupBox4.Location = new Point(12, 408);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(1127, 192);
            groupBox4.TabIndex = 6;
            groupBox4.TabStop = false;
            groupBox4.Text = "THANH TOÁN";
            // 
            // btnThanhToan
            // 
            btnThanhToan.Location = new Point(384, 141);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(125, 45);
            btnThanhToan.TabIndex = 8;
            btnThanhToan.Text = "THANH TOÁN";
            btnThanhToan.UseVisualStyleBackColor = true;
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(585, 98);
            label7.Name = "label7";
            label7.Size = new Size(85, 20);
            label7.TabIndex = 7;
            label7.Text = "Thành tiền :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(585, 40);
            label6.Name = "label6";
            label6.Size = new Size(76, 20);
            label6.TabIndex = 6;
            label6.Text = "Giảm giá :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 102);
            label5.Name = "label5";
            label5.Size = new Size(79, 20);
            label5.TabIndex = 5;
            label5.Text = "Tổng tiền :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 40);
            label4.Name = "label4";
            label4.Size = new Size(93, 20);
            label4.TabIndex = 4;
            label4.Text = "Khuyến mãi :";
            // 
            // txtThanhTien
            // 
            txtThanhTien.ForeColor = SystemColors.WindowText;
            txtThanhTien.Location = new Point(676, 95);
            txtThanhTien.Name = "txtThanhTien";
            txtThanhTien.ReadOnly = true;
            txtThanhTien.Size = new Size(151, 27);
            txtThanhTien.TabIndex = 3;
            // 
            // txtGiamGia
            // 
            txtGiamGia.Location = new Point(676, 38);
            txtGiamGia.Name = "txtGiamGia";
            txtGiamGia.ReadOnly = true;
            txtGiamGia.Size = new Size(151, 27);
            txtGiamGia.TabIndex = 2;
            // 
            // txtTongTien
            // 
            txtTongTien.Location = new Point(120, 99);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.ReadOnly = true;
            txtTongTien.Size = new Size(151, 27);
            txtTongTien.TabIndex = 1;
            // 
            // cboKhuyenMai
            // 
            cboKhuyenMai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhuyenMai.FormattingEnabled = true;
            cboKhuyenMai.Location = new Point(120, 37);
            cboKhuyenMai.Name = "cboKhuyenMai";
            cboKhuyenMai.Size = new Size(339, 28);
            cboKhuyenMai.TabIndex = 0;
            cboKhuyenMai.SelectedIndexChanged += cboKhuyenMai_SelectedIndexChanged;
            // 
            // frmBanHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1149, 629);
            Controls.Add(groupBox4);
            Controls.Add(statusStrip1);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            Name = "frmBanHang";
            Text = "frmBanHang";
            Load += frmBanHang_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHD).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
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
        private ToolStripMenuItem menuDoiMatKhau;
        private ToolStripMenuItem menuDangXuat;
        private ToolStripMenuItem menuThoat;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label lblBanDangChon;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblNguoiDung;
        private GroupBox groupBox4;
        private Button btnBan6;
        private Button btnBan5;
        private Button btnBan4;
        private Button btnBan3;
        private Button btnBan2;
        private Button btnBan1;
        private NumericUpDown nudSoLuong;
        private ComboBox cboMonAn;
        private ComboBox cboLoaiMon;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnXoaMon;
        private Button btnThemMon;
        private DataGridView dgvChiTietHD;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox txtThanhTien;
        private TextBox txtGiamGia;
        private TextBox txtTongTien;
        private ComboBox cboKhuyenMai;
        private Button btnThanhToan;
    }
}