namespace QLQAN.DTO
{
    public class NhanVien
    {
        public string MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
        public string ChucVu { get; set; }
        public string SoDienThoai { get; set; }
        public string MatKhau { get; set; }

        // Lưu thông tin nhân viên đang đăng nhập hiện tại để dùng chung cho toàn bộ các Form
        public static NhanVien NguoiDungHienTai { get; set; }
    }
}