using QLQAN.DAL;
using QLQAN.DTO;
using System.Data;

namespace QLQAN.DAL
{
    public class NhanVienDAL
    {
        public static NhanVien KiemTraDangNhap(string maNV, string matKhau)
        {
            // Giữ đúng khoảng trắng quanh dấu phẩy để DataProvider tách tham số chuẩn xác
            string query = "EXEC sp_DangNhap @SoDienThoai , @MatKhau";
            DataTable dt = DataProvider.ExecuteQuery(query, new object[] { maNV, matKhau });

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                NhanVien nv = new NhanVien
                {
                    MaNhanVien = row["MaNhanVien"].ToString(),
                    TenNhanVien = row["TenNhanVien"].ToString(),
                    ChucVu = row["ChucVu"].ToString(),
                    SoDienThoai = row["SoDienThoai"].ToString()
                };
                return nv;
            }
            return null; 
        }
        public static DataTable LayDanhSachNhanVien()
        {
            string query = "SELECT MaNhanVien, TenNhanVien, SoDienThoai, ChucVu FROM NhanVien";
            return DataProvider.ExecuteQuery(query);
        }
        public static DataTable TimKiemNhanVien(string tuKhoa)
        {
            string query = "SELECT MaNhanVien, TenNhanVien, SoDienThoai, ChucVu FROM NhanVien " +
                           "WHERE MaNhanVien LIKE @kw OR TenNhanVien LIKE @kw OR SoDienThoai LIKE @kw";
            return DataProvider.ExecuteQuery(query, new object[] { "%" + tuKhoa + "%" });
        }
        public static bool KiemTraTrungMa(string maNV)
        {
            string query = "SELECT MaNhanVien FROM NhanVien WHERE MaNhanVien = @MaNV";
            return DataProvider.ExecuteQuery(query, new object[] { maNV }).Rows.Count > 0;
        }
        public static bool KiemTraTrungSDT(string sdt, string maNVBoQua = "")
        {
            string query = "SELECT MaNhanVien FROM NhanVien WHERE SoDienThoai = @SDT AND MaNhanVien <> @MaNV";
            return DataProvider.ExecuteQuery(query, new object[] { sdt, maNVBoQua }).Rows.Count > 0;
        }
        public static bool ThemNhanVien(NhanVien nv)
        {
            string query = "INSERT INTO NhanVien (MaNhanVien, TenNhanVien, ChucVu, SoDienThoai, MatKhau) " +
                           "VALUES ( @MaNV , @TenNV , @ChucVu , @SDT , @MatKhau )";
            int result = DataProvider.ExecuteNonQuery(query, new object[] { nv.MaNhanVien, nv.TenNhanVien, nv.ChucVu, nv.SoDienThoai, nv.MatKhau });
            return result > 0;
        }
        public static bool SuaNhanVien(NhanVien nv)
        {
            string query = "UPDATE NhanVien SET TenNhanVien = @TenNV , SoDienThoai = @SDT , ChucVu = @ChucVu WHERE MaNhanVien = @MaNV";
            int result = DataProvider.ExecuteNonQuery(query, new object[] { nv.TenNhanVien, nv.SoDienThoai, nv.ChucVu, nv.MaNhanVien });
            return result > 0;
        }
        public static bool CapLaiMatKhauMacDinh(string maNV, string matKhauMacDinh)
        {
            string query = "UPDATE NhanVien SET MatKhau = @MK WHERE MaNhanVien = @MaNV";
            return DataProvider.ExecuteNonQuery(query, new object[] { matKhauMacDinh, maNV }) > 0;
        }
        public static bool XoaNhanVien(string maNV)
        {
            string query = "DELETE FROM NhanVien WHERE MaNhanVien = @MaNV";
            return DataProvider.ExecuteNonQuery(query, new object[] { maNV }) > 0;
        }
        public static bool DoiMatKhau(string maNV, string matKhauCu, string matKhauMoi)
        {
            string query = "EXEC sp_DoiMatKhau @MaNV , @MKCu , @MKMoi";
            DataTable dt = DataProvider.ExecuteQuery(query, new object[] { maNV, matKhauCu, matKhauMoi });
            return dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0]["KetQua"]) == 1;
        }

        public static bool KiemTraTaiKhoanHopLe(string maNV, string sdt)
        {
            string query = "SELECT MaNhanVien FROM NhanVien WHERE MaNhanVien = @MaNV AND SoDienThoai = @SDT";
            DataTable dt = DataProvider.ExecuteQuery(query, new object[] { maNV, sdt });
            return dt.Rows.Count > 0;
        }

        public static bool CapNhatMatKhau(string maNV, string matKhauMoi)
        {
            string query = "UPDATE NhanVien SET MatKhau = @MatKhauMoi WHERE MaNhanVien = @MaNV";
            int result = DataProvider.ExecuteNonQuery(query, new object[] { matKhauMoi, maNV });
            return result > 0;
        }
    }
}