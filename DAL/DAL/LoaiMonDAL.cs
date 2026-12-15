using System.Data;
using QLQAN.DTO;

namespace QLQAN.DAL
{
    public class LoaiMonDAL
    {
        public static DataTable LayDanhSachLoaiMon()
        {
            string query = "SELECT MaLoai, TenLoai FROM LoaiMon";
            return DataProvider.ExecuteQuery(query);
        }

        public static DataTable TimKiemLoaiMon(string tuKhoa)
        {
            string query = "SELECT MaLoai, TenLoai FROM LoaiMon WHERE MaLoai LIKE @kw OR TenLoai LIKE @kw";
            return DataProvider.ExecuteQuery(query, new object[] { "%" + tuKhoa + "%" });
        }

        public static bool KiemTraTrungMa(string maLoai)
        {
            string query = "SELECT MaLoai FROM LoaiMon WHERE MaLoai = @MaLoai";
            return DataProvider.ExecuteQuery(query, new object[] { maLoai }).Rows.Count > 0;
        }

        public static bool ThemLoaiMon(LoaiMon lm)
        {
            string query = "INSERT INTO LoaiMon (MaLoai, TenLoai) VALUES ( @MaLoai , @TenLoai )";
            return DataProvider.ExecuteNonQuery(query, new object[] { lm.MaLoai, lm.TenLoai }) > 0;
        }

        public static bool SuaLoaiMon(LoaiMon lm)
        {
            string query = "UPDATE LoaiMon SET TenLoai = @TenLoai WHERE MaLoai = @MaLoai";
            return DataProvider.ExecuteNonQuery(query, new object[] { lm.TenLoai, lm.MaLoai }) > 0;
        }

        public static bool XoaLoaiMon(string maLoai)
        {
            string query = "DELETE FROM LoaiMon WHERE MaLoai = @MaLoai";
            return DataProvider.ExecuteNonQuery(query, new object[] { maLoai }) > 0;
        }
    }
}