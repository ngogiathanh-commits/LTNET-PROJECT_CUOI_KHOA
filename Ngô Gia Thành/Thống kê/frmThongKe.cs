using QLQAN.BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLQAN.GUI
{
    public partial class frmThongKe : Form
    {
        public frmThongKe()
        {
            InitializeComponent();
        }
        private void ThucHienThongKe()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            if (tuNgay > denNgay)
            {
                MessageBox.Show("Từ ngày không được lớn hơn Đến ngày!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Nạp 4 chỉ số tổng quan (KPI)
            DataTable dtTongQuan = ThongKeBUS.LayTongQuan(tuNgay, denNgay);
            if (dtTongQuan.Rows.Count > 0)
            {
                DataRow r = dtTongQuan.Rows[0];
                int soHoaDon = Convert.ToInt32(r["SoHoaDon"]);
                decimal tongTienHang = Convert.ToDecimal(r["TongTienHang"]);
                decimal tongGiamGia = Convert.ToDecimal(r["TongGiamGia"]);
                decimal doanhThuThuc = Convert.ToDecimal(r["DoanhThuThuc"]);

                lblTongHoaDon.Text = $"{soHoaDon:N0} đơn";
                lblTongTienHang.Text = $"{tongTienHang:N0} VNĐ";
                lblTongGiamGia.Text = $"{tongGiamGia:N0} VNĐ";
                lblDoanhThuThuc.Text = $"{doanhThuThuc:N0} VNĐ";
            }

            // 2. Nạp bảng Doanh thu theo ngày
            dgvDoanhThuNgay.DataSource = ThongKeBUS.LayDoanhThuTheoNgay(tuNgay, denNgay);
            if (dgvDoanhThuNgay.Columns.Contains("Ngay"))
            {
                dgvDoanhThuNgay.Columns["Ngay"].HeaderText = "Ngày bán";
                dgvDoanhThuNgay.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvDoanhThuNgay.Columns.Contains("SoHoaDon"))
                dgvDoanhThuNgay.Columns["SoHoaDon"].HeaderText = "Số HĐ";
            if (dgvDoanhThuNgay.Columns.Contains("TongTienHang"))
            {
                dgvDoanhThuNgay.Columns["TongTienHang"].HeaderText = "Tiền hàng";
                dgvDoanhThuNgay.Columns["TongTienHang"].DefaultCellStyle.Format = "N0";
            }
            if (dgvDoanhThuNgay.Columns.Contains("TongGiamGia"))
            {
                dgvDoanhThuNgay.Columns["TongGiamGia"].HeaderText = "Giảm giá";
                dgvDoanhThuNgay.Columns["TongGiamGia"].DefaultCellStyle.Format = "N0";
            }
            if (dgvDoanhThuNgay.Columns.Contains("DoanhThuThuc"))
            {
                dgvDoanhThuNgay.Columns["DoanhThuThuc"].HeaderText = "Thực thu";
                dgvDoanhThuNgay.Columns["DoanhThuThuc"].DefaultCellStyle.Format = "N0";
            }

            // 3. Nạp bảng Top món bán chạy
            dgvTopMonAn.DataSource = ThongKeBUS.LayThongKeMonAn(tuNgay, denNgay);
            if (dgvTopMonAn.Columns.Contains("MaMonAn"))
                dgvTopMonAn.Columns["MaMonAn"].HeaderText = "Mã món";
            if (dgvTopMonAn.Columns.Contains("TenMonAn"))
                dgvTopMonAn.Columns["TenMonAn"].HeaderText = "Tên món ăn";
            if (dgvTopMonAn.Columns.Contains("TenLoai"))
                dgvTopMonAn.Columns["TenLoai"].HeaderText = "Loại món";
            if (dgvTopMonAn.Columns.Contains("TongSoLuongBan"))
            {
                dgvTopMonAn.Columns["TongSoLuongBan"].HeaderText = "Đã bán";
                dgvTopMonAn.Columns["TongSoLuongBan"].DefaultCellStyle.Format = "N0";
            }
            if (dgvTopMonAn.Columns.Contains("TongDoanhThuMon"))
            {
                dgvTopMonAn.Columns["TongDoanhThuMon"].HeaderText = "Doanh thu";
                dgvTopMonAn.Columns["TongDoanhThuMon"].DefaultCellStyle.Format = "N0";
            }
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            DateTime homNay = DateTime.Now;
            dtpTuNgay.Value = new DateTime(homNay.Year, homNay.Month, 1);
            dtpDenNgay.Value = homNay;
            ThucHienThongKe();
        }

        private void btnHomNay_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Now;
            dtpDenNgay.Value = DateTime.Now;
            ThucHienThongKe();
        }

        private void btnThangNay_Click(object sender, EventArgs e)
        {
            DateTime homNay = DateTime.Now;
            dtpTuNgay.Value = new DateTime(homNay.Year, homNay.Month, 1);
            dtpDenNgay.Value = homNay;
            ThucHienThongKe();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            ThucHienThongKe();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvDoanhThuNgay.Rows.Count == 0 && dgvTopMonAn.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu thống kê trong khoảng thời gian này để xuất!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel CSV (*.csv)|*.csv",
                FileName = $"BaoCaoDoanhThu_{dtpTuNgay.Value:ddMMyyyy}_{dtpDenNgay.Value:ddMMyyyy}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine($"BAO CAO THONG KE DOANH THU ({dtpTuNgay.Value:dd/MM/yyyy} - {dtpDenNgay.Value:dd/MM/yyyy})");
                    sb.AppendLine($"Tong so hoa don:,{lblTongHoaDon.Text}");
                    sb.AppendLine($"Tong tien hang:,{lblTongTienHang.Text}");
                    sb.AppendLine($"Tong giam gia:,{lblTongGiamGia.Text}");
                    sb.AppendLine($"Doanh thu thuc thu:,{lblDoanhThuThuc.Text}");
                    sb.AppendLine();

                    sb.AppendLine("I. DOANH THU THEO NGAY");
                    sb.AppendLine("Ngay ban,So hoa don,Tien hang,Giam gia,Thuc thu");
                    foreach (DataGridViewRow row in dgvDoanhThuNgay.Rows)
                    {
                        string ngay = Convert.ToDateTime(row.Cells["Ngay"].Value).ToString("dd/MM/yyyy");
                        string soHD = row.Cells["SoHoaDon"].Value?.ToString() ?? "0";
                        string tienHang = row.Cells["TongTienHang"].Value?.ToString() ?? "0";
                        string giamGia = row.Cells["TongGiamGia"].Value?.ToString() ?? "0";
                        string thucThu = row.Cells["DoanhThuThuc"].Value?.ToString() ?? "0";
                        sb.AppendLine($"{ngay},{soHD},{tienHang},{giamGia},{thucThu}");
                    }

                    sb.AppendLine();
                    sb.AppendLine("II. THONG KE MON AN BAN CHAY");
                    sb.AppendLine("Ma mon,Ten mon an,Loai mon,So luong da ban,Doanh thu mon");
                    foreach (DataGridViewRow row in dgvTopMonAn.Rows)
                    {
                        string maMon = row.Cells["MaMonAn"].Value?.ToString() ?? "";
                        string tenMon = $"\"{row.Cells["TenMonAn"].Value}\"";
                        string loaiMon = $"\"{row.Cells["TenLoai"].Value}\"";
                        string sl = row.Cells["TongSoLuongBan"].Value?.ToString() ?? "0";
                        string dtMon = row.Cells["TongDoanhThuMon"].Value?.ToString() ?? "0";
                        sb.AppendLine($"{maMon},{tenMon},{loaiMon},{sl},{dtMon}");
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Xuất báo cáo thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất file:\n" + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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

        private void menuHoaDon_Click(object sender, EventArgs e)
        {
            frmHoaDon frmHoaDon = new frmHoaDon();
            this.Hide();
            frmHoaDon.ShowDialog();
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
    }
}
