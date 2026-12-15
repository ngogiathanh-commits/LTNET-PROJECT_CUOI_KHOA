using System.Data;
using QLQAN.DTO;

namespace QLQAN.DAL
{
    public class MonAnDAL
    {
        // Lấy danh sách món ăn kèm Tên danh mục (TenLoai)
        public static DataTable LayDanhSachMonAn()
        {
            string query = @"SELECT m.MaMonAn, m.TenMonAn, l.TenLoai, m.DonGia, m.SoLuongTon, m.TrangThai, m.MaLoai
                             FROM MonAn m
                             LEFT JOIN LoaiMon l ON m.MaLoai = l.MaLoai";
            return DataProvider.ExecuteQuery(query);
        }

        // Lấy danh sách Loại món để đổ vào ComboBox Danh mục
        public static DataTable LayDanhSachLoaiMon()
        {
            return DataProvider.ExecuteQuery("SELECT MaLoai, TenLoai FROM LoaiMon");
        }

        public static bool KiemTraTrungMa(string maMon)
        {
            string query = "SELECT MaMonAn FROM MonAn WHERE MaMonAn = @MaMon";
            return DataProvider.ExecuteQuery(query, new object[] { maMon }).Rows.Count > 0;
        }

        public static bool ThemMonAn(MonAn mon)
        {
            string query = @"INSERT INTO MonAn (MaMonAn, TenMonAn, MaLoai, DonGia, SoLuongTon, TrangThai)
                             VALUES ( @MaMon , @TenMon , @MaLoai , @DonGia , @SoLuongTon , @TrangThai )";
            return DataProvider.ExecuteNonQuery(query, new object[]
            {
                mon.MaMonAn, mon.TenMonAn, mon.MaLoai, mon.DonGia, mon.SoLuongTon, mon.TrangThai
            }) > 0;
        }

        public static bool SuaMonAn(MonAn mon)
        {
            string query = @"UPDATE MonAn
                             SET TenMonAn = @TenMon , MaLoai = @MaLoai , DonGia = @DonGia ,
                                 SoLuongTon = @SoLuongTon , TrangThai = @TrangThai
                             WHERE MaMonAn = @MaMon";
            return DataProvider.ExecuteNonQuery(query, new object[]
            {
                mon.TenMonAn, mon.MaLoai, mon.DonGia, mon.SoLuongTon, mon.TrangThai, mon.MaMonAn
            }) > 0;
        }

        public static bool CapNhatGia(string maMon, decimal donGiaMoi)
        {
            string query = "UPDATE MonAn SET DonGia = @DonGia WHERE MaMonAn = @MaMon";
            return DataProvider.ExecuteNonQuery(query, new object[] { donGiaMoi, maMon }) > 0;
        }

        public static bool XoaMonAn(string maMon)
        {
            string query = "DELETE FROM MonAn WHERE MaMonAn = @MaMon";
            return DataProvider.ExecuteNonQuery(query, new object[] { maMon }) > 0;
        }
    }
}