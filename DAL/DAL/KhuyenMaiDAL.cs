using System.Data;
using QLQAN.DTO;

namespace QLQAN.DAL
{
    public class KhuyenMaiDAL
    {
        public static DataTable LayDanhSachKhuyenMai()
        {
            string query = "SELECT MaKhuyenMai, TenKhuyenMai, PhanTramGiam, NgayBatDau, NgayKetThuc, TrangThai FROM KhuyenMai";
            return DataProvider.ExecuteQuery(query);
        }

        // Lấy các khuyến mãi còn hiệu lực (dùng đổ vào ComboBox ở frmBanHang)
        public static DataTable LayKhuyenMaiDangApDung()
        {
            string query = @"SELECT MaKhuyenMai, TenKhuyenMai, PhanTramGiam 
                             FROM KhuyenMai 
                             WHERE TrangThai = N'Đang áp dụng' 
                               AND CAST(GETDATE() AS DATE) BETWEEN NgayBatDau AND NgayKetThuc";
            return DataProvider.ExecuteQuery(query);
        }

        public static DataTable TimKiemKhuyenMai(string tuKhoa)
        {
            string query = @"SELECT MaKhuyenMai, TenKhuyenMai, PhanTramGiam, NgayBatDau, NgayKetThuc, TrangThai 
                             FROM KhuyenMai 
                             WHERE MaKhuyenMai LIKE @kw OR TenKhuyenMai LIKE @kw";
            return DataProvider.ExecuteQuery(query, new object[] { "%" + tuKhoa + "%" });
        }

        public static bool KiemTraTrungMa(string maKhuyenMai)
        {
            string query = "SELECT MaKhuyenMai FROM KhuyenMai WHERE MaKhuyenMai = @MaKhuyenMai";
            return DataProvider.ExecuteQuery(query, new object[] { maKhuyenMai }).Rows.Count > 0;
        }

        public static bool ThemKhuyenMai(KhuyenMai km)
        {
            string query = @"INSERT INTO KhuyenMai (MaKhuyenMai, TenKhuyenMai, PhanTramGiam, NgayBatDau, NgayKetThuc, TrangThai) 
                             VALUES ( @MaKhuyenMai , @TenKhuyenMai , @PhanTramGiam , @NgayBatDau , @NgayKetThuc , @TrangThai )";
            return DataProvider.ExecuteNonQuery(query, new object[]
            {
                km.MaKhuyenMai, km.TenKhuyenMai, km.PhanTramGiam, km.NgayBatDau.Date, km.NgayKetThuc.Date, km.TrangThai
            }) > 0;
        }

        public static bool SuaKhuyenMai(KhuyenMai km)
        {
            string query = @"UPDATE KhuyenMai 
                             SET TenKhuyenMai = @TenKhuyenMai , PhanTramGiam = @PhanTramGiam , 
                                 NgayBatDau = @NgayBatDau , NgayKetThuc = @NgayKetThuc , TrangThai = @TrangThai 
                             WHERE MaKhuyenMai = @MaKhuyenMai";
            return DataProvider.ExecuteNonQuery(query, new object[]
            {
                km.TenKhuyenMai, km.PhanTramGiam, km.NgayBatDau.Date, km.NgayKetThuc.Date, km.TrangThai, km.MaKhuyenMai
            }) > 0;
        }

        public static bool XoaKhuyenMai(string maKhuyenMai)
        {
            string query = "DELETE FROM KhuyenMai WHERE MaKhuyenMai = @MaKhuyenMai";
            return DataProvider.ExecuteNonQuery(query, new object[] { maKhuyenMai }) > 0;
        }
    }
}
