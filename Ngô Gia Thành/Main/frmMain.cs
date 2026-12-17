using System;
using System.Windows.Forms;
using QLQAN.BUS;
using QLQAN.DTO;

namespace QLQAN.GUI
{
    public partial class frmMain : Form
    {
        // Nhận thông tin từ frmDangNhap truyền sang
        public string TenNhanVien = "";
        public string ChucVu = "";

        public frmMain()
        {
            InitializeComponent();
        }

        // Hàm gọi SQL Server lấy số liệu mới nhất hiển thị lên 3 ô tổng quan
        private void LoadThongKeNhanh()
        {
            try
            {
                lblBanCoKhach.Text = MainBUS.LayThongTinBan();
                lblHoaDonHomNay.Text = MainBUS.LaySoHoaDonHomNay().ToString() + " đơn";
                lblDoanhThuHomNay.Text = MainBUS.LayDoanhThuHomNay().ToString("N0") + " VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu từ SQL Server: " + ex.Message, "Lỗi kết nối",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 1. Sự kiện khi Form Main vừa mở lên
        private void frmMain_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TenNhanVien) && NhanVien.NguoiDungHienTai != null)
            {
                TenNhanVien = NhanVien.NguoiDungHienTai.TenNhanVien;
                ChucVu = NhanVien.NguoiDungHienTai.ChucVu;
            }

            // Hiển thị tên & chức vụ người trực ở góc dưới màn hình
            lblNguoiDung.Text = "Nhân viên trực: " + TenNhanVien + " (" + ChucVu + ")";

            // Phân quyền: Thu ngân không được vào mục Quản lý và Báo cáo - Thống kê
            if (IsThuNgan(ChucVu))
            {
                menuQuanLy.Visible = false;
                báoCáoThốngKêToolStripMenuItem.Visible = false;
            }

            // Tải số liệu thực tế từ SQL
            LoadThongKeNhanh();
        }

        // 2. Nút Làm mới số liệu thủ công
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadThongKeNhanh();
        }

        // 3. Cụm menu Hệ thống (Đổi mật khẩu, Đăng xuất, Thoát)
        private void menuDoiMatKhau_Click(object sender, EventArgs e)
        {
            frmDoiMatKhau f = new frmDoiMatKhau();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void menuDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void menuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // 4. Menu Bán hàng
        private void menuBanHang_Click(object sender, EventArgs e)
        {
            frmBanHang f = new frmBanHang();
            this.Hide();
            f.ShowDialog();
            this.Show();
            LoadThongKeNhanh();
        }

        // 5. Cụm menu Quản lý danh mục
        private void menuMonAn_Click(object sender, EventArgs e)
        {
            frmMonAn f = new frmMonAn();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void menuLoaiMon_Click(object sender, EventArgs e)
        {
            frmLoaiMon f = new frmLoaiMon();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void menuBan_Click(object sender, EventArgs e)
        {
            frmBan f = new frmBan();
            this.Hide();
            f.ShowDialog();
            this.Show();
            LoadThongKeNhanh();
        }

        private void menuKhuyenMai_Click(object sender, EventArgs e)
        {
            frmKhuyenMai f = new frmKhuyenMai();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void menuNhanVien_Click(object sender, EventArgs e)
        {
            frmNhanVien f = new frmNhanVien();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        // 6. Cụm menu Báo cáo - Thống kê
        private void menuHoaDon_Click(object sender, EventArgs e)
        {
            frmHoaDon f = new frmHoaDon();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void menuThongKe_Click(object sender, EventArgs e)
        {
            frmThongKe f = new frmThongKe();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private static bool IsThuNgan(string chucVu)
        {
            if (string.IsNullOrWhiteSpace(chucVu))
                return false;

            string normalized = chucVu.Trim();
            return string.Equals(normalized, "Thu ngân", StringComparison.OrdinalIgnoreCase)
                || string.Equals(normalized, "Thu ngan", StringComparison.OrdinalIgnoreCase);
        }

        private void menuMain_Click(object sender, EventArgs e)
        {
            frmMain f = new frmMain();

            this.Hide();
            f.ShowDialog();
            this.Show();
        }
    }
}