using System;
using System.Data;

namespace QLQAN.DAL
{
    public class ThongKeDAL
    {
        // 1. Lấy 4 chỉ số tổng quan trong khoảng thời gian
        public static DataTable LayTongQuanThongKe(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"SELECT COUNT(MaHoaDon) AS SoHoaDon,
                                    ISNULL(SUM(TongTien), 0) AS TongTienHang,
                                    ISNULL(SUM(GiamGia), 0) AS TongGiamGia,
                                    ISNULL(SUM(ThanhTien), 0) AS DoanhThuThuc
                             FROM HoaDon
                             WHERE TrangThai = N'Đã thanh toán'
                               AND CAST(NgayLap AS DATE) BETWEEN @TuNgay AND @DenNgay ";
            return DataProvider.ExecuteQuery(query, new object[] { tuNgay.Date, denNgay.Date });
        }

        // 2. Thống kê doanh thu gom nhóm theo từng ngày
        public static DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"SELECT CAST(NgayLap AS DATE) AS Ngay,
                                    COUNT(MaHoaDon) AS SoHoaDon,
                                    ISNULL(SUM(TongTien), 0) AS TongTienHang,
                                    ISNULL(SUM(GiamGia), 0) AS TongGiamGia,
                                    ISNULL(SUM(ThanhTien), 0) AS DoanhThuThuc
                             FROM HoaDon
                             WHERE TrangThai = N'Đã thanh toán'
                               AND CAST(NgayLap AS DATE) BETWEEN @TuNgay AND @DenNgay
                             GROUP BY CAST(NgayLap AS DATE)
                             ORDER BY Ngay DESC";
            return DataProvider.ExecuteQuery(query, new object[] { tuNgay.Date, denNgay.Date });
        }

        // 3. Thống kê số lượng bán & doanh thu theo từng món ăn (sắp xếp bán chạy nhất lên đầu)
        public static DataTable LayThongKeMonAn(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"SELECT m.MaMonAn, m.TenMonAn, ISNULL(lm.TenLoai, N'Khác') AS TenLoai,
                                    SUM(ct.SoLuong) AS TongSoLuongBan,
                                    SUM(ct.ThanhTien) AS TongDoanhThuMon
                             FROM ChiTietHoaDon ct
                             JOIN HoaDon hd ON ct.MaHoaDon = hd.MaHoaDon
                             JOIN MonAn m ON ct.MaMonAn = m.MaMonAn
                             LEFT JOIN LoaiMon lm ON m.MaLoai = lm.MaLoai
                             WHERE hd.TrangThai = N'Đã thanh toán'
                               AND CAST(hd.NgayLap AS DATE) BETWEEN @TuNgay AND @DenNgay
                             GROUP BY m.MaMonAn, m.TenMonAn, lm.TenLoai
                             ORDER BY TongSoLuongBan DESC, TongDoanhThuMon DESC";
            return DataProvider.ExecuteQuery(query, new object[] { tuNgay.Date, denNgay.Date });
        }
    }
}