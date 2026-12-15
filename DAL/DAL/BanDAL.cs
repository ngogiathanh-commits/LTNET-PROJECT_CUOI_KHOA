using System.Data;
using QLQAN.DTO;

namespace QLQAN.DAL
{
    public class BanDAL
    {
        public static DataTable LayDanhSachBan()
        {
            string query = "SELECT MaBan, TenBan, TrangThai FROM Ban ORDER BY MaBan ASC";
            return DataProvider.ExecuteQuery(query);
        }

        public static bool SuaBan(Ban ban)
        {
            string query = "UPDATE Ban SET TenBan = @TenBan , TrangThai = @TrangThai WHERE MaBan = @MaBan";
            return DataProvider.ExecuteNonQuery(query, new object[] { ban.TenBan, ban.TrangThai, ban.MaBan }) > 0;
        }
    }
}