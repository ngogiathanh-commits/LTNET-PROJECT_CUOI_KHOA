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
    public partial class frmBan : Form
    {
        public frmBan()
        {
            InitializeComponent();
        }
        private void LoadDanhSach()
        {
            dgvBan.DataSource = BanBUS.LayDanhSach();

            if (dgvBan.Columns.Contains("MaBan"))
                dgvBan.Columns["MaBan"].HeaderText = "Mã bàn";
            if (dgvBan.Columns.Contains("TenBan"))
                dgvBan.Columns["TenBan"].HeaderText = "Tên bàn";
            if (dgvBan.Columns.Contains("TrangThai"))
                dgvBan.Columns["TrangThai"].HeaderText = "Trạng thái";

            foreach (DataGridViewRow row in dgvBan.Rows)
            {
                string trangThai = row.Cells["TrangThai"].Value?.ToString() ?? "";
                if (trangThai == "Có khách")
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.Honeydew;
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                }
            }
        }
        private void LamMoiForm()
        {
            txtMaBan.Clear();
            txtTenBan.Clear();
            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;

            btnSua.Enabled = false;
        }

        private void frmBan_Load(object sender, EventArgs e)
        {
            if (cboTrangThai.Items.Count == 0)
            {
                cboTrangThai.Items.Add("Trống");
                cboTrangThai.Items.Add("Có khách");
            }
            LoadDanhSach();
            LamMoiForm();
        }

        private void dgvBan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBan.Rows[e.RowIndex];
                txtMaBan.Text = row.Cells["MaBan"].Value?.ToString() ?? "";
                txtTenBan.Text = row.Cells["TenBan"].Value?.ToString() ?? "";
                cboTrangThai.Text = row.Cells["TrangThai"].Value?.ToString() ?? "Trống";

                btnSua.Enabled = true;
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            Ban ban = new Ban
            {
                MaBan = txtMaBan.Text.Trim(),
                TenBan = txtTenBan.Text.Trim(),
                TrangThai = cboTrangThai.Text
            };

            if (BanBUS.CapNhat(ban, out string thongBao))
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

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            LoadDanhSach();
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

        private void menuDoiMatKhau_Click(object sender, EventArgs e)
        {
            frmDoiMatKhau f = new frmDoiMatKhau();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void menuDangXuat_Click(object sender, EventArgs e)
        {
            frmDangNhap f = new frmDangNhap();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void menuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
