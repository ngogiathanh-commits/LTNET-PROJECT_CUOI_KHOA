using QLQAN.BUS;
using QLQAN.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLQAN.GUI
{
    public partial class frmDoiMatKhau : Form
    {
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {
            if (NhanVien.NguoiDungHienTai != null)
            {
                txtMaNV.Text = NhanVien.NguoiDungHienTai.MaNhanVien;
            }
            txtMatKhauCu.Focus();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            bool anMatKhau = !chkHienMatKhau.Checked;
            txtMatKhauCu.UseSystemPasswordChar = anMatKhau;
            txtMatKhauMoi.UseSystemPasswordChar = anMatKhau;
            txtXacNhanMK.UseSystemPasswordChar = anMatKhau;
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string maNV = txtMaNV.Text.Trim();
            if (string.IsNullOrEmpty(maNV))
            {
                MessageBox.Show("Không xác định được tài khoản đang đăng nhập!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (NhanVienBUS.DoiMatKhau(
                    maNV,
                    txtMatKhauCu.Text.Trim(),
                    txtMatKhauMoi.Text.Trim(),
                    txtXacNhanMK.Text.Trim(),
                    out string thongBao))
                {
                    MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhauCu.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối SQL Server:\n" + ex.Message, "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void menuMain_Click(object sender, EventArgs e)
        {
            frmMain f = new frmMain();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void menuBanHang_Click(object sender, EventArgs e)
        {
            frmBanHang f = new frmBanHang();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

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

        private void menuDangXuat_Click(object sender, EventArgs e)
        {
            frmDangNhap f = new frmDangNhap();
            this.Hide();
            f.ShowDialog();
            this.Close();
        }

        private void menuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
