using System;
using System.Data;
using QLQAN.DAL;

namespace QLQAN.BUS
{
    public class BanHangBUS
    {
        public static DataTable LayMonAnTheoLoai(string maLoai) => BanHangDAL.LayMonAnTheoLoai(maLoai);
        public static string LayMaHDChuaThanhToan(string maBan) => BanHangDAL.LayMaHDChuaThanhToan(maBan);
        public static DataTable LayChiTietHoaDon(string maHoaDon) => BanHangDAL.LayChiTietHoaDon(maHoaDon);

        public static bool GoiMon(string maBan, string maNV, string maMon, int soLuong, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(maBan))
            {
                thongBao = "Vui lòng chọn một bàn trước khi gọi món!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(maMon))
            {
                thongBao = "Vui lòng chọn món ăn!";
                return false;
            }
            if (soLuong <= 0)
            {
                thongBao = "Số lượng gọi phải lớn hơn 0!";
                return false;
            }

            DataRow? mon = BanHangDAL.LayThongTinMon(maMon);
            if (mon == null)
            {
                thongBao = "Không tìm thấy thông tin món ăn!";
                return false;
            }

            int soLuongTon = Convert.ToInt32(mon["SoLuongTon"]);
            if (soLuongTon <= 0)
            {
                thongBao = "Món này đã hết hàng!";
                return false;
            }
            if (soLuong > soLuongTon)
            {
                thongBao = $"Số lượng tồn kho chỉ còn {soLuongTon} phần, không đủ đáp ứng!";
                return false;
            }

            decimal donGia = Convert.ToDecimal(mon["DonGia"]);
            string maHoaDon = BanHangDAL.LayMaHDChuaThanhToan(maBan);

            if (string.IsNullOrEmpty(maHoaDon))
            {
                // Sinh mã đúng 10 ký tự (HD + ddHHmmss) khớp với MaHoaDon VARCHAR(10)
                maHoaDon = "HD" + DateTime.Now.ToString("ddHHmmss");
                if (!BanHangDAL.TaoHoaDonMoi(maHoaDon, maNV, maBan))
                {
                    thongBao = "Không thể khởi tạo hóa đơn mới cho bàn!";
                    return false;
                }
            }

            if (BanHangDAL.ThemHoacCapNhatMon(maHoaDon, maMon, soLuong, donGia))
            {
                thongBao = "Đã thêm món vào bàn!";
                return true;
            }

            thongBao = "Thêm món thất bại!";
            return false;
        }

        public static bool XoaMon(string maBan, string maMon, int soLuong, out string thongBao)
        {
            string maHoaDon = BanHangDAL.LayMaHDChuaThanhToan(maBan);
            if (string.IsNullOrEmpty(maHoaDon) || string.IsNullOrEmpty(maMon))
            {
                thongBao = "Vui lòng chọn món cần xóa trên bảng chi tiết!";
                return false;
            }

            if (BanHangDAL.XoaMonKhoiHoaDon(maHoaDon, maMon, soLuong, maBan))
            {
                thongBao = "Đã xóa món và hoàn lại số lượng tồn kho!";
                return true;
            }

            thongBao = "Xóa món thất bại!";
            return false;
        }

        public static bool ThanhToan(string maBan, string maKhuyenMai, decimal tongTien, decimal giamGia, decimal thanhTien, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(maBan))
            {
                thongBao = "Vui lòng chọn bàn cần thanh toán!";
                return false;
            }

            string maHoaDon = BanHangDAL.LayMaHDChuaThanhToan(maBan);
            if (string.IsNullOrEmpty(maHoaDon))
            {
                thongBao = "Bàn này hiện chưa có hóa đơn nào để thanh toán!";
                return false;
            }

            if (BanHangDAL.ThanhToanHoaDon(maHoaDon, maBan, maKhuyenMai, tongTien, giamGia, thanhTien))
            {
                thongBao = $"Thanh toán thành công hóa đơn {maHoaDon}!\nTổng khách thanh toán: {thanhTien:N0} VNĐ";
                return true;
            }

            thongBao = "Thanh toán thất bại!";
            return false;
        }
    }
}