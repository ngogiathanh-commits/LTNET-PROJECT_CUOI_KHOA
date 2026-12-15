using QLQAN.DAL;
using QLQAN.DTO;
using System.Data;

namespace QLQAN.BUS
{
    public class NhanVienBUS
    {
        public const string MAT_KHAU_MAC_DINH = "123456";

        public static DataTable LayDanhSach() => NhanVienDAL.LayDanhSachNhanVien();
        public static DataTable TimKiem(string tuKhoa) => NhanVienDAL.TimKiemNhanVien(tuKhoa);
        //Thêm nhân viên với mật khẩu cho sẵn
        public static bool Them(NhanVien nv, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(nv.MaNhanVien) || string.IsNullOrWhiteSpace(nv.TenNhanVien) || string.IsNullOrWhiteSpace(nv.SoDienThoai))
            {
                thongBao = "Vui lòng nhập đầy đủ Mã nhân viên, Họ tên và Số điện thoại!";
                return false;
            }
            if (NhanVienDAL.KiemTraTrungMa(nv.MaNhanVien))
            {
                thongBao = "Mã nhân viên này đã tồn tại!";
                return false;
            }
            if (NhanVienDAL.KiemTraTrungSDT(nv.SoDienThoai))
            {
                thongBao = "Số điện thoại này đã được dùng cho nhân viên khác!";
                return false;
            }

            // Gán sẵn mật khẩu mặc định
            nv.MatKhau = MAT_KHAU_MAC_DINH;

            if (NhanVienDAL.ThemNhanVien(nv))
            {
                thongBao = "Thêm nhân viên thành công!\n" +
                           "- Tài khoản đăng nhập (SĐT): " + nv.SoDienThoai + "\n" +
                           "- Mật khẩu mặc định: " + MAT_KHAU_MAC_DINH;
                return true;
            }
            thongBao = "Thêm nhân viên thất bại!";
            return false;
        }
        //Cập nhật thông tin nhân viên và phân quyền
        public static bool Sua(NhanVien nv, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(nv.MaNhanVien) || string.IsNullOrWhiteSpace(nv.TenNhanVien) || string.IsNullOrWhiteSpace(nv.SoDienThoai))
            {
                thongBao = "Vui lòng chọn nhân viên và nhập đủ Họ tên, Số điện thoại!";
                return false;
            }
            if (NhanVienDAL.KiemTraTrungSDT(nv.SoDienThoai, nv.MaNhanVien))
            {
                thongBao = "Số điện thoại này đã thuộc về nhân viên khác!";
                return false;
            }
            // Ngăn Admin tự hạ quyền của chính mình khi đang đăng nhập
            if (NhanVien.NguoiDungHienTai != null && nv.MaNhanVien == NhanVien.NguoiDungHienTai.MaNhanVien && nv.ChucVu != "Admin")
            {
                thongBao = "Bạn không thể tự hạ quyền Admin của chính mình!";
                return false;
            }

            if (NhanVienDAL.SuaNhanVien(nv))
            {
                thongBao = "Cập nhật thông tin và phân quyền thành công!";
                return true;
            }
            thongBao = "Cập nhật thất bại!";
            return false;
        }
        //Cấp lại mật khẩu mặc định cho nhân viên
        public static bool ResetMatKhau(string maNV, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(maNV))
            {
                thongBao = "Vui lòng chọn nhân viên cần đặt lại mật khẩu!";
                return false;
            }
            if (NhanVienDAL.CapLaiMatKhauMacDinh(maNV, MAT_KHAU_MAC_DINH))
            {
                thongBao = "Đã đặt lại mật khẩu của nhân viên " + maNV + " về mặc định: " + MAT_KHAU_MAC_DINH;
                return true;
            }
            thongBao = "Đặt lại mật khẩu thất bại!";
            return false;
        }
        //Xóa nhân viên khỏi hệ thống
        public static bool Xoa(string maNV, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(maNV))
            {
                thongBao = "Vui lòng chọn nhân viên cần xóa!";
                return false;
            }
            if (NhanVien.NguoiDungHienTai != null && maNV == NhanVien.NguoiDungHienTai.MaNhanVien)
            {
                thongBao = "Không thể xóa tài khoản đang đăng nhập!";
                return false;
            }
            try
            {
                if (NhanVienDAL.XoaNhanVien(maNV))
                {
                    thongBao = "Xóa nhân viên thành công!";
                    return true;
                }
                thongBao = "Xóa thất bại!";
                return false;
            }
            catch (Exception)
            {
                thongBao = "Không thể xóa nhân viên này vì đã có lịch sử lập hóa đơn!";
                return false;
            }
        }
        //Đổi mật khẩu cho nhân viên
        public static bool DoiMatKhau(string maNhanVien, string matKhauCu, string matKhauMoi, string xacNhanMatKhau, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(matKhauCu) || string.IsNullOrWhiteSpace(matKhauMoi) || string.IsNullOrWhiteSpace(xacNhanMatKhau))
            {
                thongBao = "Vui lòng nhập đầy đủ mật khẩu cũ và mật khẩu mới!";
                return false;
            }
            if (matKhauMoi != xacNhanMatKhau)
            {
                thongBao = "Mật khẩu mới và xác nhận mật khẩu không khớp!";
                return false;
            }
            if (NhanVienDAL.DoiMatKhau(maNhanVien, matKhauCu, matKhauMoi))
            {
                thongBao = "Đổi mật khẩu thành công!";
                return true;
            }
            thongBao = "Mật khẩu cũ không chính xác!";
            return false;
        }

        //Quên mật khẩu cho nhân viên
        public static bool QuenMatKhau(string maNV, string sdt, string mkMoi, string xacNhanMK, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(maNV) || string.IsNullOrWhiteSpace(sdt) || string.IsNullOrWhiteSpace(mkMoi))
            {
                thongBao = "Vui lòng nhập đầy đủ thông tin!";
                return false;
            }
            if (mkMoi != xacNhanMK)
            {
                thongBao = "Mật khẩu mới và xác nhận không khớp!";
                return false;
            }
            if (!NhanVienDAL.KiemTraTaiKhoanHopLe(maNV, sdt))
            {
                thongBao = "Mã nhân viên hoặc Số điện thoại không chính xác!";
                return false;
            }
            if (NhanVienDAL.CapLaiMatKhauMacDinh(maNV, mkMoi))
            {
                thongBao = "Đặt lại mật khẩu thành công!";
                return true;
            }
            thongBao = "Đặt lại mật khẩu thất bại!";
            return false;
        }

        // Kiểm tra dữ liệu và gọi DAL đăng nhập
        public static NhanVien DangNhap(string sdt, string matKhau, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(sdt) || string.IsNullOrWhiteSpace(matKhau))
            {
                thongBao = "Vui lòng nhập đầy đủ Số điện thoại và Mật khẩu!";
                return null;
            }

            NhanVien nv = NhanVienDAL.KiemTraDangNhap(sdt, matKhau);
            if (nv == null)
            {
                thongBao = "Sai Số điện thoại hoặc Mật khẩu! Vui lòng thử lại.";
                return null;
            }

            thongBao = "Đăng nhập thành công!";
            return nv;
        }
    }
}