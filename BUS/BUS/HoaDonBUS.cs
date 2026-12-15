using QLQAN.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace QLQAN.BUS
{
    public class HoaDonBUS
    {
        public static DataTable LayDanhSach() => HoaDonDAL.LayDanhSachHoaDon();

        public static DataTable TimKiem(DateTime tuNgay, DateTime denNgay, string trangThai, string tuKhoa)
        {
            return HoaDonDAL.TimKiemHoaDon(tuNgay, denNgay, trangThai, tuKhoa);
        }

        public static DataTable LayChiTiet(string maHoaDon) => HoaDonDAL.LayChiTietHoaDon(maHoaDon);

        public static bool Xoa(string maHoaDon, string maBan, string trangThai, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(maHoaDon))
            {
                thongBao = "Vui lòng chọn hóa đơn cần xóa!";
                return false;
            }

            if (HoaDonDAL.XoaHoaDon(maHoaDon, maBan, trangThai))
            {
                thongBao = "Đã xóa hóa đơn thành công!";
                return true;
            }

            thongBao = "Xóa hóa đơn thất bại!";
            return false;
        }
    }
}
