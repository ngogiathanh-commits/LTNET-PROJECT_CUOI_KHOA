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
    public partial class frmNhanVien : Form
    {
        public frmNhanVien()
        {
            InitializeComponent();
        }
        private void LoadDanhSach()
        {
            dgvNhanVien.DataSource = NhanVienBUS.LayDanhSach();
            if (dgvNhanVien.Columns.Count > 0)
            {
                dgvNhanVien.Columns["MaNhanVien"].HeaderText = "Mã NV";
                dgvNhanVien.Columns["TenNhanVien"].HeaderText = "Họ và tên";
                dgvNhanVien.Columns["SoDienThoai"].HeaderText = "Số điện thoại (Tài khoản)";
                dgvNhanVien.Columns["ChucVu"].HeaderText = "Phân quyền (Chức vụ)";
            }
        }
        private void LamMoiForm()
        {
            txtMaNV.Clear();
            txtTenNV.Clear();
            txtSDT.Clear();
            txtMatKhauMacDinh.Text = NhanVienBUS.MAT_KHAU_MAC_DINH;

            if (cboChucVu.Items.Count > 0)
                cboChucVu.SelectedIndex = 1; // Mặc định chọn "Thu ngân"

            txtMaNV.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnResetMK.Enabled = false;
            txtMaNV.Focus();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            if (cboChucVu.Items.Count == 0)
            {
                cboChucVu.Items.Add("Admin");
                cboChucVu.Items.Add("Thu ngân");
            }
            LoadDanhSach();
            LamMoiForm();
        }

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                txtMaNV.Text = row.Cells["MaNhanVien"].Value.ToString();
                txtTenNV.Text = row.Cells["TenNhanVien"].Value.ToString();
                txtSDT.Text = row.Cells["SoDienThoai"].Value.ToString();
                cboChucVu.Text = row.Cells["ChucVu"].Value.ToString();

                txtMaNV.Enabled = false;
                btnThem.Enabled = false;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
                btnResetMK.Enabled = true;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            NhanVien nv = new NhanVien
            {
                MaNhanVien = txtMaNV.Text.Trim(),
                TenNhanVien = txtTenNV.Text.Trim(),
                SoDienThoai = txtSDT.Text.Trim(),
                ChucVu = cboChucVu.Text
            };

            string thongBao;
            if (NhanVienBUS.Them(nv, out thongBao))
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            NhanVien nv = new NhanVien
            {
                MaNhanVien = txtMaNV.Text.Trim(),
                TenNhanVien = txtTenNV.Text.Trim(),
                SoDienThoai = txtSDT.Text.Trim(),
                ChucVu = cboChucVu.Text
            };

            string thongBao;
            if (NhanVienBUS.Sua(nv, out thongBao))
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maNV = txtMaNV.Text.Trim();
            if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên " + maNV + "?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string thongBao;
                if (NhanVienBUS.Xoa(maNV, out thongBao))
                {
                    MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSach();
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnResetMK_Click(object sender, EventArgs e)
        {
            string maNV = txtMaNV.Text.Trim();
            if (MessageBox.Show("Đặt lại mật khẩu của nhân viên " + maNV + " về 123456?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string thongBao;
                if (NhanVienBUS.ResetMatKhau(maNV, out thongBao))
                    MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            LoadDanhSach();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvNhanVien.DataSource = NhanVienBUS.TimKiem(txtTimKiem.Text.Trim());
        }

        private void menuBanHang_Click(object sender, EventArgs e)
        {
            frmBanHang f = new frmBanHang();

            this.Hide();
            this.Close();
            f.ShowDialog();
        }

        private void menuMonAn_Click(object sender, EventArgs e)
        {
            frmMonAn f = new frmMonAn();

            this.Hide();
            this.Close();
            f.ShowDialog();
        }

        private void menuLoaiMon_Click(object sender, EventArgs e)
        {
            frmLoaiMon f = new frmLoaiMon();

            this.Hide();
            this.Close();
            f.ShowDialog();
        }

        private void menuBan_Click(object sender, EventArgs e)
        {
            frmBan f = new frmBan();

            this.Hide();
            this.Close();
            f.ShowDialog();
        }

        private void menuKhuyenMai_Click(object sender, EventArgs e)
        {
            frmKhuyenMai f = new frmKhuyenMai();

            this.Hide();
            this.Close();
            f.ShowDialog();
        }

        private void menuHoaDon_Click(object sender, EventArgs e)
        {
            frmHoaDon f = new frmHoaDon();

            this.Hide();
            this.Close();
            f.ShowDialog();
        }

        private void menuThongKe_Click(object sender, EventArgs e)
        {
            frmThongKe f = new frmThongKe();

            this.Hide();
            this.Close();
            f.ShowDialog();
        }

        private void menuDoiMatKhau_Click(object sender, EventArgs e)
        {
            frmDoiMatKhau f = new frmDoiMatKhau();

            this.Hide();
            this.Close();
            f.ShowDialog();
        }

        private void menuDangXuat_Click(object sender, EventArgs e)
        {
            frmDangNhap f = new frmDangNhap();

            this.Hide();
            this.Close();
            f.ShowDialog();
        }

        private void menuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuMain_Click(object sender, EventArgs e)
        {
            frmMain f = new frmMain();

            this.Hide();
            this.Close();
            f.ShowDialog();
        }
    }
}
