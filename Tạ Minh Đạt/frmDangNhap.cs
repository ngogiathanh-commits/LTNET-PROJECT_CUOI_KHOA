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
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }
        private void frmDangNhap_Load(object sender, EventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string sdt = txtSoDienThoai.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();
            string thongBao;

            try
            {
                NhanVien nv = NhanVienBUS.DangNhap(sdt, matKhau, out thongBao);

                if (nv != null)
                {
                    // Lưu thông tin nhân viên đang trực vào biến toàn cục
                    NhanVien.NguoiDungHienTai = nv;

                    // Khởi tạo frmMain và truyền Tên + Chức vụ để phân quyền
                    frmMain fMain = new frmMain();
                    fMain.TenNhanVien = nv.TenNhanVien;
                    fMain.ChucVu = nv.ChucVu;

                    // Ẩn Form Đăng nhập và mở Form Chính
                    this.Hide();
                    fMain.ShowDialog();

                    // Khi người dùng bấm "Đăng xuất" ở frmMain thì xóa phiên và hiện lại frmDangNhap
                    NhanVien.NguoiDungHienTai = null;
                    txtMatKhau.Clear();
                    this.Show();
                    txtSoDienThoai.Focus();
                }
                else
                {
                    MessageBox.Show(thongBao, "Thông báo đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Cơ sở dữ liệu:\n" + ex.Message, "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnQuenMatKhau_Click(object sender, EventArgs e)
        {
            frmQuenMatKhau fQuenMK = new frmQuenMatKhau();
            fQuenMK.ShowDialog();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

    }
}
