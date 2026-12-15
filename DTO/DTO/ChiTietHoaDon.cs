using System;
using System.Collections.Generic;
using System.Text;

namespace QLQAN.DTO
{
    public class ChiTietHoaDon
    {
        public string MaChiTiet { get; set; } = "";
        public string MaHoaDon { get; set; } = "";
        public string MaMonAn { get; set; } = "";
        public int SoLuong { get; set; }
        public decimal DonGiaLuu { get; set; }
        public decimal ThanhTien { get; set; }

        public ChiTietHoaDon() { }

        public ChiTietHoaDon(string maChiTiet, string maHoaDon, string maMonAn, int soLuong, decimal donGiaLuu)
        {
            MaChiTiet = maChiTiet;
            MaHoaDon = maHoaDon;
            MaMonAn = maMonAn;
            SoLuong = soLuong;
            DonGiaLuu = donGiaLuu;
            ThanhTien = soLuong * donGiaLuu;
        }
    }
}
