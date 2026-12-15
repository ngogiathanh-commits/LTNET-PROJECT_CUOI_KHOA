using System;
using System.Collections.Generic;
using System.Text;

namespace QLQAN.DTO
{
    public class KhuyenMai
    {
        public string MaKhuyenMai { get; set; } = "";
        public string TenKhuyenMai { get; set; } = "";
        public int PhanTramGiam { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string TrangThai { get; set; } = "Đang áp dụng";

        public KhuyenMai()
        {
        }

        public KhuyenMai(string maKhuyenMai, string tenKhuyenMai, int phanTramGiam, DateTime ngayBatDau, DateTime ngayKetThuc, string trangThai)
        {
            MaKhuyenMai = maKhuyenMai;
            TenKhuyenMai = tenKhuyenMai;
            PhanTramGiam = phanTramGiam;
            NgayBatDau = ngayBatDau;
            NgayKetThuc = ngayKetThuc;
            TrangThai = trangThai;
        }
    }
}
