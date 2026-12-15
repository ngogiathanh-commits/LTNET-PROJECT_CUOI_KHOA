using QLQAN.DAL;
using System;
using System.Data;

namespace QLQAN.DAL
{
    public class MainDAL
    {
        // 1. Đếm số bàn đang có khách
        public static int DemBanCoKhach()
        {
            string query = "SELECT COUNT(*) FROM Ban WHERE TrangThai = N'Có khách'";
            DataTable dt = DataProvider.ExecuteQuery(query);
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        // 2. Đếm tổng số bàn hiện có
        public static int DemTongSoBan()
        {
            string query = "SELECT COUNT(*) FROM Ban";
            DataTable dt = DataProvider.ExecuteQuery(query);
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        // 3. Đếm số hóa đơn lập trong ngày hôm nay
        public static int DemHoaDonHomNay()
        {
            string query = "SELECT COUNT(*) FROM HoaDon WHERE CAST(NgayLap AS DATE) = CAST(GETDATE() AS DATE)";
            DataTable dt = DataProvider.ExecuteQuery(query);
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        // 4. Tính tổng doanh thu các hóa đơn đã thanh toán hôm nay
        public static decimal TinhDoanhThuHomNay()
        {
            string query = "SELECT ISNULL(SUM(TongTien), 0) FROM HoaDon WHERE TrangThai = N'Đã thanh toán' AND CAST(NgayLap AS DATE) = CAST(GETDATE() AS DATE)";
            DataTable dt = DataProvider.ExecuteQuery(query);
            return Convert.ToDecimal(dt.Rows[0][0]);
        }
    }
}