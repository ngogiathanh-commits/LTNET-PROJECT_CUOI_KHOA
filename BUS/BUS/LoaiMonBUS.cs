using System;
using System.Data;
using QLQAN.DAL;
using QLQAN.DTO;

namespace QLQAN.BUS
{
    public class LoaiMonBUS
    {
        public static DataTable LayDanhSach() => LoaiMonDAL.LayDanhSachLoaiMon();
        public static DataTable TimKiem(string tuKhoa) => LoaiMonDAL.TimKiemLoaiMon(tuKhoa);

        public static bool Them(LoaiMon lm, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(lm.MaLoai) || string.IsNullOrWhiteSpace(lm.TenLoai))
            {
                thongBao = "Vui lòng nhập đầy đủ Mã loại và Tên loại món!";
                return false;
            }
            if (LoaiMonDAL.KiemTraTrungMa(lm.MaLoai))
            {
                thongBao = "Mã loại món này đã tồn tại!";
                return false;
            }

            if (LoaiMonDAL.ThemLoaiMon(lm))
            {
                thongBao = "Thêm loại món thành công!";
                return true;
            }
            thongBao = "Thêm loại món thất bại!";
            return false;
        }

        public static bool Sua(LoaiMon lm, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(lm.MaLoai) || string.IsNullOrWhiteSpace(lm.TenLoai))
            {
                thongBao = "Vui lòng chọn loại món cần sửa và nhập đủ Tên loại!";
                return false;
            }

            if (LoaiMonDAL.SuaLoaiMon(lm))
            {
                thongBao = "Cập nhật loại món thành công!";
                return true;
            }
            thongBao = "Cập nhật thất bại!";
            return false;
        }

        public static bool Xoa(string maLoai, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(maLoai))
            {
                thongBao = "Vui lòng chọn loại món cần xóa!";
                return false;
            }
            try
            {
                if (LoaiMonDAL.XoaLoaiMon(maLoai))
                {
                    thongBao = "Xóa loại món thành công!";
                    return true;
                }
                thongBao = "Xóa thất bại!";
                return false;
            }
            catch (Exception)
            {
                thongBao = "Không thể xóa loại món này vì đang có món ăn thuộc danh mục này!";
                return false;
            }
        }
    }
}