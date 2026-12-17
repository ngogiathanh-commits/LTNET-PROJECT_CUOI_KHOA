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
    public partial class frmBanHang : Form
    {
        private string maBanDangChon = "";
        private string tenBanDangChon = "";
        private decimal tongTienTamTinh = 0;
        public frmBanHang()
        {
            InitializeComponent();
        }
        private void LoadSoDo6Ban()
        {
            Button[] danhSachNutBan = { btnBan1, btnBan2, btnBan3, btnBan4, btnBan5, btnBan6 };
            DataTable dtBan = BanBUS.LayDanhSach();

            for (int i = 0; i < danhSachNutBan.Length && i < dtBan.Rows.Count; i++)
            {
                string maBan = dtBan.Rows[i]["MaBan"].ToString() ?? "";
                string tenBan = dtBan.Rows[i]["TenBan"].ToString() ?? "";
                string trangThai = dtBan.Rows[i]["TrangThai"].ToString() ?? "Trống";

                Button btn = danhSachNutBan[i];
                btn.Tag = maBan;
                btn.Text = $"{tenBan}\n({trangThai})";

                if (trangThai == "Có khách")
                {
                    btn.BackColor = Color.MistyRose;
                    btn.ForeColor = Color.DarkRed;
                }
                else
                {
                    btn.BackColor = Color.Honeydew;
                    btn.ForeColor = Color.DarkGreen;
                }

                // Viền nổi bật cho bàn đang được chọn
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = (maBan == maBanDangChon) ? 3 : 1;
                btn.FlatAppearance.BorderColor = (maBan == maBanDangChon) ? Color.DodgerBlue : Color.Silver;
            }
        }
        private void LoadDanhMucVaMonAn()
        {
            DataTable dtLoai = LoaiMonBUS.LayDanhSach();
            DataRow rowAll = dtLoai.NewRow();
            rowAll["MaLoai"] = "ALL";
            rowAll["TenLoai"] = "-- Tất cả món ăn --";
            dtLoai.Rows.InsertAt(rowAll, 0);

            cboLoaiMon.DataSource = dtLoai;
            cboLoaiMon.DisplayMember = "TenLoai";
            cboLoaiMon.ValueMember = "MaLoai";

            LoadMonAnTheoLoai("ALL");
        }

        private void LoadMonAnTheoLoai(string maLoai)
        {
            cboMonAn.DataSource = BanHangBUS.LayMonAnTheoLoai(maLoai);
            cboMonAn.DisplayMember = "HienThi";
            cboMonAn.ValueMember = "MaMonAn";
        }
        private void LoadKhuyenMai()
        {
            DataTable dtKM = KhuyenMaiBUS.LayDanhSachHieuLuc();
            DataRow rowNone = dtKM.NewRow();
            rowNone["MaKhuyenMai"] = "";
            rowNone["TenKhuyenMai"] = "Không áp dụng khuyến mãi";
            rowNone["PhanTramGiam"] = 0;
            dtKM.Rows.InsertAt(rowNone, 0);

            cboKhuyenMai.DataSource = dtKM;
            cboKhuyenMai.DisplayMember = "TenKhuyenMai";
            cboKhuyenMai.ValueMember = "MaKhuyenMai";
        }
        private void HienThiHoaDonBan(string maBan)
        {
            string maHD = BanHangBUS.LayMaHDChuaThanhToan(maBan);
            if (!string.IsNullOrEmpty(maHD))
            {
                DataTable dtCT = BanHangBUS.LayChiTietHoaDon(maHD);
                dgvChiTietHD.DataSource = dtCT;

                if (dgvChiTietHD.Columns.Contains("MaMonAn"))
                    dgvChiTietHD.Columns["MaMonAn"].HeaderText = "Mã món";
                if (dgvChiTietHD.Columns.Contains("TenMonAn"))
                    dgvChiTietHD.Columns["TenMonAn"].HeaderText = "Tên món ăn";
                if (dgvChiTietHD.Columns.Contains("SoLuong"))
                    dgvChiTietHD.Columns["SoLuong"].HeaderText = "SL";
                if (dgvChiTietHD.Columns.Contains("DonGia"))
                {
                    dgvChiTietHD.Columns["DonGia"].HeaderText = "Đơn giá";
                    dgvChiTietHD.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                }
                if (dgvChiTietHD.Columns.Contains("ThanhTien"))
                {
                    dgvChiTietHD.Columns["ThanhTien"].HeaderText = "Thành tiền";
                    dgvChiTietHD.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                }

                tongTienTamTinh = 0;
                foreach (DataRow r in dtCT.Rows)
                {
                    tongTienTamTinh += Convert.ToDecimal(r["ThanhTien"]);
                }
            }
            else
            {
                dgvChiTietHD.DataSource = null;
                tongTienTamTinh = 0;
            }

            TinhTienThanhToan();
        }
        private void TinhTienThanhToan()
        {
            int phanTramGiam = 0;
            if (cboKhuyenMai.SelectedItem is DataRowView drv)
            {
                phanTramGiam = Convert.ToInt32(drv["PhanTramGiam"]);
            }

            decimal tienGiam = Math.Round(tongTienTamTinh * phanTramGiam / 100m, 0);
            decimal thanhTien = tongTienTamTinh - tienGiam;

            txtTongTien.Text = tongTienTamTinh.ToString("N0");
            txtGiamGia.Text = tienGiam.ToString("N0");
            txtThanhTien.Text = thanhTien.ToString("N0");
        }

        private void frmBanHang_Load(object sender, EventArgs e)
        {
            NhanVien nhanVienHienTai = NhanVien.NguoiDungHienTai;
            if (nhanVienHienTai != null)
            {
                lblNguoiDung.Text = "Nhân viên trực: " + nhanVienHienTai.TenNhanVien
                    + " (" + nhanVienHienTai.ChucVu + ")";
            }
            else
            {
                lblNguoiDung.Text = "Nhân viên trực: Chưa đăng nhập";
            }

            btnBan1.Click += ChonBan_Click;
            btnBan2.Click += ChonBan_Click;
            btnBan3.Click += ChonBan_Click;
            btnBan4.Click += ChonBan_Click;
            btnBan5.Click += ChonBan_Click;
            btnBan6.Click += ChonBan_Click;

            LoadSoDo6Ban();
            LoadDanhMucVaMonAn();
            LoadKhuyenMai();
        }
        private void ChonBan_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                maBanDangChon = btn.Tag.ToString() ?? "";
                tenBanDangChon = btn.Text.Split('\n')[0];
                lblBanDangChon.Text = $"Đang chọn: {tenBanDangChon} ({maBanDangChon})";

                LoadSoDo6Ban();
                HienThiHoaDonBan(maBanDangChon);
            }
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void cboLoaiMon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLoaiMon.SelectedValue != null)
            {
                LoadMonAnTheoLoai(cboLoaiMon.SelectedValue.ToString() ?? "ALL");
            }
        }

        private void cboKhuyenMai_SelectedIndexChanged(object sender, EventArgs e)
        {
            TinhTienThanhToan();
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            string maNV = NhanVien.NguoiDungHienTai?.MaNhanVien ?? "NV01";
            string maMon = cboMonAn.SelectedValue?.ToString() ?? "";
            int soLuong = (int)nudSoLuong.Value;

            if (BanHangBUS.GoiMon(maBanDangChon, maNV, maMon, soLuong, out string thongBao))
            {
                string maLoaiHienTai = cboLoaiMon.SelectedValue?.ToString() ?? "ALL";
                LoadMonAnTheoLoai(maLoaiHienTai); // Cập nhật lại số lượng tồn hiển thị
                LoadSoDo6Ban();
                HienThiHoaDonBan(maBanDangChon);
                nudSoLuong.Value = 1;
            }
            else
            {
                MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (dgvChiTietHD.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maMon = dgvChiTietHD.CurrentRow.Cells["MaMonAn"].Value?.ToString() ?? "";
            int soLuong = Convert.ToInt32(dgvChiTietHD.CurrentRow.Cells["SoLuong"].Value);

            if (BanHangBUS.XoaMon(maBanDangChon, maMon, soLuong, out string thongBao))
            {
                string maLoaiHienTai = cboLoaiMon.SelectedValue?.ToString() ?? "ALL";
                LoadMonAnTheoLoai(maLoaiHienTai);
                LoadSoDo6Ban();
                HienThiHoaDonBan(maBanDangChon);
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (tongTienTamTinh <= 0)
            {
                MessageBox.Show("Bàn chưa có món nào để thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKM = cboKhuyenMai.SelectedValue?.ToString() ?? "";
            decimal giamGia = decimal.Parse(txtGiamGia.Text.Replace(",", "").Replace(".", ""));
            decimal thanhTien = decimal.Parse(txtThanhTien.Text.Replace(",", "").Replace(".", ""));

            if (MessageBox.Show($"Xác nhận thanh toán cho {tenBanDangChon}?\nTổng thanh toán: {thanhTien:N0} VNĐ",
                "Xác nhận thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (BanHangBUS.ThanhToan(maBanDangChon, maKM, tongTienTamTinh, giamGia, thanhTien, out string thongBao))
                {
                    MessageBox.Show(thongBao, "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cboKhuyenMai.SelectedIndex = 0;
                    LoadSoDo6Ban();
                    HienThiHoaDonBan(maBanDangChon);
                }
                else
                {
                    MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void menuMain_Click(object sender, EventArgs e)
        {
            frmMain f = new frmMain();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void menuQuanLy_Click(object sender, EventArgs e)
        {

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

        private void menuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

