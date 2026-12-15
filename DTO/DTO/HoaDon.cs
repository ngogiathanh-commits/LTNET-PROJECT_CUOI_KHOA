using System;
using System.Collections.Generic;
using System.Text;

namespace QLQAN.DTO
{
    public class HoaDon
    {
        public string MaHoaDon { get; set; } = "";
        public DateTime NgayLap { get; set; } = DateTime.Now;
        public string TrangThai { get; set; } = "Chưa thanh toán";
        public decimal TongTien { get; set; }
        public decimal GiamGia { get; set; }
        public decimal ThanhTien { get; set; }
        public string MaNhanVien { get; set; } = "";
        public string? MaBan { get; set; }
        public string? MaKhuyenMai { get; set; }
    }
}
