using System;
using System.Data;
using QLQAN.DAL;
using QLQAN.DTO;

namespace QLQAN.BUS
{
    public class KhuyenMaiBUS
    {
        public static DataTable LayDanhSach() => KhuyenMaiDAL.LayDanhSachKhuyenMai();
        public static DataTable LayDanhSachHieuLuc() => KhuyenMaiDAL.LayKhuyenMaiDangApDung();
        public static DataTable TimKiem(string tuKhoa) => KhuyenMaiDAL.TimKiemKhuyenMai(tuKhoa);

        public static bool Them(KhuyenMai km, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(km.MaKhuyenMai) || string.IsNullOrWhiteSpace(km.TenKhuyenMai))
            {
                thongBao = "Vui lòng nhập đầy đủ Mã khuyến mãi và Tên chương trình!";
                return false;
            }
            if (km.PhanTramGiam <= 0 || km.PhanTramGiam > 100)
            {
                thongBao = "Phần trăm giảm giá phải từ 1% đến 100%!";
                return false;
            }
            if (km.NgayKetThuc.Date < km.NgayBatDau.Date)
            {
                thongBao = "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu!";
                return false;
            }
            if (KhuyenMaiDAL.KiemTraTrungMa(km.MaKhuyenMai))
            {
                thongBao = "Mã khuyến mãi này đã tồn tại!";
                return false;
            }

            if (KhuyenMaiDAL.ThemKhuyenMai(km))
            {
                thongBao = "Thêm chương trình khuyến mãi thành công!";
                return true;
            }
            thongBao = "Thêm khuyến mãi thất bại!";
            return false;
        }

        public static bool Sua(KhuyenMai km, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(km.MaKhuyenMai) || string.IsNullOrWhiteSpace(km.TenKhuyenMai))
            {
                thongBao = "Vui lòng chọn khuyến mãi cần sửa và nhập đủ Tên chương trình!";
                return false;
            }
            if (km.PhanTramGiam <= 0 || km.PhanTramGiam > 100)
            {
                thongBao = "Phần trăm giảm giá phải từ 1% đến 100%!";
                return false;
            }
            if (km.NgayKetThuc.Date < km.NgayBatDau.Date)
            {
                thongBao = "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu!";
                return false;
            }

            if (KhuyenMaiDAL.SuaKhuyenMai(km))
            {
                thongBao = "Cập nhật khuyến mãi thành công!";
                return true;
            }
            thongBao = "Cập nhật thất bại!";
            return false;
        }

        public static bool Xoa(string maKhuyenMai, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(maKhuyenMai))
            {
                thongBao = "Vui lòng chọn khuyến mãi cần xóa!";
                return false;
            }
            try
            {
                if (KhuyenMaiDAL.XoaKhuyenMai(maKhuyenMai))
                {
                    thongBao = "Xóa khuyến mãi thành công!";
                    return true;
                }
                thongBao = "Xóa thất bại!";
                return false;
            }
            catch (Exception)
            {
                thongBao = "Xóa thất bại!";
                return false;
            }
        }
    }
}
