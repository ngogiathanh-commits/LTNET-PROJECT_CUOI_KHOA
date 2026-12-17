using QLQAN.BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;

namespace QLQAN.GUI
{
    public partial class frmHoaDon : Form
    {
        private string maHDDangChon = "";
        private string maBanDangChon = "";
        private string trangThaiDangChon = "";

        public frmHoaDon()
        {
            InitializeComponent();
        }
        private void DinhDangBangHoaDon(DataTable dt)
        {
            dgvHoaDon.DataSource = dt;

            if (dgvHoaDon.Columns.Contains("MaHoaDon"))
                dgvHoaDon.Columns["MaHoaDon"].HeaderText = "Mã HĐ";
            if (dgvHoaDon.Columns.Contains("NgayLap"))
            {
                dgvHoaDon.Columns["NgayLap"].HeaderText = "Ngày lập";
                dgvHoaDon.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvHoaDon.Columns.Contains("TenBan"))
                dgvHoaDon.Columns["TenBan"].HeaderText = "Bàn";
            if (dgvHoaDon.Columns.Contains("TenNhanVien"))
                dgvHoaDon.Columns["TenNhanVien"].HeaderText = "Nhân viên lập";
            if (dgvHoaDon.Columns.Contains("TenKhuyenMai"))
                dgvHoaDon.Columns["TenKhuyenMai"].HeaderText = "Khuyến mãi";
            if (dgvHoaDon.Columns.Contains("TongTien"))
            {
                dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng tiền";
                dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Format = "N0";
            }
            if (dgvHoaDon.Columns.Contains("GiamGia"))
            {
                dgvHoaDon.Columns["GiamGia"].HeaderText = "Giảm giá";
                dgvHoaDon.Columns["GiamGia"].DefaultCellStyle.Format = "N0";
            }
            if (dgvHoaDon.Columns.Contains("ThanhTien"))
            {
                dgvHoaDon.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgvHoaDon.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }
            if (dgvHoaDon.Columns.Contains("TrangThai"))
                dgvHoaDon.Columns["TrangThai"].HeaderText = "Trạng thái";
            if (dgvHoaDon.Columns.Contains("MaBan"))
                dgvHoaDon.Columns["MaBan"].Visible = false;

            // Tô màu trạng thái và tính tổng doanh thu các hóa đơn đã thanh toán
            decimal tongDoanhThu = 0;
            foreach (DataGridViewRow row in dgvHoaDon.Rows)
            {
                string tt = row.Cells["TrangThai"].Value?.ToString() ?? "";
                if (tt == "Đã thanh toán")
                {
                    row.DefaultCellStyle.BackColor = Color.Honeydew;
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                    if (decimal.TryParse(row.Cells["ThanhTien"].Value?.ToString(), out decimal tien))
                        tongDoanhThu += tien;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
            }

            lblThongKeNhanh.Text = $"Tổng số: {dt.Rows.Count} hóa đơn  |  Doanh thu (Đã thanh toán): {tongDoanhThu:N0} VNĐ";
        }
        private void LoadChiTietHoaDon(string maHD)
        {
            dgvChiTietHD.DataSource = HoaDonBUS.LayChiTiet(maHD);

            if (dgvChiTietHD.Columns.Contains("MaMonAn"))
                dgvChiTietHD.Columns["MaMonAn"].HeaderText = "Mã món";
            if (dgvChiTietHD.Columns.Contains("TenMonAn"))
                dgvChiTietHD.Columns["TenMonAn"].HeaderText = "Tên món ăn";
            if (dgvChiTietHD.Columns.Contains("SoLuong"))
                dgvChiTietHD.Columns["SoLuong"].HeaderText = "Số lượng";
            if (dgvChiTietHD.Columns.Contains("DonGiaLuu"))
            {
                dgvChiTietHD.Columns["DonGiaLuu"].HeaderText = "Đơn giá";
                dgvChiTietHD.Columns["DonGiaLuu"].DefaultCellStyle.Format = "N0";
            }
            if (dgvChiTietHD.Columns.Contains("ThanhTien"))
            {
                dgvChiTietHD.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgvChiTietHD.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }
        }
        private void LamMoiForm()
        {
            dtpTuNgay.Value = DateTime.Now.AddDays(-30);
            dtpDenNgay.Value = DateTime.Now;
            txtTimKiem.Clear();
            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;

            maHDDangChon = "";
            maBanDangChon = "";
            trangThaiDangChon = "";
            btnInHoaDon.Enabled = false;
            btnXoaHoaDon.Enabled = false;
            dgvChiTietHD.DataSource = null;

            DinhDangBangHoaDon(HoaDonBUS.LayDanhSach());
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            if (cboTrangThai.Items.Count == 0)
            {
                cboTrangThai.Items.Add("Tất cả");
                cboTrangThai.Items.Add("Đã thanh toán");
                cboTrangThai.Items.Add("Chưa thanh toán");
            }
            LamMoiForm();
        }

        private void dgvHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHoaDon.Rows[e.RowIndex];
                maHDDangChon = row.Cells["MaHoaDon"].Value?.ToString() ?? "";
                maBanDangChon = row.Cells["MaBan"].Value?.ToString() ?? "";
                trangThaiDangChon = row.Cells["TrangThai"].Value?.ToString() ?? "";

                LoadChiTietHoaDon(maHDDangChon);
                btnInHoaDon.Enabled = true;
                btnXoaHoaDon.Enabled = true;
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Từ ngày không được lớn hơn Đến ngày!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = HoaDonBUS.TimKiem(
                dtpTuNgay.Value,
                dtpDenNgay.Value,
                cboTrangThai.Text,
                txtTimKiem.Text.Trim()
            );
            DinhDangBangHoaDon(dt);
            dgvChiTietHD.DataSource = null;
            btnInHoaDon.Enabled = false;
            btnXoaHoaDon.Enabled = false;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void btnXoaHoaDon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maHDDangChon)) return;

            string canhBao = trangThaiDangChon == "Chưa thanh toán"
                ? $"Hóa đơn {maHDDangChon} chưa thanh toán. Xóa sẽ hoàn lại kho và trả bàn về Trống.\nBạn có chắc chắn muốn xóa?"
                : $"Bạn có chắc chắn muốn xóa hóa đơn {maHDDangChon}?";

            if (MessageBox.Show(canhBao, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (HoaDonBUS.Xoa(maHDDangChon, maBanDangChon, trangThaiDangChon, out string thongBao))
                {
                    MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null || string.IsNullOrEmpty(maHDDangChon))
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDocument pd = new PrintDocument();
            pd.PrintPage += Pd_PrintPage;

            PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = pd,
                Width = 650,
                Height = 750
            };
            preview.ShowDialog();
        }
        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (e.Graphics == null || dgvHoaDon.CurrentRow == null) return;

            DataGridViewRow hd = dgvHoaDon.CurrentRow;
            Font fontTieuDe = new Font("Segoe UI", 16, FontStyle.Bold);
            Font fontDam = new Font("Segoe UI", 10, FontStyle.Bold);
            Font fontThuong = new Font("Segoe UI", 10, FontStyle.Regular);
            float y = 40;
            float left = 60;

            e.Graphics.DrawString("CỬA HÀNG ĐỒ ĂN NHANH QLQAN", fontTieuDe, Brushes.Black, left + 80, y);
            y += 35;
            e.Graphics.DrawString("HÓA ĐƠN THANH TOÁN", new Font("Segoe UI", 13, FontStyle.Bold), Brushes.Black, left + 145, y);
            y += 40;

            e.Graphics.DrawString($"Mã hóa đơn: {hd.Cells["MaHoaDon"].Value}", fontThuong, Brushes.Black, left, y);
            e.Graphics.DrawString($"Ngày lập: {Convert.ToDateTime(hd.Cells["NgayLap"].Value):dd/MM/yyyy HH:mm}", fontThuong, Brushes.Black, left + 260, y);
            y += 25;
            e.Graphics.DrawString($"Bàn phục vụ: {hd.Cells["TenBan"].Value}", fontThuong, Brushes.Black, left, y);
            e.Graphics.DrawString($"Thu ngân: {hd.Cells["TenNhanVien"].Value}", fontThuong, Brushes.Black, left + 260, y);
            y += 30;

            e.Graphics.DrawLine(Pens.Black, left, y, left + 520, y);
            y += 10;
            e.Graphics.DrawString("Tên món ăn", fontDam, Brushes.Black, left, y);
            e.Graphics.DrawString("SL", fontDam, Brushes.Black, left + 260, y);
            e.Graphics.DrawString("Đơn giá", fontDam, Brushes.Black, left + 320, y);
            e.Graphics.DrawString("Thành tiền", fontDam, Brushes.Black, left + 420, y);
            y += 25;
            e.Graphics.DrawLine(Pens.Black, left, y, left + 520, y);
            y += 10;

            foreach (DataGridViewRow item in dgvChiTietHD.Rows)
            {
                string tenMon = item.Cells["TenMonAn"].Value?.ToString() ?? "";
                string sl = item.Cells["SoLuong"].Value?.ToString() ?? "0";
                decimal dg = Convert.ToDecimal(item.Cells["DonGiaLuu"].Value);
                decimal tt = Convert.ToDecimal(item.Cells["ThanhTien"].Value);

                e.Graphics.DrawString(tenMon, fontThuong, Brushes.Black, left, y);
                e.Graphics.DrawString(sl, fontThuong, Brushes.Black, left + 265, y);
                e.Graphics.DrawString($"{dg:N0}", fontThuong, Brushes.Black, left + 320, y);
                e.Graphics.DrawString($"{tt:N0}", fontThuong, Brushes.Black, left + 420, y);
                y += 25;
            }

            y += 10;
            e.Graphics.DrawLine(Pens.Black, left, y, left + 520, y);
            y += 15;

            decimal tongTien = Convert.ToDecimal(hd.Cells["TongTien"].Value);
            decimal giamGia = Convert.ToDecimal(hd.Cells["GiamGia"].Value);
            decimal thanhTien = Convert.ToDecimal(hd.Cells["ThanhTien"].Value);

            e.Graphics.DrawString($"Tổng cộng: {tongTien:N0} VNĐ", fontThuong, Brushes.Black, left + 300, y);
            y += 25;
            e.Graphics.DrawString($"Giảm giá ({hd.Cells["TenKhuyenMai"].Value}): -{giamGia:N0} VNĐ", fontThuong, Brushes.Black, left + 220, y);
            y += 28;
            e.Graphics.DrawString($"THÀNH TIỀN: {thanhTien:N0} VNĐ", new Font("Segoe UI", 12, FontStyle.Bold), Brushes.Black, left + 260, y);
            y += 45;
            e.Graphics.DrawString("Cảm ơn quý khách và hẹn gặp lại!", new Font("Segoe UI", 10, FontStyle.Italic), Brushes.Black, left + 155, y);
        }

        private void menuMain_Click(object sender, EventArgs e)
        {
            frmMain frmMain = new frmMain();
            this.Hide();
            frmMain.ShowDialog();
            this.Show();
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
            frmMain frmMain = new frmMain();
            this.Hide();
            frmMain.ShowDialog();
            this.Show();
        }

        private void menuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
