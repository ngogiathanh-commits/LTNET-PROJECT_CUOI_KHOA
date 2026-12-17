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
    public partial class frmMonAn : Form
    {
        public frmMonAn()
        {
            InitializeComponent();
        }

        private void menuBanHang_Click(object sender, EventArgs e)
        {
            frmBanHang frmBanHang = new frmBanHang();

            this.Hide();
            frmBanHang.ShowDialog();
            this.Show();
        }
        private void menuLoaiMon_Click(object sender, EventArgs e)
        {
            frmLoaiMon frmLoaiMon = new frmLoaiMon();

            this.Hide();
            frmLoaiMon.ShowDialog();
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
            frmThongKe frmDoiMatKhau = new frmThongKe();

            this.Hide();
            frmDoiMatKhau.ShowDialog();
            this.Show();
        }

        private void menuDangXuat_Click(object sender, EventArgs e)
        {
            frmDangNhap frmDangNhap = new frmDangNhap();

            this.Hide();
            frmDangNhap.ShowDialog();
            this.Show();
        }

        private void menuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void CauHinhCotDataGridView()
        {
            dgvMonAn.AutoGenerateColumns = false;
            if (dgvMonAn.Columns.Count >= 6)
            {
                dgvMonAn.Columns[0].DataPropertyName = "MaMonAn";
                dgvMonAn.Columns[1].DataPropertyName = "TenMonAn";
                dgvMonAn.Columns[2].DataPropertyName = "TenLoai";
                dgvMonAn.Columns[3].DataPropertyName = "DonGia";
                dgvMonAn.Columns[3].DefaultCellStyle.Format = "N0";
                dgvMonAn.Columns[4].DataPropertyName = "SoLuongTon";
                dgvMonAn.Columns[5].DataPropertyName = "TrangThai";
            }
        }
        private void LoadDanhMuc()
        {
            cboDanhMuc.DataSource = MonAnBUS.LayDanhMuc();
            cboDanhMuc.DisplayMember = "TenLoai";
            cboDanhMuc.ValueMember = "MaLoai";
        }

        private void LoadDanhSachMonAn()
        {
            dgvMonAn.DataSource = MonAnBUS.LayDanhSach();
        }

        private void LamMoiForm()
        {
            txtMaMon.Clear();
            txtTenMon.Clear();
            txtDonGia.Clear();
            nudSoLuongTon.Value = 0;

            if (cboDanhMuc.Items.Count > 0)
                cboDanhMuc.SelectedIndex = 0;

            txtMaMon.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnCapNhatGia.Enabled = false;
            txtMaMon.Focus();
        }

        private void frmMonAn_Load(object sender, EventArgs e)
        {
            CauHinhCotDataGridView();
            LoadDanhMuc();
            LoadDanhSachMonAn();
            LamMoiForm();
        }

        private void dgvMonAn_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMonAn.Rows[e.RowIndex];
                txtMaMon.Text = row.Cells[0].Value?.ToString() ?? "";
                txtTenMon.Text = row.Cells[1].Value?.ToString() ?? "";
                cboDanhMuc.Text = row.Cells[2].Value?.ToString() ?? "";

                if (decimal.TryParse(row.Cells[3].Value?.ToString(), out decimal gia))
                    txtDonGia.Text = gia.ToString("0");

                if (decimal.TryParse(row.Cells[4].Value?.ToString(), out decimal ton))
                    nudSoLuongTon.Value = ton;

                txtMaMon.Enabled = false;
                btnThem.Enabled = false;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
                btnCapNhatGia.Enabled = true;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtDonGia.Text.Trim(), out decimal donGia))
            {
                MessageBox.Show("Đơn giá phải là số hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return;
            }

            MonAn mon = new MonAn
            {
                MaMonAn = txtMaMon.Text.Trim(),
                TenMonAn = txtTenMon.Text.Trim(),
                MaLoai = cboDanhMuc.SelectedValue?.ToString() ?? "",
                DonGia = donGia,
                SoLuongTon = (int)nudSoLuongTon.Value
            };

            if (MonAnBUS.Them(mon, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachMonAn();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtDonGia.Text.Trim(), out decimal donGia))
            {
                MessageBox.Show("Đơn giá phải là số hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return;
            }

            MonAn mon = new MonAn
            {
                MaMonAn = txtMaMon.Text.Trim(),
                TenMonAn = txtTenMon.Text.Trim(),
                MaLoai = cboDanhMuc.SelectedValue?.ToString() ?? "",
                DonGia = donGia,
                SoLuongTon = (int)nudSoLuongTon.Value
            };

            if (MonAnBUS.Sua(mon, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachMonAn();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maMon = txtMaMon.Text.Trim();
            if (MessageBox.Show("Bạn có chắc muốn xóa món ăn " + maMon + "?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (MonAnBUS.Xoa(maMon, out string thongBao))
                {
                    MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSachMonAn();
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCapNhatGia_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtDonGia.Text.Trim(), out decimal donGiaMoi))
            {
                MessageBox.Show("Vui lòng nhập đơn giá mới hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return;
            }

            if (MonAnBUS.CapNhatGiaNhanh(txtMaMon.Text.Trim(), donGiaMoi, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachMonAn();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            LoadDanhSachMonAn();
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
