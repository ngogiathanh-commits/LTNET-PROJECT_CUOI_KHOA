using System;
using System.Data;
using QLQAN.DAL;
using QLQAN.DTO;

namespace QLQAN.BUS
{
    public class MonAnBUS
    {
        public static DataTable LayDanhSach() => MonAnDAL.LayDanhSachMonAn();
        public static DataTable LayDanhMuc() => MonAnDAL.LayDanhSachLoaiMon();

        // Tự động gán Trạng thái dựa vào Số lượng tồn
        private static string XacDinhTrangThai(int soLuongTon)
        {
            return soLuongTon > 0 ? "Còn hàng" : "Hết hàng";
        }

        public static bool Them(MonAn mon, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(mon.MaMonAn) || string.IsNullOrWhiteSpace(mon.TenMonAn))
            {
                thongBao = "Vui lòng nhập đầy đủ Mã món ăn và Tên món ăn!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(mon.MaLoai))
            {
                thongBao = "Vui lòng chọn Danh mục món ăn!";
                return false;
            }
            if (mon.DonGia <= 0)
            {
                thongBao = "Đơn giá phải lớn hơn 0!";
                return false;
            }
            if (MonAnDAL.KiemTraTrungMa(mon.MaMonAn))
            {
                thongBao = "Mã món ăn này đã tồn tại!";
                return false;
            }

            mon.TrangThai = XacDinhTrangThai(mon.SoLuongTon);

            if (MonAnDAL.ThemMonAn(mon))
            {
                thongBao = "Thêm món ăn thành công!";
                return true;
            }
            thongBao = "Thêm món ăn thất bại!";
            return false;
        }

        public static bool Sua(MonAn mon, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(mon.MaMonAn) || string.IsNullOrWhiteSpace(mon.TenMonAn))
            {
                thongBao = "Vui lòng chọn món ăn cần sửa và nhập đủ Tên món!";
                return false;
            }
            if (mon.DonGia <= 0)
            {
                thongBao = "Đơn giá phải lớn hơn 0!";
                return false;
            }

            mon.TrangThai = XacDinhTrangThai(mon.SoLuongTon);

            if (MonAnDAL.SuaMonAn(mon))
            {
                thongBao = "Cập nhật thông tin món ăn thành công!";
                return true;
            }
            thongBao = "Cập nhật thất bại!";
            return false;
        }

        public static bool CapNhatGiaNhanh(string maMon, decimal donGiaMoi, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(maMon))
            {
                thongBao = "Vui lòng chọn món ăn trên bảng cần cập nhật giá!";
                return false;
            }
            if (donGiaMoi <= 0)
            {
                thongBao = "Đơn giá mới phải lớn hơn 0!";
                return false;
            }
            if (MonAnDAL.CapNhatGia(maMon, donGiaMoi))
            {
                thongBao = "Đã cập nhật đơn giá mới thành công!";
                return true;
            }
            thongBao = "Cập nhật giá thất bại!";
            return false;
        }

        public static bool Xoa(string maMon, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(maMon))
            {
                thongBao = "Vui lòng chọn món ăn cần xóa!";
                return false;
            }
            try
            {
                if (MonAnDAL.XoaMonAn(maMon))
                {
                    thongBao = "Xóa món ăn thành công!";
                    return true;
                }
                thongBao = "Xóa thất bại!";
                return false;
            }
            catch (Exception)
            {
                thongBao = "Không thể xóa món ăn này vì đã có trong hóa đơn bán hàng!";
                return false;
            }
        }
    }
}