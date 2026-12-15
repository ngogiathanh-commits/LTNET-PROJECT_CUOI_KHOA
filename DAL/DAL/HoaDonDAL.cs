using System;
using System.Data;

namespace QLQAN.DAL
{
    public class HoaDonDAL
    {
        // Lấy toàn bộ danh sách hóa đơn kèm tên nhân viên, tên bàn, tên khuyến mãi
        public static DataTable LayDanhSachHoaDon()
        {
            string query = @"SELECT hd.MaHoaDon, hd.NgayLap, b.TenBan, nv.TenNhanVien, 
                                    ISNULL(km.TenKhuyenMai, N'Không áp dụng') AS TenKhuyenMai,
                                    hd.TongTien, hd.GiamGia, hd.ThanhTien, hd.TrangThai, hd.MaBan
                             FROM HoaDon hd
                             LEFT JOIN Ban b ON hd.MaBan = b.MaBan
                             LEFT JOIN NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien
                             LEFT JOIN KhuyenMai km ON hd.MaKhuyenMai = km.MaKhuyenMai
                             ORDER BY hd.NgayLap DESC";
            return DataProvider.ExecuteQuery(query);
        }

        // Tìm kiếm & lọc hóa đơn theo khoảng ngày, trạng thái và từ khóa
        public static DataTable TimKiemHoaDon(DateTime tuNgay, DateTime denNgay, string trangThai, string tuKhoa)
        {
            string query = @"SELECT hd.MaHoaDon, hd.NgayLap, b.TenBan, nv.TenNhanVien, 
                                    ISNULL(km.TenKhuyenMai, N'Không áp dụng') AS TenKhuyenMai,
                                    hd.TongTien, hd.GiamGia, hd.ThanhTien, hd.TrangThai, hd.MaBan
                             FROM HoaDon hd
                             LEFT JOIN Ban b ON hd.MaBan = b.MaBan
                             LEFT JOIN NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien
                             LEFT JOIN KhuyenMai km ON hd.MaKhuyenMai = km.MaKhuyenMai
                             WHERE CAST(hd.NgayLap AS DATE) BETWEEN @TuNgay AND @DenNgay
                               AND ( @TrangThai = N'Tất cả' OR hd.TrangThai = @TrangThai2 )
                               AND ( hd.MaHoaDon LIKE @kw OR b.TenBan LIKE @kw2 OR nv.TenNhanVien LIKE @kw3 )
                             ORDER BY hd.NgayLap DESC";

            string kw = "%" + tuKhoa + "%";
            return DataProvider.ExecuteQuery(query, new object[]
            {
                tuNgay.Date, denNgay.Date, trangThai, trangThai, kw, kw, kw
            });
        }

        // Lấy danh sách món ăn của 1 hóa đơn
        public static DataTable LayChiTietHoaDon(string maHoaDon)
        {
            string query = @"SELECT ct.MaMonAn, m.TenMonAn, ct.SoLuong, ct.DonGiaLuu, ct.ThanhTien
                             FROM ChiTietHoaDon ct
                             JOIN MonAn m ON ct.MaMonAn = m.MaMonAn
                             WHERE ct.MaHoaDon = @MaHD ";
            return DataProvider.ExecuteQuery(query, new object[] { maHoaDon });
        }

        // Xóa hóa đơn (bảng ChiTietHoaDon tự động xóa theo nhờ ON DELETE CASCADE)
        public static bool XoaHoaDon(string maHoaDon, string maBan, string trangThai)
        {
            // Nếu hóa đơn chưa thanh toán, hoàn lại số lượng tồn kho cho các món trong hóa đơn trước khi xóa
            if (trangThai == "Chưa thanh toán")
            {
                DataTable dtCT = LayChiTietHoaDon(maHoaDon);
                foreach (DataRow row in dtCT.Rows)
                {
                    string maMon = row["MaMonAn"].ToString() ?? "";
                    int soLuong = Convert.ToInt32(row["SoLuong"]);
                    string qHoanKho = @"UPDATE MonAn 
                                        SET SoLuongTon = SoLuongTon + @SL ,
                                            TrangThai = N'Còn hàng'
                                        WHERE MaMonAn = @MaMon ";
                    DataProvider.ExecuteNonQuery(qHoanKho, new object[] { soLuong, maMon });
                }

                if (!string.IsNullOrEmpty(maBan))
                {
                    DataProvider.ExecuteNonQuery("UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = @MaBan ", new object[] { maBan });
                }
            }

            string query = "DELETE FROM HoaDon WHERE MaHoaDon = @MaHD ";
            return DataProvider.ExecuteNonQuery(query, new object[] { maHoaDon }) > 0;
        }
    }
}