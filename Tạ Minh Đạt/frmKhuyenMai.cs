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
    public partial class frmKhuyenMai : Form
    {
        public frmKhuyenMai()
        {
            InitializeComponent();
        }
        private void LoadDanhSach()
        {
            dgvKhuyenMai.DataSource = KhuyenMaiBUS.LayDanhSach();

            if (dgvKhuyenMai.Columns.Contains("MaKhuyenMai"))
                dgvKhuyenMai.Columns["MaKhuyenMai"].HeaderText = "Mã KM";
            if (dgvKhuyenMai.Columns.Contains("TenKhuyenMai"))
                dgvKhuyenMai.Columns["TenKhuyenMai"].HeaderText = "Tên chương trình";
            if (dgvKhuyenMai.Columns.Contains("PhanTramGiam"))
                dgvKhuyenMai.Columns["PhanTramGiam"].HeaderText = "Giảm (%)";
            if (dgvKhuyenMai.Columns.Contains("NgayBatDau"))
            {
                dgvKhuyenMai.Columns["NgayBatDau"].HeaderText = "Ngày bắt đầu";
                dgvKhuyenMai.Columns["NgayBatDau"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvKhuyenMai.Columns.Contains("NgayKetThuc"))
            {
                dgvKhuyenMai.Columns["NgayKetThuc"].HeaderText = "Ngày kết thúc";
                dgvKhuyenMai.Columns["NgayKetThuc"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvKhuyenMai.Columns.Contains("TrangThai"))
                dgvKhuyenMai.Columns["TrangThai"].HeaderText = "Trạng thái";

            ToMauTrangThai();
        }
        private void ToMauTrangThai()
        {
            foreach (DataGridViewRow row in dgvKhuyenMai.Rows)
            {
                string trangThai = row.Cells["TrangThai"].Value?.ToString() ?? "";
                if (trangThai == "Đang áp dụng")
                {
                    row.DefaultCellStyle.BackColor = Color.Honeydew;
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
            }
        }
        private void LamMoiForm()
        {
            txtMaKM.Clear();
            txtTenKM.Clear();
            txtTimKiem.Clear();
            nudPhanTramGiam.Value = 10;
            dtpNgayBatDau.Value = DateTime.Now;
            dtpNgayKetThuc.Value = DateTime.Now.AddDays(7);

            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;

            txtMaKM.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            txtMaKM.Focus();
        }

        private void frmKhuyenMai_Load(object sender, EventArgs e)
        {
            if (cboTrangThai.Items.Count == 0)
            {
                cboTrangThai.Items.Add("Đang áp dụng");
                cboTrangThai.Items.Add("Ngừng áp dụng");
            }
            LoadDanhSach();
            LamMoiForm();
        }

        private void dgvKhuyenMai_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhuyenMai.Rows[e.RowIndex];
                txtMaKM.Text = row.Cells["MaKhuyenMai"].Value?.ToString() ?? "";
                txtTenKM.Text = row.Cells["TenKhuyenMai"].Value?.ToString() ?? "";

                if (decimal.TryParse(row.Cells["PhanTramGiam"].Value?.ToString(), out decimal giam))
                    nudPhanTramGiam.Value = giam;

                if (DateTime.TryParse(row.Cells["NgayBatDau"].Value?.ToString(), out DateTime ngayBD))
                    dtpNgayBatDau.Value = ngayBD;

                if (DateTime.TryParse(row.Cells["NgayKetThuc"].Value?.ToString(), out DateTime ngayKT))
                    dtpNgayKetThuc.Value = ngayKT;

                cboTrangThai.Text = row.Cells["TrangThai"].Value?.ToString() ?? "Đang áp dụng";

                txtMaKM.Enabled = false;
                btnThem.Enabled = false;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            KhuyenMai km = new KhuyenMai
            {
                MaKhuyenMai = txtMaKM.Text.Trim(),
                TenKhuyenMai = txtTenKM.Text.Trim(),
                PhanTramGiam = (int)nudPhanTramGiam.Value,
                NgayBatDau = dtpNgayBatDau.Value,
                NgayKetThuc = dtpNgayKetThuc.Value,
                TrangThai = cboTrangThai.Text
            };

            if (KhuyenMaiBUS.Them(km, out string thongBao))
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
            KhuyenMai km = new KhuyenMai
            {
                MaKhuyenMai = txtMaKM.Text.Trim(),
                TenKhuyenMai = txtTenKM.Text.Trim(),
                PhanTramGiam = (int)nudPhanTramGiam.Value,
                NgayBatDau = dtpNgayBatDau.Value,
                NgayKetThuc = dtpNgayKetThuc.Value,
                TrangThai = cboTrangThai.Text
            };

            if (KhuyenMaiBUS.Sua(km, out string thongBao))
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
            string maKhuyenMai = txtMaKM.Text.Trim();
            if (MessageBox.Show("Bạn có chắc muốn xóa khuyến mãi " + maKhuyenMai + "?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (KhuyenMaiBUS.Xoa(maKhuyenMai, out string thongBao))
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
            dgvKhuyenMai.DataSource = KhuyenMaiBUS.TimKiem(txtTimKiem.Text.Trim());
            ToMauTrangThai();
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
            this.Close();
        }
    }
}


