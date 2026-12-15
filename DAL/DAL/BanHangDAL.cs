using System;
using System.Data;

namespace QLQAN.DAL
{
    public class BanHangDAL
    {
        // Lấy danh sách món ăn theo loại (hoặc tất cả)
        public static DataTable LayMonAnTheoLoai(string maLoai)
        {
            if (string.IsNullOrEmpty(maLoai) || maLoai == "ALL")
            {
                string query = @"SELECT MaMonAn, TenMonAn, DonGia, SoLuongTon,
                                        TenMonAn + N' (' + FORMAT(DonGia, 'N0') + N'đ - Tồn: ' + CAST(SoLuongTon AS NVARCHAR) + N')' AS HienThi
                                 FROM MonAn";
                return DataProvider.ExecuteQuery(query);
            }
            else
            {
                string query = @"SELECT MaMonAn, TenMonAn, DonGia, SoLuongTon,
                                        TenMonAn + N' (' + FORMAT(DonGia, 'N0') + N'đ - Tồn: ' + CAST(SoLuongTon AS NVARCHAR) + N')' AS HienThi
                                 FROM MonAn WHERE MaLoai = @MaLoai ";
                return DataProvider.ExecuteQuery(query, new object[] { maLoai });
            }
        }

        // Lấy thông tin 1 món ăn
        public static DataRow? LayThongTinMon(string maMon)
        {
            string query = "SELECT MaMonAn, TenMonAn, DonGia, SoLuongTon FROM MonAn WHERE MaMonAn = @MaMon ";
            DataTable dt = DataProvider.ExecuteQuery(query, new object[] { maMon });
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        // Lấy MaHoaDon chưa thanh toán của 1 bàn
        public static string LayMaHDChuaThanhToan(string maBan)
        {
            string query = "SELECT MaHoaDon FROM HoaDon WHERE MaBan = @MaBan AND TrangThai = N'Chưa thanh toán'";
            DataTable dt = DataProvider.ExecuteQuery(query, new object[] { maBan });
            return dt.Rows.Count > 0 ? dt.Rows[0]["MaHoaDon"].ToString() ?? "" : "";
        }

        // Lấy chi tiết hóa đơn (đặt alias DonGiaLuu AS DonGia để khớp với cột trên giao diện)
        public static DataTable LayChiTietHoaDon(string maHoaDon)
        {
            string query = @"SELECT ct.MaChiTiet, ct.MaMonAn, m.TenMonAn, ct.SoLuong, ct.DonGiaLuu AS DonGia, ct.ThanhTien
                             FROM ChiTietHoaDon ct
                             JOIN MonAn m ON ct.MaMonAn = m.MaMonAn
                             WHERE ct.MaHoaDon = @MaHoaDon ";
            return DataProvider.ExecuteQuery(query, new object[] { maHoaDon });
        }

        // Tạo hóa đơn mới và đổi trạng thái bàn thành Có khách
        public static bool TaoHoaDonMoi(string maHoaDon, string maNhanVien, string maBan)
        {
            string qHD = @"INSERT INTO HoaDon (MaHoaDon, NgayLap, TrangThai, TongTien, GiamGia, ThanhTien, MaNhanVien, MaBan)
                           VALUES ( @MaHoaDon , GETDATE(), N'Chưa thanh toán', 0, 0, 0, @MaNhanVien , @MaBan )";
            bool taoOK = DataProvider.ExecuteNonQuery(qHD, new object[] { maHoaDon, maNhanVien, maBan }) > 0;

            if (taoOK)
            {
                string qBan = "UPDATE Ban SET TrangThai = N'Có khách' WHERE MaBan = @MaBan ";
                DataProvider.ExecuteNonQuery(qBan, new object[] { maBan });
            }
            return taoOK;
        }

        // Thêm hoặc cộng dồn món vào ChiTietHoaDon (không chèn cột ThanhTien vì SQL tự tính PERSISTED)
        public static bool ThemHoacCapNhatMon(string maHoaDon, string maMonAn, int soLuongThem, decimal donGiaLuu)
        {
            string qCheck = "SELECT SoLuong FROM ChiTietHoaDon WHERE MaHoaDon = @MaHoaDon AND MaMonAn = @MaMonAn ";
            DataTable dt = DataProvider.ExecuteQuery(qCheck, new object[] { maHoaDon, maMonAn });

            bool ketQua;
            if (dt.Rows.Count > 0)
            {
                int soLuongMoi = Convert.ToInt32(dt.Rows[0]["SoLuong"]) + soLuongThem;
                string qUpdate = @"UPDATE ChiTietHoaDon 
                                   SET SoLuong = @SL 
                                   WHERE MaHoaDon = @MaHoaDon AND MaMonAn = @MaMonAn ";
                ketQua = DataProvider.ExecuteNonQuery(qUpdate, new object[] { soLuongMoi, maHoaDon, maMonAn }) > 0;
            }
            else
            {
                // Sinh mã chi tiết <= 15 ký tự khớp với VARCHAR(15)
                string maChiTiet = "CT" + DateTime.Now.ToString("ddHHmmssfff");
                string qInsert = @"INSERT INTO ChiTietHoaDon (MaChiTiet, MaHoaDon, MaMonAn, SoLuong, DonGiaLuu)
                                   VALUES ( @MaCT , @MaHD , @MaMon , @SL , @DG )";
                ketQua = DataProvider.ExecuteNonQuery(qInsert, new object[] { maChiTiet, maHoaDon, maMonAn, soLuongThem, donGiaLuu }) > 0;
            }

            if (ketQua)
            {
                CapNhatTonKho(maMonAn, -soLuongThem);
            }
            return ketQua;
        }

        // Xóa 1 món khỏi hóa đơn + Hoàn lại tồn kho
        public static bool XoaMonKhoiHoaDon(string maHoaDon, string maMonAn, int soLuongHoan, string maBan)
        {
            string qDel = "DELETE FROM ChiTietHoaDon WHERE MaHoaDon = @MaHD AND MaMonAn = @MaMon ";
            bool xoaOK = DataProvider.ExecuteNonQuery(qDel, new object[] { maHoaDon, maMonAn }) > 0;

            if (xoaOK)
            {
                CapNhatTonKho(maMonAn, soLuongHoan);

                // Nếu hóa đơn không còn món nào thì xóa hóa đơn và trả bàn về Trống
                string qCount = "SELECT COUNT(*) AS Dem FROM ChiTietHoaDon WHERE MaHoaDon = @MaHD ";
                DataTable dt = DataProvider.ExecuteQuery(qCount, new object[] { maHoaDon });
                if (dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0]["Dem"]) == 0)
                {
                    DataProvider.ExecuteNonQuery("DELETE FROM HoaDon WHERE MaHoaDon = @MaHD ", new object[] { maHoaDon });
                    DataProvider.ExecuteNonQuery("UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = @MaBan ", new object[] { maBan });
                }
            }
            return xoaOK;
        }

        private static void CapNhatTonKho(string maMon, int chenhLech)
        {
            string query = @"UPDATE MonAn 
                             SET SoLuongTon = SoLuongTon + @CL ,
                                 TrangThai = CASE WHEN (SoLuongTon + @CL2 ) > 0 THEN N'Còn hàng' ELSE N'Hết hàng' END
                             WHERE MaMonAn = @MaMon ";
            DataProvider.ExecuteNonQuery(query, new object[] { chenhLech, chenhLech, maMon });
        }

        // Thanh toán hóa đơn (dùng đúng cột MaKhuyenMai và MaHoaDon)
        public static bool ThanhToanHoaDon(string maHoaDon, string maBan, string maKhuyenMai, decimal tongTien, decimal giamGia, decimal thanhTien)
        {
            int rows;
            if (string.IsNullOrEmpty(maKhuyenMai))
            {
                string query = @"UPDATE HoaDon 
                                 SET NgayLap = GETDATE(), MaKhuyenMai = NULL, TongTien = @TongTien , 
                                     GiamGia = @GiamGia , ThanhTien = @ThanhTien , TrangThai = N'Đã thanh toán'
                                 WHERE MaHoaDon = @MaHD ";
                rows = DataProvider.ExecuteNonQuery(query, new object[] { tongTien, giamGia, thanhTien, maHoaDon });
            }
            else
            {
                string query = @"UPDATE HoaDon 
                                 SET NgayLap = GETDATE(), MaKhuyenMai = @MaKhuyenMai , TongTien = @TongTien , 
                                     GiamGia = @GiamGia , ThanhTien = @ThanhTien , TrangThai = N'Đã thanh toán'
                                 WHERE MaHoaDon = @MaHD ";
                rows = DataProvider.ExecuteNonQuery(query, new object[] { maKhuyenMai, tongTien, giamGia, thanhTien, maHoaDon });
            }

            if (rows > 0)
            {
                DataProvider.ExecuteNonQuery("UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = @MaBan ", new object[] { maBan });
                return true;
            }
            return false;
        }
    }
}

