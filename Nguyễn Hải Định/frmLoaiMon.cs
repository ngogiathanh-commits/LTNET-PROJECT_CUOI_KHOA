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
    public partial class frmLoaiMon : Form
    {
        public frmLoaiMon()
        {
            InitializeComponent();
        }
        private void LoadDanhSach()
        {
            dgvLoaiMon.DataSource = LoaiMonBUS.LayDanhSach();
            if (dgvLoaiMon.Columns.Contains("MaLoai"))
                dgvLoaiMon.Columns["MaLoai"].HeaderText = "Mã loại món";
            if (dgvLoaiMon.Columns.Contains("TenLoai"))
                dgvLoaiMon.Columns["TenLoai"].HeaderText = "Tên loại món";
        }
        private void LamMoiForm()
        {
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            txtTimKiem.Clear();

            txtMaLoai.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            txtMaLoai.Focus();
        }

        private void frmLoaiMon_Load(object sender, EventArgs e)
        {
            LoadDanhSach();
            LamMoiForm();
        }

        private void dgvLoaiMon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLoaiMon.Rows[e.RowIndex];
                txtMaLoai.Text = row.Cells["MaLoai"].Value?.ToString() ?? "";
                txtTenLoai.Text = row.Cells["TenLoai"].Value?.ToString() ?? "";

                txtMaLoai.Enabled = false;
                btnThem.Enabled = false;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            LoaiMon lm = new LoaiMon
            {
                MaLoai = txtMaLoai.Text.Trim(),
                TenLoai = txtTenLoai.Text.Trim()
            };

            if (LoaiMonBUS.Them(lm, out string thongBao))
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
            LoaiMon lm = new LoaiMon
            {
                MaLoai = txtMaLoai.Text.Trim(),
                TenLoai = txtTenLoai.Text.Trim()
            };

            if (LoaiMonBUS.Sua(lm, out string thongBao))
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
            string maLoai = txtMaLoai.Text.Trim();
            if (MessageBox.Show("Bạn có chắc muốn xóa loại món " + maLoai + "?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (LoaiMonBUS.Xoa(maLoai, out string thongBao))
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

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            LoadDanhSach();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvLoaiMon.DataSource = LoaiMonBUS.TimKiem(txtTimKiem.Text.Trim());
        }

        private void menuBanHang_Click(object sender, EventArgs e)
        {
            frmBanHang frmBanHang = new frmBanHang();

            this.Hide();
            frmBanHang.ShowDialog();
            this.Show();
        }

        private void menuMonAn_Click(object sender, EventArgs e)
        {
            frmMonAn frmMonAn = new frmMonAn();

            this.Hide();
            frmMonAn.ShowDialog();
            this.Show();
        }

        private void menuBan_Click(object sender, EventArgs e)
        {
            frmBan frmBan = new frmBan();

            this.Hide();
            frmBan.ShowDialog();
            this.Show();
        }

        private void menuKhuyenMai_Click(object sender, EventArgs e)
        {
            frmKhuyenMai frmKhuyenMai = new frmKhuyenMai();

            this.Hide();
            frmKhuyenMai.ShowDialog();
            this.Show();
        }

        private void menuNhanVien_Click(object sender, EventArgs e)
        {
            frmNhanVien frmNhanVien = new frmNhanVien();

            this.Hide();
            frmNhanVien.ShowDialog();
            this.Show();
        }

        private void menuHoaDon_Click(object sender, EventArgs e)
        {
            frmHoaDon frmHoaDon = new frmHoaDon();

            this.Hide();
            frmHoaDon.ShowDialog();
            this.Show();
        }

        private void menuThongKe_Click(object sender, EventArgs e)
        {
            frmThongKe frmThongKe = new frmThongKe();

            this.Hide();
            frmThongKe.ShowDialog();
            this.Show();
        }

        private void menuDoiMatKhau_Click(object sender, EventArgs e)
        {
            frmDoiMatKhau frmDoiMatKhau = new frmDoiMatKhau();

            this.Hide();
            frmDoiMatKhau.ShowDialog();
            this.Show();
        }

        private void menuDangXuat_Click(object sender, EventArgs e)
        {
            frmDangNhap frmDangNhap = new frmDangNhap();

            this.Hide();
            frmDangNhap.ShowDialog();
            this.Close();
        }

        private void menuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuMain_Click(object sender, EventArgs e)
        {
            frmMain frmMain = new frmMain();

            this.Hide();
            frmMain.ShowDialog();
            this.Show();
        }
    }
}
